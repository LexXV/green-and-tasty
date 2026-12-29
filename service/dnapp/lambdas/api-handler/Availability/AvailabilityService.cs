using APIHandler.Storage;

namespace APIHandler.Availability;

internal sealed class AvailabilityService(AvailabilityRepository repository)
{
    private static readonly TimeSpan Duration = TimeSpan.FromMinutes(90);
    private static readonly TimeSpan Buffer = TimeSpan.FromMinutes(15);

    internal async Task<Table[]> SearchAsync(string? locationId, int capacity, DateTime start)
    {
        var close = start.Date.AddHours(22);
        if (close - start < Duration) return [];

        List<Table> available = [];
        foreach (var table in await repository.TablesAsync(locationId))
        {
            if (table.Capacity < capacity) continue;
            var bookings = await repository.ReservationsAsync(table.Id);
            if (HasGap(bookings, start, close))
                available.Add(new Table(table.Id, table.LocationId, table.Capacity, table.TableNumber));
        }
        return available.ToArray();
    }

    private static bool HasGap(IEnumerable<ReservationEntity> bookings, DateTime cursor, DateTime close)
    {
        // Search needs one continuous gap. Overlapping reservations can only move its start forward.
        foreach (var booking in bookings.Where(b => b.Status == ReservationState.Reserved).OrderBy(b => b.StartTime))
        {
            if (booking.StartTime >= close) break;
            if (booking.EndTime <= cursor) continue;
            if (booking.StartTime - cursor >= Duration) return true;
            cursor = booking.EndTime;
        }
        return close - cursor >= Duration;
    }

    internal async Task<TimeSlot[]> SlotsAsync(string tableId, DateTime start)
    {
        var close = start.Date.AddHours(22);
        if (close - start < Duration) return [];

        var opening = start.Date.AddHours(10);
        var offset = (start - opening).Ticks % Duration.Ticks;
        if (offset > 0) start = start.AddTicks(Duration.Ticks - offset);

        // Unlike search, even a cancelled reservation blocks an overlapping slot.
        var bookings = (await repository.ReservationsAsync(tableId)).OrderBy(b => b.StartTime).ToArray();
        List<TimeSlot> slots = [];
        var next = 0;
        while (close - start >= Duration)
        {
            while (next < bookings.Length && bookings[next].EndTime <= start) next++;
            var end = start + Duration;
            if (next < bookings.Length && bookings[next].StartTime < end)
            {
                var blockedUntil = bookings[next++].EndTime;
                if (blockedUntil >= close) break;
                start = blockedUntil + Buffer;
                continue;
            }
            slots.Add(new TimeSlot(start, end));
            start = end + Buffer;
        }
        return slots.ToArray();
    }
}
