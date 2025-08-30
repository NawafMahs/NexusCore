# Start only RabbitMQ for Development mode
Write-Host "🐰 Starting RabbitMQ for Development..." -ForegroundColor Cyan

# Stop any existing RabbitMQ container
docker stop nexuscore-rabbitmq 2>$null
docker rm nexuscore-rabbitmq 2>$null

# Start RabbitMQ container
Write-Host "Starting RabbitMQ container..." -ForegroundColor Yellow
docker run -d `
  --name nexuscore-rabbitmq `
  -p 15672:15672 `
  -p 5672:5672 `
  -e RABBITMQ_DEFAULT_USER=guest `
  -e RABBITMQ_DEFAULT_PASS=guest `
  rabbitmq:3-management

Write-Host "Waiting for RabbitMQ to start..." -ForegroundColor Gray
Start-Sleep -Seconds 15

# Check if RabbitMQ is running
$rabbitStatus = docker ps --filter "name=nexuscore-rabbitmq" --format "{{.Status}}"
if ($rabbitStatus -like "*Up*") {
    Write-Host "✅ RabbitMQ is running!" -ForegroundColor Green
    Write-Host "🌐 Management UI: http://localhost:15672 (guest/guest)" -ForegroundColor Cyan
    Write-Host "🔌 AMQP Port: localhost:5672" -ForegroundColor Cyan
} else {
    Write-Host "❌ Failed to start RabbitMQ" -ForegroundColor Red
    docker logs nexuscore-rabbitmq
}