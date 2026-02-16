# 🐛 Debugging Guide - Azure Durable Functions in Cursor/VS Code

Complete guide for debugging the Travel Booking Durable Functions application locally in Cursor IDE and Visual Studio Code.

---

## 📋 Table of Contents

1. [Prerequisites](#prerequisites)
2. [Quick Start - Debugging in 3 Steps](#quick-start---debugging-in-3-steps)
3. [Cursor/VS Code Setup](#cursorvs-code-setup)
4. [Debugging Configurations](#debugging-configurations)
5. [Debugging Workflows](#debugging-workflows)
6. [Breakpoint Strategies](#breakpoint-strategies)
7. [Debugging Durable Functions Patterns](#debugging-durable-functions-patterns)
8. [Advanced Debugging Techniques](#advanced-debugging-techniques)
9. [Troubleshooting](#troubleshooting)
10. [Tips & Best Practices](#tips--best-practices)

---

## Prerequisites

### Required Tools

| Tool | Version | Status | Installation |
|------|---------|--------|--------------|
| **.NET SDK** | 10.0 | ✅ Required | [Download](https://dotnet.microsoft.com/download/dotnet/10.0) |
| **Azure Functions Core Tools** | 4.x | ✅ Required | `npm install -g azure-functions-core-tools@4` |
| **Azurite** | Latest | ✅ Required | `npm install -g azurite` |
| **Cursor IDE** or **VS Code** | Latest | ✅ Required | [Cursor](https://cursor.sh/) \| [VS Code](https://code.visualstudio.com/) |
| **C# Extension** | Latest | ⚠️ Recommended | [ms-dotnettools.csharp](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csharp) |
| **Azure Functions Extension** | Latest | ⚠️ Recommended | [ms-azuretools.vscode-azurefunctions](https://marketplace.visualstudio.com/items?itemName=ms-azuretools.vscode-azurefunctions) |

### Verify Installation

```powershell
# Check all tools
dotnet --version          # Should show 10.0.x
func --version            # Should show 4.x
azurite --version         # Should show 3.x
node --version            # Should show 18.x+
npm --version             # Should show 9.x+
```

---

## Quick Start - Debugging in 3 Steps

### Step 1: Install Required VS Code Extensions

Open Cursor/VS Code and install these extensions:

```powershell
# From Cursor/VS Code Command Palette (Ctrl+Shift+P):
# Type: "Extensions: Install Extensions"

# Install:
# 1. C# (ms-dotnettools.csharp)
# 2. Azure Functions (ms-azuretools.vscode-azurefunctions)
```

**Or using the command line:**

```powershell
# For VS Code
code --install-extension ms-dotnettools.csharp
code --install-extension ms-azuretools.vscode-azurefunctions

# For Cursor
cursor --install-extension ms-dotnettools.csharp
cursor --install-extension ms-azuretools.vscode-azurefunctions
```

### Step 2: Start Azurite

**Terminal 1 (PowerShell):**

```powershell
azurite --silent --location C:\azurite

# Leave this terminal running
```

**What you should see:**
```
Azurite Blob service is starting at http://127.0.0.1:10000
Azurite Queue service is starting at http://127.0.0.1:10001
Azurite Table service is starting at http://127.0.0.1:10002
```

### Step 3: Start Debugging

**Option A: Press F5 (Recommended)**

1. Open the project in Cursor: `File` → `Open Folder` → Select `e:\net\durable`
2. Press **F5**
3. Select configuration: **"Attach to .NET Functions"**
4. Wait for the debugger to attach

**Option B: Manual Start + Attach**

**Terminal 2 (PowerShell):**

```powershell
cd "e:\net\durable\TravelBookingDurableApp\src\TravelBooking.FunctionApp"
func start --port 7071
```

Then in Cursor:
1. Press **F5**
2. Select **"Attach to .NET Functions"**
3. Choose the `func` process from the list

---

## Cursor/VS Code Setup

### Project Structure for Debugging

```
e:\net\durable\
├── .vscode/                    # VS Code/Cursor configuration
│   ├── launch.json            # Debug configurations ✅
│   ├── tasks.json             # Build tasks ✅
│   ├── settings.json          # Workspace settings ✅
│   └── extensions.json        # Recommended extensions ✅
└── TravelBookingDurableApp/
    └── src/
        └── TravelBooking.FunctionApp/
            ├── Features/
            ├── host.json
            └── local.settings.json
```

### Configuration Files

#### `.vscode/launch.json` (Already Updated ✅)

This file contains **3 debug configurations**:

1. **Attach to .NET Functions** - Attach to running process
2. **Debug Azure Functions (F5)** - Launch with debugger
3. **Launch Functions (Manual Build)** - Build + Launch

#### `.vscode/tasks.json` (Already Updated ✅)

Pre-configured tasks:
- `clean (functions)` - Clean build artifacts
- `build (functions)` - Build the project
- `publish (functions)` - Publish for deployment
- `func: host start` - Start Azure Functions host

#### `.vscode/settings.json`

Recommended workspace settings:

```json
{
    "azureFunctions.deploySubpath": "TravelBookingDurableApp/src/TravelBooking.FunctionApp",
    "azureFunctions.projectLanguage": "C#",
    "azureFunctions.projectRuntime": "~4",
    "debug.internalConsoleOptions": "neverOpen",
    "azureFunctions.preDeployTask": "publish (functions)"
}
```

---

## Debugging Configurations

### Configuration 1: Attach to .NET Functions (Recommended)

**When to Use:** Best for debugging an already running Function App.

**How it Works:**
1. Start the Function App manually (`func start`)
2. Press **F5** in Cursor
3. Select **"Attach to .NET Functions"**
4. Debugger attaches to the running process

**Advantages:**
- Fast iteration
- See console output in separate terminal
- Full control over function startup
- Works with hot reload

**Steps:**

```powershell
# Terminal 1: Start Azurite
azurite --silent --location C:\azurite

# Terminal 2: Start Function App
cd "e:\net\durable\TravelBookingDurableApp\src\TravelBooking.FunctionApp"
func start --port 7071

# In Cursor: Press F5 → Select "Attach to .NET Functions"
```

### Configuration 2: Debug Azure Functions (F5)

**When to Use:** One-click debugging from Cursor.

**How it Works:**
- Automatically builds the project
- Starts the Function App
- Attaches the debugger

**Advantages:**
- Single keypress (F5)
- Integrated experience
- Automatic build

**Note:** Requires the `func: host start` task to be configured correctly.

### Configuration 3: Launch Functions (Manual Build)

**When to Use:** When you need explicit control over the build process.

**How it Works:**
1. Runs the `build (functions)` task
2. Launches the Function App
3. Opens in integrated terminal

**Steps:**
1. Press **F5**
2. Select **"Launch Functions (Manual Build)"**
3. Debug console appears

---

## Debugging Workflows

### Workflow 1: Full Debugging Session (Recommended)

**Use Case:** Debugging the entire SAGA orchestration with breakpoints.

**Steps:**

1. **Start Azurite:**
   ```powershell
   azurite --silent --location C:\azurite
   ```

2. **Set Breakpoints:**
   - `BookingHttpClient.cs` → Line 36 (StartBooking entry point)
   - `BookTripOrchestrator.cs` → Line 45 (Start of orchestration)
   - `BookFlightActivity.cs` → Line 24 (Flight booking)
   - `BookHotelActivity.cs` → Line 24 (Hotel booking)
   - `FlightEntity.cs` → Line 34 (ReserveSeat)

3. **Start Function App:**
   ```powershell
   cd "e:\net\durable\TravelBookingDurableApp\src\TravelBooking.FunctionApp"
   func start --port 7071
   ```

4. **Attach Debugger:**
   - Press **F5** in Cursor
   - Select **"Attach to .NET Functions"**

5. **Send Test Request:**
   ```powershell
   curl -X POST http://localhost:7071/api/bookings `
     -H "Content-Type: application/json" `
     -d '{
       "userId": "user123",
       "flightNumber": "AA100",
       "travelDate": "2026-06-15T10:00:00Z",
       "destination": "Paris",
       "amount": 1500.00,
       "hotelId": "HOTEL-01"
     }'
   ```

6. **Step Through Code:**
   - Hit breakpoint at `StartBooking`
   - Press **F10** (Step Over) or **F11** (Step Into)
   - Inspect variables in the **Variables** pane
   - Watch orchestration flow

7. **Inspect Orchestration State:**
   - Check `context.InstanceId`
   - Watch `request` object properties
   - Monitor activity results

### Workflow 2: Debugging Failed Orchestrations

**Use Case:** Testing SAGA compensation logic.

**Steps:**

1. Set breakpoints in compensation logic:
   - `BookTripOrchestrator.cs` → Line 108 (catch block)
   - `CancelFlightActivity.cs` → Line 24

2. Send request to **ErrorCity** (triggers failure):
   ```powershell
   curl -X POST http://localhost:7071/api/bookings `
     -H "Content-Type: application/json" `
     -d '{
       "userId": "user456",
       "flightNumber": "AA200",
       "travelDate": "2026-07-20T14:00:00Z",
       "destination": "ErrorCity",
       "amount": 2000.00,
       "hotelId": "HOTEL-02"
     }'
   ```

3. Step through compensation:
   - Watch `TaskFailedException` being caught
   - Monitor `CancelFlightActivity` execution
   - Verify `ReleaseSeat` entity call

### Workflow 3: Debugging Durable Entities

**Use Case:** Testing concurrency control in FlightEntity.

**Steps:**

1. Set breakpoints in `FlightEntity.cs`:
   - Line 34 (ReserveSeat method)
   - Line 52 (ReleaseSeat method)

2. Send **multiple concurrent requests** (same flight):
   ```powershell
   # Terminal 3, 4, 5 (run simultaneously):
   curl -X POST http://localhost:7071/api/bookings -H "Content-Type: application/json" -d '{"userId":"user1","flightNumber":"AA100","travelDate":"2026-06-15T10:00:00Z","destination":"Paris","amount":1500,"hotelId":"HOTEL-01"}'
   
   curl -X POST http://localhost:7071/api/bookings -H "Content-Type: application/json" -d '{"userId":"user2","flightNumber":"AA100","travelDate":"2026-06-15T10:00:00Z","destination":"Paris","amount":1500,"hotelId":"HOTEL-01"}'
   
   curl -X POST http://localhost:7071/api/bookings -H "Content-Type: application/json" -d '{"userId":"user3","flightNumber":"AA100","travelDate":"2026-06-15T10:00:00Z","destination":"Paris","amount":1500,"hotelId":"HOTEL-01"}'
   ```

3. Observe serialized execution:
   - First request enters `ReserveSeat`
   - Other requests queue
   - Entity processes one at a time

---

## Breakpoint Strategies

### Strategic Breakpoint Locations

#### 1. **HTTP Trigger Entry Points**

```csharp
// BookingHttpClient.cs
[Function("StartBooking")]
public async Task<HttpResponseData> StartBooking(...) // ← BREAKPOINT HERE
{
    // Entry point for all bookings
```

**Why:** Catch every incoming request before orchestration starts.

#### 2. **Orchestrator Entry & Decision Points**

```csharp
// BookTripOrchestrator.cs
[Function("RunBookTripOrchestration")]
public async Task<BookingResult> RunOrchestrator(
    [OrchestrationTrigger] TaskOrchestrationContext context) // ← BREAKPOINT HERE
{
    // Orchestration start
    
    try
    {
        // Set breakpoint before each activity call
        var seatReserved = await context.Entities.CallEntityAsync<bool>(
            entityId, "ReserveSeat", request.UserId); // ← BREAKPOINT HERE
```

**Why:** Monitor orchestration flow and activity transitions.

#### 3. **Activity Functions**

```csharp
// BookFlightActivity.cs
[Function("BookFlightActivity")]
public async Task<string> Run(
    [ActivityTrigger] BookingRequest request) // ← BREAKPOINT HERE
{
    // External API simulation
```

**Why:** Verify activity input/output and simulate API failures.

#### 4. **Durable Entity Operations**

```csharp
// FlightEntity.cs
public async Task ReserveSeat(string userId) // ← BREAKPOINT HERE
{
    // Concurrency control logic
```

**Why:** Debug state management and race conditions.

#### 5. **Error Handling & Compensation**

```csharp
// BookTripOrchestrator.cs
catch (TaskFailedException ex) // ← BREAKPOINT HERE
{
    logger.LogError(ex, "Booking orchestration failed...");
    // Compensation logic
```

**Why:** Verify SAGA rollback and cleanup operations.

### Conditional Breakpoints

**Use Case:** Break only for specific users or flights.

**How to Set:**

1. Right-click breakpoint → **Edit Breakpoint**
2. Add condition:
   ```csharp
   request.UserId == "user123"
   request.FlightNumber == "AA100"
   request.Destination.Contains("Error")
   ```

**Example:**
```csharp
// Break only when destination is ErrorCity
// Condition: request.Destination == "ErrorCity"
var hotelBookingId = await context.CallActivityAsync<string>(
    "BookHotelActivity", request);
```

### Logpoint (Non-Breaking Debugging)

**Use Case:** Log values without stopping execution.

**How to Set:**

1. Right-click on line → **Add Logpoint**
2. Enter message:
   ```
   User {request.UserId} booking flight {request.FlightNumber}
   ```

**Appears in Debug Console without breaking.**

---

## Debugging Durable Functions Patterns

### Pattern 1: Debugging Orchestrator Replay

**⚠️ CRITICAL:** Orchestrators replay from history.

**What This Means:**
- Breakpoints may hit **multiple times** for the same orchestration
- Each activity call triggers a replay
- Logging must be replay-safe

**How to Debug:**

1. **Watch for Replay:**
   ```csharp
   // BookTripOrchestrator.cs
   if (!context.IsReplaying) // ← Add this check
   {
       logger.LogInformation("Orchestration starting (not replay)");
   }
   ```

2. **Use Conditional Breakpoints:**
   ```csharp
   // Break only on non-replay execution
   // Condition: !context.IsReplaying
   ```

3. **Inspect InstanceId:**
   - Same `InstanceId` = same orchestration (replaying)
   - Different `InstanceId` = new orchestration

### Pattern 2: Debugging SAGA Compensation

**Key Points:**
- Compensation runs in `catch` block
- Multiple activities may need rollback
- Order matters (reverse of execution)

**Debug Steps:**

```csharp
catch (TaskFailedException ex)
{
    // BREAKPOINT 1: Start of compensation
    logger.LogError(ex, "Booking orchestration failed...");
    
    var compensationTasks = new List<Task>();
    
    if (flightBookingId != null)
    {
        // BREAKPOINT 2: Flight cancellation
        compensationTasks.Add(context.CallActivityAsync(
            "CancelFlightActivity", flightBookingId));
    }
    
    if (seatReserved)
    {
        // BREAKPOINT 3: Seat release
        var entityId = new EntityInstanceId(nameof(FlightEntity), request.FlightNumber);
        compensationTasks.Add(context.Entities.CallEntityAsync(
            entityId, "ReleaseSeat", request.UserId));
    }
    
    // BREAKPOINT 4: Wait for all compensation
    await Task.WhenAll(compensationTasks);
    
    // BREAKPOINT 5: Compensation complete
    return BookingResult.CreateCompensated(ex.Message);
}
```

### Pattern 3: Debugging Durable Entities (Actor Pattern)

**Key Concepts:**
- Entities process operations **one at a time** (serialized)
- Concurrent requests queue automatically
- State persists between operations

**Debug Flow:**

```csharp
[JsonObjectState]
public class FlightEntity : IFlightEntity
{
    public FlightState State { get; set; } = new();
    
    // BREAKPOINT 1: Entity operation entry
    public async Task ReserveSeat(string userId)
    {
        // BREAKPOINT 2: Check current state
        if (!State.HasAvailableSeats())
        {
            throw new InvalidOperationException(
                $"No available seats on flight. Booked: {State.BookedPassengers.Count}/{State.TotalSeats}");
        }
        
        // BREAKPOINT 3: Check duplicate booking
        if (State.IsUserBooked(userId))
        {
            throw new InvalidOperationException($"User {userId} already has a seat reserved");
        }
        
        // BREAKPOINT 4: Modify state
        State.BookedPassengers.Add(userId);
        
        // BREAKPOINT 5: Operation complete
    }
}
```

**Watch Variables:**
- `State.TotalSeats`
- `State.BookedPassengers.Count`
- `State.AvailableSeats`

---

## Advanced Debugging Techniques

### Technique 1: Debugging with Azure Storage Explorer

**Use Case:** Inspect orchestration state in storage.

**Steps:**

1. **Install Azure Storage Explorer:** [Download](https://azure.microsoft.com/en-us/products/storage/storage-explorer/)

2. **Connect to Azurite:**
   - Open Storage Explorer
   - Connect to **Local Emulator**
   - Use connection string:
     ```
     UseDevelopmentStorage=true
     ```

3. **Inspect Tables:**
   - **DurableTask-TravelBookingHub-Instances** - Orchestration instances
   - **DurableTask-TravelBookingHub-History** - Execution history
   - **FlightEntity@AA100** - Entity state for flight AA100

4. **What to Look For:**
   - Instance status (Running, Completed, Failed)
   - Input/output JSON
   - Entity state snapshots

### Technique 2: Debug Console Commands

**Use in Debug Console (while debugging):**

```csharp
// Inspect variables
request
request.UserId
context.InstanceId

// Evaluate expressions
request.Amount > 1000
context.IsReplaying

// Call methods
request.Validate()
State.HasAvailableSeats()
```

### Technique 3: Hot Reload Debugging

**Azure Functions Core Tools supports hot reload for isolated worker process.**

**How to Enable:**

```powershell
# Start with watch mode
cd "e:\net\durable\TravelBookingDurableApp\src\TravelBooking.FunctionApp"
func start --port 7071 --dotnet-isolated-debug

# Keep debugger attached
# Edit code → Save → Automatic reload (no restart)
```

**Limitations:**
- Doesn't work for host.json changes
- Orchestrator changes may require restart (due to replay)

### Technique 4: Multi-Target Debugging

**Use Case:** Debug both Function App and unit tests simultaneously.

**Steps:**

1. **Terminal 1:** Start Function App with debugger
2. **Terminal 2:** Run unit tests with debugger
   ```powershell
   cd tests\TravelBooking.Tests
   dotnet test --no-build
   ```
3. Set breakpoints in both projects
4. Attach debugger to both processes

---

## Troubleshooting

### Issue 1: "Failed to attach to process"

**Symptoms:**
```
Could not attach to process. The debugger cannot attach to the process.
```

**Solutions:**

1. **Check if Function App is running:**
   ```powershell
   Get-Process | Where-Object {$_.ProcessName -like "*func*"}
   ```

2. **Restart Function App:**
   ```powershell
   # Stop (Ctrl+C in func terminal)
   # Start again
   func start --port 7071
   ```

3. **Check port 7071:**
   ```powershell
   netstat -ano | findstr :7071
   ```

### Issue 2: Breakpoints Not Hit (Grayed Out)

**Symptoms:** Breakpoint has hollow circle (not filled).

**Causes & Solutions:**

1. **Build out of sync:**
   ```powershell
   dotnet clean
   dotnet build
   # Restart debugging
   ```

2. **Wrong PDB path:**
   - Check `launch.json` → `program` path matches build output
   - Verify: `bin/Debug/net10.0/TravelBooking.FunctionApp.dll`

3. **Optimized build:**
   ```xml
   <!-- In .csproj, ensure Debug configuration: -->
   <PropertyGroup Condition="'$(Configuration)' == 'Debug'">
       <DebugType>full</DebugType>
       <Optimize>false</Optimize>
   </PropertyGroup>
   ```

### Issue 3: Orchestrator Breakpoint Hits Multiple Times

**Symptoms:** Same breakpoint hits repeatedly for one request.

**Cause:** **Orchestrator replay** (this is normal behavior).

**Solution:** Use conditional breakpoint:
```csharp
// Condition: !context.IsReplaying
```

### Issue 4: "Azurite is not running"

**Symptoms:**
```
Microsoft.Azure.WebJobs.Host: Error indexing method 'StartBooking'.
Microsoft.WindowsAzure.Storage: No such host is known.
```

**Solution:**

```powershell
# Check if Azurite is running
Get-Process azurite

# If not, start it
azurite --silent --location C:\azurite
```

### Issue 5: Function App Port Conflict

**Symptoms:**
```
Port 7071 is unavailable. Close the process using that port, or specify another port using --port [-p].
Failed to start Function App. Port 7071 is already in use.
```

**Quick Solution - Use the cleanup script:**

```powershell
# Run automated port cleanup
cd "e:\net\durable\TravelBookingDurableApp"
.\kill-port-7071.ps1

# Then start debugging again
```

**Manual Solution:**

```powershell
# Find process using port 7071
netstat -ano | findstr :7071

# Identify the process
Get-Process -Id <PID> | Format-Table Id, ProcessName, Path

# Kill the process (replace <PID>)
taskkill /PID <PID> /F

# Or stop gracefully
Stop-Process -Id <PID> -Force

# Alternative: Use different port
func start --port 7072
```

**PowerShell One-Liner:**

```powershell
# Kill all func.exe processes using port 7071
Get-NetTCPConnection -LocalPort 7071 -ErrorAction SilentlyContinue | ForEach-Object { Stop-Process -Id $_.OwningProcess -Force }
```

---

## Tips & Best Practices

### 1. Use Replay-Safe Logging

**❌ Don't:**
```csharp
// Logs every replay (clutters output)
logger.LogInformation($"Processing user {request.UserId}");
```

**✅ Do:**
```csharp
// Logs only once
if (!context.IsReplaying)
{
    logger.LogInformation($"Processing user {request.UserId}");
}
```

### 2. Use Data Breakpoints for State Changes

**How:** Right-click variable → **Break When Value Changes**

**Use Case:** Track when `State.BookedPassengers` changes in `FlightEntity`.

### 3. Debug with Minimal Payload First

**Start Simple:**
```json
{
  "userId": "test1",
  "flightNumber": "AA100",
  "travelDate": "2026-06-15T10:00:00Z",
  "destination": "Paris",
  "amount": 1500.00,
  "hotelId": "HOTEL-01"
}
```

**Then Add Complexity:**
- Multiple concurrent requests
- Invalid data
- Error scenarios (ErrorCity)

### 4. Use Watch Window

**Add to Watch (Ctrl+Shift+W):**
```csharp
context.InstanceId
request.UserId
State.AvailableSeats
flightBookingId
```

**Watch updates in real-time as you step through code.**

### 5. Enable Exception Settings

**Break on All Exceptions:**

1. Open **Exception Settings** (Ctrl+Alt+E)
2. Check **Common Language Runtime Exceptions**
3. Now debugger breaks on **any** exception (even handled)

**Use Case:** Find hidden errors in try-catch blocks.

### 6. Use Step Filters

**Skip over framework code:**

1. **Settings** → **Debug** → **Step Filters**
2. Enable **Step Over Properties and Operators**
3. Enable **Step Over Framework Code**

**Result:** F11 (Step Into) skips .NET internals.

### 7. Create Debug Profiles

**For different scenarios:**

```json
// .vscode/launch.json
{
    "configurations": [
        {
            "name": "Debug - Success Path",
            "request": "attach",
            "processId": "${command:azureFunctions.pickProcess}",
            "env": {
                "TEST_SCENARIO": "success"
            }
        },
        {
            "name": "Debug - Error Path",
            "request": "attach",
            "processId": "${command:azureFunctions.pickProcess}",
            "env": {
                "TEST_SCENARIO": "error"
            }
        }
    ]
}
```

### 8. Use Task Output for Build Errors

**View → Terminal → Task Output**

Shows:
- Build errors
- Compilation warnings
- Task execution logs

### 9. Debug Multiple Instances

**Use different ports:**

```powershell
# Terminal 1: Instance A
cd src\TravelBooking.FunctionApp
func start --port 7071

# Terminal 2: Instance B
func start --port 7072
```

**Attach debugger to both processes.**

### 10. Keyboard Shortcuts

| Action | Windows | macOS |
|--------|---------|-------|
| **Start Debugging** | F5 | F5 |
| **Step Over** | F10 | F10 |
| **Step Into** | F11 | F11 |
| **Step Out** | Shift+F11 | Shift+F11 |
| **Continue** | F5 | F5 |
| **Stop Debugging** | Shift+F5 | Shift+F5 |
| **Restart** | Ctrl+Shift+F5 | Cmd+Shift+F5 |
| **Toggle Breakpoint** | F9 | F9 |
| **Debug Console** | Ctrl+Shift+Y | Cmd+Shift+Y |
| **Watch** | Ctrl+Shift+W | Cmd+Shift+W |

---

## 🚀 Quick Reference Card

### Start Debugging (3 Commands)

```powershell
# Terminal 1: Azurite
azurite --silent --location C:\azurite

# Terminal 2: Function App
cd "e:\net\durable\TravelBookingDurableApp\src\TravelBooking.FunctionApp"
func start --port 7071

# Cursor: Press F5 → Select "Attach to .NET Functions"
```

### Send Test Request

```powershell
# Success case
curl -X POST http://localhost:7071/api/bookings -H "Content-Type: application/json" -d '{"userId":"test1","flightNumber":"AA100","travelDate":"2026-06-15T10:00:00Z","destination":"Paris","amount":1500,"hotelId":"HOTEL-01"}'

# Error case (triggers compensation)
curl -X POST http://localhost:7071/api/bookings -H "Content-Type: application/json" -d '{"userId":"test2","flightNumber":"AA200","travelDate":"2026-07-20T14:00:00Z","destination":"ErrorCity","amount":2000,"hotelId":"HOTEL-02"}'
```

### Essential Breakpoint Locations

1. `BookingHttpClient.cs:36` - Entry point
2. `BookTripOrchestrator.cs:45` - Orchestration start
3. `BookTripOrchestrator.cs:108` - Error handling
4. `FlightEntity.cs:34` - Entity ReserveSeat
5. `BookFlightActivity.cs:24` - Flight booking

### Check Status

```powershell
# Get orchestration status
curl http://localhost:7071/api/bookings

# Get specific booking
curl http://localhost:7071/api/bookings/{instanceId}
```

---

## 📚 Additional Resources

- [Azure Functions Debugging Documentation](https://learn.microsoft.com/en-us/azure/azure-functions/functions-develop-vs-code?tabs=isolated-process%2Ccsharp&pivots=programming-language-csharp)
- [Durable Functions Debugging Guide](https://learn.microsoft.com/en-us/azure/azure-functions/durable/durable-functions-diagnostics)
- [VS Code Debugging](https://code.visualstudio.com/docs/editor/debugging)
- [C# Debugging in VS Code](https://code.visualstudio.com/docs/csharp/debugging)

---

## ✅ Debugging Checklist

Before starting a debugging session:

- [ ] Azurite is running (`azurite --silent --location C:\azurite`)
- [ ] Project is built (`dotnet build`)
- [ ] Function App is running (`func start --port 7071`)
- [ ] C# extension is installed in Cursor/VS Code
- [ ] Azure Functions extension is installed
- [ ] Breakpoints are set at key locations
- [ ] Watch window has relevant variables
- [ ] Debug Console is visible (Ctrl+Shift+Y)

**Ready to debug!** Press **F5** and select **"Attach to .NET Functions"**.

---

**Happy Debugging! 🐛🔍**

For more information, see:
- [RUNNING_AND_DEBUGGING.md](./RUNNING_AND_DEBUGGING.md) - General running guide
- [LOCAL_SETUP.md](./LOCAL_SETUP.md) - Initial setup
- [README.md](../README.md) - Project overview
