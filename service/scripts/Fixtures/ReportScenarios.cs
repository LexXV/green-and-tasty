using System.Globalization;
using APIHandler.Storage;
using static Fixtures.FixtureFiles;

namespace Fixtures;

internal sealed class ReportScenarios(FixtureFiles files, FixtureStorage storage)
{
    private readonly DateTime date = files.Date;
    private readonly Bindings b = files.Bound;
    private string Waiter => b.Subject("W");
    private string Hall => b.Ids["L"];
    private string Admin => b.Subject("A");
    private bool Single => files.Scenario == "single-visit";

    private ReportEntity[] Weekly() =>
    [
        new(Waiter, date.AddDays(-8), Hall, 4, 3, 4, 3, 40, 2, 2),
        new(Waiter, date.AddDays(-7), Hall, 4, 4, 5, 5, 20, 1.5m, 1),
        new(Waiter, date, Hall, 2, 1, 3, 2, 40, 3.5m, 3)
    ];

    private ReportEntity[] Expected(string checkpoint)
    {
        if (checkpoint == "empty") return [];
        if (!Single) return Weekly();
        return [checkpoint == "after-rf2"
            ? new(Waiter, date.AddDays(-1), Hall, 3, 2, 4, 3, 20, 2.5m, 2)
            : new(Waiter, date.AddDays(-1), Hall, 4, 4, 5, 5, 0, 1.5m, 1)];
    }

    private static string Day(DateTime value) => value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private bool MatchesHistory(List<Item> history)
    {
        if (history.Count != 2 || history.Select(r => r["id"].S).Distinct().Count() != 2) return false;
        if (history.Any(h => !Guid.TryParse(h["id"].S, out _))) return false;
        var rows = history.OrderBy(h => h["reportType"].N, StringComparer.Ordinal).ToArray();
        var start = Day(date.AddDays(-7));
        var end = Day(date);
        var service = new ReportHistoryEntity(rows[0]["id"].S, Admin, ReportKind.Service,
            start, end, Hall, "Test Hall", Single ? 1 : 4, Waiter, FixtureAccounts.FullName("W"),
            files.Input.Accounts["W"].Email, Single ? 1.5m : 5, Single ? 4 : 3, Single ? 4 : 1,
            Single ? 0 : 75, Single ? 0 : 200);
        var sales = new ReportHistoryEntity(rows[1]["id"].S, Admin, ReportKind.Sales,
            start, end, Hall, "Test Hall", Single ? 1 : 4, AvgCuisineFeedback: Single ? 5 : 4,
            MinCuisineFeedback: Single ? 5 : 2, Revenue: Single ? 0 : 60, DeltaAvgCuisineFeedback: 0,
            DeltaRevenue: Single ? 0 : 50);
        return Row.Canonical(rows[0]) == Row.Canonical(StorageMappings.Encode(service))
            && Row.Canonical(rows[1]) == Row.Canonical(StorageMappings.Encode(sales));
    }

    // Never use the caller GSI for a preflight. Read both base tables consistently, including empty pages.
    public async Task<object> Check(string checkpoint)
    {
        var start = date.AddDays(-15);
        var reports = await storage.Scan("Reports", row =>
        {
            var day = DateTime.Parse(row["date"].S, CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal).Date;
            return day >= start && day <= date;
        });
        var history = await storage.Scan("ReportsHistory", row => row["userId"].S == Admin);
        var observation = new
        {
            Checkpoint = checkpoint, VisitDate = Single ? Day(date.AddDays(-1)) : null,
            PreviousStart = Day(start), PreviousEnd = Day(date.AddDays(-8)),
            CurrentStart = Day(date.AddDays(-7)), CurrentEnd = Day(date), Caller = Admin,
            Reports = reports.Select(Row.View).ToArray(), History = history.Select(Row.View).ToArray()
        };
        files.Record(checkpoint, observation);

        var expected = Expected(checkpoint).Select(r => Row.Canonical(StorageMappings.Encode(r)))
            .Order(StringComparer.Ordinal);
        Require(expected.SequenceEqual(reports.Select(Row.Canonical)), "Unexpected aggregate keys or fields. See private evidence.");
        if (checkpoint is "exported" or "after-rf2")
        {
            Require(MatchesHistory(history), "Unexpected report history. See private evidence.");
            var path = Path.Combine(files.EvidenceDirectory, "exported-history.json");
            var snapshot = Json(observation.History);
            if (File.Exists(path))
                Require(File.ReadAllText(path) == snapshot, "Exported history changed.");
            else
            {
                Require(checkpoint == "exported", "Missing original export evidence.");
                Save(path, snapshot);
            }
        }
        else Require(history.Count == 0, "Unexpected caller history. See private evidence.");
        return observation;
    }

    public async Task<List<Row>> Prepare()
    {
        if (!Single)
            return Weekly().Select(r => new Row("Reports", Day(r.Date), r)).ToList();

        var id = b.Ids["RF"];
        Require((await storage.Query("Feedback", null, "reservationId", id)).Count == 0,
            "The reporting visit already has feedback.");
        var start = date.AddDays(-1).AddHours(12);
        List<Row> rows =
        [
            new("Reservations", "RF", new ReservationEntity(id, b.Ids["T1"], b.Subject("C"), Waiter, false,
                start, start.AddMinutes(90), 1, ReservationState.InProgress)),
            FixtureData.Order(b, start, true),
            new("Waiters", "W", new WaiterEntity(Waiter, Hall, b.SetupUtc, []))
        ];
        await storage.InspectRows(rows, singleVisit: true);
        return rows;
    }
}
