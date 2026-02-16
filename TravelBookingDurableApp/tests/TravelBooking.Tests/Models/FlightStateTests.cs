using TravelBooking.FunctionApp.Features.Booking.Models;
using Xunit;

namespace TravelBooking.Tests.Models;

/// <summary>
/// Tests for FlightState logic
/// </summary>
public class FlightStateTests
{
    [Fact]
    public void HasAvailableSeats_NewFlightState_ReturnsTrue()
    {
        // Arrange
        var flightState = new FlightState();

        // Act
        var result = flightState.HasAvailableSeats();

        // Assert
        Assert.True(result);
        Assert.Equal(50, flightState.AvailableSeats);
    }

    [Fact]
    public void HasAvailableSeats_FullyBooked_ReturnsFalse()
    {
        // Arrange
        var flightState = new FlightState
        {
            TotalSeats = 2,
            BookedPassengers = new List<string> { "user1", "user2" }
        };

        // Act
        var result = flightState.HasAvailableSeats();

        // Assert
        Assert.False(result);
        Assert.Equal(0, flightState.AvailableSeats);
    }

    [Fact]
    public void IsUserBooked_ExistingUser_ReturnsTrue()
    {
        // Arrange
        var flightState = new FlightState
        {
            BookedPassengers = new List<string> { "user1", "user2", "user3" }
        };

        // Act
        var result = flightState.IsUserBooked("user2");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsUserBooked_CaseInsensitive_ReturnsTrue()
    {
        // Arrange
        var flightState = new FlightState
        {
            BookedPassengers = new List<string> { "User123" }
        };

        // Act
        var result = flightState.IsUserBooked("user123");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsUserBooked_NonExistingUser_ReturnsFalse()
    {
        // Arrange
        var flightState = new FlightState
        {
            BookedPassengers = new List<string> { "user1", "user2" }
        };

        // Act
        var result = flightState.IsUserBooked("user3");

        // Assert
        Assert.False(result);
    }
}
