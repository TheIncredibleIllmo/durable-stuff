using TravelBooking.FunctionApp.Features.Booking.Entities;
using TravelBooking.FunctionApp.Features.Booking.Models;
using Xunit;

namespace TravelBooking.Tests.Entities;

/// <summary>
/// Tests for FlightEntity operations
/// </summary>
public class FlightEntityTests
{
    [Fact]
    public void ReserveSeat_AvailableSeats_ReturnsTrue()
    {
        // Arrange
        var entity = new FlightEntity();
        var userId = "user123";

        // Act
        var result = entity.ReserveSeat(userId);

        // Assert
        Assert.True(result);
        Assert.Contains(userId, entity.State.BookedPassengers);
        Assert.Equal(49, entity.State.AvailableSeats);
    }

    [Fact]
    public void ReserveSeat_AlreadyBooked_ReturnsFalse()
    {
        // Arrange
        var entity = new FlightEntity();
        var userId = "user123";
        entity.ReserveSeat(userId); // First booking

        // Act
        var result = entity.ReserveSeat(userId); // Try to book again

        // Assert
        Assert.False(result);
        Assert.Single(entity.State.BookedPassengers); // Should still have only one entry
    }

    [Fact]
    public void ReserveSeat_FullyBooked_ReturnsFalse()
    {
        // Arrange
        var entity = new FlightEntity
        {
            State = new FlightState
            {
                TotalSeats = 2,
                BookedPassengers = new List<string> { "user1", "user2" }
            }
        };

        // Act
        var result = entity.ReserveSeat("user3");

        // Assert
        Assert.False(result);
        Assert.DoesNotContain("user3", entity.State.BookedPassengers);
    }

    [Fact]
    public void ReleaseSeat_BookedUser_RemovesFromList()
    {
        // Arrange
        var entity = new FlightEntity();
        var userId = "user123";
        entity.ReserveSeat(userId);

        // Act
        entity.ReleaseSeat(userId);

        // Assert
        Assert.DoesNotContain(userId, entity.State.BookedPassengers);
        Assert.Equal(50, entity.State.AvailableSeats);
    }

    [Fact]
    public void ReleaseSeat_NonBookedUser_DoesNothing()
    {
        // Arrange
        var entity = new FlightEntity();
        entity.ReserveSeat("user1");

        // Act
        entity.ReleaseSeat("user2"); // User that doesn't exist

        // Assert
        Assert.Single(entity.State.BookedPassengers);
        Assert.Contains("user1", entity.State.BookedPassengers);
    }

    [Fact]
    public void GetAvailableSeats_ReturnsCorrectCount()
    {
        // Arrange
        var entity = new FlightEntity();
        entity.ReserveSeat("user1");
        entity.ReserveSeat("user2");
        entity.ReserveSeat("user3");

        // Act
        var availableSeats = entity.GetAvailableSeats();

        // Assert
        Assert.Equal(47, availableSeats);
    }

    [Fact]
    public void Reset_ClearsAllBookings()
    {
        // Arrange
        var entity = new FlightEntity();
        entity.ReserveSeat("user1");
        entity.ReserveSeat("user2");

        // Act
        entity.Reset();

        // Assert
        Assert.Empty(entity.State.BookedPassengers);
        Assert.Equal(50, entity.State.AvailableSeats);
    }
}
