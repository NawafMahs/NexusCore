# PowerShell script to update the database column name
# This script renames MachineTypeId to MachineTypeRef in the Machines table

param(
    [string]$ServerInstance = "localhost,1433",
    [string]$Database = "NexusCoreDb",
    [string]$Username = "sa",
    [string]$Password = "Aboobeida123@@@"
)

Write-Host "Starting database column rename operation..." -ForegroundColor Green
Write-Host "Server: $ServerInstance" -ForegroundColor Yellow
Write-Host "Database: $Database" -ForegroundColor Yellow

try {
    # Create connection string
    $connectionString = "Server=$ServerInstance;Database=$Database;User Id=$Username;Password=$Password;TrustServerCertificate=True;"
    
    # Create SQL connection
    $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    $connection.Open()
    
    Write-Host "Connected to database successfully." -ForegroundColor Green
    
    # Check if the column exists
    $checkColumnQuery = @"
    SELECT COUNT(*) as ColumnCount 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'Machines' AND COLUMN_NAME = 'MachineTypeId'
"@
    
    $command = New-Object System.Data.SqlClient.SqlCommand($checkColumnQuery, $connection)
    $result = $command.ExecuteScalar()
    
    if ($result -gt 0) {
        Write-Host "Column MachineTypeId found. Proceeding with rename..." -ForegroundColor Yellow
        
        # Rename the column
        $renameQuery = @"
        EXEC sp_rename 'Machines.MachineTypeId', 'MachineTypeRef', 'COLUMN';
"@
        
        $command.CommandText = $renameQuery
        $command.ExecuteNonQuery()
        
        Write-Host "Column renamed successfully from MachineTypeId to MachineTypeRef." -ForegroundColor Green
        
        # Verify the change
        $verifyQuery = @"
        SELECT COUNT(*) as ColumnCount 
        FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'Machines' AND COLUMN_NAME = 'MachineTypeRef'
"@
        
        $command.CommandText = $verifyQuery
        $verifyResult = $command.ExecuteScalar()
        
        if ($verifyResult -gt 0) {
            Write-Host "Verification successful: Column MachineTypeRef exists in Machines table." -ForegroundColor Green
        } else {
            Write-Host "ERROR: Column MachineTypeRef was not created successfully." -ForegroundColor Red
        }
    } else {
        Write-Host "Column MachineTypeId does not exist in Machines table." -ForegroundColor Yellow
        
        # Check if the new column name already exists
        $checkNewColumnQuery = @"
        SELECT COUNT(*) as ColumnCount 
        FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'Machines' AND COLUMN_NAME = 'MachineTypeRef'
"@
        
        $command.CommandText = $checkNewColumnQuery
        $newColumnResult = $command.ExecuteScalar()
        
        if ($newColumnResult -gt 0) {
            Write-Host "Column MachineTypeRef already exists. No action needed." -ForegroundColor Green
        } else {
            Write-Host "Neither MachineTypeId nor MachineTypeRef columns exist. Table structure may be different." -ForegroundColor Red
        }
    }
}
catch {
    Write-Host "Error occurred: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "Stack trace: $($_.Exception.StackTrace)" -ForegroundColor Red
}
finally {
    if ($connection -and $connection.State -eq 'Open') {
        $connection.Close()
        Write-Host "Database connection closed." -ForegroundColor Yellow
    }
}

Write-Host "Database column rename operation completed." -ForegroundColor Green


