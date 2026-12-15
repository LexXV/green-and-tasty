namespace APIHandler.Storage;

// An empty page can still have a continuation. Only a null cursor ends the read.
public sealed record StoragePage<T>(IReadOnlyList<T> Items, string? NextCursor);

public sealed class StorageBindings(IReadOnlyDictionary<string, string> variables)
{
    // Keep ordinals even if the caller supplied a case-insensitive environment dictionary.
    private readonly Dictionary<string, string> names = new(variables, StringComparer.Ordinal);

    public string ApiRegion => names["REGION"];
    public string WorkerRegion => names["AwsRegion"];
    public string SenderRegion => names["Region"];
    public string WorkerReports => names["ReportsTableName"];
    public string SenderReports => names["ReportTableName"];
    public string SenderLocations => names["LocationTableName"];

    public string Locations => names["locationsTable"];
    public string Dishes => names["dishesTable"];
    public string Tables => names["tablesTable"];
    public string Waiters => names["WaiterListTableName"];
    public string Reservations => names["reservationsTable"];
    public string Orders => names["ordersTable"];
    public string GroupReservations => names["groupReservationsTable"];
    public string GuestSessions => names["guestSessionTable"];
    public string Feedback => names["FEEDBACK_TABLE_NAME"];
    public string ProfileImages => names["profileImagesTable"];
    public string Notifications => names["notificationsTable"];
    public string Reports => names["reportsTable"];
    public string ReportsHistory => names["reportsHistoryTable"];

    public string TablesByLocation => names["tableLocationIdIndex"];
    public string WaitersByLocation => names["waitersGlobalIndex"];
    public string ReservationsByTable => names["reservationsTableGlobalIndex"];
    public string ReservationsByWaiter => names["reservationsWaiterIdGlobalIndex"];
    public string ReservationsByCustomer => names["reservationsCustomerIdGlobalIndex"];
    public string OrdersByCustomer => "GSI_CustomerId";
    public string OrdersByReservation => names.GetValueOrDefault("OrderIndexReservationId", "GSI_ReservationId");
    public string GroupsByToken => "reservationToken";
    public string GroupsByReservation => "reservationId";
    public string SessionsByGroup => "groupReservationId";
    public string SessionsByHash => "guestSessionTokenHash";
    public string FeedbackByLocation => names["feedbackGlobalIndex"];
    public string NotificationsByUser => names["notificationsUserIdIndex"];
    public string HistoryByUser => "UserIdIndex";
}

public interface ILocationRepository
{
    Task<LocationEntity?> GetAsync(string tableName, string id);
    Task SaveAsync(string tableName, LocationEntity record);
    Task DeleteAsync(string tableName, string id);
    Task<StoragePage<LocationEntity>> ScanAsync(string tableName, string? cursor);
}

public interface IDishRepository
{
    Task<DishEntity?> GetAsync(string tableName, string id);
    Task SaveAsync(string tableName, DishEntity record);
    Task DeleteAsync(string tableName, string id);
    Task<StoragePage<DishEntity>> ScanAsync(string tableName, string? cursor);
}

public interface ITableRepository
{
    Task<TableEntity?> GetAsync(string tableName, string id);
    Task SaveAsync(string tableName, TableEntity record);
    Task DeleteAsync(string tableName, string id);
    Task<StoragePage<TableEntity>> ByLocationAsync(string tableName, string indexName, string locationId,
        string? cursor, bool consistentRead = false);
}

public interface IWaiterRepository
{
    Task<WaiterEntity?> GetAsync(string tableName, string userId);
    Task SaveAsync(string tableName, WaiterEntity record);
    Task DeleteAsync(string tableName, string userId);
    Task<StoragePage<WaiterEntity>> ByLocationAsync(string tableName, string indexName, string locationId,
        string? cursor, bool consistentRead = false);
}

public interface IReservationRepository
{
    Task<ReservationEntity?> GetAsync(string tableName, string id);
    Task SaveAsync(string tableName, ReservationEntity record);
    Task DeleteAsync(string tableName, string id);
    Task<StoragePage<ReservationEntity>> ByTableAsync(string tableName, string indexName, string tableId,
        string? cursor, bool consistentRead = false);
    Task<StoragePage<ReservationEntity>> ByWaiterAsync(string tableName, string indexName, string waiterId,
        string? cursor, bool consistentRead = false);
    Task<StoragePage<ReservationEntity>> ByCustomerAsync(string tableName, string indexName, string customerId,
        string? cursor, bool consistentRead = false);
}

public interface IOrderRepository
{
    Task<OrderEntity?> GetAsync(string tableName, string orderId, string customerId);
    Task SaveAsync(string tableName, OrderEntity record);
    Task DeleteAsync(string tableName, string orderId, string customerId);
    Task<StoragePage<OrderEntity>> ByCustomerAsync(string tableName, string indexName, string customerId,
        string? cursor, bool consistentRead = false);
    Task<StoragePage<OrderEntity>> ByReservationAsync(string tableName, string indexName, string reservationId,
        string? cursor, bool consistentRead = false);

    // Return one ID per line across all orders, including repeats, regardless of quantity.
    Task<StoragePage<string>> ScanDishIdsAsync(string tableName, string? cursor);
}

public interface IGroupReservationRepository
{
    Task<GroupReservationEntity?> GetAsync(string tableName, string groupReservationId);
    Task SaveAsync(string tableName, GroupReservationEntity record);
    Task<StoragePage<GroupReservationEntity>> ByTokenAsync(string tableName, string indexName,
        string reservationToken, string? cursor, bool consistentRead = false);
    Task<StoragePage<GroupReservationEntity>> ByReservationAsync(string tableName, string indexName,
        string reservationId, string? cursor, bool consistentRead = false);

    // Commit both writes atomically. A failed condition returns false and leaves both rows unchanged.
    Task<bool> SubmitAsync(string tableName, string ordersTableName, string groupReservationId, OrderEntity order,
        GroupState expectedStatus = GroupState.Open, GroupState newStatus = GroupState.Submitted);
}

public interface IGuestSessionRepository
{
    Task<GuestSessionEntity?> GetAsync(string tableName, string guestSessionId);
    Task SaveAsync(string tableName, GuestSessionEntity record);
    Task DeleteAsync(string tableName, string guestSessionId);
    Task<StoragePage<GuestSessionEntity>> ByGroupAsync(string tableName, string indexName,
        string groupReservationId, string? cursor, bool consistentRead = false);
    Task<StoragePage<GuestSessionEntity>> ByTokenHashAsync(string tableName, string indexName,
        string guestSessionTokenHash, string? cursor, bool consistentRead = false);
}

public interface IFeedbackRepository
{
    Task SaveAsync(string tableName, FeedbackEntity record);
    Task EditAsync(string tableName, string reservationId, DateTime createdAt, string? comment, int rating);
    Task<StoragePage<FeedbackEntity>> ByReservationAsync(string tableName, string reservationId, string? cursor);
    Task<StoragePage<FeedbackEntity>> ByLocationAndTimeAsync(string tableName, string indexName,
        string locationId, string? cursor, bool consistentRead = false);
}

public interface IProfileImageRepository
{
    Task<ProfileImageEntity?> GetAsync(string tableName, string userId);
    Task SaveAsync(string tableName, ProfileImageEntity record);
}

public interface INotificationRepository
{
    Task<NotificationEntity?> GetAsync(string tableName, string id);
    Task SaveAsync(string tableName, NotificationEntity record);
    Task MarkReadAsync(string tableName, string id);
    Task<StoragePage<NotificationEntity>> UnreadByUserAsync(string tableName, string indexName,
        string userId, string? cursor, bool consistentRead = false);
}

public interface IReportRepository
{
    Task<ReportEntity?> GetAsync(string tableName, string waiterId, DateTime date);
    Task SaveAsync(string tableName, ReportEntity record);

    // Both ranges use the UTC timestamp format of the Reports sort key.
    Task<StoragePage<ReportEntity>> ScanLocationAsync(string tableName, string fromInclusive,
        string throughInclusive, string locationId, string? cursor);
    Task<StoragePage<ReportEntity>> ScanWeeklyAsync(string tableName, string fromInclusive,
        string throughInclusive, string? cursor, bool consistentRead = true);
}

public interface IReportHistoryRepository
{
    Task SaveAsync(string tableName, ReportHistoryEntity record);
    Task<StoragePage<ReportHistoryEntity>> ByUserAsync(string tableName, string indexName,
        string userId, string? cursor, bool consistentRead = false);
}
