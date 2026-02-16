# 🖥️ Local Machine Setup - Step by Step Guide

Complete instructions for running the Travel Booking Durable Functions project on your local Windows machine.

---

## ⚡ Quick Setup (Copy & Paste)

If you already have all prerequisites installed, run these commands:

```powershell
# 1. Navigate to project
cd "e:\net\durable\TravelBookingDurableApp"

# 2. Restore dependencies
dotnet restore

# 3. Build project
dotnet build

# 4. Start Azurite (Terminal 1)
azurite --silent --location C:\azurite

# 5. Start Function App (Terminal 2)
cd src\TravelBooking.FunctionApp
func start --port 7071

# 6. Test (Terminal 3)
curl -X POST http://localhost:7071/api/bookings -H "Content-Type: application/json" -d '{"userId":"test1","flightNumber":"AA100","travelDate":"2026-06-15T10:00:00Z","destination":"Paris","amount":1500.00,"hotelId":"HOTEL-01"}'
```

**Done!** Your application is running at `http://localhost:7071`

---

## 📋 Prerequisites Installation

### Step 1: Install .NET 10 SDK

**Check if installed:**
```powershell
dotnet --version
# Should show: 10.0.x
```

**If not installed:**
1. Download from: https://dotnet.microsoft.com/download/dotnet/10.0
2. Run installer
3. Restart PowerShell
4. Verify: `dotnet --version`

---

### Step 2: Install Node.js (Required for npm)

**Check if installed:**
```powershell
node --version
# Should show: 18.x or higher
```

**If not installed:**
1. Download from: https://nodejs.org/ (LTS version)
2. Run installer
3. Restart PowerShell
4. Verify: `node --version`

---

### Step 3: Install Azure Functions Core Tools

```powershell
# Install globally via npm
npm install -g azure-functions-core-tools@4 --unsafe-perm true

# Wait for installation to complete (may take 2-3 minutes)

# Verify installation
func --version
# Should show: 4.x.x
```

**Troubleshooting:**
- If `npm` command not found → Restart PowerShell after Node.js installation
- If installation fails → Run PowerShell as Administrator

---

### Step 4: Install Azurite (Storage Emulator)

```powershell
# Install globally
npm install -g azurite

# Verify installation
azurite --version
# Should show version number
```

---

## 🏗️ Project Setup

### Step 1: Navigate to Project Directory

```powershell
cd "e:\net\durable\TravelBookingDurableApp"

# Verify you're in the correct directory
Get-Location
# Should show: E:\net\durable\TravelBookingDurableApp
```

---

### Step 2: Restore .NET Dependencies

```powershell
# Restore all project dependencies
dotnet restore

# Expected output:
# "Restore succeeded."
```

**What this does:**
- Downloads all NuGet packages
- Resolves dependencies
- Prepares project for building

---

### Step 3: Build the Project

```powershell
# Build the solution
dotnet build

# Expected output:
# "Build succeeded."
# "0 Warning(s)"
# "0 Error(s)"
```

**If build fails:**
```powershell
# Clean and rebuild
dotnet clean
dotnet build
```

---

### Step 4: Run Unit Tests (Optional but Recommended)

```powershell
# Navigate to test project
cd tests\TravelBooking.Tests

# Run tests
dotnet test

# Expected output:
# "Passed! - Failed: 0, Passed: 20, Skipped: 0"

# Return to root
cd ..\..
```

---

## ▶️ Running the Application

### Step 1: Start Azurite (Storage Emulator)

Open **Terminal 1** (PowerShell):

```powershell
# Start Azurite (folder already created at C:\azurite)
azurite --silent --location C:\azurite

# LEAVE THIS TERMINAL OPEN
```

**Success Indicators:**
- Terminal stays running (no error messages)
- No output if `--silent` flag used

**Troubleshooting:**
- If port 10000-10002 are in use, close conflicting applications
- If permission error, run PowerShell as Administrator

---

### Step 2: Start Azure Functions

Open **Terminal 2** (PowerShell):

```powershell
# Navigate to function app directory
cd "e:\net\durable\TravelBookingDurableApp\src\TravelBooking.FunctionApp"

# Start the function host
func start --port 7071

# Wait for startup (15-20 seconds first time)
```

**Success Indicators:**

You should see these messages:

```
✅ "Azure Functions Core Tools"
✅ "Core Tools Version: 4.x.x"
✅ "Function Runtime Version: 4.x.x"
✅ "10 functions found"
✅ "10 functions loaded"
✅ "Host started (XXXms)"
✅ "Job host started"

Functions:
  BookFlightActivity: activityTrigger
  BookHotelActivity: activityTrigger
  CancelFlightActivity: activityTrigger
  CancelBooking: [DELETE] http://localhost:7071/api/bookings/{instanceId}
  FlightEntity: entityTrigger
  GetBookingStatus: [GET] http://localhost:7071/api/bookings/{instanceId}
  ListBookings: [GET] http://localhost:7071/api/bookings
  ProcessPaymentActivity: activityTrigger
  RunBookTripOrchestration: orchestrationTrigger
  StartBooking: [POST] http://localhost:7071/api/bookings
```

**Troubleshooting:**
- **Port 7071 in use:** Use `func start --port 7072` instead
- **Build errors:** Run `dotnet clean` then `dotnet build`
- **Storage errors:** Ensure Azurite is running (Terminal 1)

---

## 🧪 Testing the Application

### Test 1: Successful Booking

Open **Terminal 3** (PowerShell):

```powershell
# Make a successful booking request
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
  "id": "abc123-...",
  "statusQueryGetUri": "http://localhost:7071/runtime/webhooks/durabletask/instances/abc123...",
  "sendEventPostUri": "...",
  "terminatePostUri": "...",
  "purgeHistoryDeleteUri": "..."
}
```

**Check Status:**
```powershell
# Copy the instanceId from the response above, then:
curl http://localhost:7071/api/bookings/YOUR-INSTANCE-ID

# Or use the statusQueryGetUri directly
curl http://localhost:7071/runtime/webhooks/durabletask/instances/YOUR-INSTANCE-ID
```

**Logs in Terminal 2 (Function App):**
```
[INFO] Received new booking request
[INFO] Started booking orchestration. Instance ID: abc123...
[INFO] Starting booking orchestration for user user123...
[INFO] Seat reserved successfully on flight AA100
[INFO] Flight booking created: FL-ABC12345
[INFO] Hotel booking created: HT-XYZ67890
[INFO] Payment processed successfully
```

---

### Test 2: SAGA Compensation (Trigger Rollback)

```powershell
# Send booking to "ErrorCity" to trigger hotel failure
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

**Expected Logs (Showing Compensation):**
```
[INFO] Started booking orchestration...
[INFO] Seat reserved successfully on flight AA200
[INFO] Flight booking created: FL-ABC12345
[WARN] Simulating hotel booking failure for ErrorCity
[ERROR] Booking orchestration failed. Executing compensation...
[WARN] Cancelling flight booking: FL-ABC12345
[INFO] Cancelling flight booking FL-ABC12345
[WARN] Releasing seat for user user456 on flight AA200
[INFO] Compensation completed successfully
```

**Verify Status:**
```powershell
curl http://localhost:7071/api/bookings/YOUR-INSTANCE-ID

# Response shows:
# "success": false
# "message": "Booking failed and was rolled back..."
```

---

### Test 3: List All Bookings

```powershell
# Get all orchestration instances
curl http://localhost:7071/api/bookings

# Response:
# {
#   "count": 2,
#   "bookings": [ ... ]
# }
```

---

### Test 4: Invalid Request (Validation)

```powershell
# Send request with invalid data (empty userId)
curl -X POST http://localhost:7071/api/bookings `
  -H "Content-Type: application/json" `
  -d '{
    "userId": "",
    "flightNumber": "AA100",
    "travelDate": "2026-06-15T10:00:00Z",
    "destination": "Paris",
    "amount": 1500.00,
    "hotelId": "HOTEL-01"
  }'

# Expected: 400 Bad Request
# "UserId is required"
```

---

## 🛑 Stopping the Application

### Graceful Shutdown

**Terminal 2 (Function App):**
```
Press Ctrl+C
Wait for "Host stopped" message
```

**Terminal 1 (Azurite):**
```
Press Ctrl+C
```

### Force Stop (If Needed)

```powershell
# Find and kill func.exe process
Get-Process func | Stop-Process -Force

# Find and kill azurite process
Get-Process node | Where-Object {$_.CommandLine -like "*azurite*"} | Stop-Process -Force
```

---

## 🔄 Restarting After Changes

### If You Modified Code

```powershell
# Terminal 2 (Function App terminal)
# Press Ctrl+C to stop

# Rebuild
dotnet build

# Restart
func start --port 7071

# Hot reload is automatic in most cases
```

### If You Modified Configuration (host.json, local.settings.json)

```powershell
# Must restart function app
# Terminal 2: Ctrl+C then func start
```

---

## 🎯 Verifying Everything Works

### Checklist

Run these commands to verify your setup:

```powershell
# ✅ Check .NET SDK
dotnet --version
# Expected: 10.0.x

# ✅ Check Azure Functions Core Tools
func --version
# Expected: 4.x.x

# ✅ Check Node.js
node --version
# Expected: 18.x or higher

# ✅ Check npm
npm --version
# Expected: 9.x or higher

# ✅ Check Azurite
azurite --version
# Expected: Version info

# ✅ Test project builds
cd "e:\net\durable\TravelBookingDurableApp"
dotnet build
# Expected: "Build succeeded."

# ✅ Test unit tests pass
cd tests\TravelBooking.Tests
dotnet test
# Expected: "Passed! - 20 tests"
```

---

## 📱 Alternative Testing Methods

### Using Postman

1. **Open Postman**

2. **Create New Request:**
   - Method: `POST`
   - URL: `http://localhost:7071/api/bookings`
   - Headers: 
     - Key: `Content-Type`
     - Value: `application/json`
   - Body (raw JSON):
   ```json
   {
     "userId": "user123",
     "flightNumber": "AA100",
     "travelDate": "2026-06-15T10:00:00Z",
     "destination": "Paris",
     "amount": 1500.00,
     "hotelId": "HOTEL-PARIS-01"
   }
   ```

3. **Click Send**

4. **Copy `id` from response**

5. **Create GET Request:**
   - Method: `GET`
   - URL: `http://localhost:7071/api/bookings/{PASTE-ID-HERE}`
   - Click Send

### Using VS Code REST Client

1. **Install "REST Client" extension**

2. **Create file:** `test-requests.http`

```http
### Start Booking - Success Case
POST http://localhost:7071/api/bookings
Content-Type: application/json

{
  "userId": "user123",
  "flightNumber": "AA100",
  "travelDate": "2026-06-15T10:00:00Z",
  "destination": "Paris",
  "amount": 1500.00,
  "hotelId": "HOTEL-PARIS-01"
}

### Start Booking - Failure Case (SAGA)
POST http://localhost:7071/api/bookings
Content-Type: application/json

{
  "userId": "user456",
  "flightNumber": "AA200",
  "travelDate": "2026-06-20T10:00:00Z",
  "destination": "ErrorCity",
  "amount": 2000.00,
  "hotelId": "HOTEL-ERROR"
}

### Get Booking Status (replace with your instance ID)
GET http://localhost:7071/api/bookings/YOUR-INSTANCE-ID

### List All Bookings
GET http://localhost:7071/api/bookings
```

3. **Click "Send Request" above each request**

---

## 🐛 Debugging in Visual Studio 2022

### Step 1: Open Project

```powershell
# From project root
cd "e:\net\durable\TravelBookingDurableApp"

# Open in Visual Studio (if installed)
start src\TravelBooking.FunctionApp\TravelBooking_FunctionApp.csproj
```

### Step 2: Configure Debugging

1. **Set Startup Project:**
   - Right-click `TravelBooking.FunctionApp` in Solution Explorer
   - Select "Set as Startup Project"

2. **Set Breakpoints:**
   - Open `BookTripOrchestrator.cs`
   - Click in left margin on line 84 (after seat reservation)
   - Click in left margin on line 134 (compensation logic)

3. **Start Debugging:**
   - Press **F5** (or click Start)
   - Wait for Function App to start

### Step 3: Trigger Breakpoint

Open another PowerShell window and run:

```powershell
curl -X POST http://localhost:7071/api/bookings `
  -H "Content-Type: application/json" `
  -d '{
    "userId": "debug123",
    "flightNumber": "AA100",
    "travelDate": "2026-06-15T10:00:00Z",
    "destination": "Paris",
    "amount": 1500.00,
    "hotelId": "HOTEL-PARIS-01"
  }'
```

**Visual Studio will pause at your breakpoint!**

- **Inspect Variables:** Hover over variables to see values
- **Step Over:** F10
- **Step Into:** F11
- **Continue:** F5

---

## 🐛 Debugging in VS Code

### Step 1: Open Project in VS Code

```powershell
cd "e:\net\durable\TravelBookingDurableApp"
code .
```

### Step 2: Install Extensions

1. Open Extensions (Ctrl+Shift+X)
2. Install:
   - **Azure Functions**
   - **C# Dev Kit**
   - **REST Client** (optional)

### Step 3: Start Debugging

1. **Open** `src/TravelBooking.FunctionApp/Features/Booking/Orchestrators/BookTripOrchestrator.cs`

2. **Set Breakpoint:** Click in left margin on line 84

3. **Press F5** (Start Debugging)
   - Select ".NET 10" if prompted
   - Function App starts with debugger attached

4. **Send Request** (use Terminal or REST Client)

5. **Debugger pauses at breakpoint**
   - View variables in Debug panel
   - Step through code with F10/F11

---

## 📊 Viewing Application Logs

### Console Logs (Terminal 2)

All logs appear in the terminal where you ran `func start`:

```
[INFO] Starting booking orchestration...
[INFO] Seat reserved successfully...
[INFO] Flight booking created: FL-ABC12345
[INFO] Hotel booking created: HT-XYZ67890
[INFO] Payment processed successfully
```

### Structured Logging Levels

| Level | Color | When Used |
|-------|-------|-----------|
| INFO | White | Normal operations |
| WARNING | Yellow | Compensation, retries |
| ERROR | Red | Failures, exceptions |

### Filter Logs

```powershell
# In Terminal 2, you can filter by searching
# Ctrl+F in Windows Terminal to search logs
```

---

## 🗄️ Viewing Storage Data (Optional)

### Using Azure Storage Explorer

1. **Download:** https://azure.microsoft.com/features/storage-explorer/

2. **Connect to Local Emulator:**
   - Open Storage Explorer
   - Right-click "Emulator & Attached"
   - Select "Connect to Local Emulator"

3. **View Data:**
   - Expand "Emulator - Default Ports"
   - Tables → `travelbookinghub...` (orchestration state)
   - Queues → `travelbookinghub-control-XX` (messages)
   - Blobs → `azure-webjobs-secrets` (function keys)

### Using Azure Storage Explorer (CLI)

```powershell
# List tables
az storage table list --connection-string "UseDevelopmentStorage=true"

# Query orchestration history
az storage entity query --table-name travelbookinghub... --connection-string "UseDevelopmentStorage=true"
```

---

## 🎯 Complete Test Scenarios

### Scenario 1: Happy Path (Everything Succeeds)

```powershell
# Terminal 3
curl -X POST http://localhost:7071/api/bookings `
  -H "Content-Type: application/json" `
  -d '{
    "userId": "happy-user",
    "flightNumber": "AA100",
    "travelDate": "2026-06-15T10:00:00Z",
    "destination": "Tokyo",
    "amount": 1500.00,
    "hotelId": "HOTEL-TOKYO"
  }'

# Copy instanceId from response

# Wait 5 seconds, then check status
curl http://localhost:7071/api/bookings/YOUR-INSTANCE-ID

# Expected: "success": true, "flightBookingId": "FL-...", "hotelBookingId": "HT-..."
```

---

### Scenario 2: SAGA Compensation (Hotel Fails)

```powershell
# Terminal 3
curl -X POST http://localhost:7071/api/bookings `
  -H "Content-Type: application/json" `
  -d '{
    "userId": "compensation-user",
    "flightNumber": "AA200",
    "travelDate": "2026-06-20T10:00:00Z",
    "destination": "ErrorCity",
    "amount": 2000.00,
    "hotelId": "HOTEL-ERROR"
  }'

# Copy instanceId

# Check status
curl http://localhost:7071/api/bookings/YOUR-INSTANCE-ID

# Expected: "success": false, "message": "Booking failed and was rolled back..."
```

**Watch Terminal 2 Logs:**
```
✅ Flight booked
❌ Hotel failed
⏪ Cancelling flight
⏪ Releasing seat
✅ Compensation completed
```

---

### Scenario 3: Concurrent Bookings (Entity Test)

Test that FlightEntity prevents race conditions:

```powershell
# Open 3 terminals and run these SIMULTANEOUSLY:

# Terminal 3
curl -X POST http://localhost:7071/api/bookings -H "Content-Type: application/json" -d '{"userId":"concurrent1","flightNumber":"AA300","travelDate":"2026-07-01T10:00:00Z","destination":"London","amount":1800,"hotelId":"HOTEL-LON"}'

# Terminal 4
curl -X POST http://localhost:7071/api/bookings -H "Content-Type: application/json" -d '{"userId":"concurrent2","flightNumber":"AA300","travelDate":"2026-07-01T10:00:00Z","destination":"London","amount":1800,"hotelId":"HOTEL-LON"}'

# Terminal 5
curl -X POST http://localhost:7071/api/bookings -H "Content-Type: application/json" -d '{"userId":"concurrent3","flightNumber":"AA300","travelDate":"2026-07-01T10:00:00Z","destination":"London","amount":1800,"hotelId":"HOTEL-LON"}'
```

**Result:** All 3 bookings should succeed. FlightEntity automatically serializes seat reservations - no double booking!

---

### Scenario 4: Validation Errors

```powershell
# Missing required fields
curl -X POST http://localhost:7071/api/bookings `
  -H "Content-Type: application/json" `
  -d '{
    "userId": "",
    "flightNumber": "AA100"
  }'

# Expected: 400 Bad Request
# "UserId is required"
```

---

### Scenario 5: List and Monitor

```powershell
# List all bookings
curl http://localhost:7071/api/bookings

# Sample response:
# {
#   "count": 5,
#   "bookings": [
#     {
#       "instanceId": "abc123...",
#       "runtimeStatus": "Completed",
#       "createdTime": "2026-02-15T22:00:00Z"
#     },
#     ...
#   ]
# }
```

---

## ❌ Common Issues & Solutions

### Issue 1: "func: command not found"

**Cause:** Azure Functions Core Tools not installed or not in PATH

**Solution:**
```powershell
# Reinstall
npm install -g azure-functions-core-tools@4 --unsafe-perm true

# Restart PowerShell

# Verify
func --version
```

---

### Issue 2: "Azure Storage Emulator not running"

**Cause:** Azurite not started

**Solution:**
```powershell
# Check if running
Get-Process azurite

# If not running, start it
azurite --silent --location e:\net\durable\azurite
```

---

### Issue 3: Port 7071 Already in Use

**Cause:** Another process using port 7071

**Solution:**
```powershell
# Option 1: Find and kill process
netstat -ano | findstr :7071
# Note the PID, then:
taskkill /PID <PID> /F

# Option 2: Use different port
func start --port 7072
# Update URLs in test commands to use 7072
```

---

### Issue 4: Build Errors

**Cause:** Dependencies not restored or corrupted

**Solution:**
```powershell
cd "e:\net\durable\TravelBookingDurableApp"

# Clean everything
dotnet clean

# Remove obj and bin folders
Remove-Item -Recurse -Force src\TravelBooking.FunctionApp\bin
Remove-Item -Recurse -Force src\TravelBooking.FunctionApp\obj

# Restore and rebuild
dotnet restore
dotnet build
```

---

### Issue 5: Orchestration Never Completes

**Cause:** Activity threw exception or infinite loop

**Solution:**
```powershell
# Check logs in Terminal 2 for errors

# Terminate stuck instance
curl -X DELETE http://localhost:7071/api/bookings/YOUR-INSTANCE-ID

# Restart function app (Ctrl+C, then func start)
```

---

### Issue 6: Tests Failing

**Cause:** Build issues or code changes

**Solution:**
```powershell
cd tests\TravelBooking.Tests

# Clean and rebuild tests
dotnet clean
dotnet build

# Run tests
dotnet test --verbosity detailed

# Run specific test
dotnet test --filter "FlightEntityTests"
```

---

## 📝 Configuration Files

### local.settings.json

**Location:** `src/TravelBooking.FunctionApp/local.settings.json`

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
    "APPLICATIONINSIGHTS_CONNECTION_STRING": ""
  },
  "Host": {
    "LocalHttpPort": 7071,
    "CORS": "*",
    "CORSCredentials": false
  }
}
```

**What the settings mean:**
- `UseDevelopmentStorage=true` → Use Azurite (local emulator)
- `dotnet-isolated` → Isolated Worker Process model
- `LocalHttpPort: 7071` → Function app listens on port 7071
- `CORS: "*"` → Allow all origins (development only)

### host.json

**Location:** `src/TravelBooking.FunctionApp/host.json`

Key settings:
```json
{
  "extensions": {
    "durableTask": {
      "hubName": "TravelBookingHub",
      "storageProvider": {
        "type": "azureStorage"
      },
      "maxConcurrentActivityFunctions": 10,
      "maxConcurrentOrchestratorFunctions": 10
    }
  }
}
```

**What the settings mean:**
- `hubName` → Namespace for orchestration data
- `azureStorage` → Use Azure Storage for state
- `maxConcurrent` → Limits for scaling

---

## 🎓 Understanding What's Running

### Terminal 1 (Azurite)

**What it does:**
- Emulates Azure Storage (Blob, Queue, Table)
- Runs on ports: 10000 (blob), 10001 (queue), 10002 (table)
- Persists data to: `C:\azurite`

**Files created in C:\azurite:**
- `__blobstorage__`
- `__queuestorage__`
- `__tablestorage__`
- `__azurite_db_blob__.json`
- `__azurite_db_queue__.json`
- `__azurite_db_table__.json`

### Terminal 2 (Function App)

**What it does:**
- Runs Azure Functions runtime
- Loads 10 functions
- Listens for HTTP requests on port 7071
- Processes orchestrations, activities, and entities
- Connects to Azurite for storage

**Functions loaded:**
1. `StartBooking` - HTTP Trigger
2. `GetBookingStatus` - HTTP Trigger
3. `ListBookings` - HTTP Trigger
4. `CancelBooking` - HTTP Trigger
5. `RunBookTripOrchestration` - Orchestrator
6. `BookFlightActivity` - Activity
7. `BookHotelActivity` - Activity
8. `CancelFlightActivity` - Activity
9. `ProcessPaymentActivity` - Activity
10. `FlightEntity` - Durable Entity

---

## 🎯 Development Tips

### Tip 1: Keep Terminals Organized

Use Windows Terminal with tabs:
- **Tab 1:** Azurite
- **Tab 2:** Function App
- **Tab 3:** Testing/commands

### Tip 2: Watch Logs in Real-Time

Terminal 2 shows live execution:
```
[INFO] messages → Normal flow
[WARN] messages → Retries, compensation
[ERROR] messages → Failures
```

### Tip 3: Reset Storage Data

```powershell
# Stop Azurite (Ctrl+C in Terminal 1)

# Delete storage data
Remove-Item -Recurse -Force C:\azurite\__*

# Restart Azurite
azurite --silent --location C:\azurite
```

### Tip 4: Test Quickly with PowerShell Variables

```powershell
# Define reusable request
$booking = @{
    userId = "test-user"
    flightNumber = "AA100"
    travelDate = "2026-06-15T10:00:00Z"
    destination = "Paris"
    amount = 1500.00
    hotelId = "HOTEL-01"
} | ConvertTo-Json

# Send request
$response = Invoke-RestMethod -Uri "http://localhost:7071/api/bookings" -Method Post -Body $booking -ContentType "application/json"

# Check status
$status = Invoke-RestMethod -Uri "http://localhost:7071/api/bookings/$($response.id)"
$status
```

---

## 📚 Next Steps

### After Getting It Running

1. ✅ **Explore the code** - Open files in VS Code/Visual Studio
2. ✅ **Set breakpoints** - Debug orchestrator and activities
3. ✅ **Modify behavior** - Change destination, amounts, etc.
4. ✅ **Add new features** - Create new activities or entities
5. ✅ **Review documentation** - Read `docs/README.md` for deep dive

### For Interview Preparation

1. **Practice explaining** the SAGA pattern
2. **Demonstrate** the compensation logic (ErrorCity test)
3. **Show** entity concurrency control (concurrent bookings test)
4. **Walk through** the vertical slice architecture
5. **Highlight** SOLID principles in code

### To Deploy to Azure

See `docs/DEPLOYMENT_INSTRUCTIONS.md` for:
- GitHub repository setup
- Azure resource creation
- Production deployment
- CI/CD pipeline

---

## ✅ Final Verification

Run this complete test sequence:

```powershell
# 1. Verify prerequisites
dotnet --version
func --version
azurite --version

# 2. Build project
cd "e:\net\durable\TravelBookingDurableApp"
dotnet build

# 3. Run tests
cd tests\TravelBooking.Tests
dotnet test
cd ..\..

# 4. Start services (if not already running)
# Terminal 1: azurite --silent --location e:\net\durable\azurite
# Terminal 2: cd src\TravelBooking.FunctionApp; func start

# 5. Test successful booking
curl -X POST http://localhost:7071/api/bookings -H "Content-Type: application/json" -d '{"userId":"final-test","flightNumber":"FINAL-01","travelDate":"2026-08-01T10:00:00Z","destination":"Rome","amount":1800,"hotelId":"HOTEL-ROME"}'

# 6. Test SAGA compensation
curl -X POST http://localhost:7071/api/bookings -H "Content-Type: application/json" -d '{"userId":"saga-test","flightNumber":"FINAL-02","travelDate":"2026-08-05T10:00:00Z","destination":"ErrorCity","amount":2000,"hotelId":"HOTEL-ERR"}'

# 7. List bookings
curl http://localhost:7071/api/bookings
```

**If all tests pass → You're ready! 🎉**

---

## 📞 Getting Help

### Documentation

- **Setup Issues:** This file (LOCAL_SETUP.md)
- **Architecture Questions:** `docs/ARCHITECTURE_DIAGRAM.md`
- **API Reference:** `docs/README.md`
- **Debugging Details:** `docs/RUNNING_AND_DEBUGGING.md`

### Common Questions

**Q: How do I stop the application?**  
A: Press Ctrl+C in both Terminal 1 (Azurite) and Terminal 2 (Function App)

**Q: How do I clear orchestration history?**  
A: Stop Azurite, delete `e:\net\durable\azurite\__*` folders, restart Azurite

**Q: Can I use a different port?**  
A: Yes, use `func start --port 7072` and update test URLs

**Q: Where are logs stored?**  
A: Console output only (no files). For persistent logs, configure Application Insights

**Q: How do I reset entity state?**  
A: Call the `Reset()` operation on the entity or clear storage data

---

## 🚀 Quick Command Reference

```powershell
# Start everything
azurite --silent --location C:\azurite
cd src\TravelBooking.FunctionApp; func start --port 7071

# Test success
curl -X POST http://localhost:7071/api/bookings -H "Content-Type: application/json" -d '{"userId":"test","flightNumber":"AA100","travelDate":"2026-06-15T10:00:00Z","destination":"Paris","amount":1500,"hotelId":"HOTEL-01"}'

# Test SAGA
curl -X POST http://localhost:7071/api/bookings -H "Content-Type: application/json" -d '{"userId":"test","flightNumber":"AA200","travelDate":"2026-06-20T10:00:00Z","destination":"ErrorCity","amount":2000,"hotelId":"HOTEL-ERR"}'

# Run tests
cd tests\TravelBooking.Tests; dotnet test

# Stop (Ctrl+C in both terminals)
```

---

## ✅ Success Criteria

Your setup is complete when:

- ✅ `dotnet --version` shows 10.0.x
- ✅ `func --version` shows 4.x.x
- ✅ `dotnet build` succeeds with 0 errors
- ✅ `dotnet test` shows 20/20 tests passed
- ✅ Azurite starts without errors
- ✅ Function App shows "10 functions loaded"
- ✅ Booking request returns 202 Accepted
- ✅ Status check shows orchestration completed
- ✅ ErrorCity triggers compensation (visible in logs)

---

**🎉 You're all set!** Your Azure Durable Functions application is running on your local machine.

**Project Location:** `e:\net\durable\TravelBookingDurableApp`  
**Documentation:** See `docs/` folder for detailed guides  
**Support:** Check troubleshooting section above

---

**Last Updated:** February 15, 2026  
**Version:** 1.0  
**Status:** ✅ Complete & Tested
