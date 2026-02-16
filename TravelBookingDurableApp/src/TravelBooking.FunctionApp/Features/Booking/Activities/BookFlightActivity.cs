using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using TravelBooking.FunctionApp.Features.Booking.Models;

namespace TravelBooking.FunctionApp.Features.Booking.Activities;

/// <summary>
/// Activity function that simulates booking a flight with an external system.
/// In production, this would integrate with a real flight booking API.
/// </summary>
public class BookFlightActivity
{
    private readonly ILogger<BookFlightActivity> _logger;

    public BookFlightActivity(ILogger<BookFlightActivity> logger)
    {
        _logger = logger;
    }

    [Function(nameof(BookFlightActivity))]
    public async Task<string> Run(
        [ActivityTrigger] BookingRequest request,
        FunctionContext executionContext)
    {
        _logger.LogInformation(
            "Booking flight {FlightNumber} for user {UserId} to {Destination} on {TravelDate}",
            request.FlightNumber, request.UserId, request.Destination, request.TravelDate);

        try
        {
            // Simulate API call latency
            await Task.Delay(TimeSpan.FromSeconds(1));

            // Simulate flight booking logic
            var bookingId = $"FL-{Guid.NewGuid().ToString()[..8].ToUpper()}";

            _logger.LogInformation(
                "Flight booking successful. Booking ID: {BookingId}",
                bookingId);

            return bookingId;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to book flight {FlightNumber}", request.FlightNumber);
            throw;
        }
    }
}
