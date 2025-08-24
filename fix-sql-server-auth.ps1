# PowerShell script to enable SQL Server Mixed Mode Authentication and SA account
# Run this script as Administrator

Write-Host "🔧 Configuring SQL Server for Mixed Mode Authentication..." -ForegroundColor Yellow

# Enable Mixed Mode Authentication
Write-Host "1. Enabling Mixed Mode Authentication..." -ForegroundColor Cyan
sqlcmd -S localhost -E -Q "
EXEC xp_instance_regwrite N'HKEY_LOCAL_MACHINE', 
N'Software\Microsoft\MSSQLServer\MSSQLServer', 
N'LoginMode', REG_DWORD, 2"

# Enable SA account
Write-Host "2. Enabling SA account..." -ForegroundColor Cyan
sqlcmd -S localhost -E -Q "ALTER LOGIN sa ENABLE"

# Set SA password
Write-Host "3. Setting SA password..." -ForegroundColor Cyan
sqlcmd -S localhost -E -Q "ALTER LOGIN sa WITH PASSWORD = 'Aboobeida123@@@'"

# Check TCP/IP protocol status
Write-Host "4. Checking TCP/IP protocol..." -ForegroundColor Cyan

# Note: TCP/IP configuration requires SQL Server Configuration Manager
Write-Host "⚠️  IMPORTANT: You need to manually enable TCP/IP protocol:" -ForegroundColor Red
Write-Host "   1. Open SQL Server Configuration Manager" -ForegroundColor White
Write-Host "   2. Go to SQL Server Network Configuration > Protocols for MSSQLSERVER" -ForegroundColor White
Write-Host "   3. Right-click TCP/IP > Enable" -ForegroundColor White
Write-Host "   4. Right-click TCP/IP > Properties > IP Addresses tab" -ForegroundColor White
Write-Host "   5. Scroll to IPAll section at bottom" -ForegroundColor White
Write-Host "   6. Set TCP Port to 1433" -ForegroundColor White
Write-Host "   7. Restart SQL Server service" -ForegroundColor White

Write-Host "5. Restarting SQL Server service..." -ForegroundColor Cyan
Restart-Service -Name "MSSQLSERVER" -Force

Write-Host "✅ SQL Server configuration completed!" -ForegroundColor Green
Write-Host "🔄 Please manually configure TCP/IP as described above, then restart SQL Server again." -ForegroundColor Yellow

# Test connection
Write-Host "6. Testing SA connection..." -ForegroundColor Cyan
Start-Sleep -Seconds 5
try {
    sqlcmd -S localhost -U sa -P "Aboobeida123@@@" -Q "SELECT 'SA Connection Successful' AS Result"
    Write-Host "✅ SA authentication is working!" -ForegroundColor Green
} catch {
    Write-Host "❌ SA authentication failed. Please check TCP/IP configuration." -ForegroundColor Red
}
