using Microsoft.Azure.Functions.Worker;
using Microsoft.DurableTask;
using Microsoft.DurableTask.Entities;
using Microsoft.Extensions.Logging;
using TravelBooking.FunctionApp.Features.Booking.Entities;
using TravelBooking.FunctionApp.Features.Booking.Models;

namespace TravelBooking.FunctionApp.Features.Booking.Orchestrators;

/// <summary>
/// Orchestrator that implements the SAGA pattern for coordinating flight and hotel bookings
/// with automatic compensation on failure.
/// </summary>
public class BookTripOrchestrator
{
    [Function(nameof(RunBookTripOrchestration))]
    public static async Task<BookingResult> RunBookTripOrchestration(
        [OrchestrationTrigger] TaskOrchestrationContext context)
    {
        var logger = context.CreateReplaySafeLogger(nameof(RunBookTripOrchestration));
        
        BookingRequest? request = null;
        
        try
        {
            // Get input with validation
            request = context.GetInput<BookingRequest>();
            
            if (request == null)
            {
                logger.LogError("Booking request is null");
                return BookingResult.CreateFailure("Invalid booking request");
            }

            logger.LogInformation(
                "Starting booking orchestration for user {UserId}, flight {FlightNumber}, destination {Destination}",
                request.UserId, request.FlightNumber, request.Destination);

            // Configure retry policy for resilience (Exponential backoff)
            var retryOptions = TaskOptions.FromRetryPolicy(new RetryPolicy(
                maxNumberOfAttempts: 3,
                firstRetryInterval: TimeSpan.FromSeconds(5),
                backoffCoefficient: 2.0, // 5s, 10s, 20s
                maxRetryInterval: TimeSpan.FromSeconds(30)
            ));

            string? flightBookingId = null;
            string? hotelBookingId = null;
            bool seatReserved = false;

            // ============================================
            // STEP 1: Reserve Seat in Flight Entity
            // ============================================
            var entityId = new EntityInstanceId(nameof(FlightEntity), request.FlightNumber);
            
            try
            {
                seatReserved = await context.Entities.CallEntityAsync<bool>(
                    entityId,
                    "ReserveSeat",
                    request.UserId
                );
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to call flight entity for seat reservation");
                return BookingResult.CreateFailure("Unable to check seat availability");
            }

            if (!seatReserved)
            {
                logger.LogWarning(
                    "No seats available on flight {FlightNumber} for user {UserId}",
                    request.FlightNumber, request.UserId);
                return BookingResult.CreateFailure("Flight is fully booked");
            }

            logger.LogInformation(
                "Seat reserved successfully on flight {FlightNumber} for user {UserId}",
                request.FlightNumber, request.UserId);

            try
            {
                // ============================================
                // STEP 2: Book Flight (Activity)
                // ============================================
                flightBookingId = await context.CallActivityAsync<string>(
                    "BookFlightActivity",
                    request,
                    retryOptions
                );

                logger.LogInformation(
                    "Flight booking created: {FlightBookingId}",
                    flightBookingId);

                // ============================================
                // STEP 3: Book Hotel (Activity)
                // ============================================
                hotelBookingId = await context.CallActivityAsync<string>(
                    "BookHotelActivity",
                    request,
                    retryOptions
                );

                logger.LogInformation(
                    "Hotel booking created: {HotelBookingId}",
                    hotelBookingId);

                // ============================================
                // STEP 4: Process Payment (Activity)
                // ============================================
                await context.CallActivityAsync(
                    "ProcessPaymentActivity",
                    request.Amount,
                    retryOptions
                );

                logger.LogInformation(
                    "Payment processed successfully for amount {Amount:C}",
                    request.Amount);

                // ============================================
                // SUCCESS: All steps completed
                // ============================================
                return BookingResult.CreateSuccess(flightBookingId, hotelBookingId);
            }
            catch (TaskFailedException ex)
            {
            // ============================================
            // COMPENSATION LOGIC (SAGA Pattern)
            // ============================================
            logger.LogError(ex, "Booking orchestration failed. Executing compensation...");

            var compensationTasks = new List<Task>();

            // Compensate: Cancel flight booking if it was created
            if (flightBookingId != null)
            {
                logger.LogWarning("Cancelling flight booking: {FlightBookingId}", flightBookingId);
                compensationTasks.Add(context.CallActivityAsync(
                    "CancelFlightActivity",
                    flightBookingId
                ));
            }

            // Compensate: Cancel hotel booking if it was created
            if (hotelBookingId != null)
            {
                logger.LogWarning("Cancelling hotel booking: {HotelBookingId}", hotelBookingId);
                compensationTasks.Add(context.CallActivityAsync(
                    "CancelHotelActivity",
                    hotelBookingId
                ));
            }

            // Compensate: Release seat in entity if it was reserved
            if (request != null && flightBookingId != null)
            {
                logger.LogWarning(
                    "Releasing seat for user {UserId} on flight {FlightNumber}",
                    request.UserId, request.FlightNumber);
                
                compensationTasks.Add(context.Entities.CallEntityAsync(
                    entityId,
                    "ReleaseSeat",
                    request.UserId
                ));
            }

                // Execute all compensation actions in parallel
                await Task.WhenAll(compensationTasks);

                logger.LogInformation("Compensation completed successfully");

                return BookingResult.CreateCompensated(ex.Message);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error in booking orchestration");
            return BookingResult.CreateFailure($"Unexpected error: {ex.Message}");
        }
    }
}
