# 🐛 Debugging Quick Start - 3 Minutes

Get debugging up and running in Cursor/VS Code in 3 simple steps.

---

## Prerequisites ✅

You should already have:
- ✅ .NET 10 SDK
- ✅ Azure Functions Core Tools (v4)
- ✅ Azurite (npm package)
- ✅ Cursor or VS Code

---

## Method 1: Automated Script (Recommended)

### Run the Quick Start Script

```powershell
# From project root
cd "e:\net\durable\TravelBookingDurableApp"
.\start-debugging.ps1
```

**The script will:**
1. ✅ Check all prerequisites
2. ✅ Start Azurite (if not running)
3. ✅ Build the project
4. ✅ Start the Function App
5. ✅ Display debugging instructions

**Then in Cursor:**
- Press **F5**
- Select **"Attach to .NET Functions"**
- Done! 🎉

---

## Method 2: Manual (3 Steps)

### Step 1: Start Azurite

**Terminal 1 (PowerShell):**
```powershell
azurite --silent --location C:\azurite
```

Leave this running ✅

### Step 2: Start Function App

**Terminal 2 (PowerShell):**
```powershell
cd "e:\net\durable\TravelBookingDurableApp\src\TravelBooking.FunctionApp"
func start --port 7071
```

Wait for this message:
```
Functions:
  StartBooking: [POST] http://localhost:7071/api/bookings
```

### Step 3: Attach Debugger

**In Cursor/VS Code:**
1. Press **F5** (or Run → Start Debugging)
2. Select: **"Attach to .NET Functions"**
3. Choose the `func.exe` process

**You're debugging!** 🎉

---

## Set Your First Breakpoint

### Recommended Breakpoint Locations

1. **Entry point** - Where all bookings start:
   ```
   File: src/TravelBooking.FunctionApp/Features/Booking/Clients/BookingHttpClient.cs
   Line: 36 (inside StartBooking method)
   ```

2. **Orchestration start**:
   ```
   File: src/TravelBooking.FunctionApp/Features/Booking/Orchestrators/BookTripOrchestrator.cs
   Line: 45 (start of RunOrchestrator)
   ```

3. **Error handling**:
   ```
   File: src/TravelBooking.FunctionApp/Features/Booking/Orchestrators/BookTripOrchestrator.cs
   Line: 108 (catch block)
   ```

**How to set:**
1. Open the file
2. Click in the left margin (gutter) next to the line number
3. Red dot appears = breakpoint is set ✅

---

## Test the Debugger

### Send a Test Request

**Terminal 3 (PowerShell):**

**Success case:**
```powershell
curl -X POST http://localhost:7071/api/bookings `
  -H "Content-Type: application/json" `
  -d '{
    "userId": "test1",
    "flightNumber": "AA100",
    "travelDate": "2026-06-15T10:00:00Z",
    "destination": "Paris",
    "amount": 1500.00,
    "hotelId": "HOTEL-01"
  }'
```

**Error case (tests SAGA compensation):**
```powershell
curl -X POST http://localhost:7071/api/bookings `
  -H "Content-Type: application/json" `
  -d '{
    "userId": "test2",
    "flightNumber": "AA200",
    "travelDate": "2026-07-20T14:00:00Z",
    "destination": "ErrorCity",
    "amount": 2000.00,
    "hotelId": "HOTEL-02"
  }'
```

**What happens:**
1. Request hits your breakpoint in `BookingHttpClient.cs`
2. Execution pauses ⏸️
3. You can inspect variables
4. Step through code with F10 (over) or F11 (into)

---

## Debugging Controls

| Key | Action | Use When |
|-----|--------|----------|
| **F5** | Continue | Resume after breakpoint |
| **F10** | Step Over | Execute current line |
| **F11** | Step Into | Enter function call |
| **Shift+F11** | Step Out | Exit current function |
| **Shift+F5** | Stop Debugging | End session |
| **F9** | Toggle Breakpoint | Add/remove breakpoint |

---

## Inspect Variables

When paused at a breakpoint:

### 1. Hover over variable
```csharp
request  // ← Hover to see all properties
```

### 2. Use Variables pane (left side)
- Shows all local variables
- Expand objects to see properties

### 3. Use Watch window (Ctrl+Shift+W)
Add expressions like:
- `request.UserId`
- `context.InstanceId`
- `State.AvailableSeats`

### 4. Use Debug Console (Ctrl+Shift+Y)
Type expressions:
```csharp
request
request.Amount > 1000
context.IsReplaying
```

---

## Common Issues & Fixes

### ❌ "Cannot attach to process"

**Fix:**
```powershell
# Restart Function App (Terminal 2)
# Press Ctrl+C
func start --port 7071

# Then attach again (F5 in Cursor)
```

### ❌ Breakpoint is hollow/grayed out

**Fix:**
```powershell
# Rebuild project
cd src\TravelBooking.FunctionApp
dotnet clean
dotnet build

# Restart debugger (Shift+F5, then F5)
```

### ❌ "Azurite is not running"

**Fix:**
```powershell
# Terminal 1
azurite --silent --location C:\azurite
```

### ❌ Port 7071 already in use

**Quick Fix - Use the script:**
```powershell
# Run the automated port cleanup script
cd "e:\net\durable\TravelBookingDurableApp"
.\kill-port-7071.ps1

# Then try debugging again (F5)
```

**Manual Fix:**
```powershell
# Find and kill process
netstat -ano | findstr :7071
# Note the PID (last column)
taskkill /PID <PID> /F

# Or use different port
func start --port 7072
```

---

## Next Steps

### Learn More:
- 📖 **[Full Debugging Guide](docs/DEBUGGING_GUIDE.md)** - 50+ pages of debugging techniques
- 🏗️ **[Architecture Diagrams](docs/ARCHITECTURE_DIAGRAM.md)** - Understand the code flow
- 🚀 **[Local Setup](docs/LOCAL_SETUP.md)** - Detailed environment setup

### Advanced Debugging:
- Conditional breakpoints (right-click breakpoint)
- Logpoints (log without stopping)
- Debugging Durable Entity concurrency
- SAGA compensation flow
- Orchestrator replay behavior

---

## Debugging Configurations Available

Your `.vscode/launch.json` has **3 configurations**:

1. **Attach to .NET Functions** ⭐ (Recommended)
   - Start app manually, then attach
   - Best for iterative development

2. **Debug Azure Functions (F5)**
   - One-click debugging
   - Automatic build + launch

3. **Launch Functions (Manual Build)**
   - Explicit control over build
   - Uses integrated terminal

Switch between them in the **Run and Debug** panel (Ctrl+Shift+D)

---

## 🎯 You're Ready!

You now have everything you need to debug Azure Durable Functions in Cursor.

**Your setup includes:**
- ✅ Updated `.vscode/launch.json` with 3 debug configs
- ✅ Enhanced `.vscode/settings.json` for optimal debugging
- ✅ `start-debugging.ps1` automated setup script
- ✅ Comprehensive debugging guide
- ✅ Quick reference (this file)

**Happy debugging!** 🐛🔍

---

**Questions?** See the [Full Debugging Guide](docs/DEBUGGING_GUIDE.md) for detailed explanations.
