# RabbitMQ Setup Guide for NexusCore Dashboard API

## Overview

This guide provides instructions for setting up RabbitMQ to work with the NexusCore Dashboard API for machine message queue connectivity.

## Issues Fixed

### 1. **Missing Queue Message Viewing Endpoints** ✅
- Added `/api/Machines/{machineId}/connect` - Connect to a machine and start listening for messages
- Added `/api/Machines/{machineId}/disconnect` - Disconnect from a machine
- Added `/api/Machines/{machineId}/queue-messages` - View messages in the queue for a specific machine
- Added `/api/Machines/{machineId}/connection-status` - Check RabbitMQ connection status for a machine
- Added `/api/Machines/test-rabbitmq` - Test overall RabbitMQ connectivity

### 2. **Fixed RabbitMQ Connection Factory** ✅
- Replaced mock implementation with real RabbitMQ client connections
- Added proper connection management and disposal
- Implemented connection pooling and retry logic

### 3. **Enhanced Background Services** ✅
- Improved `MachineResponseBackgroundService` with better error handling
- Added proper telemetry and command acknowledgment consumers
- Implemented health checks and periodic monitoring

### 4. **Comprehensive Error Handling and Logging** ✅
- Added detailed logging throughout the RabbitMQ integration
- Implemented proper exception handling with meaningful error messages
- Added health checks for monitoring RabbitMQ connectivity

## RabbitMQ Installation Options

### Option 1: Docker (Recommended)

```bash
# Start RabbitMQ with management UI
docker run -d \
  --name rabbitmq-nexuscore \
  -p 5672:5672 \
  -p 15672:15672 \
  -e RABBITMQ_DEFAULT_USER=guest \
  -e RABBITMQ_DEFAULT_PASS=guest \
  rabbitmq:3-management

# Check if running
docker ps | grep rabbitmq
```

### Option 2: Native Installation (Ubuntu/Debian)

```bash
# Install RabbitMQ
sudo apt-get update
sudo apt-get install rabbitmq-server

# Enable management plugin
sudo rabbitmq-plugins enable rabbitmq_management

# Start service
sudo systemctl start rabbitmq-server
sudo systemctl enable rabbitmq-server
```

### Option 3: Native Installation (Windows)

1. Download RabbitMQ from https://www.rabbitmq.com/download.html
2. Install Erlang/OTP first, then RabbitMQ
3. Enable management plugin: `rabbitmq-plugins enable rabbitmq_management`

## Configuration

The API is configured to connect to RabbitMQ using these settings in `appsettings.json`:

```json
{
  "RabbitMQ": {
    "HostName": "localhost",
    "Port": 5672,
    "UserName": "guest",
    "Password": "guest",
    "VirtualHost": "/",
    "AutomaticRecoveryEnabled": true,
    "NetworkRecoveryIntervalSeconds": 10,
    "ConnectionTimeoutSeconds": 30,
    "MaxRetries": 5,
    "RetryIntervalSeconds": 5
  }
}
```

## Testing the Integration

### 1. Start the API

```bash
cd /path/to/nexuscore
dotnet run --project NexusCore.Dashboard.API
```

### 2. Test RabbitMQ Connectivity

```bash
# Test overall RabbitMQ connection
curl -X GET "http://localhost:5071/api/Machines/test-rabbitmq"

# Check health endpoint
curl -X GET "http://localhost:5071/health"
```

### 3. Test Machine Connectivity

```bash
# Connect to a machine
curl -X POST "http://localhost:5071/api/Machines/machine-001/connect"

# Check connection status
curl -X GET "http://localhost:5071/api/Machines/machine-001/connection-status"

# View queue messages
curl -X GET "http://localhost:5071/api/Machines/machine-001/queue-messages?messageType=all&limit=10"

# Disconnect from machine
curl -X POST "http://localhost:5071/api/Machines/machine-001/disconnect"
```

## Queue Structure

The system uses the following RabbitMQ structure:

- **Exchange**: `nexuscore.machines` (Topic exchange)
- **Command Queues**: `machine.commands.{machineId}`
- **Status Queues**: `machine.status.{machineId}`
- **Telemetry Queues**: `machine.telemetry.{machineId}`

## Monitoring

### RabbitMQ Management UI
- URL: http://localhost:15672
- Username: guest
- Password: guest

### API Health Checks
- General Health: http://localhost:5071/health
- Health UI: http://localhost:5071/health-ui

## Troubleshooting

### Common Issues

1. **Connection Refused**
   - Ensure RabbitMQ is running: `docker ps` or `systemctl status rabbitmq-server`
   - Check port 5672 is accessible: `telnet localhost 5672`

2. **Authentication Failed**
   - Verify credentials in appsettings.json
   - Check RabbitMQ user permissions

3. **Queue Not Found**
   - Queues are created automatically when machines connect
   - Check RabbitMQ management UI for queue status

### Logs to Check

- Application logs for RabbitMQ connection status
- RabbitMQ logs: `/var/log/rabbitmq/` (Linux) or RabbitMQ installation directory (Windows)
- Docker logs: `docker logs rabbitmq-nexuscore`

## Next Steps

1. **Start RabbitMQ** using one of the installation options above
2. **Run the API** and test the new endpoints
3. **Connect your Golang machine clients** to the RabbitMQ queues
4. **Monitor the message flow** using the new API endpoints and RabbitMQ management UI

The system is now ready to handle machine-to-API communication through RabbitMQ message queues!
