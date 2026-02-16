# Running and Debugging Guide - Travel Booking Durable Functions

Complete guide for setting up, running, debugging, and testing the Azure Durable Functions application.

---

## 📋 Table of Contents

1. [Prerequisites](#prerequisites)
2. [Quick Start (5 Minutes)](#quick-start-5-minutes)
3. [Detailed Setup Instructions](#detailed-setup-instructions)
4. [Running the Application](#running-the-application)
5. [Debugging Guide](#debugging-guide)
6. [Testing the Application](#testing-the-application)
7. [Running Unit Tests](#running-unit-tests)
8. [Troubleshooting](#troubleshooting)
9. [Development Workflow](#development-workflow)

---

## Prerequisites

### Required Software

| Software | Version | Download Link | Purpose |
|----------|---------|---------------|---------|
| .NET SDK | 10.0 | [Download](https://dotnet.microsoft.com/download/dotnet/10.0) | Runtime environment |
| Azure Functions Core Tools | v4 | `npm install -g azure-functions-core-tools@4` | Local function runtime |
| Azurite | Latest | `npm install -g azurite` | Storage emulator |
| Node.js | 18+ | [Download](https://nodejs.org/) | For npm packages |
| Git | Latest | [Download](https://git-scm.com/) | Version control |

### Optional Software

| Software | Purpose |
|----------|---------|
| Visual Studio 2022 | Full IDE with debugger |
| VS Code | Lightweight editor with Azure Functions extension |
| Postman | API testing |
| Azure Storage Explorer | View storage data |

### Verify Installation

```powershell
# Check all required tools
dotnet --version          # Should show 10.0.x
func --version            # Should show 4.x
azurite --version         # Should show version info
node --version            # Should show 18.x or higher
git --version             # Should show version info
```

---

## Quick Start (5 Minutes)

For experienced developers who want to get running immediately:

```powershell
# 1. Navigate to project
cd "e:\net\durable\TravelBookingDurableApp\src\TravelBooking.FunctionApp"

# 2. Restore dependencies
dotnet restore

# 3. Start Azurite (in a separate terminal)
azurite --silent --location C:\azurite

# 4. Start Function App (in project directory)
func start --port 7071

# 5. Test the API (in another terminal)
curl -X POST http://localhost:7071/api/bookings `
  -H "Content-Type: application/json" `
  -d '{
    "userId": "user123",
    "flightNumber": "AA100",
    "travelDate": "2026-06-15T10:00:00Z",
    "destination": "Paris",
    "amount": 1500.00,
    "hotelId": "HOTEL-PARIS-01"
  }'
```

**Expected Result:** 202 Accepted with status query URLs

---

## Detailed Setup Instructions

### Step 1: Install .NET 10 SDK

```powershell
# Download and install .NET 10 SDK from:
# https://dotnet.microsoft.com/download/dotnet/10.0

# Verify installation
dotnet --version

# Expected output: 10.0.x
```

### Step 2: Install Azure Functions Core Tools

```powershell
# Option 1: Using npm (Recommended)
npm install -g azure-functions-core-tools@4 --unsafe-perm true

# Option 2: Using Chocolatey
choco install azure-functions-core-tools-4

# Option 3: Using MSI installer
# Download from: https://github.com/Azure/azure-functions-core-tools/releases

# Verify installation
func --version

# Expected output: 4.x.x
```

### Step 3: Install Azurite (Storage Emulator)

```powershell
# Install Azurite globally
npm install -g azurite

# Verify installation
azurite --version

# Storage directory already created at C:\azurite
```

### Step 4: Restore Project Dependencies

```powershell
# Navigate to project root
cd "e:\net\durable\TravelBookingDurableApp"

# Restore main project
cd src\TravelBooking.FunctionApp
dotnet restore

# Restore test project
cd ..\..\tests\TravelBooking.Tests
dotnet restore

# Build to verify everything is correct
cd ..\..
dotnet build
```

**Expected Output:**
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

---

## Running the Application

### Method 1: Using Azure Functions Core Tools (Recommended)

#### Terminal 1: Start Azurite

```powershell
# Start storage emulator
azurite --silent --location C:\azurite

# Leave this terminal running
```

#### Terminal 2: Start Function App

```powershell
# Navigate to function app
cd "e:\net\durable\TravelBookingDurableApp\src\TravelBooking.FunctionApp"

# Start the function host
func start --port 7071

# Wait for startup messages
```

**Startup Success Indicators:**
```
✅ "Host started (XXXms)"
✅ "Job host started"
✅ "10 functions loaded"
✅ Endpoint URLs displayed
```

**Available Endpoints:**
```
StartBooking: [POST] http://localhost:7071/api/bookings
GetBookingStatus: [GET] http://localhost:7071/api/bookings/{instanceId}
ListBookings: [GET] http://localhost:7071/api/bookings
CancelBooking: [DELETE] http://localhost:7071/api/bookings/{instanceId}
```

### Method 2: Using Visual Studio 2022

1. Open `TravelBooking.FunctionApp.csproj` in Visual Studio
2. Press **F5** or click **Start**
3. Azurite starts automatically (if configured)
4. Debugger attaches automatically
5. Breakpoints work immediately

### Method 3: Using VS Code

1. Open project folder in VS Code
2. Install "Azure Functions" extension
3. Press **F5** (or Debug → Start Debugging)
4. Select ".NET 10" when prompted
5. Functions start with debugger attached

---

## Debugging Guide

### Setting Up Debugging

#### VS Code Configuration

Create `.vscode/launch.json`:

```json
{
  "version": "0.2.0",
  "configurations": [
    {
      "name": "Attach to .NET Functions",
      "type": "coreclr",
      "request": "attach",
      "processId": "${command:azureFunctions.pickProcess}"
    }
  ]
}
```

#### Visual Studio Configuration

1. Right-click project → **Properties**
2. Go to **Debug** tab
3. Select "Azure Functions" profile
4. Set breakpoints in code
5. Press F5 to start debugging

### Debugging Orchestrators

**Important:** Orchestrators replay on each checkpoint!

```csharp
// ❌ BAD: This will log multiple times during replay
_logger.LogInformation("Step executed");

// ✅ GOOD: Use replay-safe logger
var logger = context.CreateReplaySafeLogger(nameof(BookTripOrchestrator));
logger.LogInformation("Step executed"); // Only logs once
```

### Debugging Activities

Activities are straightforward - they execute once per invocation:

```csharp
[Function(nameof(BookFlightActivity))]
public async Task<string> Run(
    [ActivityTrigger] BookingRequest request,
    FunctionContext executionContext)
{
    var logger = executionContext.GetLogger(nameof(BookFlightActivity));
    
    // Set breakpoint here 👇
    logger.LogInformation("Booking flight {FlightNumber}", request.FlightNumber);
    
    // Your debugging code
    await Task.Delay(500);
    
    return $"FL-{Guid.NewGuid()}";
}
```

### Debugging Entities

Entities are singletons - operations are serialized:

```csharp
public bool ReserveSeat(string userId)
{
    // Set breakpoint here to see concurrent requests queue
    if (!State.HasAvailableSeats())
    {
        return false;
    }
    
    State.BookedPassengers.Add(userId);
    return true;
}
```

### Breakpoint Locations

| Location | Purpose | Notes |
|----------|---------|-------|
| `BookingHttpClient.StartBooking` | HTTP request entry | First breakpoint to hit |
| `BookTripOrchestrator` line 84 | After seat reservation | Check if seat was reserved |
| `BookFlightActivity.Run` | Flight booking logic | Simulate external API |
| `FlightEntity.ReserveSeat` | Concurrency control | See serialization in action |
| Compensation logic (line 134) | SAGA rollback | Triggered on failures |

### Viewing Orchestration State

#### Using Storage Explorer

1. Install [Azure Storage Explorer](https://azure.microsoft.com/features/storage-explorer/)
2. Connect to Local Storage Emulator
3. Navigate to **Tables** → `travelbookinghub...History`
4. View orchestration state and events

#### Using Durable Functions Monitor

```powershell
# Install Durable Functions Monitor
npm install -g durable-functions-monitor

# Start monitor
durable-functions-monitor
```

---

## Testing the Application

### Test Scenario 1: Successful Booking

```powershell
# Send booking request
curl -X POST http://localhost:7071/api/bookings `
  -H "Content-Type: application/json" `
  -d '{
    "userId": "user123",
    "flightNumber": "AA100",
    "travelDate": "2026-06-15T10:00:00Z",
    "destination": "Paris",
    "amount": 1500.00,
    "hotelId": "HOTEL-PARIS-01"
  }'
```

**Expected Response:**
```json
{
  "id": "abc123...",
  "statusQueryGetUri": "http://localhost:7071/runtime/webhooks/durabletask/instances/abc123...",
  "sendEventPostUri": "...",
  "terminatePostUri": "...",
  "purgeHistoryDeleteUri": "..."
}
```

**Check Status:**
```powershell
# Use the statusQueryGetUri from response
curl http://localhost:7071/runtime/webhooks/durabletask/instances/abc123...

# Or use custom endpoint
curl http://localhost:7071/api/bookings/abc123...
```

**Expected Status Response:**
```json
{
  "instanceId": "abc123...",
  "runtimeStatus": "Completed",
  "createdTime": "2026-02-15T22:00:00Z",
  "lastUpdatedTime": "2026-02-15T22:00:05Z",
  "input": {
    "userId": "user123",
    "flightNumber": "AA100",
    "destination": "Paris"
  },
  "output": {
    "success": true,
    "message": "Booking completed successfully",
    "flightBookingId": "FL-ABC123",
    "hotelBookingId": "HT-XYZ789"
  }
}
```

### Test Scenario 2: SAGA Compensation (Failure)

```powershell
# Book to "ErrorCity" to trigger hotel failure
curl -X POST http://localhost:7071/api/bookings `
  -H "Content-Type: application/json" `
  -d '{
    "userId": "user456",
    "flightNumber": "AA200",
    "travelDate": "2026-06-20T10:00:00Z",
    "destination": "ErrorCity",
    "amount": 2000.00,
    "hotelId": "HOTEL-ERROR"
  }'
```

**Expected Logs:**
```
[INFO] Flight booked: FL-ABC123
[WARN] Hotel booking failed: No rooms available
[WARN] Executing compensation...
[INFO] Cancelling flight: FL-ABC123
[INFO] Releasing seat for user456
[INFO] Compensation completed successfully
```

**Status Check Shows:**
```json
{
  "success": false,
  "message": "Booking failed and was rolled back: No rooms available"
}
```

### Test Scenario 3: Concurrent Bookings (Entity Test)

```powershell
# Open multiple terminals and run simultaneously
# Terminal 1
curl -X POST http://localhost:7071/api/bookings -H "Content-Type: application/json" -d '{"userId":"user1","flightNumber":"AA300","travelDate":"2026-06-25T10:00:00Z","destination":"London","amount":1800,"hotelId":"HOTEL-LON"}'

# Terminal 2 (run immediately)
curl -X POST http://localhost:7071/api/bookings -H "Content-Type: application/json" -d '{"userId":"user2","flightNumber":"AA300","travelDate":"2026-06-25T10:00:00Z","destination":"London","amount":1800,"hotelId":"HOTEL-LON"}'

# Terminal 3 (run immediately)
curl -X POST http://localhost:7071/api/bookings -H "Content-Type: application/json" -d '{"userId":"user3","flightNumber":"AA300","travelDate":"2026-06-25T10:00:00Z","destination":"London","amount":1800,"hotelId":"HOTEL-LON"}'
```

**Expected Result:** All three bookings succeed - FlightEntity serializes seat reservations automatically, preventing race conditions.

### Test Scenario 4: Validation Errors

```powershell
# Missing required field
curl -X POST http://localhost:7071/api/bookings `
  -H "Content-Type: application/json" `
  -d '{
    "userId": "",
    "flightNumber": "AA100"
  }'
```

**Expected Response:** `400 Bad Request` with validation message

### Test Scenario 5: List All Bookings

```powershell
curl http://localhost:7071/api/bookings
```

**Expected Response:**
```json
{
  "count": 3,
  "bookings": [
    {
      "instanceId": "abc123...",
      "runtimeStatus": "Completed",
      "createdTime": "2026-02-15T22:00:00Z"
    },
    ...
  ]
}
```

### Using Postman

1. **Import Collection:**
   Create a new Postman collection with these requests:

   **Start Booking:**
   - Method: POST
   - URL: `http://localhost:7071/api/bookings`
   - Headers: `Content-Type: application/json`
   - Body (raw JSON):
   ```json
   {
     "userId": "{{$randomUUID}}",
     "flightNumber": "AA100",
     "travelDate": "2026-06-15T10:00:00Z",
     "destination": "Paris",
     "amount": 1500.00,
     "hotelId": "HOTEL-PARIS-01"
   }
   ```

   **Get Status:**
   - Method: GET
   - URL: `http://localhost:7071/api/bookings/:instanceId`
   - Set `instanceId` as path variable

2. **Save Response Variables:**
   In "Tests" tab of Start Booking:
   ```javascript
   pm.test("Status code is 202", function () {
       pm.response.to.have.status(202);
   });
   
   var jsonData = pm.response.json();
   pm.environment.set("instanceId", jsonData.id);
   ```

---

## Running Unit Tests

### Run All Tests

```powershell
# Navigate to test project
cd "e:\net\durable\TravelBookingDurableApp\tests\TravelBooking.Tests"

# Run all tests
dotnet test

# Expected output:
# Passed! - Failed: 0, Passed: 20, Skipped: 0
```

### Run Tests with Detailed Output

```powershell
# Verbose output
dotnet test --verbosity detailed

# Show individual test results
dotnet test --logger "console;verbosity=normal"
```

### Run Specific Test Class

```powershell
# Run only FlightEntity tests
dotnet test --filter "FullyQualifiedName~FlightEntityTests"

# Run only Model tests
dotnet test --filter "FullyQualifiedName~Models"
```

### Run Tests with Coverage

```powershell
# Install coverage tool
dotnet tool install --global dotnet-coverage

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Generate HTML report
reportgenerator -reports:TestResults/**/coverage.cobertura.xml -targetdir:coverage -reporttypes:Html
```

### Debug Individual Tests

#### VS Code:
1. Open test file
2. Click on "Debug Test" above test method
3. Breakpoints work normally

#### Visual Studio:
1. Right-click test method
2. Select "Debug Test"
3. Debugger attaches automatically

### Test Results Location

```
tests/TravelBooking.Tests/TestResults/
├── coverage.cobertura.xml
└── {guid}/
    └── coverage.cobertura.xml
```

---

## Troubleshooting

### Issue 1: "Storage emulator not running"

**Symptoms:**
```
Azure Storage Emulator is not running
```

**Solution:**
```powershell
# Check if Azurite is running
Get-Process azurite

# If not running, start it
azurite --silent --location C:\azurite
```

### Issue 2: Port 7071 Already in Use

**Symptoms:**
```
Unable to bind to http://localhost:7071
```

**Solution:**
```powershell
# Find process using port 7071
netstat -ano | findstr :7071

# Kill the process (replace PID)
taskkill /PID <PID> /F

# Or use different port
func start --port 7072
```

### Issue 3: Functions Not Loading

**Symptoms:**
```
No job functions found
```

**Solution:**
```powershell
# Clean and rebuild
cd src\TravelBooking.FunctionApp
dotnet clean
dotnet build

# Check for build errors
dotnet build --verbosity normal
```

### Issue 4: Orchestration Stuck in "Running"

**Symptoms:**
- Orchestration never completes
- No activity logs

**Solution:**
```powershell
# Check Azurite logs
# Verify storage connection in local.settings.json

# Terminate stuck instance
curl -X DELETE http://localhost:7071/api/bookings/{instanceId}

# Restart function app
```

### Issue 5: Entity State Not Persisting

**Symptoms:**
- Seat reservations lost
- Overbooking occurs

**Solution:**
1. Check Azurite is running
2. Verify connection string in `local.settings.json`
3. Check table storage has `TravelBookingHub...` tables

```powershell
# View entity state in Storage Explorer
# Tables → TravelBookingHub...Instances
```

### Issue 6: Tests Failing

**Symptoms:**
```
Test Failed: Expected true but was false
```

**Solution:**
```powershell
# Clean test artifacts
cd tests\TravelBooking.Tests
dotnet clean

# Rebuild and run
dotnet build
dotnet test

# Run specific failing test with debug
dotnet test --filter "ReserveSeat_AvailableSeats_ReturnsTrue"
```

### Issue 7: Application Insights Not Logging

**Symptoms:**
- No logs in console
- Missing telemetry

**Solution:**
1. Check `APPLICATIONINSIGHTS_CONNECTION_STRING` in `local.settings.json`
2. For local dev, leave empty (logs to console)
3. Verify `host.json` logging configuration

### Common Error Messages

| Error | Cause | Solution |
|-------|-------|----------|
| `TaskFailedException` | Activity failed after retries | Check activity logs for root cause |
| `FunctionInvocationException` | Function code threw exception | Debug with breakpoints |
| `JsonException` | Invalid request JSON | Validate JSON syntax |
| `ArgumentException` | Validation failed | Check BookingRequest.Validate() |
| `Storage throttling` | Too many operations | Reduce concurrent requests |

---

## Development Workflow

### Daily Development Cycle

```powershell
# 1. Morning: Pull latest changes
cd "e:\net\durable\TravelBookingDurableApp"
git pull

# 2. Start services
# Terminal 1: Azurite
azurite --silent --location C:\azurite

# Terminal 2: Function App
cd src\TravelBooking.FunctionApp
func start --port 7071

# 3. Make code changes

# 4. Hot reload (automatic in func start)
# Function app reloads on file save

# 5. Test changes
curl -X POST http://localhost:7071/api/bookings ...

# 6. Run tests before commit
cd ..\..\tests\TravelBooking.Tests
dotnet test

# 7. Commit changes
git add .
git commit -m "Description of changes"
git push
```

### Adding New Features

1. **Create feature slice:**
   ```
   Features/NewFeature/
   ├── Models/
   ├── Orchestrators/
   ├── Activities/
   └── Clients/
   ```

2. **Implement code with tests**
3. **Update documentation**
4. **Test locally**
5. **Commit and push**

### Performance Testing

```powershell
# Install Apache Bench
# For Windows: Download from https://www.apachelounge.com/download/

# Run load test
ab -n 1000 -c 10 -p booking.json -T application/json http://localhost:7071/api/bookings

# Where booking.json contains:
# {"userId":"loadtest","flightNumber":"AA999",...}
```

---

## Environment Variables

### local.settings.json (Development)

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

### Production Settings (Azure)

Configure in Azure Portal → Function App → Configuration:

```
AzureWebJobsStorage = <connection-string>
APPLICATIONINSIGHTS_CONNECTION_STRING = <app-insights-connection>
```

---

## Useful Commands Cheat Sheet

```powershell
# Build
dotnet build

# Run tests
dotnet test

# Start function app
func start --port 7071

# Start with specific host
func start --port 7071 --useHttps

# Clean build artifacts
dotnet clean

# Restore packages
dotnet restore

# View function metadata
func extensions list

# Install new package
dotnet add package PackageName

# Update packages
dotnet list package --outdated
dotnet add package PackageName --version x.y.z

# Check for vulnerabilities
dotnet list package --vulnerable
```

---

## IDE Configuration

### VS Code Settings

`.vscode/settings.json`:
```json
{
  "azureFunctions.deploySubpath": "src/TravelBooking.FunctionApp/bin/Release/net10.0/publish",
  "azureFunctions.projectLanguage": "C#",
  "azureFunctions.projectRuntime": "~4",
  "debug.internalConsoleOptions": "neverOpen",
  "azureFunctions.preDeployTask": "publish (functions)"
}
```

### Recommended VS Code Extensions

- Azure Functions
- C# Dev Kit
- REST Client
- Azure Storage Explorer
- GitLens

---

## Additional Resources

- **Official Docs**: [Azure Durable Functions](https://learn.microsoft.com/en-us/azure/azure-functions/durable/)
- **Samples**: [GitHub Samples](https://github.com/Azure/azure-functions-durable-extension/tree/main/samples)
- **Stack Overflow**: Tag `azure-durable-functions`
- **Discord**: Azure Functions Community

---

## Quick Reference

**Start Everything:**
```powershell
# Terminal 1
azurite --silent --location C:\azurite

# Terminal 2
cd "e:\net\durable\TravelBookingDurableApp\src\TravelBooking.FunctionApp"
func start --port 7071
```

**Test Success Case:**
```powershell
curl -X POST http://localhost:7071/api/bookings -H "Content-Type: application/json" -d '{"userId":"test1","flightNumber":"AA100","travelDate":"2026-06-15T10:00:00Z","destination":"Paris","amount":1500,"hotelId":"HOTEL-01"}'
```

**Test SAGA Compensation:**
```powershell
curl -X POST http://localhost:7071/api/bookings -H "Content-Type: application/json" -d '{"userId":"test2","flightNumber":"AA200","travelDate":"2026-06-20T10:00:00Z","destination":"ErrorCity","amount":2000,"hotelId":"HOTEL-ERROR"}'
```

**Run All Tests:**
```powershell
cd tests\TravelBooking.Tests
dotnet test
```

---

**Happy Coding! 🚀**

Last Updated: February 15, 2026  
Version: 1.0
