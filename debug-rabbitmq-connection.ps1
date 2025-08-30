Write-Host "Debugging RabbitMQ Connection Issue"

# Check Docker Compose services
Write-Host "Checking Docker services..."
docker-compose ps

# Check RabbitMQ container specifically  
Write-Host "Checking RabbitMQ container..."
docker ps --filter "name=rabbitmq"

# Check Environment Variables
Write-Host "Checking Environment Variables..."
$envVars = @(
    "RABBITMQ_ENABLED",
    "RABBITMQ_HOST", 
    "RABBITMQ_HOSTNAME",
    "RABBITMQ_PORT",
    "RABBITMQ_USERNAME",
    "RABBITMQ_USER"
)

foreach ($envVar in $envVars) {
    $value = [Environment]::GetEnvironmentVariable($envVar)
    if ($value) {
        Write-Host "$envVar = $value"
    } else {
        Write-Host "$envVar = (not set)"
    }
}

Write-Host "Analysis Complete"