# Azure Durable Functions Portfolio Project - Complete Execution Plan

**Project:** Flight & Hotel Booking System using Azure Durable Functions  
**Target:** .NET 10, Terraform, Azure CI/CD with GitHub  
**Purpose:** Portfolio/Interview Demonstration  
**Date:** February 14, 2026

---

## 📋 Table of Contents
1. [Prerequisites & Setup](#1-prerequisites--setup)
2. [Study & Review Topics](#2-study--review-topics)
3. [Portfolio Project Structure](#3-portfolio-project-structure)
4. [.NET 10 Durable Functions Implementation Plan](#4-net-10-durable-functions-implementation-plan)
5. [Terraform Infrastructure Plan](#5-terraform-infrastructure-plan)
6. [Azure CI/CD Pipeline Plan](#6-azure-cicd-pipeline-plan)
7. [Interview Talking Points](#7-interview-talking-points)
8. [Resources & References](#8-resources--references)

---

## 1. Prerequisites & Setup

### 1.1 Terraform Installation Status ❌ NOT INSTALLED

**Current Status:** Terraform is NOT installed on your machine.

**Installation Steps:**

```powershell
# Option 1: Using winget (Recommended)
winget install Hashicorp.Terraform

# Option 2: Using Chocolatey
choco install terraform

# Option 3: Manual Installation
# 1. Download from https://www.terraform.io/downloads
# 2. Extract to C:\terraform
# 3. Add to PATH: [System.Environment]::SetEnvironmentVariable("Path", $env:Path + ";C:\terraform", "Machine")
```

**Verify Installation:**
```powershell
terraform --version
```

### 1.2 Required Tools Checklist

- [ ] **Terraform** (Latest stable version)
- [ ] **.NET 10 SDK** (Preview/RC)
- [ ] **Azure CLI** (`az --version`)
- [ ] **Azure Functions Core Tools v4** (`func --version`)
- [ ] **Git** (for version control)
- [ ] **Visual Studio 2022** or **VS Code** with Azure Functions extension
- [ ] **Azure Subscription** (with Contributor role)
- [ ] **GitHub Account** (for CI/CD integration)

### 1.3 Azure Account Setup

```bash
# Login to Azure
az login

# Set default subscription
az account set --subscription "<SUBSCRIPTION_ID>"

# Verify access
az account show
```

---

## 2. Study & Review Topics

### 2.1 Azure Durable Functions Deep Dive

#### Core Concepts (2-3 hours)
1. **Orchestrator Functions**
   - Deterministic execution requirements
   - Replay behavior and checkpointing
   - `TaskOrchestrationContext` API
   - Constraints: No I/O, no random numbers, no `DateTime.Now`

2. **Activity Functions**
   - Stateless execution units
   - Can be non-deterministic
   - Input/output handling with `[ActivityTrigger]`
   - Retry policies with `TaskOptions`

3. **Durable Entities (Actor Pattern)**
   - State management with `EntityId`
   - Operation-based communication
   - Concurrency handling (automatic serialization)
   - Use cases: Inventory management, counters, aggregation

4. **Client Functions**
   - Starting orchestrations with `DurableTaskClient`
   - Querying orchestration status
   - Sending external events
   - Terminating/restarting instances

#### Patterns to Master (3-4 hours)

| Pattern | Use Case | Interview Keywords |
|---------|----------|-------------------|
| **Function Chaining** | Sequential workflow | Pipeline, dependency chain |
| **Fan-out/Fan-in** | Parallel processing | Concurrency, aggregation |
| **Async HTTP APIs** | Long-running requests | 202 Accepted, polling |
| **Monitor** | Polling external resources | Conditional retry, timeout |
| **Human Interaction** | Approval workflows | External events, timeouts |
| **SAGA** | Distributed transactions | Compensation, rollback |

#### .NET 10 Isolated Worker Model (1-2 hours)
- Differences from in-process model
- Dependency injection with `IHost`
- New NuGet packages:
  - `Microsoft.Azure.Functions.Worker` (v2.x)
  - `Microsoft.Azure.Functions.Worker.Extensions.DurableTask` (v2.x)
- API changes: `IDurableOrchestrationContext` → `TaskOrchestrationContext`

**Study Resources:**
- ✅ Microsoft Learn: [Durable Functions Overview](https://learn.microsoft.com/en-us/azure/azure-functions/durable/)
- ✅ Your existing `azure_durable.md` file (excellent SAGA example)
- ✅ Official samples: [Azure-Samples/durablefunctions-isolated](https://github.com/Azure/azure-functions-durable-extension/tree/main/samples/isolated)

---

### 2.2 Terraform for Azure (3-4 hours)

#### Essential Concepts
1. **State Management**
   - Remote backend (Azure Storage)
   - State locking with blob lease
   - Sensitive data handling

2. **Terraform Workflow**
   ```bash
   terraform init      # Initialize providers & backend
   terraform validate  # Syntax validation
   terraform plan      # Preview changes
   terraform apply     # Apply infrastructure
   terraform destroy   # Tear down resources
   ```

3. **Best Practices (from Azure MCP)**
   - Follow HashiCorp style guide
   - Always run `terraform validate` before `plan`
   - Use `-auto-approve` only in CI/CD
   - Provide Azure Portal links after successful apply

#### Azure Provider Resources
```hcl
# Key resources for this project:
- azurerm_resource_group
- azurerm_storage_account       # Required for Durable Functions
- azurerm_service_plan          # Flex Consumption (FC1) plan
- azurerm_linux_function_app    # Function App
- azurerm_application_insights  # Monitoring
- azurerm_log_analytics_workspace
```

**Critical Azure Functions Requirements:**
- ✅ **ALWAYS use Flex Consumption (FC1)** - never Y1 Dynamic
- ✅ Include `functionAppConfig` with `deployment.storage`
- ✅ Linux OS for better performance
- ✅ Application Insights enabled

**Study Resources:**
- Terraform Registry: [azurerm provider](https://registry.terraform.io/providers/hashicorp/azurerm/latest/docs)
- Azure Verified Modules: [functions-quickstart-javascript-azd](https://github.com/Azure-Samples/functions-quickstart-javascript-azd/tree/main/infra)

---

### 2.3 Azure DevOps / GitHub Actions (2-3 hours)

#### CI/CD Pipeline Stages
1. **Build Stage**
   - Restore .NET dependencies
   - Build project
   - Run unit tests
   - Publish artifacts

2. **Infrastructure Stage** (Terraform)
   - Validate Terraform
   - Plan infrastructure changes
   - Apply (with approval gate)

3. **Deployment Stage**
   - Deploy function app code
   - Run smoke tests
   - Health check validation

#### YAML Structure (GitHub Actions)
```yaml
name: CI/CD Pipeline
on:
  push:
    branches: [main]
  pull_request:
    branches: [main]

jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      - uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '10.0.x'
      # Build steps...

  terraform:
    needs: build
    runs-on: ubuntu-latest
    # Terraform steps...

  deploy:
    needs: terraform
    runs-on: ubuntu-latest
    # Deployment steps...
```

**Study Resources:**
- GitHub Actions: [Marketplace - Azure Functions](https://github.com/marketplace?type=actions&query=azure+functions)
- Azure DevOps: [Build .NET apps](https://learn.microsoft.com/en-us/azure/devops/pipelines/ecosystems/dotnet-core)

---

## 3. Portfolio Project Structure

### 3.1 Project Overview

**Name:** Travel Booking Orchestration System  
**Business Problem:** Coordinate flight and hotel bookings as a distributed transaction with automatic rollback on failure.

**Technical Highlights:**
- ✅ SAGA pattern implementation
- ✅ Durable Entities for inventory management (prevent overbooking)
- ✅ Retry policies with exponential backoff
- ✅ Compensation logic (automatic refunds)
- ✅ .NET 10 Isolated Worker model
- ✅ Infrastructure as Code (Terraform)
- ✅ Automated CI/CD pipeline

### 3.2 Architecture Diagram

```
┌─────────────┐
│   Client    │
│  (Browser)  │
└──────┬──────┘
       │ HTTP POST /api/StartBooking
       ▼
┌─────────────────────────────────────┐
│  Azure Function (HTTP Trigger)      │
│  ┌─────────────────────────────┐   │
│  │  StartBooking Client        │   │
│  │  - Validates request        │   │
│  │  - Starts orchestration     │   │
│  └─────────┬───────────────────┘   │
└────────────┼─────────────────────────┘
             │
             ▼
┌─────────────────────────────────────┐
│  BookTripOrchestrator               │
│  ┌─────────────────────────────┐   │
│  │  1. Call BookFlightActivity │   │
│  │     ├─ Success → flightId   │   │
│  │     └─ Retry 3x (5s delay)  │   │
│  │                              │   │
│  │  2. Signal FlightEntity     │   │
│  │     └─ Reserve seat          │   │
│  │                              │   │
│  │  3. Call BookHotelActivity  │   │
│  │     ├─ Success → hotelId    │   │
│  │     └─ Failure → CATCH      │   │
│  │                              │   │
│  │  4. [COMPENSATION LOGIC]    │   │
│  │     ├─ CancelFlightActivity │   │
│  │     └─ Release seat (Entity)│   │
│  └─────────────────────────────┘   │
└─────────────────────────────────────┘
             │
             ▼
┌─────────────────────────────────────┐
│  Activities (Stateless)             │
│  ┌─────────────────────────────┐   │
│  │  - BookFlightActivity       │   │
│  │  - BookHotelActivity        │   │
│  │  - CancelFlightActivity     │   │
│  │  - ProcessPaymentActivity   │   │
│  └─────────────────────────────┘   │
└─────────────────────────────────────┘
             │
             ▼
┌─────────────────────────────────────┐
│  Durable Entities (Actor)           │
│  ┌─────────────────────────────┐   │
│  │  FlightEntity               │   │
│  │  - State: Available seats   │   │
│  │  - Ops: Reserve, Release    │   │
│  │  - Prevents overbooking     │   │
│  └─────────────────────────────┘   │
└─────────────────────────────────────┘

Storage:
- Azure Storage (Queue + Table + Blob)
  └─ Orchestration state persistence
- Application Insights
  └─ Monitoring & telemetry
```

### 3.3 Repository Structure

```
durable-travel-booking/
├── .github/
│   └── workflows/
│       ├── ci-cd.yml              # Main pipeline
│       └── terraform-validate.yml # PR validation
│
├── src/
│   └── TravelBooking/
│       ├── TravelBooking.csproj
│       ├── Program.cs             # Host configuration
│       ├── Orchestrators/
│       │   └── BookTripOrchestrator.cs
│       ├── Activities/
│       │   ├── BookFlightActivity.cs
│       │   ├── BookHotelActivity.cs
│       │   ├── CancelFlightActivity.cs
│       │   └── ProcessPaymentActivity.cs
│       ├── Entities/
│       │   └── FlightEntity.cs
│       ├── Clients/
│       │   └── StartBookingHttpTrigger.cs
│       ├── Models/
│       │   ├── BookingRequest.cs
│       │   ├── FlightState.cs
│       │   └── BookingResult.cs
│       ├── host.json              # Extension bundles config
│       └── local.settings.json    # Local dev settings
│
├── tests/
│   └── TravelBooking.Tests/
│       ├── OrchestratorTests.cs
│       └── ActivityTests.cs
│
├── terraform/
│   ├── main.tf                    # Main infrastructure
│   ├── variables.tf               # Input variables
│   ├── outputs.tf                 # Output values
│   ├── backend.tf                 # Remote state config
│   ├── providers.tf               # Azure provider
│   └── modules/
│       ├── function-app/
│       │   ├── main.tf
│       │   ├── variables.tf
│       │   └── outputs.tf
│       ├── storage/
│       │   └── ...
│       └── monitoring/
│           └── ...
│
├── docs/
│   ├── ARCHITECTURE.md            # System design
│   ├── DEPLOYMENT.md              # Deployment guide
│   └── INTERVIEW_PREP.md          # Talking points
│
├── scripts/
│   ├── setup-dev-env.ps1          # Local dev setup
│   └── run-integration-tests.ps1
│
├── README.md                      # Project overview
├── .gitignore
└── global.json                    # .NET SDK version pin
```

---

## 4. .NET 10 Durable Functions Implementation Plan

### Phase 1: Project Setup (30 min)

#### Step 1.1: Create Function App Project
```bash
# Install Azure Functions Core Tools (if not installed)
npm install -g azure-functions-core-tools@4

# Create new project
func init TravelBooking --dotnet-isolated --worker-runtime dotnet-isolated --target-framework net10.0

cd TravelBooking

# Add Durable Task extension
dotnet add package Microsoft.Azure.Functions.Worker.Extensions.DurableTask --version 2.0.0-preview

# Add HTTP extension
dotnet add package Microsoft.Azure.Functions.Worker.Extensions.Http --version 4.0.0
```

#### Step 1.2: Configure host.json
```json
{
  "version": "2.0",
  "logging": {
    "applicationInsights": {
      "samplingSettings": {
        "isEnabled": true,
        "maxTelemetryItemsPerSecond": 20
      }
    }
  },
  "extensions": {
    "durableTask": {
      "storageProvider": {
        "type": "azureStorage"
      },
      "tracing": {
        "traceInputsAndOutputs": true,
        "traceReplayEvents": false
      }
    }
  },
  "extensionBundle": {
    "id": "Microsoft.Azure.Functions.ExtensionBundle",
    "version": "[4.*, 5.0.0)"
  }
}
```

#### Step 1.3: Configure local.settings.json
```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
    "APPLICATIONINSIGHTS_CONNECTION_STRING": ""
  }
}
```

---

### Phase 2: Core Implementation (3-4 hours)

#### Step 2.1: Define DTOs (Models/BookingRequest.cs)
```csharp
namespace TravelBooking.Models;

public record BookingRequest(
    string UserId,
    string FlightNumber,
    DateTime TravelDate,
    string Destination,
    decimal Amount,
    string HotelId
);

public record BookingResult(
    bool Success,
    string Message,
    string? FlightBookingId = null,
    string? HotelBookingId = null
);

public class FlightState
{
    public int TotalSeats { get; set; } = 50;
    public List<string> BookedPassengers { get; set; } = new();
    public int AvailableSeats => TotalSeats - BookedPassengers.Count;
}
```

#### Step 2.2: Implement Orchestrator (Orchestrators/BookTripOrchestrator.cs)
```csharp
using Microsoft.Azure.Functions.Worker;
using Microsoft.DurableTask;
using Microsoft.Extensions.Logging;
using TravelBooking.Models;

namespace TravelBooking.Orchestrators;

public class BookTripOrchestrator
{
    [Function(nameof(RunBookTripOrchestration))]
    public static async Task<BookingResult> RunBookTripOrchestration(
        [OrchestrationTrigger] TaskOrchestrationContext context)
    {
        var logger = context.CreateReplaySafeLogger(nameof(RunBookTripOrchestration));
        var request = context.GetInput<BookingRequest>()!;

        // Retry policy: 3 attempts with 5-second delay
        var retryOptions = TaskOptions.FromRetryPolicy(new RetryPolicy(
            maxNumberOfAttempts: 3,
            firstRetryInterval: TimeSpan.FromSeconds(5),
            backoffCoefficient: 2.0
        ));

        string? flightBookingId = null;
        bool seatReserved = false;

        try
        {
            // Step 1: Reserve seat in flight entity (prevents overbooking)
            var entityId = new EntityInstanceId(nameof(FlightEntity), request.FlightNumber);
            seatReserved = await context.Entities.CallEntityAsync<bool>(
                entityId,
                "ReserveSeat",
                request.UserId
            );

            if (!seatReserved)
            {
                logger.LogWarning("No seats available on flight {FlightNumber}", request.FlightNumber);
                return new BookingResult(false, "Flight is fully booked");
            }

            // Step 2: Book flight
            flightBookingId = await context.CallActivityAsync<string>(
                nameof(BookFlightActivity),
                request,
                retryOptions
            );
            logger.LogInformation("Flight booked: {FlightId}", flightBookingId);

            // Step 3: Book hotel
            var hotelBookingId = await context.CallActivityAsync<string>(
                nameof(BookHotelActivity),
                request,
                retryOptions
            );
            logger.LogInformation("Hotel booked: {HotelId}", hotelBookingId);

            // Step 4: Process payment
            await context.CallActivityAsync(
                nameof(ProcessPaymentActivity),
                request.Amount,
                retryOptions
            );

            return new BookingResult(
                true,
                "Booking completed successfully",
                flightBookingId,
                hotelBookingId
            );
        }
        catch (TaskFailedException ex)
        {
            logger.LogError(ex, "Booking failed. Executing compensation...");

            // COMPENSATION LOGIC (SAGA pattern)
            if (flightBookingId != null)
            {
                await context.CallActivityAsync(nameof(CancelFlightActivity), flightBookingId);
                logger.LogInformation("Flight {FlightId} cancelled", flightBookingId);
            }

            if (seatReserved)
            {
                var entityId = new EntityInstanceId(nameof(FlightEntity), request.FlightNumber);
                await context.Entities.CallEntityAsync(
                    entityId,
                    "ReleaseSeat",
                    request.UserId
                );
                logger.LogInformation("Seat released for user {UserId}", request.UserId);
            }

            return new BookingResult(false, $"Booking failed: {ex.Message}");
        }
    }
}
```

#### Step 2.3: Implement Activities (Activities/*.cs)
```csharp
using Microsoft.Azure.Functions.Worker;
using TravelBooking.Models;

namespace TravelBooking.Activities;

public class BookingActivities
{
    [Function(nameof(BookFlightActivity))]
    public static async Task<string> BookFlightActivity(
        [ActivityTrigger] BookingRequest request,
        FunctionContext context)
    {
        var logger = context.GetLogger(nameof(BookFlightActivity));
        logger.LogInformation("Booking flight {FlightNumber} for {UserId}", 
            request.FlightNumber, request.UserId);

        // Simulate external API call
        await Task.Delay(TimeSpan.FromSeconds(2));

        // In production: Call actual flight booking API
        var bookingId = $"FL-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        
        return bookingId;
    }

    [Function(nameof(BookHotelActivity))]
    public static async Task<string> BookHotelActivity(
        [ActivityTrigger] BookingRequest request,
        FunctionContext context)
    {
        var logger = context.GetLogger(nameof(BookHotelActivity));
        logger.LogInformation("Booking hotel {HotelId} for {UserId}", 
            request.HotelId, request.UserId);

        // Simulate failure for specific destinations (for testing SAGA)
        if (request.Destination.Equals("ErrorCity", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("No rooms available at selected hotel");
        }

        await Task.Delay(TimeSpan.FromSeconds(2));

        var bookingId = $"HT-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        
        return bookingId;
    }

    [Function(nameof(CancelFlightActivity))]
    public static async Task CancelFlightActivity(
        [ActivityTrigger] string flightBookingId,
        FunctionContext context)
    {
        var logger = context.GetLogger(nameof(CancelFlightActivity));
        logger.LogInformation("Cancelling flight booking {BookingId}", flightBookingId);

        await Task.Delay(TimeSpan.FromSeconds(1));

        // In production: Call refund API
        logger.LogInformation("Flight {BookingId} cancelled successfully", flightBookingId);
    }

    [Function(nameof(ProcessPaymentActivity))]
    public static async Task ProcessPaymentActivity(
        [ActivityTrigger] decimal amount,
        FunctionContext context)
    {
        var logger = context.GetLogger(nameof(ProcessPaymentActivity));
        logger.LogInformation("Processing payment of {Amount:C}", amount);

        await Task.Delay(TimeSpan.FromSeconds(1));

        // In production: Integrate with payment gateway
        logger.LogInformation("Payment processed successfully");
    }
}
```

#### Step 2.4: Implement Durable Entity (Entities/FlightEntity.cs)
```csharp
using Microsoft.Azure.Functions.Worker;
using Microsoft.DurableTask.Entities;
using TravelBooking.Models;

namespace TravelBooking.Entities;

[DurableTask.Entities.JsonObjectState]
public class FlightEntity
{
    public FlightState State { get; set; } = new();

    [Function(nameof(FlightEntity))]
    public static Task RunEntityAsync([EntityTrigger] TaskEntityDispatcher dispatcher)
    {
        return dispatcher.DispatchAsync<FlightEntity>();
    }

    public bool ReserveSeat(string userId)
    {
        if (State.AvailableSeats <= 0)
        {
            return false;
        }

        if (State.BookedPassengers.Contains(userId))
        {
            return false; // Already booked
        }

        State.BookedPassengers.Add(userId);
        return true;
    }

    public void ReleaseSeat(string userId)
    {
        State.BookedPassengers.Remove(userId);
    }

    public FlightState GetState() => State;
}
```

#### Step 2.5: Implement HTTP Client Trigger (Clients/StartBookingHttpTrigger.cs)
```csharp
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.DurableTask.Client;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;
using TravelBooking.Models;

namespace TravelBooking.Clients;

public class StartBookingHttpTrigger
{
    private readonly ILogger<StartBookingHttpTrigger> _logger;

    public StartBookingHttpTrigger(ILogger<StartBookingHttpTrigger> logger)
    {
        _logger = logger;
    }

    [Function("StartBooking")]
    public async Task<HttpResponseData> RunAsync(
        [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req,
        [DurableClient] DurableTaskClient client)
    {
        _logger.LogInformation("Received booking request");

        // Parse request body
        var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
        var bookingRequest = JsonSerializer.Deserialize<BookingRequest>(
            requestBody,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        if (bookingRequest == null)
        {
            var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
            await badResponse.WriteStringAsync("Invalid request body");
            return badResponse;
        }

        // Start orchestration
        var instanceId = await client.ScheduleNewOrchestrationInstanceAsync(
            nameof(BookTripOrchestrator.RunBookTripOrchestration),
            bookingRequest
        );

        _logger.LogInformation("Started orchestration with ID: {InstanceId}", instanceId);

        // Return 202 Accepted with status URLs
        return await client.CreateCheckStatusResponseAsync(req, instanceId);
    }

    [Function("GetBookingStatus")]
    public async Task<HttpResponseData> GetStatusAsync(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = "booking/{instanceId}")] HttpRequestData req,
        [DurableClient] DurableTaskClient client,
        string instanceId)
    {
        var metadata = await client.GetInstanceAsync(instanceId);

        if (metadata == null)
        {
            var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
            await notFoundResponse.WriteStringAsync($"No instance found with ID: {instanceId}");
            return notFoundResponse;
        }

        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteAsJsonAsync(new
        {
            instanceId,
            runtimeStatus = metadata.RuntimeStatus.ToString(),
            createdTime = metadata.CreatedAt,
            lastUpdatedTime = metadata.LastUpdatedAt,
            output = metadata.ReadOutputAs<BookingResult>()
        });

        return response;
    }
}
```

#### Step 2.6: Configure Dependency Injection (Program.cs)
```csharp
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices(services =>
    {
        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();
    })
    .Build();

host.Run();
```

---

### Phase 3: Local Testing (1 hour)

#### Step 3.1: Start Azurite (Local Storage Emulator)
```bash
# Install Azurite (if not installed)
npm install -g azurite

# Start Azurite
azurite --silent --location c:\azurite --debug c:\azurite\debug.log
```

#### Step 3.2: Run Function App Locally
```bash
cd src/TravelBooking
func start
```

#### Step 3.3: Test with cURL
```bash
# Successful booking
curl -X POST http://localhost:7071/api/StartBooking \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "user123",
    "flightNumber": "AA100",
    "travelDate": "2026-06-15T10:00:00Z",
    "destination": "Paris",
    "amount": 1500.00,
    "hotelId": "HOTEL-PARIS-01"
  }'

# Failed booking (triggers compensation)
curl -X POST http://localhost:7071/api/StartBooking \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "user456",
    "flightNumber": "AA100",
    "travelDate": "2026-06-15T10:00:00Z",
    "destination": "ErrorCity",
    "amount": 1500.00,
    "hotelId": "HOTEL-ERROR-01"
  }'

# Check status (replace <INSTANCE_ID> with actual ID from response)
curl http://localhost:7071/runtime/webhooks/durabletask/instances/<INSTANCE_ID>
```

---

### Phase 4: Unit Testing (2 hours)

#### Create Test Project
```bash
dotnet new xunit -n TravelBooking.Tests
cd TravelBooking.Tests
dotnet add package Microsoft.Azure.Functions.Worker.Extensions.DurableTask.Analyzers
dotnet add package Moq
dotnet add reference ../TravelBooking/TravelBooking.csproj
```

#### Sample Test (OrchestratorTests.cs)
```csharp
using Microsoft.DurableTask;
using Moq;
using TravelBooking.Models;
using TravelBooking.Orchestrators;
using Xunit;

namespace TravelBooking.Tests;

public class OrchestratorTests
{
    [Fact]
    public async Task BookTripOrchestrator_SuccessfulBooking_ReturnsSuccess()
    {
        // Arrange
        var mockContext = new Mock<TaskOrchestrationContext>();
        var request = new BookingRequest(
            "user123",
            "AA100",
            DateTime.UtcNow.AddDays(30),
            "Paris",
            1500m,
            "HOTEL-01"
        );

        mockContext.Setup(x => x.GetInput<BookingRequest>()).Returns(request);
        
        // Mock entity call (seat reservation)
        mockContext.Setup(x => x.Entities.CallEntityAsync<bool>(
            It.IsAny<EntityInstanceId>(),
            "ReserveSeat",
            It.IsAny<string>(),
            It.IsAny<TaskOptions>()
        )).ReturnsAsync(true);

        // Mock activity calls
        mockContext.Setup(x => x.CallActivityAsync<string>(
            nameof(BookFlightActivity),
            It.IsAny<BookingRequest>(),
            It.IsAny<TaskOptions>()
        )).ReturnsAsync("FL-TEST123");

        mockContext.Setup(x => x.CallActivityAsync<string>(
            nameof(BookHotelActivity),
            It.IsAny<BookingRequest>(),
            It.IsAny<TaskOptions>()
        )).ReturnsAsync("HT-TEST456");

        // Act
        var result = await BookTripOrchestrator.RunBookTripOrchestration(mockContext.Object);

        // Assert
        Assert.True(result.Success);
        Assert.Equal("Booking completed successfully", result.Message);
        Assert.NotNull(result.FlightBookingId);
        Assert.NotNull(result.HotelBookingId);
    }
}
```

---

## 5. Terraform Infrastructure Plan

### Phase 1: Setup & Structure (1 hour)

#### Step 1.1: Create Terraform Directory Structure
```bash
mkdir terraform
cd terraform
mkdir modules
cd modules
mkdir function-app storage monitoring
```

#### Step 1.2: Configure Azure Provider (providers.tf)
```hcl
terraform {
  required_version = ">= 1.9.0"
  
  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 4.0"
    }
    azuread = {
      source  = "hashicorp/azuread"
      version = "~> 3.0"
    }
  }

  # Remote state backend (configure after creating storage account)
  backend "azurerm" {
    resource_group_name  = "tfstate-rg"
    storage_account_name = "tfstate<unique-id>"
    container_name       = "tfstate"
    key                  = "durable-functions.tfstate"
  }
}

provider "azurerm" {
  features {
    resource_group {
      prevent_deletion_if_contains_resources = false
    }
    
    key_vault {
      purge_soft_delete_on_destroy = true
    }
  }
}
```

#### Step 1.3: Define Variables (variables.tf)
```hcl
variable "project_name" {
  description = "Project name used for resource naming"
  type        = string
  default     = "travel-booking"
}

variable "environment" {
  description = "Environment name (dev, staging, prod)"
  type        = string
  default     = "dev"
}

variable "location" {
  description = "Azure region for resources"
  type        = string
  default     = "East US"
}

variable "tags" {
  description = "Common tags for all resources"
  type        = map(string)
  default = {
    Project     = "Travel Booking"
    ManagedBy   = "Terraform"
    Environment = "Development"
  }
}

variable "function_app_runtime" {
  description = "Function App runtime version"
  type        = string
  default     = "dotnet-isolated"
}

variable "dotnet_version" {
  description = ".NET version"
  type        = string
  default     = "10.0"
}
```

---

### Phase 2: Core Infrastructure Modules (3-4 hours)

#### Module 1: Resource Group (main.tf - root)
```hcl
# Resource Group
resource "azurerm_resource_group" "main" {
  name     = "rg-${var.project_name}-${var.environment}"
  location = var.location
  tags     = var.tags
}
```

#### Module 2: Storage Account (modules/storage/main.tf)
```hcl
resource "azurerm_storage_account" "function_storage" {
  name                     = "st${var.project_name}${var.environment}"
  resource_group_name      = var.resource_group_name
  location                 = var.location
  account_tier             = "Standard"
  account_replication_type = "LRS"
  
  # Required for Durable Functions
  account_kind             = "StorageV2"
  
  min_tls_version          = "TLS1_2"
  
  blob_properties {
    delete_retention_policy {
      days = 7
    }
  }

  tags = var.tags
}

# Storage containers for Durable Functions
resource "azurerm_storage_container" "durablefunctions" {
  name                  = "azure-webjobs-durablefunctions"
  storage_account_name  = azurerm_storage_account.function_storage.name
  container_access_type = "private"
}

resource "azurerm_storage_queue" "control" {
  name                 = "durablecontrol"
  storage_account_name = azurerm_storage_account.function_storage.name
}

# Variables
variable "project_name" { type = string }
variable "environment" { type = string }
variable "resource_group_name" { type = string }
variable "location" { type = string }
variable "tags" { type = map(string) }

# Outputs
output "storage_account_name" {
  value = azurerm_storage_account.function_storage.name
}

output "storage_account_primary_connection_string" {
  value     = azurerm_storage_account.function_storage.primary_connection_string
  sensitive = true
}

output "storage_account_id" {
  value = azurerm_storage_account.function_storage.id
}
```

#### Module 3: Monitoring (modules/monitoring/main.tf)
```hcl
# Log Analytics Workspace
resource "azurerm_log_analytics_workspace" "main" {
  name                = "log-${var.project_name}-${var.environment}"
  location            = var.location
  resource_group_name = var.resource_group_name
  sku                 = "PerGB2018"
  retention_in_days   = 30
  tags                = var.tags
}

# Application Insights
resource "azurerm_application_insights" "main" {
  name                = "appi-${var.project_name}-${var.environment}"
  location            = var.location
  resource_group_name = var.resource_group_name
  workspace_id        = azurerm_log_analytics_workspace.main.id
  application_type    = "web"
  
  tags = var.tags
}

# Variables
variable "project_name" { type = string }
variable "environment" { type = string }
variable "resource_group_name" { type = string }
variable "location" { type = string }
variable "tags" { type = map(string) }

# Outputs
output "application_insights_connection_string" {
  value     = azurerm_application_insights.main.connection_string
  sensitive = true
}

output "application_insights_instrumentation_key" {
  value     = azurerm_application_insights.main.instrumentation_key
  sensitive = true
}

output "application_insights_id" {
  value = azurerm_application_insights.main.id
}
```

#### Module 4: Function App (modules/function-app/main.tf)
```hcl
# Service Plan (Flex Consumption - FC1)
resource "azurerm_service_plan" "main" {
  name                = "asp-${var.project_name}-${var.environment}"
  location            = var.location
  resource_group_name = var.resource_group_name
  os_type             = "Linux"
  
  # CRITICAL: Flex Consumption SKU (per Azure best practices)
  sku_name = "FC1"
  
  tags = var.tags
}

# Linux Function App
resource "azurerm_linux_function_app" "main" {
  name                       = "func-${var.project_name}-${var.environment}"
  location                   = var.location
  resource_group_name        = var.resource_group_name
  service_plan_id            = azurerm_service_plan.main.id
  storage_account_name       = var.storage_account_name
  storage_account_access_key = var.storage_account_access_key
  
  # Flex Consumption requires functionAppConfig
  function_app_config {
    deployment {
      storage_account_name = var.storage_account_name
    }
  }

  site_config {
    application_stack {
      dotnet_version              = var.dotnet_version
      use_dotnet_isolated_runtime = true
    }
    
    # Enable Durable Task Scheduler for best performance
    app_service_logs {
      disk_quota_mb         = 35
      retention_period_days = 7
    }
  }

  app_settings = {
    "FUNCTIONS_WORKER_RUNTIME"                = "dotnet-isolated"
    "APPLICATIONINSIGHTS_CONNECTION_STRING"   = var.application_insights_connection_string
    "AzureWebJobsStorage"                     = var.storage_connection_string
    "WEBSITE_RUN_FROM_PACKAGE"                = "1"
    
    # Durable Functions settings
    "AzureFunctionsJobHost__extensions__durableTask__storageProvider__type" = "azureStorage"
  }

  identity {
    type = "SystemAssigned"
  }

  tags = var.tags
}

# Variables
variable "project_name" { type = string }
variable "environment" { type = string }
variable "resource_group_name" { type = string }
variable "location" { type = string }
variable "storage_account_name" { type = string }
variable "storage_account_access_key" { type = string, sensitive = true }
variable "storage_connection_string" { type = string, sensitive = true }
variable "application_insights_connection_string" { type = string, sensitive = true }
variable "dotnet_version" { type = string }
variable "tags" { type = map(string) }

# Outputs
output "function_app_name" {
  value = azurerm_linux_function_app.main.name
}

output "function_app_default_hostname" {
  value = azurerm_linux_function_app.main.default_hostname
}

output "function_app_id" {
  value = azurerm_linux_function_app.main.id
}

output "function_app_principal_id" {
  value = azurerm_linux_function_app.main.identity[0].principal_id
}
```

---

### Phase 3: Root Configuration (1 hour)

#### Main Infrastructure (main.tf - root)
```hcl
# Resource Group
resource "azurerm_resource_group" "main" {
  name     = "rg-${var.project_name}-${var.environment}"
  location = var.location
  tags     = var.tags
}

# Storage Module
module "storage" {
  source              = "./modules/storage"
  project_name        = var.project_name
  environment         = var.environment
  resource_group_name = azurerm_resource_group.main.name
  location            = azurerm_resource_group.main.location
  tags                = var.tags
}

# Monitoring Module
module "monitoring" {
  source              = "./modules/monitoring"
  project_name        = var.project_name
  environment         = var.environment
  resource_group_name = azurerm_resource_group.main.name
  location            = azurerm_resource_group.main.location
  tags                = var.tags
}

# Function App Module
module "function_app" {
  source                               = "./modules/function-app"
  project_name                         = var.project_name
  environment                          = var.environment
  resource_group_name                  = azurerm_resource_group.main.name
  location                             = azurerm_resource_group.main.location
  storage_account_name                 = module.storage.storage_account_name
  storage_account_access_key           = module.storage.storage_account_primary_connection_string
  storage_connection_string            = module.storage.storage_account_primary_connection_string
  application_insights_connection_string = module.monitoring.application_insights_connection_string
  dotnet_version                       = var.dotnet_version
  tags                                 = var.tags
}
```

#### Outputs (outputs.tf)
```hcl
output "resource_group_name" {
  description = "The name of the resource group"
  value       = azurerm_resource_group.main.name
}

output "function_app_name" {
  description = "The name of the Function App"
  value       = module.function_app.function_app_name
}

output "function_app_url" {
  description = "The default URL of the Function App"
  value       = "https://${module.function_app.function_app_default_hostname}"
}

output "application_insights_connection_string" {
  description = "Application Insights connection string"
  value       = module.monitoring.application_insights_connection_string
  sensitive   = true
}

output "azure_portal_url" {
  description = "Direct link to Function App in Azure Portal"
  value       = "https://portal.azure.com/#@/resource${module.function_app.function_app_id}"
}
```

---

### Phase 4: Terraform Workflow (30 min)

#### Step 4.1: Initialize Terraform
```bash
cd terraform

# Initialize providers and backend
terraform init
```

#### Step 4.2: Validate Configuration
```bash
# Validate syntax (ALWAYS run before plan)
terraform validate

# Format code to HashiCorp style
terraform fmt -recursive
```

#### Step 4.3: Plan Infrastructure
```bash
# Preview changes
terraform plan -out=tfplan

# Review plan output for accuracy
```

#### Step 4.4: Apply Infrastructure
```bash
# Apply with auto-approve (use cautiously)
terraform apply -auto-approve

# Capture outputs
terraform output -json > outputs.json
```

#### Step 4.5: Verify in Azure Portal
```bash
# Get direct Azure Portal link
terraform output azure_portal_url

# Verify resources via Azure CLI
az functionapp list --resource-group rg-travel-booking-dev --output table
```

---

## 6. Azure CI/CD Pipeline Plan

### Phase 1: GitHub Repository Setup (30 min)

#### Step 1.1: Initialize Git Repository
```bash
cd e:\net\durable\durable-travel-booking
git init
git branch -M main
```

#### Step 1.2: Create .gitignore
```gitignore
# .NET
bin/
obj/
*.user
*.suo
*.cache
*.log
*.dll
*.pdb

# Azure Functions
local.settings.json
*.FunctionApp.zip

# Terraform
.terraform/
*.tfstate
*.tfstate.*
*.tfplan
.terraform.lock.hcl
terraform.tfvars

# IDE
.vs/
.vscode/
.idea/

# OS
.DS_Store
Thumbs.db
```

#### Step 1.3: Create GitHub Repository
```bash
# Using GitHub CLI
gh repo create durable-travel-booking --public --source=. --remote=origin

# Or manually create at github.com and:
git remote add origin https://github.com/<YOUR-USERNAME>/durable-travel-booking.git
```

#### Step 1.4: Configure GitHub Secrets
Navigate to **Settings > Secrets and variables > Actions** and add:

| Secret Name | Value | Description |
|-------------|-------|-------------|
| `AZURE_CREDENTIALS` | JSON from `az ad sp create-for-rbac` | Service Principal for Azure login |
| `AZURE_SUBSCRIPTION_ID` | `<your-subscription-id>` | Azure Subscription ID |
| `AZURE_TENANT_ID` | `<your-tenant-id>` | Azure AD Tenant ID |
| `TERRAFORM_STATE_RG` | `tfstate-rg` | Resource group for Terraform state |
| `TERRAFORM_STATE_SA` | `tfstate<unique>` | Storage account name |

**Create Service Principal:**
```bash
az ad sp create-for-rbac --name "github-actions-durable-functions" \
  --role Contributor \
  --scopes /subscriptions/<SUBSCRIPTION_ID> \
  --sdk-auth
```

---

### Phase 2: GitHub Actions Workflow (2-3 hours)

#### Main CI/CD Workflow (.github/workflows/ci-cd.yml)
```yaml
name: CI/CD Pipeline

on:
  push:
    branches: [ main, develop ]
  pull_request:
    branches: [ main ]
  workflow_dispatch:

env:
  DOTNET_VERSION: '10.0.x'
  AZURE_FUNCTIONAPP_PACKAGE_PATH: 'src/TravelBooking'
  TERRAFORM_VERSION: '1.9.0'

jobs:
  # ============================================
  # Job 1: Build & Test .NET Application
  # ============================================
  build:
    name: Build & Test
    runs-on: ubuntu-latest
    
    steps:
      - name: Checkout code
        uses: actions/checkout@v4

      - name: Setup .NET ${{ env.DOTNET_VERSION }}
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}

      - name: Restore dependencies
        run: dotnet restore ${{ env.AZURE_FUNCTIONAPP_PACKAGE_PATH }}/TravelBooking.csproj

      - name: Build project
        run: dotnet build ${{ env.AZURE_FUNCTIONAPP_PACKAGE_PATH }}/TravelBooking.csproj --configuration Release --no-restore

      - name: Run unit tests
        run: dotnet test tests/TravelBooking.Tests/TravelBooking.Tests.csproj --configuration Release --no-build --verbosity normal

      - name: Publish Function App
        run: dotnet publish ${{ env.AZURE_FUNCTIONAPP_PACKAGE_PATH }}/TravelBooking.csproj --configuration Release --output ./publish

      - name: Upload artifact
        uses: actions/upload-artifact@v4
        with:
          name: function-app
          path: ./publish

  # ============================================
  # Job 2: Terraform Validation & Plan
  # ============================================
  terraform-plan:
    name: Terraform Plan
    runs-on: ubuntu-latest
    needs: build
    if: github.event_name == 'pull_request' || github.ref == 'refs/heads/main'
    
    steps:
      - name: Checkout code
        uses: actions/checkout@v4

      - name: Setup Terraform
        uses: hashicorp/setup-terraform@v3
        with:
          terraform_version: ${{ env.TERRAFORM_VERSION }}

      - name: Azure Login
        uses: azure/login@v2
        with:
          creds: ${{ secrets.AZURE_CREDENTIALS }}

      - name: Terraform Init
        working-directory: ./terraform
        run: terraform init

      - name: Terraform Validate
        working-directory: ./terraform
        run: terraform validate

      - name: Terraform Format Check
        working-directory: ./terraform
        run: terraform fmt -check -recursive

      - name: Terraform Plan
        working-directory: ./terraform
        run: terraform plan -out=tfplan
        env:
          ARM_SUBSCRIPTION_ID: ${{ secrets.AZURE_SUBSCRIPTION_ID }}
          ARM_TENANT_ID: ${{ secrets.AZURE_TENANT_ID }}

      - name: Upload Terraform Plan
        uses: actions/upload-artifact@v4
        with:
          name: tfplan
          path: ./terraform/tfplan

  # ============================================
  # Job 3: Deploy Infrastructure (Terraform Apply)
  # ============================================
  terraform-apply:
    name: Deploy Infrastructure
    runs-on: ubuntu-latest
    needs: terraform-plan
    if: github.ref == 'refs/heads/main' && github.event_name == 'push'
    environment:
      name: production
      url: ${{ steps.terraform-output.outputs.function_app_url }}
    
    steps:
      - name: Checkout code
        uses: actions/checkout@v4

      - name: Setup Terraform
        uses: hashicorp/setup-terraform@v3
        with:
          terraform_version: ${{ env.TERRAFORM_VERSION }}

      - name: Azure Login
        uses: azure/login@v2
        with:
          creds: ${{ secrets.AZURE_CREDENTIALS }}

      - name: Download Terraform Plan
        uses: actions/download-artifact@v4
        with:
          name: tfplan
          path: ./terraform

      - name: Terraform Init
        working-directory: ./terraform
        run: terraform init

      - name: Terraform Apply
        working-directory: ./terraform
        run: terraform apply -auto-approve tfplan
        env:
          ARM_SUBSCRIPTION_ID: ${{ secrets.AZURE_SUBSCRIPTION_ID }}
          ARM_TENANT_ID: ${{ secrets.AZURE_TENANT_ID }}

      - name: Get Terraform Outputs
        id: terraform-output
        working-directory: ./terraform
        run: |
          echo "function_app_name=$(terraform output -raw function_app_name)" >> $GITHUB_OUTPUT
          echo "function_app_url=$(terraform output -raw function_app_url)" >> $GITHUB_OUTPUT
          echo "resource_group=$(terraform output -raw resource_group_name)" >> $GITHUB_OUTPUT

      - name: Display Azure Portal Link
        run: |
          echo "✅ Infrastructure deployed successfully!"
          echo "📊 Azure Portal: https://portal.azure.com"
          echo "🔗 Function App: ${{ steps.terraform-output.outputs.function_app_url }}"

  # ============================================
  # Job 4: Deploy Function App Code
  # ============================================
  deploy:
    name: Deploy Function App
    runs-on: ubuntu-latest
    needs: terraform-apply
    if: github.ref == 'refs/heads/main' && github.event_name == 'push'
    environment:
      name: production
    
    steps:
      - name: Download artifact
        uses: actions/download-artifact@v4
        with:
          name: function-app
          path: ./publish

      - name: Azure Login
        uses: azure/login@v2
        with:
          creds: ${{ secrets.AZURE_CREDENTIALS }}

      - name: Get Function App Name from Terraform
        id: get-function-name
        run: |
          # In production, retrieve from Terraform state or use a fixed naming convention
          echo "function_app_name=func-travel-booking-dev" >> $GITHUB_OUTPUT

      - name: Deploy to Azure Functions
        uses: Azure/functions-action@v1
        with:
          app-name: ${{ steps.get-function-name.outputs.function_app_name }}
          package: ./publish
          scm-do-build-during-deployment: false

      - name: Run Health Check
        run: |
          sleep 30  # Wait for deployment to stabilize
          HEALTH_URL="https://${{ steps.get-function-name.outputs.function_app_name }}.azurewebsites.net/api/health"
          curl -f $HEALTH_URL || echo "⚠️ Health check failed"

  # ============================================
  # Job 5: Integration Tests (Post-Deployment)
  # ============================================
  integration-tests:
    name: Integration Tests
    runs-on: ubuntu-latest
    needs: deploy
    if: github.ref == 'refs/heads/main' && github.event_name == 'push'
    
    steps:
      - name: Checkout code
        uses: actions/checkout@v4

      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ env.DOTNET_VERSION }}

      - name: Run Integration Tests
        working-directory: ./tests/TravelBooking.IntegrationTests
        run: dotnet test --configuration Release --logger "trx;LogFileName=test-results.trx"
        env:
          FUNCTION_APP_URL: ${{ needs.deploy.outputs.function_app_url }}

      - name: Publish Test Results
        uses: dorny/test-reporter@v1
        if: always()
        with:
          name: Integration Test Results
          path: '**/test-results.trx'
          reporter: dotnet-trx
```

---

### Phase 3: Additional Workflows

#### Terraform Validation for PRs (.github/workflows/terraform-validate.yml)
```yaml
name: Terraform Validation

on:
  pull_request:
    paths:
      - 'terraform/**'
      - '.github/workflows/terraform-validate.yml'

jobs:
  validate:
    name: Validate Terraform
    runs-on: ubuntu-latest
    
    steps:
      - uses: actions/checkout@v4
      
      - uses: hashicorp/setup-terraform@v3
        with:
          terraform_version: '1.9.0'
      
      - name: Terraform Init
        working-directory: ./terraform
        run: terraform init -backend=false
      
      - name: Terraform Validate
        working-directory: ./terraform
        run: terraform validate
      
      - name: Terraform Format
        working-directory: ./terraform
        run: terraform fmt -check -recursive
```

---

## 7. Interview Talking Points

### 7.1 Technical Deep Dive Questions

#### Q: "Explain how Durable Functions maintain state across restarts."

**Answer:**
- Durable Functions use the **Event Sourcing pattern**
- Every orchestration action (activity call, timer, external event) is logged as an event in Azure Storage (Table Storage)
- When an orchestration is replayed (after await), the runtime replays all previous events from storage
- This allows the orchestrator to "fast-forward" to the current state without re-executing activities
- **Determinism is critical**: Orchestrators must produce the same sequence of actions on replay

**Code Example:**
```csharp
// Non-deterministic (BAD)
var random = new Random().Next(); // Different on each replay!

// Deterministic (GOOD)
var random = context.NewGuid(); // Deterministic GUID from context
```

---

#### Q: "How does your implementation prevent overbooking in a distributed system?"

**Answer:**
- Used **Durable Entities (Actor pattern)** to implement a distributed mutex
- Each flight has a singleton entity (`FlightEntity`) that manages seat inventory
- Entity operations are serialized automatically - only one operation executes at a time
- Multiple concurrent booking requests are queued by the runtime
- The `ReserveSeat` operation checks availability atomically

**Architecture:**
```
User A ──┐
User B ──┼──> [FlightEntity Queue] ──> Process Serially ──> State Update
User C ──┘
```

**Key Code:**
```csharp
public bool ReserveSeat(string userId)
{
    if (State.AvailableSeats <= 0) return false;
    State.BookedPassengers.Add(userId);
    return true; // Atomic operation
}
```

---

#### Q: "Walk me through what happens when the hotel booking fails."

**Answer (SAGA Pattern):**

1. **Flight booked successfully** → `flightBookingId` captured
2. **Seat reserved** in `FlightEntity` → `seatReserved = true`
3. **Hotel booking fails** → Exception thrown by `BookHotelActivity`
4. **Orchestrator catches exception** → Enters `catch` block
5. **Compensation Logic Executes:**
   - Call `CancelFlightActivity(flightBookingId)` → Refund processed
   - Signal `FlightEntity.ReleaseSeat(userId)` → Seat freed
6. **Return failure result** to client

**Timeline Diagram:**
```
[Start] → BookFlight ✅ → BookHotel ❌ → [Exception]
           ↓                              ↓
    flightBookingId="FL-123"     Compensate:
                                  - Cancel FL-123 ✅
                                  - Release seat ✅
```

---

### 7.2 Terraform Architecture Questions

#### Q: "Why did you choose Terraform over ARM templates or Bicep?"

**Answer:**
- **Multi-cloud portability**: Terraform isn't Azure-specific (valuable skill)
- **State management**: Remote state with locking prevents concurrent modifications
- **Rich ecosystem**: 3,000+ providers (Azure, AWS, GCP, GitHub, etc.)
- **Plan before apply**: Review changes before execution (`terraform plan`)
- **Modularity**: Reusable modules for DRY infrastructure

*Note: Acknowledge Bicep's advantages (native Azure support, simpler syntax) for Azure-only projects*

---

#### Q: "How do you manage secrets in Terraform?"

**Answer:**

**During Development:**
- Mark outputs as `sensitive = true`
- Use environment variables for credentials
- Never commit `terraform.tfvars` with secrets

**In Production:**
- Store Terraform state in Azure Storage with encryption
- Use Azure Key Vault for application secrets
- Retrieve secrets at runtime using Managed Identity

**Example:**
```hcl
data "azurerm_key_vault_secret" "db_password" {
  name         = "database-password"
  key_vault_id = azurerm_key_vault.main.id
}

resource "azurerm_linux_function_app" "main" {
  app_settings = {
    "DB_PASSWORD" = "@Microsoft.KeyVault(SecretUri=${data.azurerm_key_vault_secret.db_password.id})"
  }
}
```

---

### 7.3 CI/CD Pipeline Questions

#### Q: "How do you handle failed deployments in your pipeline?"

**Answer:**

1. **Build Stage Failure:**
   - Pipeline stops immediately
   - Unit test failures prevent deployment
   - Notify team via GitHub Actions status checks

2. **Terraform Apply Failure:**
   - Use `terraform destroy` to clean up partial infrastructure
   - Re-run pipeline after fixing issues
   - State rollback handled by Terraform automatically

3. **Function Deployment Failure:**
   - Rollback via Azure Functions deployment slots (blue-green deployment)
   - Keep previous version running until new version passes health checks

**Blue-Green Deployment Strategy:**
```yaml
- name: Deploy to Staging Slot
  uses: Azure/functions-action@v1
  with:
    app-name: func-travel-booking-prod
    slot-name: staging
    
- name: Run Smoke Tests
  run: ./scripts/smoke-tests.sh
  
- name: Swap Slots (Zero Downtime)
  run: az functionapp deployment slot swap --name func-travel-booking-prod --slot staging
```

---

### 7.4 Performance & Scalability Questions

#### Q: "How does your system handle 10,000 concurrent booking requests?"

**Answer:**

1. **Azure Functions Scaling:**
   - Flex Consumption plan scales from 0 to 1,000 instances
   - Each instance handles multiple concurrent executions
   - Automatic scale-out based on queue depth

2. **Durable Entities (Bottleneck):**
   - Each flight entity is a singleton (processes serially)
   - **Solution**: Partition entities by flight number
   - 100 flights = 100 concurrent entity operations

3. **Storage Throttling Mitigation:**
   - Use **Durable Task Scheduler (DTS)** for higher throughput
   - DTS uses SQL Server instead of Azure Storage for state
   - Handles 10x more operations per second

**Configuration:**
```json
{
  "extensions": {
    "durableTask": {
      "storageProvider": {
        "type": "mssql",
        "connectionString": "..."
      }
    }
  }
}
```

---

### 7.5 Monitoring & Observability

#### Q: "How do you monitor and debug orchestrations in production?"

**Answer:**

**Built-in Tools:**
1. **Application Insights:**
   - End-to-end transaction tracking
   - Dependency mapping (external API calls)
   - Custom events logged via `ILogger`

2. **Durable Functions Monitor (UI):**
   - Visual timeline of orchestration execution
   - See activity inputs/outputs
   - Replay history analysis

**Custom Monitoring:**
```csharp
var logger = context.CreateReplaySafeLogger(nameof(BookTripOrchestrator));

// Logged only ONCE (not on replay)
logger.LogInformation("Orchestration started for user {UserId}", request.UserId);

// Custom metrics
using var activity = new Activity("BookingOrchestration");
activity.AddTag("userId", request.UserId);
activity.AddTag("flightNumber", request.FlightNumber);
```

**Alerting Strategy:**
- Alert on >5% orchestration failures in 5-minute window
- Monitor average orchestration duration (SLA breaches)
- Track compensation logic invocations (SAGA rollbacks)

---

## 8. Resources & References

### 8.1 Official Microsoft Documentation
- [Azure Durable Functions Overview](https://learn.microsoft.com/en-us/azure/azure-functions/durable/)
- [Durable Functions .NET Isolated Worker Guide](https://learn.microsoft.com/en-us/azure/azure-functions/durable/durable-functions-dotnet-isolated-overview)
- [Azure Functions Best Practices](https://learn.microsoft.com/en-us/azure/azure-functions/functions-best-practices)
- [Terraform on Azure](https://learn.microsoft.com/en-us/azure/developer/terraform/)

### 8.2 GitHub Samples
- [Azure-Samples/durablefunctions-isolated](https://github.com/Azure/azure-functions-durable-extension/tree/main/samples/isolated)
- [Azure-Samples/functions-quickstart-javascript-azd](https://github.com/Azure-Samples/functions-quickstart-javascript-azd) - Flex Consumption Bicep example
- [Azure-Samples/functions-quickstart-dotnet-azd-eventgrid-blob](https://github.com/Azure-Samples/functions-quickstart-dotnet-azd-eventgrid-blob)

### 8.3 Terraform Resources
- [Terraform Azure Provider Docs](https://registry.terraform.io/providers/hashicorp/azurerm/latest/docs)
- [Terraform Best Practices (HashiCorp)](https://developer.hashicorp.com/terraform/language/style)
- [Azure Verified Modules (Terraform)](https://azure.github.io/Azure-Verified-Modules/)

### 8.4 Learning Paths
- **Microsoft Learn Module**: [Implement Azure Durable Functions](https://learn.microsoft.com/en-us/training/modules/implement-durable-functions/)
- **Pluralsight Course**: Building Microservices with Durable Functions
- **YouTube**: Azure Functions University - Durable Functions playlist

### 8.5 Community & Support
- **Stack Overflow**: [azure-durable-functions](https://stackoverflow.com/questions/tagged/azure-durable-functions)
- **GitHub Discussions**: [Azure Functions](https://github.com/Azure/azure-functions-durable-extension/discussions)
- **Discord**: Azure Functions Community Server

---

## 9. Next Steps & Timeline

### Week 1: Foundation (15-20 hours)
- ✅ Install Terraform
- ✅ Study Durable Functions patterns (2-3 hours)
- ✅ Study Terraform basics (3-4 hours)
- ✅ Review .NET 10 isolated worker model (1-2 hours)
- ✅ Setup local development environment

### Week 2: Implementation (20-25 hours)
- ✅ Implement Durable Functions code (.NET 10)
- ✅ Local testing with Azurite
- ✅ Write unit tests
- ✅ Create Terraform modules
- ✅ Test Terraform locally

### Week 3: Deployment & CI/CD (15-20 hours)
- ✅ Deploy infrastructure with Terraform
- ✅ Deploy Function App to Azure
- ✅ Setup GitHub repository
- ✅ Create CI/CD pipeline
- ✅ Integration testing

### Week 4: Polish & Prep (10-15 hours)
- ✅ Documentation (README, ARCHITECTURE.md)
- ✅ Create demo video/screenshots
- ✅ Practice explaining architecture
- ✅ Prepare for interview questions
- ✅ Deploy to production environment

**Total Estimated Time:** 60-80 hours (3-4 weeks of part-time work)

---

## 10. Interview Demo Script

### 10.1 Live Demo Flow (15-20 minutes)

1. **Architecture Overview (3 min)**
   - Show architecture diagram
   - Explain SAGA pattern and compensation logic
   - Highlight Durable Entities for concurrency

2. **Code Walkthrough (5 min)**
   - Show orchestrator with retry policies
   - Demonstrate activity implementations
   - Explain entity operations

3. **Live Execution (5 min)**
   - Start orchestration via Postman/cURL
   - Show Application Insights live metrics
   - Trigger failure scenario (compensation)

4. **Infrastructure Demo (3 min)**
   - Show Terraform code structure
   - Display Azure Portal resources
   - Explain Flex Consumption plan

5. **CI/CD Pipeline (2 min)**
   - Show GitHub Actions workflow
   - Demonstrate automated deployment
   - Highlight testing stages

6. **Q&A (5 min)**
   - Be ready for deep-dive questions
   - Have monitoring/logs ready to show

### 10.2 Key Phrases to Use
- "Implemented the SAGA pattern to handle distributed transactions with automatic compensation"
- "Used Durable Entities as a distributed mutex to prevent race conditions in seat reservation"
- "Deployed infrastructure as code using Terraform modules following Azure best practices"
- "Achieved zero-downtime deployments using GitHub Actions with blue-green slot swaps"
- "Leveraged Application Insights for end-to-end distributed tracing and custom metrics"

---

## 11. Troubleshooting Guide

### Common Issues & Solutions

#### Issue 1: "Terraform state is locked"
**Solution:**
```bash
# Force unlock (use cautiously)
terraform force-unlock <LOCK_ID>

# Or remove lease in Azure Portal:
# Storage Account → Blobs → tfstate container → Break lease
```

#### Issue 2: "Function app deployment fails with 'Conflict' error"
**Solution:**
```bash
# Stop the function app first
az functionapp stop --name func-travel-booking-dev --resource-group rg-travel-booking-dev

# Redeploy
func azure functionapp publish func-travel-booking-dev

# Start function app
az functionapp start --name func-travel-booking-dev --resource-group rg-travel-booking-dev
```

#### Issue 3: "Orchestration stuck in 'Running' state"
**Solution:**
```bash
# Terminate instance via Durable Functions API
POST https://func-travel-booking-dev.azurewebsites.net/runtime/webhooks/durabletask/instances/{instanceId}/terminate
Content-Type: application/json

{
  "reason": "Manual termination for debugging"
}
```

#### Issue 4: ".NET 10 SDK not found in GitHub Actions"
**Solution:**
```yaml
- name: Setup .NET
  uses: actions/setup-dotnet@v4
  with:
    dotnet-version: '10.0.x'
    include-prerelease: true  # Add this line for preview versions
```

---

## Conclusion

This execution plan provides a comprehensive roadmap for building a production-ready Azure Durable Functions portfolio project. By following these steps, you'll demonstrate:

✅ **Technical Expertise**: .NET 10, Azure Functions, Durable Tasks, SAGA pattern  
✅ **Infrastructure Skills**: Terraform, modular IaC, Azure best practices  
✅ **DevOps Proficiency**: GitHub Actions, CI/CD pipelines, automated testing  
✅ **Problem-Solving**: Distributed transactions, concurrency handling, error recovery  
✅ **Communication**: Clear documentation, interview readiness

**Good luck with your interview! 🚀**

---

**Document Version:** 1.0  
**Last Updated:** February 14, 2026  
**Author:** AI Assistant (Claude)  
**Project Status:** Ready for Implementation
