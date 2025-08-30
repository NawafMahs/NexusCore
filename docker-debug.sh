#!/bin/bash

# NexusCore Docker Debugging Script (Linux/Mac)
# Run this script to diagnose Docker issues

echo "🔍 NexusCore Docker Diagnostics"
echo "================================"

# Check if Docker is running
echo -e "\n1. Checking Docker status..."
docker --version
if [ $? -ne 0 ]; then
    echo "❌ Docker is not installed or not running!"
    exit 1
fi

echo -e "\n2. Checking Docker Compose..."
docker-compose --version

echo -e "\n3. Current containers status..."
docker-compose ps

echo -e "\n4. Container logs..."
echo "=== SQL Server Logs ==="
docker-compose logs --tail=20 sqlserver

echo -e "\n=== RabbitMQ Logs ==="
docker-compose logs --tail=20 rabbitmq

echo -e "\n=== API Logs ==="
docker-compose logs --tail=20 nexuscore-api

echo -e "\n5. Network connectivity..."
docker network ls | grep nexuscore

echo -e "\n6. Port status..."
echo "Checking if ports are available..."
ports=(1433 5672 15672 5000)
for port in "${ports[@]}"; do
    if nc -z localhost $port 2>/dev/null; then
        echo "✅ Port $port is OPEN"
    else
        echo "❌ Port $port is CLOSED"
    fi
done

echo -e "\n7. Environment variables..."
if [ -f ".env" ]; then
    echo "✅ .env file exists"
    cat .env
else
    echo "❌ .env file missing!"
fi

echo -e "\n8. Disk space..."
docker system df

echo -e "\n9. Container health status..."
docker ps --format "table {{.Names}}\t{{.Status}}\t{{.Ports}}"

echo -e "\n🔧 Common fixes:"
echo "- To restart everything: docker-compose down && docker-compose up -d"
echo "- To rebuild API: docker-compose build nexuscore-api"
echo "- To view real-time logs: docker-compose logs -f"
echo "- To clean up: docker-compose down -v && docker system prune -f"