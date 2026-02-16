using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace TravelBooking.FunctionApp.Features.Booking.Activities;

/// <summary>
/// Compensation activity that cancels a flight booking.
/// Part of the SAGA pattern's rollback mechanism.
/// </summary>
public class CancelFlightActivity
{
    private readonly ILogger<CancelFlightActivity> _logger;

    public CancelFlightActivity(ILogger<CancelFlightActivity> logger)
    {
        _logger = logger;
    }

    [Function(nameof(CancelFlightActivity))]
    public async Task Run(
        [ActivityTrigger] string flightBookingId,
        FunctionContext executionContext)
    {
        _logger.LogWarning(
            "Cancelling flight booking: {FlightBookingId}",
            flightBookingId);

        try
        {
            // Simulate API call latency
            await Task.Delay(TimeSpan.FromMilliseconds(500));

            // In production: Call refund API, update booking status, etc.
            _logger.LogInformation(
                "Flight booking {FlightBookingId} cancelled successfully. Refund initiated.",
                flightBookingId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to cancel flight booking {FlightBookingId}",
                flightBookingId);
            throw;
        }
    }
}
