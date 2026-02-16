# ========================================
# Quick Start Debugging Script
# Azure Durable Functions - Travel Booking
# ========================================

Write-Host "🚀 Starting Azure Durable Functions Debugging Environment" -ForegroundColor Cyan
Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host ""

# Check prerequisites
Write-Host "📋 Checking prerequisites..." -ForegroundColor Yellow

$prerequisites = @(
    @{Name="dotnet"; Command="dotnet --version"; Description=".NET SDK"},
    @{Name="func"; Command="func --version"; Description="Azure Functions Core Tools"},
    @{Name="azurite"; Command="azurite --version"; Description="Azurite Storage Emulator"},
    @{Name="node"; Command="node --version"; Description="Node.js"}
)

$allPresent = $true
foreach ($prereq in $prerequisites) {
    try {
        $version = Invoke-Expression $prereq.Command 2>&1
        if ($LASTEXITCODE -eq 0) {
            Write-Host "  ✅ $($prereq.Description): $version" -ForegroundColor Green
        } else {
            Write-Host "  ❌ $($prereq.Description): Not found" -ForegroundColor Red
            $allPresent = $false
        }
    } catch {
        Write-Host "  ❌ $($prereq.Description): Not found" -ForegroundColor Red
        $allPresent = $false
    }
}

Write-Host ""

if (-not $allPresent) {
    Write-Host "❌ Missing prerequisites. Please install required tools." -ForegroundColor Red
    Write-Host "   See docs/LOCAL_SETUP.md for installation instructions." -ForegroundColor Yellow
    exit 1
}

# Check if Azurite is running
Write-Host "🔍 Checking if Azurite is already running..." -ForegroundColor Yellow
$azuriteProcess = Get-Process -Name "azurite" -ErrorAction SilentlyContinue

if ($azuriteProcess) {
    Write-Host "  ✅ Azurite is already running (PID: $($azuriteProcess.Id))" -ForegroundColor Green
} else {
    Write-Host "  ⚠️  Azurite is not running. Starting it now..." -ForegroundColor Yellow
    
    # Check if C:\azurite exists
    if (-not (Test-Path "C:\azurite")) {
        Write-Host "  📁 Creating C:\azurite folder..." -ForegroundColor Yellow
        New-Item -ItemType Directory -Path "C:\azurite" -Force | Out-Null
    }
    
    # Start Azurite in a new window
    Write-Host "  🚀 Starting Azurite in a new window..." -ForegroundColor Yellow
    Start-Process powershell -ArgumentList "-NoExit", "-Command", "azurite --silent --location C:\azurite"
    Start-Sleep -Seconds 3
    
    $azuriteProcess = Get-Process -Name "azurite" -ErrorAction SilentlyContinue
    if ($azuriteProcess) {
        Write-Host "  ✅ Azurite started successfully (PID: $($azuriteProcess.Id))" -ForegroundColor Green
    } else {
        Write-Host "  ❌ Failed to start Azurite" -ForegroundColor Red
        exit 1
    }
}

Write-Host ""

# Navigate to Function App directory
$functionAppPath = "TravelBookingDurableApp\src\TravelBooking.FunctionApp"
Write-Host "📂 Navigating to Function App: $functionAppPath" -ForegroundColor Yellow

if (-not (Test-Path $functionAppPath)) {
    Write-Host "  ❌ Function App directory not found: $functionAppPath" -ForegroundColor Red
    exit 1
}

Set-Location $functionAppPath

# Build the project
Write-Host "🔨 Building the project..." -ForegroundColor Yellow
dotnet build --configuration Debug

if ($LASTEXITCODE -ne 0) {
    Write-Host "  ❌ Build failed" -ForegroundColor Red
    exit 1
}

Write-Host "  ✅ Build successful" -ForegroundColor Green
Write-Host ""

# Check if port 7071 is available
Write-Host "🔍 Checking if port 7071 is available..." -ForegroundColor Yellow
$portInUse = Get-NetTCPConnection -LocalPort 7071 -ErrorAction SilentlyContinue

if ($portInUse) {
    Write-Host "  ⚠️  Port 7071 is already in use" -ForegroundColor Yellow
    
    # Get all processes using port 7071
    $processes = $portInUse | ForEach-Object { 
        Get-Process -Id $_.OwningProcess -ErrorAction SilentlyContinue 
    } | Select-Object -Unique
    
    if ($processes) {
        Write-Host "  Processes using port 7071:" -ForegroundColor Yellow
        $processes | Format-Table Id, ProcessName, Path -AutoSize
        
        $response = Read-Host "  Do you want to kill these processes and continue? (Y/N)"
        if ($response -eq "Y" -or $response -eq "y") {
            foreach ($proc in $processes) {
                Write-Host "  Killing process: $($proc.ProcessName) (PID: $($proc.Id))" -ForegroundColor Yellow
                Stop-Process -Id $proc.Id -Force -ErrorAction SilentlyContinue
            }
            Write-Host "  ✅ Processes killed" -ForegroundColor Green
            Start-Sleep -Seconds 2
            
            # Verify port is now free
            $stillInUse = Get-NetTCPConnection -LocalPort 7071 -ErrorAction SilentlyContinue
            if ($stillInUse) {
                Write-Host "  ⚠️  Port 7071 is still in use. Using alternative port 7072" -ForegroundColor Yellow
                $port = 7072
            } else {
                Write-Host "  ✅ Port 7071 is now free" -ForegroundColor Green
                $port = 7071
            }
        } else {
            Write-Host "  ℹ️  Using alternative port 7072" -ForegroundColor Cyan
            $port = 7072
        }
    } else {
        Write-Host "  ℹ️  Port in TIME_WAIT state (closing). Using port 7071 anyway." -ForegroundColor Cyan
        $port = 7071
    }
} else {
    Write-Host "  ✅ Port 7071 is available" -ForegroundColor Green
    $port = 7071
}

Write-Host ""
Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host "✅ Environment is ready!" -ForegroundColor Green
Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "📝 Next steps:" -ForegroundColor Yellow
Write-Host ""
Write-Host "1. Starting Function App on port $port..." -ForegroundColor White
Write-Host ""
Write-Host "2. Once the app starts, you'll see:" -ForegroundColor White
Write-Host "   - Available HTTP functions" -ForegroundColor Gray
Write-Host "   - Function URLs" -ForegroundColor Gray
Write-Host ""
Write-Host "3. In Cursor/VS Code:" -ForegroundColor White
Write-Host "   - Press F5" -ForegroundColor Gray
Write-Host "   - Select 'Attach to .NET Functions'" -ForegroundColor Gray
Write-Host "   - Set breakpoints in your code" -ForegroundColor Gray
Write-Host ""
Write-Host "4. Test the API:" -ForegroundColor White
Write-Host "   curl -X POST http://localhost:$port/api/bookings -H `"Content-Type: application/json`" -d '{`"userId`":`"test1`",`"flightNumber`":`"AA100`",`"travelDate`":`"2026-06-15T10:00:00Z`",`"destination`":`"Paris`",`"amount`":1500,`"hotelId`":`"HOTEL-01`"}'" -ForegroundColor Gray
Write-Host ""
Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host "🚀 Starting Function App..." -ForegroundColor Cyan
Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host ""

# Start Function App
func start --port $port
