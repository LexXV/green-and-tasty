using System.Globalization;
using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2.Model;
using Item = System.Collections.Generic.Dictionary<string, Amazon.DynamoDBv2.Model.AttributeValue>;

namespace APIHandler.Storage;

public static class StorageMappings
{
    private static AttributeValue Text(string value) => new() { S = value };
    private static AttributeValue Number(decimal value) => new() { N = value.ToString(CultureInfo.InvariantCulture) };
    private static AttributeValue Flag(bool value) => new() { BOOL = value };
    private static AttributeValue Ids(IReadOnlyList<string> values) => new() { L = values.Select(Text).ToList() };

    // Use this same representation for UTC keys and inclusive report scan bounds.
    public static string Timestamp(DateTime utc)
    {
        if (utc.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Expected a UTC timestamp.", nameof(utc));
        DynamoDBEntry entry = utc;
        return entry.AsString();
    }

    private static AttributeValue Time(DateTime value) => Text(Timestamp(value));

    private static string HistoryDate(string value)
    {
        _ = DateOnly.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        return value;
    }

    private static AttributeValue Lines(IReadOnlyList<DishLine> dishes) => new()
    {
        L = dishes.Select(line => new AttributeValue
        {
            M = new Item
            {
                ["dishId"] = Text(line.DishId),
                ["quantity"] = Number(line.Quantity),
                ["state"] = Number((int)line.State)
            }
        }).ToList()
    };

    private static void Optional(Item item, string name, string? value)
    {
        if (value != null)
            item.Add(name, Text(value));
    }

    public static Item Encode<T>(T entity)
    {
        switch (entity)
        {
            case LocationEntity location:
                var place = new Item
                {
                    ["id"] = Text(location.Id),
                    ["address"] = Text(location.Address),
                    ["description"] = Text(location.Description),
                    ["totalCapacity"] = Number(location.TotalCapacity),
                    ["averageOccupancy"] = Text(location.AverageOccupancy),
                    ["rating"] = Number(location.Rating),
                    ["specialtyDishIds"] = Ids(location.SpecialtyDishIds)
                };
                Optional(place, "imageUrl", location.ImageUrl);
                return place;

            case DishEntity dish:
                var food = new Item
                {
                    ["id"] = Text(dish.Id),
                    ["name"] = Text(dish.Name),
                    ["description"] = Text(dish.Description),
                    ["dishType"] = Number((int)dish.DishType),
                    ["price"] = Number(dish.Price),
                    ["weight"] = Text(dish.Weight),
                    ["calories"] = Text(dish.Calories),
                    ["proteins"] = Text(dish.Proteins),
                    ["fats"] = Text(dish.Fats),
                    ["carbohydrates"] = Text(dish.Carbohydrates),
                    ["vitamins"] = Text(dish.Vitamins),
                    ["state"] = Number((int)dish.State),
                    ["locationId"] = Text(dish.LocationId)
                };
                Optional(food, "imageUrl", dish.ImageUrl);
                return food;

            case TableEntity table:
                return new Item
                {
                    ["id"] = Text(table.Id),
                    ["locationId"] = Text(table.LocationId),
                    ["capacity"] = Number(table.Capacity),
                    ["tableNumber"] = Number(table.TableNumber)
                };

            case WaiterEntity waiter:
                return new Item
                {
                    ["userId"] = Text(waiter.UserId),
                    ["locationId"] = Text(waiter.LocationId),
                    ["createdAt"] = Time(waiter.CreatedAt),
                    ["reservations"] = Ids(waiter.Reservations)
                };

            case ReservationEntity reservation:
                var booking = new Item
                {
                    ["id"] = Text(reservation.Id),
                    ["tableId"] = Text(reservation.TableId),
                    ["waiterId"] = Text(reservation.WaiterId),
                    ["createdByWaiter"] = Flag(reservation.CreatedByWaiter),
                    ["startTime"] = Time(reservation.StartTime),
                    ["endTime"] = Time(reservation.EndTime),
                    ["guestCount"] = Number(reservation.GuestCount),
                    ["status"] = Number((int)reservation.Status)
                };
                Optional(booking, "customerId", reservation.CustomerId);
                return booking;

            case OrderEntity order:
                var purchase = new Item
                {
                    ["orderId"] = Text(order.OrderId),
                    ["customerId"] = Text(order.CustomerId),
                    ["reservationId"] = Text(order.ReservationId),
                    ["reservationAddress"] = Text(order.ReservationAddress),
                    ["reservationTime"] = Text(order.ReservationTime),
                    ["dishes"] = Lines(order.Dishes),
                    ["status"] = Number((int)order.Status),
                    ["discountPercent"] = Number(order.DiscountPercent)
                };
                if (order.CreatedAt is DateTime created)
                    purchase.Add("createdAt", Time(created));
                Optional(purchase, "groupBonusTier", order.GroupBonusTier);
                return purchase;

            case GroupReservationEntity group:
                return new Item
                {
                    ["groupReservationId"] = Text(group.GroupReservationId),
                    ["reservationId"] = Text(group.ReservationId),
                    ["reservationToken"] = Text(group.ReservationToken),
                    ["status"] = Number((int)group.Status)
                };

            case GuestSessionEntity session:
                var guest = new Item
                {
                    ["guestSessionId"] = Text(session.GuestSessionId),
                    ["groupReservationId"] = Text(session.GroupReservationId),
                    ["dishes"] = Lines(session.Dishes),
                    ["isOwnerSession"] = Flag(session.IsOwnerSession),
                    ["isSubmitted"] = Flag(session.IsSubmitted)
                };
                Optional(guest, "guestName", session.GuestName);
                Optional(guest, "guestSessionTokenHash", session.GuestSessionTokenHash);
                Optional(guest, "ownerUserId", session.OwnerUserId);
                if (session.SubmittedAt is DateTime submitted)
                    guest.Add("submittedAt", Time(submitted));
                return guest;

            case FeedbackEntity feedback:
                var review = new Item
                {
                    ["reservationId"] = Text(feedback.ReservationId),
                    ["createdAt"] = Time(feedback.CreatedAt),
                    ["locationId"] = Text(feedback.LocationId),
                    ["userId"] = feedback.UserId == null ? new AttributeValue { NULL = true } : Text(feedback.UserId),
                    ["rating"] = Number(feedback.Rating),
                    ["type"] = Number((int)feedback.Type)
                };
                Optional(review, "comment", feedback.Comment);
                return review;

            case ProfileImageEntity image:
                return new Item { ["userId"] = Text(image.UserId), ["imageKey"] = Text(image.ImageKey) };

            case NotificationEntity notification:
                var notice = new Item
                {
                    ["id"] = Text(notification.Id),
                    ["userId"] = Text(notification.UserId),
                    ["message"] = Text(notification.Message),
                    ["createdAt"] = Time(notification.CreatedAt),
                    ["isRead"] = Flag(notification.IsRead)
                };
                Optional(notice, "orderId", notification.OrderId);
                Optional(notice, "reservationId", notification.ReservationId);
                return notice;

            case ReportEntity report:
                return new Item
                {
                    ["waiterId"] = Text(report.WaiterId),
                    ["date"] = Time(report.Date.Date),
                    ["locationId"] = Text(report.LocationId),
                    ["averageServiceRating"] = Number(report.AverageServiceRating),
                    ["minimumServiceRating"] = Number(report.MinimumServiceRating),
                    ["averageCuisineRating"] = Number(report.AverageCuisineRating),
                    ["minimumCuisineRating"] = Number(report.MinimumCuisineRating),
                    ["totalRevenue"] = Number(report.TotalRevenue),
                    ["hoursWorked"] = Number(report.HoursWorked),
                    ["ordersProcessed"] = Number(report.OrdersProcessed)
                };

            case ReportHistoryEntity history:
                return EncodeHistory(history);
            default:
                throw new NotSupportedException($"Unsupported storage entity {typeof(T).Name}.");
        }
    }

    private static Item EncodeHistory(ReportHistoryEntity history)
    {
        var item = new Item
        {
            ["id"] = Text(history.Id),
            ["userId"] = Text(history.UserId),
            ["reportType"] = Number((int)history.ReportType),
            ["startDate"] = Text(HistoryDate(history.StartDate)),
            ["endDate"] = Text(HistoryDate(history.EndDate)),
            ["locationId"] = Text(history.LocationId),
            ["locationName"] = Text(history.LocationName),
            ["totalOrders"] = Number(history.TotalOrders)
        };
        void Metric(string key, decimal? value) =>
            item.Add(key, Number(value ?? throw new InvalidDataException($"Missing history field {key}.")));
        void Snapshot(string key, string? value) =>
            item.Add(key, Text(value ?? throw new InvalidDataException($"Missing history field {key}.")));

        switch (history.ReportType)
        {
            case ReportKind.Service:
                Snapshot("waiterId", history.WaiterId);
                Snapshot("waiterName", history.WaiterName);
                Snapshot("waiterEmail", history.WaiterEmail);
                Metric("workingHours", history.WorkingHours);
                Metric("avgServiceFeedback", history.AvgServiceFeedback);
                Metric("minServiceFeedback", history.MinServiceFeedback);
                Metric("deltaAvgServiceFeedback", history.DeltaAvgServiceFeedback);
                Metric("deltaTotalOrders", history.DeltaTotalOrders);
                break;
            case ReportKind.Sales:
                Metric("avgCuisineFeedback", history.AvgCuisineFeedback);
                Metric("minCuisineFeedback", history.MinCuisineFeedback);
                Metric("revenue", history.Revenue);
                Metric("deltaAvgCuisineFeedback", history.DeltaAvgCuisineFeedback);
                Metric("deltaRevenue", history.DeltaRevenue);
                break;
            default:
                throw new InvalidDataException("Unknown report type.");
        }
        return item;
    }

    public static T Decode<T>(Item item) => (T)new Reader(item).Read(typeof(T));

    private sealed class Reader(Item item)
    {
        private string StringValue(string key) =>
            item[key].S ?? throw new InvalidDataException($"Expected string field {key}.");
        private string? OptionalText(string key) => item.ContainsKey(key) ? StringValue(key) : null;
        private int Integer(string key) => int.Parse(item[key].N, CultureInfo.InvariantCulture);
        private decimal Amount(string key) => decimal.Parse(item[key].N, NumberStyles.Float, CultureInfo.InvariantCulture);
        private bool Boolean(string key) =>
            item[key].BOOL ?? throw new InvalidDataException($"Expected Boolean field {key}.");
        private DateTime Instant(string key) => DateTime.Parse(StringValue(key), CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
        private DateTime? OptionalTime(string key) => item.ContainsKey(key) ? Instant(key) : null;
        private string[] Sequence(string key) => item[key].L.Select(value => value.S).ToArray();

        private DishLine[] Dishes() => item["dishes"].L.Select(value =>
        {
            var line = new Reader(value.M);
            return new DishLine(line.StringValue("dishId"), line.Integer("quantity"), (LineState)line.Integer("state"));
        }).ToArray();

        internal object Read(Type type)
        {
            if (type == typeof(LocationEntity))
                return new LocationEntity(StringValue("id"), StringValue("address"), StringValue("description"),
                    Integer("totalCapacity"), StringValue("averageOccupancy"), OptionalText("imageUrl"),
                    Amount("rating"), Sequence("specialtyDishIds"));
            if (type == typeof(DishEntity))
                return new DishEntity(StringValue("id"), StringValue("name"), StringValue("description"),
                    (DishKind)Integer("dishType"), Amount("price"), StringValue("weight"), StringValue("calories"),
                    StringValue("proteins"), StringValue("fats"), StringValue("carbohydrates"), StringValue("vitamins"),
                    OptionalText("imageUrl"), (DishState)Integer("state"), StringValue("locationId"));
            if (type == typeof(TableEntity))
                return new TableEntity(StringValue("id"), StringValue("locationId"), Integer("capacity"),
                    Integer("tableNumber"));
            if (type == typeof(WaiterEntity))
                return new WaiterEntity(StringValue("userId"), StringValue("locationId"), Instant("createdAt"),
                    Sequence("reservations"));
            if (type == typeof(ReservationEntity))
                return new ReservationEntity(StringValue("id"), StringValue("tableId"), OptionalText("customerId"),
                    StringValue("waiterId"), Boolean("createdByWaiter"), Instant("startTime"), Instant("endTime"),
                    Integer("guestCount"), (ReservationState)Integer("status"));
            if (type == typeof(OrderEntity))
                return new OrderEntity(StringValue("orderId"), StringValue("customerId"), StringValue("reservationId"),
                    StringValue("reservationAddress"), StringValue("reservationTime"), Dishes(), (OrderState)Integer("status"),
                    OptionalTime("createdAt"), OptionalText("groupBonusTier"),
                    item.ContainsKey("discountPercent") ? Integer("discountPercent") : 0);
            if (type == typeof(GroupReservationEntity))
                return new GroupReservationEntity(StringValue("groupReservationId"), StringValue("reservationId"),
                    StringValue("reservationToken"), (GroupState)Integer("status"));
            if (type == typeof(GuestSessionEntity))
                return new GuestSessionEntity(StringValue("guestSessionId"), StringValue("groupReservationId"),
                    OptionalText("guestName"), Dishes(), OptionalText("guestSessionTokenHash"), Boolean("isOwnerSession"),
                    OptionalText("ownerUserId"), Boolean("isSubmitted"), OptionalTime("submittedAt"));
            if (type == typeof(FeedbackEntity))
                return new FeedbackEntity(StringValue("reservationId"), Instant("createdAt"), StringValue("locationId"),
                    item["userId"].NULL == true ? null : StringValue("userId"), OptionalText("comment"),
                    Integer("rating"), (FeedbackKind)Integer("type"));
            if (type == typeof(ProfileImageEntity))
                return new ProfileImageEntity(StringValue("userId"), StringValue("imageKey"));
            if (type == typeof(NotificationEntity))
                return new NotificationEntity(StringValue("id"), StringValue("userId"), StringValue("message"),
                    Instant("createdAt"), OptionalText("orderId"), OptionalText("reservationId"),
                    item.ContainsKey("isRead") && Boolean("isRead"));
            if (type == typeof(ReportEntity))
                return new ReportEntity(StringValue("waiterId"), Instant("date"), StringValue("locationId"),
                    Amount("averageServiceRating"), Amount("minimumServiceRating"), Amount("averageCuisineRating"),
                    Amount("minimumCuisineRating"), Amount("totalRevenue"), Amount("hoursWorked"), Integer("ordersProcessed"));
            if (type == typeof(ReportHistoryEntity))
                return History();
            throw new NotSupportedException($"Unsupported storage entity {type.Name}.");
        }

        private ReportHistoryEntity History()
        {
            var common = new ReportHistoryEntity(StringValue("id"), StringValue("userId"),
                (ReportKind)Integer("reportType"), HistoryDate(StringValue("startDate")), HistoryDate(StringValue("endDate")),
                StringValue("locationId"), StringValue("locationName"), Integer("totalOrders"));
            return common.ReportType switch
            {
                ReportKind.Service => common with
                {
                    WaiterId = StringValue("waiterId"), WaiterName = StringValue("waiterName"),
                    WaiterEmail = StringValue("waiterEmail"), WorkingHours = Amount("workingHours"),
                    AvgServiceFeedback = Amount("avgServiceFeedback"), MinServiceFeedback = Amount("minServiceFeedback"),
                    DeltaAvgServiceFeedback = Amount("deltaAvgServiceFeedback"), DeltaTotalOrders = Amount("deltaTotalOrders")
                },
                ReportKind.Sales => common with
                {
                    AvgCuisineFeedback = Amount("avgCuisineFeedback"), MinCuisineFeedback = Amount("minCuisineFeedback"),
                    Revenue = Amount("revenue"), DeltaAvgCuisineFeedback = Amount("deltaAvgCuisineFeedback"),
                    DeltaRevenue = Amount("deltaRevenue")
                },
                _ => throw new InvalidDataException("Unknown report type.")
            };
        }
    }
}
