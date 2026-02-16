using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using TravelBooking.FunctionApp.Features.Booking.Models;

namespace TravelBooking.FunctionApp.Features.Booking.Activities;

/// <summary>
/// Activity function that simulates booking a hotel with an external system.
/// Includes failure simulation for testing SAGA compensation logic.
/// </summary>
public class BookHotelActivity
{
    private readonly ILogger<BookHotelActivity> _logger;

    public BookHotelActivity(ILogger<BookHotelActivity> logger)
    {
        _logger = logger;
    }

    [Function(nameof(BookHotelActivity))]
    public async Task<string> Run(
        [ActivityTrigger] BookingRequest request,
        FunctionContext executionContext)
    {
        _logger.LogInformation(
            "Booking hotel {HotelId} for user {UserId} in {Destination}",
            request.HotelId, request.UserId, request.Destination);

        try
        {
            // Simulate failure for testing SAGA pattern (ErrorCity triggers compensation)
            if (request.Destination.Equals("ErrorCity", StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("Simulating hotel booking failure for ErrorCity");
                throw new InvalidOperationException("No rooms available at selected hotel");
            }

            // Simulate API call latency
            await Task.Delay(TimeSpan.FromSeconds(1));

            // Simulate hotel booking logic
            var bookingId = $"HT-{Guid.NewGuid().ToString()[..8].ToUpper()}";

            _logger.LogInformation(
                "Hotel booking successful. Booking ID: {BookingId}",
                bookingId);

            return bookingId;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to book hotel {HotelId}", request.HotelId);
            throw;
        }
    }
}
