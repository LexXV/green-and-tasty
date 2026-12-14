using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Amazon.Lambda.APIGatewayEvents;

namespace APIHandler;

public sealed record Registration(string FirstName, string LastName, string Email, string Password, string ConfirmPassword);
public sealed record SignIn(string Email, string Password);
public sealed record SignInResult(string Message, string IdToken, string AccessToken);
public sealed record User(string Id, string FirstName, string LastName, string Email, string Role);
public sealed record ProfileUpdate(string FirstName, string LastName);
public sealed record PasswordChange(string OldPassword, string NewPassword, string AccessToken);
public sealed record ProfileImageWrite(string Base64Image);
public sealed record ProfileImageUrl(string PresignedUrl);
public sealed record UserName(string Name);

public sealed record LocationWrite(string Address, string Description, string AverageOccupancy,
    int TotalCapacity = 0, string? ImageBase64 = null, decimal Rating = 0);
public sealed record Location(string Id, string Address, string Description, int TotalCapacity,
    string AverageOccupancy, string? ImageUrl, decimal Rating);
public sealed record Table(string Id, string LocationId, int Capacity, int TableNumber);
public sealed record TableCreate(string LocationId, int Capacity, int TableNumber);
public sealed record TableUpdate(int TableNumber, int Capacity);
public sealed record TimeSlot(DateTimeOffset Start, DateTimeOffset End);
public sealed record WaiterAssignment(string Email, string LocationId);
public sealed record WaiterLocation(string LocationId);

[JsonConverter(typeof(JsonStringEnumConverter<DishType>))]
public enum DishType { Appetizer, MainCourse, Dessert }

[JsonConverter(typeof(JsonStringEnumConverter<DishAvailability>))]
public enum DishAvailability { OnStop, Available, OutOfStock }

public sealed record DishWrite(string Name, string Description, string Weight, string Calories, string Proteins,
    string Fats, string Carbohydrates, string Vitamins, string[] LocationIds, DishType DishType = DishType.Appetizer,
    decimal Price = 0, string? ImageBase64 = null, DishAvailability State = DishAvailability.OnStop);
public sealed record Dish(string Id, string Name, string Description, string DishType, decimal Price,
    string Weight, string Calories, string Proteins, string Fats, string Carbohydrates, string Vitamins,
    string? ImageUrl, string State);
public sealed record DishListItem(string Id, string Name, string Description, string DishType, decimal Price,
    string Weight, string Calories, string Proteins, [property: JsonPropertyName("Fats")] string Fats,
    string Carbohydrates, string Vitamins, string? ImageUrl, string State);

public sealed record Booking(string TableId, DateTimeOffset StartTime, DateTimeOffset EndTime,
    int GuestCount = 0, string? CustomerEmail = null, string? CustomerId = null);
public sealed record Reservation(string Id, string TableId, int? TableNumber, DateTimeOffset StartTime,
    DateTimeOffset EndTime, int GuestCount, int Status, string? CustomerId, string WaiterId,
    string LocationAddress, string RestaurantName, bool HasSubmittedPreOrder, bool GuestInviteLinkAvailable);
public sealed record ReservationUpdate(string ReservationId, DateTimeOffset StartTime,
    DateTimeOffset EndTime, int GuestCount = 0);
public sealed record ReservationCancellation(string Id);
public sealed record TableReassignment(string TableId);
public sealed record ReservationStatusUpdate(int NewStatus);
public sealed record ReservationFeedback(FeedbackItem? Service, FeedbackItem? CuisineExperience);

public sealed record ItemWrite(string DishId, int Quantity, int State = 0);
public sealed record OrderItem(Dish Dish, int Quantity, int State);
public sealed record OrderCreate(string ReservationId, ItemWrite[] OrderItems);
public sealed record OrderUpdate(ItemWrite[] OrderItems);
public sealed record Order(string OrderId, string ReservationId, string ReservationAddress,
    string ReservationTime, OrderItem[] OrderItems, int Status, string? GroupBonusTier, int DiscountPercent);

public sealed record InviteToken(string Token);
public sealed record Invite(
    [property: JsonPropertyName("GroupReservationId")] string GroupReservationId,
    [property: JsonPropertyName("LocationId")] string LocationId,
    [property: JsonPropertyName("RestaurantName")] string RestaurantName,
    [property: JsonPropertyName("LocationAddress")] string LocationAddress,
    [property: JsonPropertyName("StartTime")] DateTimeOffset StartTime,
    [property: JsonPropertyName("EndTime")] DateTimeOffset EndTime,
    [property: JsonPropertyName("MaxGuestCount")] int MaxGuestCount,
    [property: JsonPropertyName("TableNumber")] int TableNumber,
    [property: JsonPropertyName("InviterName")] string InviterName);
public sealed record SessionCreate(string GroupReservationId, string GuestName);
public sealed record SessionCreated(
    [property: JsonPropertyName("SessionId")] string SessionId,
    [property: JsonPropertyName("SessionToken")] string SessionToken);
public sealed record OwnerSession(string GuestSessionId);
public sealed record Cart(string Name, OrderItem[] Items, decimal Total, bool IsSubmitted);
public sealed record GuestDish(string Id, string Name, string Description, decimal Price, string Weight,
    string Calories, string Proteins, string Fats, string Carbohydrates, string Vitamins,
    string? ImageUrl, string State, bool Selectable);
public sealed record GuestMenu(IReadOnlyDictionary<string, GuestDish[]> Dishes);
public sealed record Delta(string DishId, int Quantity);
public sealed record GroupSubmit(string ReservationId);
public sealed record GroupStatus(int CurrentParticipants, int MaxCapacity, string Status, int OrderedCount, Bonus Bonus);
public sealed record Bonus(string State, string? Tier, int DiscountPercent, DateTimeOffset? Deadline);
public sealed record Participant(string? Id, string Type, string Name, OrderItem[] Items, decimal Total, bool IsSubmitted);
public sealed record Snapshot(Participant[] Participants, decimal Total, Participant? Owner);

public sealed record FeedbackWrite(string ReservationId, int Rating, int Type, string? UserId = null, string? Comment = null);
public sealed record FeedbackItem(string ReservationId, string LocationId, string? UserId,
    string? Comment, int Rating, DateTimeOffset CreatedAt, int Type, string? Username);
public sealed record FeedbackPage(FeedbackItem[] Items, int TotalPages, int CurrentPage);
public record ReportKey(DateOnly StartDate, DateOnly EndDate, string UserId, string LocationId,
    string LocationName, int ReportType);
public sealed record ServiceRow(DateOnly StartDate, DateOnly EndDate, string UserId, string LocationId,
    string LocationName, string WaiterId, string WaiterName, string WaiterEmail, decimal WorkingHours,
    int TotalOrders, decimal AvgServiceFeedback, decimal MinServiceFeedback,
    decimal DeltaAvgServiceFeedback, decimal DeltaTotalOrders)
    : ReportKey(StartDate, EndDate, UserId, LocationId, LocationName, 0);
public sealed record SalesRow(DateOnly StartDate, DateOnly EndDate, string UserId, string LocationId,
    string LocationName, int TotalOrders, decimal AvgCuisineFeedback, decimal MinCuisineFeedback,
    decimal Revenue, decimal DeltaAvgCuisineFeedback, decimal DeltaRevenue)
    : ReportKey(StartDate, EndDate, UserId, LocationId, LocationName, 1);
public sealed record Notification(string Id, string Message, string? OrderId, string? ReservationId,
    DateTimeOffset CreatedAt, bool IsRead);

public sealed record Message([property: JsonPropertyName("message")] string Text);
public sealed record ErrorBody(string Error);
public sealed record GuestError(string Message, string ErrorCode);
public sealed record ValidationError(string Title, IReadOnlyDictionary<string, string[]> Errors);

public sealed class DomainException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

public static class WireResponse
{
    private sealed class UtcInstantConverter : JsonConverter<DateTimeOffset>
    {
        public override DateTimeOffset Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options) =>
            reader.GetDateTimeOffset().ToUniversalTime();

        public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options) =>
            writer.WriteStringValue(value.UtcDateTime);
    }

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new UtcInstantConverter() }
    };

    internal static object? Bind(APIGatewayProxyRequest request, Type? type)
    {
        if (type == null || request.Body == null) return null;
        if (request.IsBase64Encoded)
            return JsonSerializer.Deserialize(Convert.FromBase64String(request.Body), type, Options);
        return JsonSerializer.Deserialize(request.Body, type, Options);
    }

    public static APIGatewayProxyResponse Json(int status, object? value) =>
        Response(status, "application/json", JsonSerializer.Serialize(value, Options));

    public static APIGatewayProxyResponse Text(int status, string value) =>
        Response(status, "text/plain", value);

    public static APIGatewayProxyResponse Download(string? format, DateOnly firstStart, DateOnly firstEnd, byte[] bytes)
    {
        var (media, extension, binary) = format switch
        {
            "pdf" => ("application/pdf", "pdf", true),
            "excel" => ("application/vnd.ms-excel", "xls", true),
            _ => ("text/csv", "csv", false)
        };
        var result = Response(200, media, binary ? Convert.ToBase64String(bytes) : Encoding.UTF8.GetString(bytes), binary);
        var filename = string.Create(CultureInfo.InvariantCulture, $"report_{firstStart:yyyy-MM-dd}-{firstEnd:yyyy-MM-dd}.{extension}");
        result.Headers["Content-Disposition"] = $"attachment; filename=\"{filename}\"";
        result.Headers["Access-Control-Expose-Headers"] = "Content-Disposition";
        return result;
    }

    private static APIGatewayProxyResponse Response(int status, string media, string body, bool binary = false) => new()
    {
        StatusCode = status,
        Headers = new Dictionary<string, string> { ["Content-Type"] = media, ["Access-Control-Allow-Origin"] = "*" },
        Body = body,
        IsBase64Encoded = binary
    };
}
