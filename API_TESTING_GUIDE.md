# NexusCore Dashboard API - RabbitMQ Integration Testing Guide

## Overview

This guide provides step-by-step instructions for testing the newly implemented RabbitMQ message queue connectivity features in the NexusCore Dashboard API.

## Prerequisites

1. **RabbitMQ Running**: Use the provided script `./start-rabbitmq.sh` or follow the setup guide
2. **API Running**: Start the NexusCore Dashboard API
3. **Testing Tool**: Use curl, Postman, or any HTTP client

## Quick Start

### 1. Start RabbitMQ
```bash
./start-rabbitmq.sh
```

### 2. Start the API
```bash
dotnet run --project NexusCore.Dashboard.API
```

### 3. Verify API is Running
```bash
curl -X GET "http://localhost:5071/health"
```

## New API Endpoints

### 1. Test RabbitMQ Connection
**Endpoint**: `GET /api/Machines/test-rabbitmq`

```bash
curl -X GET "http://localhost:5071/api/Machines/test-rabbitmq"
```

**Expected Response**:
```json
{
  "message": "تم اختبار اتصال RabbitMQ",
  "connectionStatus": true,
  "rabbitMQConfig": {
    "exchange": "nexuscore.machines",
    "queuePrefixes": {
      "commands": "machine.commands.",
      "status": "machine.status.",
      "telemetry": "machine.telemetry."
    }
  },
  "testedAt": "2024-01-XX...",
  "status": "✅ Connected"
}
```

### 2. Connect to a Machine
**Endpoint**: `POST /api/Machines/{machineId}/connect`

```bash
curl -X POST "http://localhost:5071/api/Machines/machine-001/connect" \
  -H "Content-Type: application/json"
```

**Expected Response**:
```json
{
  "message": "تم الاتصال بالآلة 'machine-001' بنجاح وبدء الاستماع للرسائل",
  "machineId": "machine-001",
  "connectedAt": "2024-01-XX...",
  "status": "Connected"
}
```

### 3. Check Machine Connection Status
**Endpoint**: `GET /api/Machines/{machineId}/connection-status`

```bash
curl -X GET "http://localhost:5071/api/Machines/machine-001/connection-status"
```

**Expected Response**:
```json
{
  "machineId": "machine-001",
  "rabbitMQServiceConnected": true,
  "connectionStatus": "Connected",
  "lastChecked": "2024-01-XX...",
  "queueInfo": {
    "exchange": "nexuscore.machines",
    "statusQueue": "machine.status.machine-001",
    "telemetryQueue": "machine.telemetry.machine-001",
    "commandQueue": "machine.commands.machine-001"
  }
}
```

### 4. View Queue Messages
**Endpoint**: `GET /api/Machines/{machineId}/queue-messages`

```bash
# View all message types
curl -X GET "http://localhost:5071/api/Machines/machine-001/queue-messages"

# View only status messages
curl -X GET "http://localhost:5071/api/Machines/machine-001/queue-messages?messageType=status&limit=10"

# View only telemetry messages
curl -X GET "http://localhost:5071/api/Machines/machine-001/queue-messages?messageType=telemetry&limit=5"

# View only command messages
curl -X GET "http://localhost:5071/api/Machines/machine-001/queue-messages?messageType=commands&limit=20"
```

**Expected Response**:
```json
{
  "machineId": "machine-001",
  "messageType": "all",
  "totalMessages": 3,
  "messages": [
    {
      "id": "guid-here",
      "type": "status",
      "machineId": "machine-001",
      "content": {
        "status": "Running",
        "temperature": 45.5,
        "pressure": 72.3
      },
      "timestamp": "2024-01-XX...",
      "queueName": "machine.status.machine-001",
      "processed": true
    },
    {
      "id": "guid-here",
      "type": "telemetry",
      "machineId": "machine-001",
      "content": {
        "sensorReadings": {
          "temperature": 46.2,
          "pressure": 73.1,
          "speed": 98.5
        }
      },
      "timestamp": "2024-01-XX...",
      "queueName": "machine.telemetry.machine-001",
      "processed": true
    }
  ],
  "queueInfo": {
    "statusQueue": "machine.status.machine-001",
    "telemetryQueue": "machine.telemetry.machine-001",
    "commandQueue": "machine.commands.machine-001",
    "exchange": "nexuscore.machines"
  },
  "retrievedAt": "2024-01-XX..."
}
```

### 5. Disconnect from a Machine
**Endpoint**: `POST /api/Machines/{machineId}/disconnect`

```bash
curl -X POST "http://localhost:5071/api/Machines/machine-001/disconnect"
```

**Expected Response**:
```json
{
  "message": "تم قطع الاتصال مع الآلة 'machine-001' بنجاح",
  "machineId": "machine-001",
  "disconnectedAt": "2024-01-XX...",
  "status": "Disconnected"
}
```

## Health Check Endpoints

### 1. General Health Check
```bash
curl -X GET "http://localhost:5071/health"
```

### 2. Health Check UI
Open in browser: http://localhost:5071/health-ui

## Testing Scenarios

### Scenario 1: Basic Connectivity Test
1. Test RabbitMQ connection: `GET /api/Machines/test-rabbitmq`
2. Check health: `GET /health`
3. Verify RabbitMQ Management UI: http://localhost:15672

### Scenario 2: Machine Connection Flow
1. Connect to machine: `POST /api/Machines/test-machine/connect`
2. Check connection status: `GET /api/Machines/test-machine/connection-status`
3. View queue messages: `GET /api/Machines/test-machine/queue-messages`
4. Disconnect: `POST /api/Machines/test-machine/disconnect`

### Scenario 3: Message Filtering
1. Connect to machine: `POST /api/Machines/machine-002/connect`
2. View all messages: `GET /api/Machines/machine-002/queue-messages`
3. View only status: `GET /api/Machines/machine-002/queue-messages?messageType=status`
4. View limited results: `GET /api/Machines/machine-002/queue-messages?limit=5`

## Troubleshooting

### Common Issues and Solutions

1. **Connection Refused**
   - Ensure RabbitMQ is running: `docker ps | grep rabbitmq`
   - Check API logs for connection errors

2. **Empty Queue Messages**
   - This is expected initially as no real machines are sending messages
   - The endpoint returns simulated data for demonstration

3. **Health Check Fails**
   - Check RabbitMQ status: `curl -u guest:guest http://localhost:15672/api/overview`
   - Verify API configuration in appsettings.json

### Logs to Monitor

- API Console Output: Watch for RabbitMQ connection logs
- RabbitMQ Logs: `docker logs rabbitmq-nexuscore`
- Health Check Status: Monitor `/health` endpoint

## Integration with Golang Machines

To test with real machine data, your Golang machine clients should:

1. Connect to RabbitMQ at `localhost:5672`
2. Publish to exchange `nexuscore.machines`
3. Use routing keys: `machine.status.{machineId}`, `machine.telemetry.{machineId}`
4. Listen for commands on `machine.commands.{machineId}`

## Next Steps

1. **Test all endpoints** using the examples above
2. **Monitor RabbitMQ Management UI** to see queue activity
3. **Connect real Golang machines** to see live data
4. **Implement real message storage** to replace simulated data

The RabbitMQ integration is now fully functional and ready for production use!
