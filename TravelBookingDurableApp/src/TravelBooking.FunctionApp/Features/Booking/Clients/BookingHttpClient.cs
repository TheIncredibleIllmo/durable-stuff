using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.DurableTask.Client;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;
using TravelBooking.FunctionApp.Features.Booking.Models;

namespace TravelBooking.FunctionApp.Features.Booking.Clients;

/// <summary>
/// HTTP-triggered client functions for initiating and monitoring booking orchestrations.
/// </summary>
public class BookingHttpClient
{
    private readonly ILogger<BookingHttpClient> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public BookingHttpClient(ILogger<BookingHttpClient> logger)
    {
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };
    }

    /// <summary>
    /// Starts a new booking orchestration.
    /// Returns 202 Accepted with status query URLs.
    /// </summary>
    [Function("StartBooking")]
    public async Task<HttpResponseData> StartBooking(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "bookings")] HttpRequestData req,
        [DurableClient] DurableTaskClient client)
    {
        _logger.LogInformation("Received new booking request");

        try
        {
            // Parse and validate request body
            var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            
            if (string.IsNullOrWhiteSpace(requestBody))
            {
                return await CreateBadRequestResponse(req, "Request body is empty");
            }

            var bookingRequest = JsonSerializer.Deserialize<BookingRequest>(
                requestBody,
                _jsonOptions);

            if (bookingRequest is null)
            {
                return await CreateBadRequestResponse(req, "Invalid request body");
            }

            // Validate request data
            try
            {
                bookingRequest.Validate();
            }
            catch (ArgumentException ex)
            {
                return await CreateBadRequestResponse(req, ex.Message);
            }

            // Start orchestration
            var instanceId = await client.ScheduleNewOrchestrationInstanceAsync(
                "RunBookTripOrchestration",
                bookingRequest
            );

            _logger.LogInformation(
                "Started booking orchestration. Instance ID: {InstanceId}, User: {UserId}, Flight: {FlightNumber}",
                instanceId, bookingRequest.UserId, bookingRequest.FlightNumber);

            // Return 202 Accepted with status URLs
            return await client.CreateCheckStatusResponseAsync(req, instanceId);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse booking request");
            return await CreateBadRequestResponse(req, "Invalid JSON format");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to start booking orchestration");
            return await CreateErrorResponse(req, "Failed to process booking request");
        }
    }

    /// <summary>
    /// Gets the status and result of a booking orchestration.
    /// </summary>
    [Function("GetBookingStatus")]
    public async Task<HttpResponseData> GetBookingStatus(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = "bookings/{instanceId}")] HttpRequestData req,
        [DurableClient] DurableTaskClient client,
        string instanceId)
    {
        _logger.LogInformation("Checking status for booking instance: {InstanceId}", instanceId);

        try
        {
            var metadata = await client.GetInstanceAsync(instanceId);

            if (metadata == null)
            {
                _logger.LogWarning("Booking instance not found: {InstanceId}", instanceId);
                return await CreateNotFoundResponse(req, $"No booking found with ID: {instanceId}");
            }

            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "application/json; charset=utf-8");

            var statusInfo = new
            {
                instanceId,
                runtimeStatus = metadata.RuntimeStatus.ToString(),
                createdTime = metadata.CreatedAt,
                lastUpdatedTime = metadata.LastUpdatedAt,
                input = metadata.ReadInputAs<BookingRequest>(),
                output = metadata.RuntimeStatus == OrchestrationRuntimeStatus.Completed
                    ? metadata.ReadOutputAs<BookingResult>()
                    : null
            };

            await response.WriteAsJsonAsync(statusInfo);
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get booking status for instance: {InstanceId}", instanceId);
            return await CreateErrorResponse(req, "Failed to retrieve booking status");
        }
    }

    /// <summary>
    /// Lists all booking orchestrations (with optional status filter).
    /// Useful for monitoring and debugging.
    /// </summary>
    [Function("ListBookings")]
    public async Task<HttpResponseData> ListBookings(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = "bookings")] HttpRequestData req,
        [DurableClient] DurableTaskClient client)
    {
        _logger.LogInformation("Listing all booking orchestrations");

        try
        {
            var instances = client.GetAllInstancesAsync(new OrchestrationQuery
            {
                PageSize = 100
            });

            var bookings = new List<object>();

            await foreach (var instance in instances)
            {
                bookings.Add(new
                {
                    instanceId = instance.InstanceId,
                    runtimeStatus = instance.RuntimeStatus.ToString(),
                    createdTime = instance.CreatedAt,
                    lastUpdatedTime = instance.LastUpdatedAt
                });
            }

            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "application/json; charset=utf-8");

            await response.WriteAsJsonAsync(new
            {
                count = bookings.Count,
                bookings
            });

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to list booking orchestrations");
            return await CreateErrorResponse(req, "Failed to retrieve bookings");
        }
    }

    /// <summary>
    /// Terminates a running booking orchestration.
    /// Use with caution - compensation logic may not execute.
    /// </summary>
    [Function("CancelBooking")]
    public async Task<HttpResponseData> CancelBooking(
        [HttpTrigger(AuthorizationLevel.Function, "delete", Route = "bookings/{instanceId}")] HttpRequestData req,
        [DurableClient] DurableTaskClient client,
        string instanceId)
    {
        _logger.LogWarning("Terminating booking instance: {InstanceId}", instanceId);

        try
        {
            await client.TerminateInstanceAsync(instanceId, "Cancelled by user");

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteStringAsync($"Booking {instanceId} has been cancelled");

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to cancel booking instance: {InstanceId}", instanceId);
            return await CreateErrorResponse(req, "Failed to cancel booking");
        }
    }

    // Helper methods for creating standard HTTP responses
    private async Task<HttpResponseData> CreateBadRequestResponse(HttpRequestData req, string message)
    {
        var response = req.CreateResponse(HttpStatusCode.BadRequest);
        await response.WriteStringAsync(message);
        return response;
    }

    private async Task<HttpResponseData> CreateNotFoundResponse(HttpRequestData req, string message)
    {
        var response = req.CreateResponse(HttpStatusCode.NotFound);
        await response.WriteStringAsync(message);
        return response;
    }

    private async Task<HttpResponseData> CreateErrorResponse(HttpRequestData req, string message)
    {
        var response = req.CreateResponse(HttpStatusCode.InternalServerError);
        await response.WriteStringAsync(message);
        return response;
    }
}
