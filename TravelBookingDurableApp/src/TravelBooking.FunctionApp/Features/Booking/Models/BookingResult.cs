namespace TravelBooking.FunctionApp.Features.Booking.Models;

/// <summary>
/// Represents the result of a booking operation.
/// </summary>
public record BookingResult(
    bool Success,
    string Message,
    string? FlightBookingId = null,
    string? HotelBookingId = null,
    DateTime? CompletedAt = null)
{
    /// <summary>
    /// Creates a successful booking result.
    /// </summary>
    public static BookingResult CreateSuccess(string flightId, string hotelId) =>
        new(true, "Booking completed successfully", flightId, hotelId, DateTime.UtcNow);

    /// <summary>
    /// Creates a failed booking result.
    /// </summary>
    public static BookingResult CreateFailure(string message) =>
        new(false, message);

    /// <summary>
    /// Creates a compensated booking result (rollback occurred).
    /// </summary>
    public static BookingResult CreateCompensated(string reason) =>
        new(false, $"Booking failed and was rolled back: {reason}");
}
