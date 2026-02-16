namespace TravelBooking.FunctionApp.Features.Booking.Models;

/// <summary>
/// Represents the state of a flight entity for managing seat inventory.
/// </summary>
public class FlightState
{
    /// <summary>
    /// Total number of seats available on the flight.
    /// </summary>
    public int TotalSeats { get; set; } = 50;

    /// <summary>
    /// List of user IDs who have booked seats.
    /// </summary>
    public List<string> BookedPassengers { get; set; } = new();

    /// <summary>
    /// Gets the number of available seats.
    /// </summary>
    public int AvailableSeats => TotalSeats - BookedPassengers.Count;

    /// <summary>
    /// Checks if seats are available.
    /// </summary>
    public bool HasAvailableSeats() => AvailableSeats > 0;

    /// <summary>
    /// Checks if a user already has a booking.
    /// </summary>
    public bool IsUserBooked(string userId) =>
        BookedPassengers.Contains(userId, StringComparer.OrdinalIgnoreCase);
}
