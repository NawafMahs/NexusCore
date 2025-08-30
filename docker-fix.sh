#!/bin/bash

# NexusCore Docker Fix Script (Linux/Mac version)
# This script follows proper service startup order: Database → RabbitMQ → API

echo "🔧 NexusCore Docker Fix Script"
echo "=============================="

# Step 1: Stop all containers and clean up
echo ""
echo "1. Stopping all containers and cleaning up..."
docker-compose down
docker-compose down -v  # Remove volumes to ensure clean start

# Step 2: Clean Docker system
echo ""
echo "2. Cleaning Docker system..."
docker system prune -f

# Step 3: Rebuild containers
echo ""
echo "3. Rebuilding containers..."
docker-compose build --no-cache

# Step 4: Start services in proper order (Database → RabbitMQ → API)
echo ""
echo "4. Starting SQL Server first..."
docker-compose up -d sqlserver

echo "Waiting for SQL Server to be healthy..."
while true; do
    sleep 5
    health=$(docker inspect --format='{{.State.Health.Status}}' nexuscore-sqlserver 2>/dev/null)
    echo "SQL Server health: $health"
    if [ "$health" = "healthy" ]; then
        echo "✅ SQL Server is healthy!"
        break
    elif [ "$health" = "unhealthy" ]; then
        echo "❌ SQL Server failed to start properly"
        echo "SQL Server logs:"
        docker-compose logs sqlserver
        exit 1
    fi
done

# Step 5: Start RabbitMQ
echo ""
echo "5. Starting RabbitMQ..."
docker-compose up -d rabbitmq

echo "Waiting for RabbitMQ to be healthy..."
while true; do
    sleep 5
    health=$(docker inspect --format='{{.State.Health.Status}}' nexuscore-rabbitmq 2>/dev/null)
    echo "RabbitMQ health: $health"
    if [ "$health" = "healthy" ]; then
        echo "✅ RabbitMQ is healthy!"
        break
    elif [ "$health" = "unhealthy" ]; then
        echo "❌ RabbitMQ failed to start properly"
        echo "RabbitMQ logs:"
        docker-compose logs rabbitmq
        exit 1
    fi
done

# Step 6: Start API
echo ""
echo "6. Starting NexusCore API..."
docker-compose up -d nexuscore-api

echo "Waiting for API to be healthy..."
attempts=0
while [ $attempts -lt 12 ]; do
    sleep 10
    attempts=$((attempts+1))
    if curl -f http://localhost:5000/health >/dev/null 2>&1; then
        echo "✅ API is healthy and responding!"
        break
    else
        echo "API not ready yet... (attempt $attempts)"
    fi
done

if [ $attempts -ge 12 ]; then
    echo "❌ API failed to start properly"
    echo "API logs:"
    docker-compose logs nexuscore-api
    exit 1
fi

# Step 7: Final status check
echo ""
echo "7. Final status check..."
docker-compose ps

echo ""
echo "🎉 All services are running!"
echo "Services available:"
echo "- API: http://localhost:5000/health"
echo "- RabbitMQ Management: http://localhost:15672 (guest/guest)"
echo "- SQL Server: localhost:1433 (sa/Aboobeida123@@@)"

echo ""
echo "To view logs: docker-compose logs -f"