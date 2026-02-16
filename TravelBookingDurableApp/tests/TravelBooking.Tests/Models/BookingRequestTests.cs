using TravelBooking.FunctionApp.Features.Booking.Models;
using Xunit;

namespace TravelBooking.Tests.Models;

/// <summary>
/// Tests for BookingRequest validation logic
/// </summary>
public class BookingRequestTests
{
    [Fact]
    public void Validate_ValidRequest_DoesNotThrow()
    {
        // Arrange
        var request = new BookingRequest(
            UserId: "user123",
            FlightNumber: "AA100",
            TravelDate: DateTime.UtcNow.AddDays(30),
            Destination: "Paris",
            Amount: 1500m,
            HotelId: "HOTEL-01"
        );

        // Act & Assert
        var exception = Record.Exception(() => request.Validate());
        Assert.Null(exception);
    }

    [Theory]
    [InlineData(null, "FlightNumber", "Destination", "HotelId")]
    [InlineData("", "FlightNumber", "Destination", "HotelId")]
    [InlineData("   ", "FlightNumber", "Destination", "HotelId")]
    public void Validate_InvalidUserId_ThrowsArgumentException(string? userId, string flightNumber, string destination, string hotelId)
    {
        // Arrange
        var request = new BookingRequest(
            UserId: userId!,
            FlightNumber: flightNumber,
            TravelDate: DateTime.UtcNow.AddDays(30),
            Destination: destination,
            Amount: 1500m,
            HotelId: hotelId
        );

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => request.Validate());
        Assert.Contains("UserId", exception.Message);
    }

    [Fact]
    public void Validate_PastTravelDate_ThrowsArgumentException()
    {
        // Arrange
        var request = new BookingRequest(
            UserId: "user123",
            FlightNumber: "AA100",
            TravelDate: DateTime.UtcNow.AddDays(-1), // Past date
            Destination: "Paris",
            Amount: 1500m,
            HotelId: "HOTEL-01"
        );

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => request.Validate());
        Assert.Contains("future", exception.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void Validate_InvalidAmount_ThrowsArgumentException(decimal amount)
    {
        // Arrange
        var request = new BookingRequest(
            UserId: "user123",
            FlightNumber: "AA100",
            TravelDate: DateTime.UtcNow.AddDays(30),
            Destination: "Paris",
            Amount: amount,
            HotelId: "HOTEL-01"
        );

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => request.Validate());
        Assert.Contains("Amount", exception.Message);
    }
}
