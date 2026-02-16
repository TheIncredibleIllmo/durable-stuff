using Microsoft.Azure.Functions.Worker;
using Microsoft.DurableTask.Entities;
using TravelBooking.FunctionApp.Features.Booking.Models;

namespace TravelBooking.FunctionApp.Features.Booking.Entities;

/// <summary>
/// Durable Entity implementing the Actor pattern for managing flight seat inventory.
/// Provides automatic serialization of operations to prevent race conditions and overbooking.
/// Each flight number has its own entity instance acting as a distributed mutex.
/// </summary>
public class FlightEntity : IFlightEntity
{
    /// <summary>
    /// The internal state of the flight entity
    /// </summary>
    public FlightState State { get; set; } = new();

    /// <summary>
    /// Azure Functions entry point for the entity
    /// </summary>
    [Function(nameof(FlightEntity))]
    public static Task RunEntityAsync([EntityTrigger] TaskEntityDispatcher dispatcher)
    {
        return dispatcher.DispatchAsync<FlightEntity>();
    }

    /// <summary>
    /// Reserves a seat for a user if available.
    /// Thread-safe operation - automatically serialized by Durable Entities framework.
    /// </summary>
    /// <param name="userId">The user requesting the seat reservation</param>
    /// <returns>True if seat was successfully reserved, false otherwise</returns>
    public bool ReserveSeat(string userId)
    {
        // Check if seats are available
        if (!State.HasAvailableSeats())
        {
            return false;
        }

        // Check if user already has a booking
        if (State.IsUserBooked(userId))
        {
            return false; // User already has a seat
        }

        // Reserve the seat
        State.BookedPassengers.Add(userId);
        
        return true;
    }

    /// <summary>
    /// Releases a previously reserved seat for a user.
    /// Part of the SAGA compensation logic when bookings need to be rolled back.
    /// </summary>
    /// <param name="userId">The user whose reservation should be released</param>
    public void ReleaseSeat(string userId)
    {
        State.BookedPassengers.RemoveAll(
            p => p.Equals(userId, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Gets the current state of the flight (for monitoring/debugging)
    /// </summary>
    public FlightState GetState() => State;

    /// <summary>
    /// Gets the count of available seats
    /// </summary>
    public int GetAvailableSeats() => State.AvailableSeats;

    /// <summary>
    /// Resets the flight state (useful for testing)
    /// </summary>
    public void Reset()
    {
        State = new FlightState();
    }
}

/// <summary>
/// Interface defining the operations supported by FlightEntity.
/// Follows Interface Segregation Principle (SOLID).
/// </summary>
public interface IFlightEntity
{
    bool ReserveSeat(string userId);
    void ReleaseSeat(string userId);
    FlightState GetState();
    int GetAvailableSeats();
    void Reset();
}
