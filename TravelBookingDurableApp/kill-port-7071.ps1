# Quick script to kill process using port 7071
# Use this before debugging if you get "Port 7071 is unavailable" error

Write-Host "🔍 Checking for processes using port 7071..." -ForegroundColor Yellow

$connections = netstat -ano | findstr :7071
if ($connections) {
    Write-Host "Found processes using port 7071:" -ForegroundColor Cyan
    Write-Host $connections
    
    # Extract PIDs from netstat output
    $pids = $connections | ForEach-Object {
        if ($_ -match '\s+(\d+)\s*$') {
            $matches[1]
        }
    } | Where-Object { $_ -ne "0" } | Select-Object -Unique
    
    foreach ($pid in $pids) {
        try {
            $process = Get-Process -Id $pid -ErrorAction Stop
            Write-Host "  Killing process: $($process.ProcessName) (PID: $pid)" -ForegroundColor Yellow
            Stop-Process -Id $pid -Force
            Write-Host "  ✅ Process killed successfully" -ForegroundColor Green
        } catch {
            Write-Host "  ⚠️  Could not kill process $pid (may have already stopped)" -ForegroundColor Gray
        }
    }
    
    Start-Sleep -Seconds 1
    
    # Verify port is now free
    $stillUsed = netstat -ano | findstr :7071
    if ($stillUsed) {
        Write-Host "⚠️  Port 7071 is still in use. You may need to restart your computer." -ForegroundColor Red
    } else {
        Write-Host "✅ Port 7071 is now free!" -ForegroundColor Green
    }
} else {
    Write-Host "✅ Port 7071 is already free!" -ForegroundColor Green
}

Write-Host ""
Write-Host "You can now start debugging (F5 in Cursor)" -ForegroundColor Cyan
