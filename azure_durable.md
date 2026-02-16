# Azure Durable Functions: Arquitectura, Patrones y Guía de Implementación (.NET 10)

## 1. Resumen Ejecutivo
Azure Durable Functions es una extensión de Azure Functions que permite escribir flujos de trabajo con estado (stateful) en un entorno serverless. Resuelve problemas complejos de orquestación distribuida, manejo de errores y gestión de estado sin necesidad de gestionar infraestructura o bases de datos complejas para el control de flujo.

### Conceptos Core
1.  **Orchestrator (Orquestador):** Define el flujo de negocio (Workflow). Su ejecución debe ser determinista. Se pausa y reanuda automáticamente, guardando el estado en Azure Storage.
2.  **Activity (Actividad):** Realiza el trabajo real (I/O, llamadas a APIs, acceso a DB). Es stateless y puede ser no-determinista.
3.  **Durable Entity (Entidad):** Implementa el patrón Actor. Es un objeto con estado direccionable que procesa operaciones serialmente (una a una), gestionando concurrencia automáticamente.
4.  **Client (Cliente):** Función trigger (HTTP, Timer, Event Grid) que inicia una orquestación o señala una entidad.

---

## 2. Stack Tecnológico
* **Framework:** .NET 10 (Preview/RC)
* **Modelo de Hosting:** Isolated Worker Process
* **Paquetes NuGet Clave:**
    * `Microsoft.Azure.Functions.Worker`
    * `Microsoft.Azure.Functions.Worker.Extensions.DurableTask`
    * `Microsoft.Azure.Functions.Worker.Extensions.Http`

---

## 3. Escenario 1: Patrón SAGA (Orquestación con Compensación)
**Objetivo:** Procesar una reserva de viaje (Vuelo + Hotel). Si el segundo paso falla, se debe revertir el primero (Transacción distribuida).

### Código de Implementación

```csharp
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.DurableTask;
using Microsoft.DurableTask.Client;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace TravelBookingSystem
{
    // DTOs
    public record BookingRequest(string Destination, DateTime Date, string UserId, string FlightNumber);

    public class BookingOrchestration
    {
        // ---------------------------------------------------------
        // ORQUESTADOR: Define el flujo y la compensación (SAGA)
        // ---------------------------------------------------------
        [Function(nameof(BookTripOrchestrator))]
        public static async Task<string> BookTripOrchestrator(
            [OrchestrationTrigger] TaskOrchestrationContext context)
        {
            var logger = context.CreateReplaySafeLogger(nameof(BookTripOrchestrator));
            var bookingRequest = context.GetInput<BookingRequest>();

            // Política de Reintentos (Resiliencia)
            var retryOptions = TaskOptions.FromRetryPolicy(new RetryPolicy(
                maxNumberOfAttempts: 3,
                firstRetryInterval: TimeSpan.FromSeconds(5)));

            string flightBookingId = null;

            try
            {
                // PASO 1: Reservar Vuelo (Actividad)
                flightBookingId = await context.CallActivityAsync<string>(
                    nameof(BookFlightActivity), 
                    bookingRequest, 
                    retryOptions);
                
                logger.LogInformation($"Vuelo reservado exitosamente: {flightBookingId}");

                // PASO 2: Reservar Hotel (Actividad)
                // Si falla tras 3 intentos, saltará al catch
                var hotelBookingId = await context.CallActivityAsync<string>(
                    nameof(BookHotelActivity), 
                    bookingRequest, 
                    retryOptions);

                logger.LogInformation($"Hotel reservado: {hotelBookingId}");

                return $"Viaje confirmado. Vuelo: {flightBookingId}, Hotel: {hotelBookingId}";
            }
            catch (TaskFailedException)
            {
                // COMPENSACIÓN (Rollback)
                if (flightBookingId != null)
                {
                    logger.LogWarning("Fallo en hotel. Ejecutando compensación de vuelo...");
                    await context.CallActivityAsync(
                        nameof(CancelFlightActivity), 
                        flightBookingId);
                }

                return "Reserva fallida. Se aplicó compensación.";
            }
        }

        // ---------------------------------------------------------
        // ACTIVIDADES: Ejecutan la lógica de negocio real (Stateless)
        // ---------------------------------------------------------
        [Function(nameof(BookFlightActivity))]
        public static async Task<string> BookFlightActivity(
            [ActivityTrigger] BookingRequest request, FunctionContext executionContext)
        {
            // Simulación de llamada a API externa
            await Task.Delay(500); 
            return $"FLIGHT-{Guid.NewGuid().ToString()[..4]}";
        }

        [Function(nameof(BookHotelActivity))]
        public static async Task<string> BookHotelActivity(
            [ActivityTrigger] BookingRequest request, FunctionContext executionContext)
        {
            // Simulación de error para probar SAGA
            if (request.Destination == "ErrorCity") 
                throw new Exception("No hay habitaciones disponibles.");

            await Task.Delay(500);
            return $"HOTEL-{Guid.NewGuid().ToString()[..4]}";
        }

        [Function(nameof(CancelFlightActivity))]
        public static async Task CancelFlightActivity(
            [ActivityTrigger] string flightId, FunctionContext executionContext)
        {
            // Lógica de reembolso
            await Task.Delay(500); 
        }

        // ---------------------------------------------------------
        // HTTP TRIGGER: Punto de entrada
        // ---------------------------------------------------------
        [Function("StartBooking")]
        public static async Task<HttpResponseData> HttpStart(
            [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req,
            [DurableClient] DurableTaskClient client,
            FunctionContext executionContext)
        {
            var logger = executionContext.GetLogger("StartBooking");
            var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            var bookingRequest = JsonSerializer.Deserialize<BookingRequest>(requestBody);

            string instanceId = await client.ScheduleNewOrchestrationInstanceAsync(
                nameof(BookTripOrchestrator), 
                bookingRequest);

            return client.CreateCheckStatusResponse(req, instanceId);
        }
    }
}

# Azure Durable Functions: Arquitectura Híbrida (Saga + Entities)

## 1. Descripción del Escenario (Nivel Senior)
Este diseño resuelve el problema clásico de una reserva de viajes en un sistema distribuido con alta concurrencia. Combina dos patrones:

1.  **Patrón Actor (Durable Entities):** Se utiliza para gestionar el inventario de asientos de avión. Actúa como un *mutex distribuido* (semáforo) para evitar el "Overbooking" cuando múltiples usuarios intentan comprar el último asiento simultáneamente.
2.  **Patrón SAGA (Orchestration):** Gestiona la transacción distribuida de larga duración. Si el pago o la reserva de hotel fallan, el orquestador ejecuta acciones de compensación para revertir los pasos anteriores (Reembolsar dinero y liberar el asiento).

## 2. Stack Tecnológico
* **Framework:** .NET 8 / .NET 10 (Isolated Worker Process)
* **Librería:** `Microsoft.Azure.Functions.Worker.Extensions.DurableTask`

---

## 3. Implementación de Código

### 3.1. Definición de Datos (DTOs)
```csharp
namespace TravelBookingSystem
{
    public record BookingRequest(
        string UserId, 
        string FlightNumber, 
        DateTime Date, 
        decimal Amount, 
        string HotelId);

    // Estado interno de la Entidad de Vuelo
    public class FlightState
    {
        public int TotalSeats { get; set; } = 50; // Capacidad del avión
        public List<string> BookedPassengers { get; set; } = new();
    }
}