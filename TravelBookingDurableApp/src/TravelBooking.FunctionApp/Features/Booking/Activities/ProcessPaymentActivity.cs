using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace TravelBooking.FunctionApp.Features.Booking.Activities;

/// <summary>
/// Activity function that simulates payment processing.
/// In production, this would integrate with a payment gateway (Stripe, PayPal, etc.)
/// </summary>
public class ProcessPaymentActivity
{
    private readonly ILogger<ProcessPaymentActivity> _logger;

    public ProcessPaymentActivity(ILogger<ProcessPaymentActivity> logger)
    {
        _logger = logger;
    }

    [Function(nameof(ProcessPaymentActivity))]
    public async Task Run(
        [ActivityTrigger] decimal amount,
        FunctionContext executionContext)
    {
        _logger.LogInformation("Processing payment of {Amount:C}", amount);

        try
        {
            // Validate amount
            if (amount <= 0)
            {
                throw new ArgumentException("Payment amount must be greater than zero", nameof(amount));
            }

            // Simulate payment gateway call
            await Task.Delay(TimeSpan.FromSeconds(1));

            // In production: Call payment API (Stripe, etc.)
            var transactionId = $"TXN-{Guid.NewGuid().ToString()[..8].ToUpper()}";

            _logger.LogInformation(
                "Payment processed successfully. Amount: {Amount:C}, Transaction ID: {TransactionId}",
                amount, transactionId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process payment of {Amount:C}", amount);
            throw;
        }
    }
}
