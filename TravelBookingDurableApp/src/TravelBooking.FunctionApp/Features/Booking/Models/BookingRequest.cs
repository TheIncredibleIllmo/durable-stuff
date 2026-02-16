namespace TravelBooking.FunctionApp.Features.Booking.Models;

/// <summary>
/// Represents a travel booking request containing flight and hotel information.
/// </summary>
public record BookingRequest(
    string UserId,
    string FlightNumber,
    DateTime TravelDate,
    string Destination,
    decimal Amount,
    string HotelId)
{
    /// <summary>
    /// Validates the booking request data.
    /// </summary>
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(UserId))
            throw new ArgumentException("UserId is required", nameof(UserId));

        if (string.IsNullOrWhiteSpace(FlightNumber))
            throw new ArgumentException("FlightNumber is required", nameof(FlightNumber));

        if (string.IsNullOrWhiteSpace(Destination))
            throw new ArgumentException("Destination is required", nameof(Destination));

        if (string.IsNullOrWhiteSpace(HotelId))
            throw new ArgumentException("HotelId is required", nameof(HotelId));

        if (Amount <= 0)
            throw new ArgumentException("Amount must be greater than zero", nameof(Amount));

        if (TravelDate <= DateTime.UtcNow)
            throw new ArgumentException("Travel date must be in the future", nameof(TravelDate));
    }
}
