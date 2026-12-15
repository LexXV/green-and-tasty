namespace APIHandler.Storage;

// These numbers are persisted in DynamoDB independently of the HTTP representations.
public enum DishKind { Appetizer = 0, MainCourse = 1, Dessert = 2 }
public enum DishState { OnStop = 0, Available = 1, OutOfStock = 2 }
public enum ReservationState { Reserved = 0, Cancelled = 1, InProgress = 2, Completed = 3 }
public enum OrderState { Created = 0, Submitted = 1, Cancelled = 2, SubmittedByCustomer = 3 }
public enum LineState { Pending = 0, Confirmed = 1, Canceled = 2 }
public enum GroupState { Open = 0, Submitted = 1, Closed = 2 }
public enum FeedbackKind { Service = 0, CuisineExperience = 1 }
public enum ReportKind { Service = 0, Sales = 1 }

public sealed record LocationEntity(string Id, string Address, string Description, int TotalCapacity,
    string AverageOccupancy, string? ImageUrl, decimal Rating, IReadOnlyList<string> SpecialtyDishIds);

public sealed record DishEntity(string Id, string Name, string Description, DishKind DishType, decimal Price,
    string Weight, string Calories, string Proteins, string Fats, string Carbohydrates, string Vitamins,
    string? ImageUrl, DishState State, string LocationId);

public sealed record TableEntity(string Id, string LocationId, int Capacity, int TableNumber);

public sealed record WaiterEntity(string UserId, string LocationId, DateTime CreatedAt,
    IReadOnlyList<string> Reservations);

public sealed record ReservationEntity(string Id, string TableId, string? CustomerId, string WaiterId,
    bool CreatedByWaiter, DateTime StartTime, DateTime EndTime, int GuestCount, ReservationState Status);

public sealed record DishLine(string DishId, int Quantity, LineState State);

public sealed record OrderEntity(string OrderId, string CustomerId, string ReservationId, string ReservationAddress,
    string ReservationTime, IReadOnlyList<DishLine> Dishes, OrderState Status, DateTime? CreatedAt,
    string? GroupBonusTier = null, int DiscountPercent = 0);

public sealed record GroupReservationEntity(string GroupReservationId, string ReservationId,
    string ReservationToken, GroupState Status);

public sealed record GuestSessionEntity(string GuestSessionId, string GroupReservationId, string? GuestName,
    IReadOnlyList<DishLine> Dishes, string? GuestSessionTokenHash, bool IsOwnerSession, string? OwnerUserId,
    bool IsSubmitted, DateTime? SubmittedAt);

public sealed record FeedbackEntity(string ReservationId, DateTime CreatedAt, string LocationId,
    string? UserId, string? Comment, int Rating, FeedbackKind Type);

public sealed record ProfileImageEntity(string UserId, string ImageKey);

public sealed record NotificationEntity(string Id, string UserId, string Message, DateTime CreatedAt,
    string? OrderId = null, string? ReservationId = null, bool IsRead = false);

public sealed record ReportEntity(string WaiterId, DateTime Date, string LocationId, decimal AverageServiceRating,
    decimal MinimumServiceRating, decimal AverageCuisineRating, decimal MinimumCuisineRating,
    decimal TotalRevenue, decimal HoursWorked, int OrdersProcessed);

public sealed record ReportHistoryEntity(string Id, string UserId, ReportKind ReportType,
    string StartDate, string EndDate, string LocationId, string LocationName, int TotalOrders,
    string? WaiterId = null, string? WaiterName = null, string? WaiterEmail = null,
    decimal? WorkingHours = null, decimal? AvgServiceFeedback = null, decimal? MinServiceFeedback = null,
    decimal? DeltaAvgServiceFeedback = null, decimal? DeltaTotalOrders = null,
    decimal? AvgCuisineFeedback = null, decimal? MinCuisineFeedback = null, decimal? Revenue = null,
    decimal? DeltaAvgCuisineFeedback = null, decimal? DeltaRevenue = null);
