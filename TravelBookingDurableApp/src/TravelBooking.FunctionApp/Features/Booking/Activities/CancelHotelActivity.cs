using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace TravelBooking.FunctionApp.Features.Booking.Activities;

/// <summary>
/// Compensation activity that cancels a hotel booking.
/// Part of the SAGA pattern's rollback mechanism.
/// </summary>
public class CancelHotelActivity
{
    private readonly ILogger<CancelHotelActivity> _logger;

    public CancelHotelActivity(ILogger<CancelHotelActivity> logger)
    {
        _logger = logger;
    }

    [Function(nameof(CancelHotelActivity))]
    public async Task Run(
        [ActivityTrigger] string hotelBookingId,
        FunctionContext executionContext)
    {
        _logger.LogWarning(
            "Cancelling hotel booking: {HotelBookingId}",
            hotelBookingId);

        try
        {
            // Simulate API call latency
            await Task.Delay(TimeSpan.FromMilliseconds(500));

            // In production: Call cancellation API, update booking status, etc.
            _logger.LogInformation(
                "Hotel booking {HotelBookingId} cancelled successfully. Refund initiated.",
                hotelBookingId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to cancel hotel booking {HotelBookingId}",
                hotelBookingId);
            throw;
        }
    }
}
