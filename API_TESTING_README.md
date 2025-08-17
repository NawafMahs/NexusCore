# NexusCore API for Machine Telemetry

This document provides instructions for testing the Machine Telemetry API endpoint that receives data from machines and stores it in the database.

## Overview

The API provides endpoints for:
1. Receiving telemetry data from machines
2. Retrieving the latest telemetry for a specific machine
3. Retrieving recent telemetry history for a machine

## Prerequisites

Before testing the API, make sure you have:

1. **Database Setup**:
   - A SQL Server database (or LocalDB) with the NexusCore schema
   - Correct connection string in `NexusCore.Dashboard.API/appsettings.json`
   - At least one machine record with SerialNumber "machine-001"
   - Sensors configured for the machine

2. **Development Tools**:
   - .NET SDK 9.0 or later
   - Go 1.16 or later (for the test client)
   - An IDE like Visual Studio or Visual Studio Code

## API Endpoints

### POST /api/MachineTelemetry
Receives telemetry data from machines.

**Request Body:**
```json
{
  "messageId": "msg-12345",
  "timestamp": "2023-10-15T12:30:45Z",
  "machineId": "machine-001",
  "status": "RUNNING",
  "sensorReadings": {
    "temperature": 42.5,
    "pressure": 75.2,
    "humidity": 55.0,
    "vibration": 0.25
  },
  "errorCodes": []
}
```

**Response:**
```json
{
  "success": true,
  "message": "Telemetry processed successfully",
  "processedAt": "2023-10-15T12:30:46Z",
  "telemetryId": "3fa85f64-5717-4562-b3fc-2c963f66afa6"
}
```

### GET /api/MachineTelemetry/{machineId}/latest
Gets the latest telemetry for a specific machine.

**Response:**
```json
{
  "messageId": "msg-12345",
  "timestamp": "2023-10-15T12:30:45Z",
  "machineId": "machine-001",
  "status": "RUNNING",
  "sensorReadings": {
    "temperature": 42.5,
    "pressure": 75.2,
    "humidity": 55.0,
    "vibration": 0.25
  },
  "errorCodes": []
}
```

### GET /api/MachineTelemetry/{machineId}?limit=10
Gets recent telemetry history for a machine.

**Response:**
```json
[
  {
    "messageId": "msg-12345",
    "timestamp": "2023-10-15T12:30:45Z",
    "machineId": "machine-001",
    "status": "RUNNING",
    "sensorReadings": {
      "temperature": 42.5,
      "pressure": 75.2,
      "humidity": 55.0,
      "vibration": 0.25
    },
    "errorCodes": []
  },
  {
    "messageId": "msg-12344",
    "timestamp": "2023-10-15T12:25:45Z",
    "machineId": "machine-001",
    "status": "RUNNING",
    "sensorReadings": {
      "temperature": 41.8,
      "pressure": 74.9,
      "humidity": 54.5,
      "vibration": 0.22
    },
    "errorCodes": []
  }
]
```

## Testing with the Go Client

We've provided a Go client (`machine-client-http.go`) that simulates a machine sending telemetry data to the API.

### Running the Test

1. Make sure your database is properly set up with the required machine and sensor records
2. Run the test script:
   ```
   test-api-client.bat
   ```

This will:
1. Start the NexusCore API on https://localhost:5001
2. Start the Go machine client that sends telemetry every 5 seconds
3. The client will simulate temperature, pressure, humidity, and vibration readings
4. If temperature exceeds 48°C, it will send a WARNING status with an error code

### Expected Output

In the API window, you should see logs like:
```
info: NexusCore.Dashboard.API.Controllers.MachineTelemetryController[0]
      Received telemetry from machine machine-001 with 4 sensor readings
info: NexusCore.Dashboard.API.Services.MachineTelemetryService[0]
      Processed telemetry from machine machine-001 with 4 sensor readings
```

In the Go client window, you should see logs like:
```
Normal operation - Temperature: 42.50°C
2023/10/15 12:30:46 Telemetry sent successfully: Telemetry processed successfully
WARNING: Temperature high at 49.20°C
2023/10/15 12:30:51 Telemetry sent successfully: Telemetry processed successfully
```

### Testing with Swagger UI

You can also test the API using Swagger UI:

1. Open a browser and navigate to https://localhost:5001
2. Use the Swagger UI to test the endpoints

## Troubleshooting

1. **API fails to start**: Check if the port 5001 is already in use
2. **Database connection error**: Verify your connection string in `appsettings.json`
3. **"Machine not found" error**: Make sure you have a machine with SerialNumber "machine-001" in your database
4. **Go client fails to connect**: Make sure the API is running and accessible
5. **TLS certificate error**: The Go client is configured to skip TLS verification for development

## Database Setup Example

If you need to create test data, you can use the following SQL script:

```sql
-- Create a machine
INSERT INTO Machines (Id, SerialNumber, ModelNumber, StatusName, StatusCode, StatusIsPowered, StatusCanAcceptCommands, IsActive, CreatedDate)
VALUES (NEWID(), 'machine-001', 'TEST-MODEL', 'Offline', 0, 0, 0, 1, GETDATE());

-- Get the machine ID
DECLARE @MachineId uniqueidentifier = (SELECT Id FROM Machines WHERE SerialNumber = 'machine-001');

-- Create a sensor type
INSERT INTO SensorTypes (Id, Name, Description)
VALUES (NEWID(), 'Temperature', 'Temperature sensor');

-- Get the sensor type ID
DECLARE @SensorTypeId uniqueidentifier = (SELECT Id FROM SensorTypes WHERE Name = 'Temperature');

-- Create a sensor
INSERT INTO Sensors (Id, SensorType, Name, ModBusAddress, UnitType, IsActive, CreatedAt)
VALUES (NEWID(), @SensorTypeId, 'Main Temperature', 101, 1, 1, GETDATE());

-- Get the sensor ID
DECLARE @SensorId uniqueidentifier = (SELECT Id FROM Sensors WHERE Name = 'Main Temperature');

-- Create a machine sensor
INSERT INTO MachineSensors (Id, MachineRef, SensorRef, Name, MinValue, MaxValue, WarningLowThreshold, WarningHighThreshold, IsActive, ConfiguredAt)
VALUES (NEWID(), @MachineId, @SensorId, 'Temperature', 0, 100, 10, 90, 1, GETDATE());
```

This script creates a test machine with a temperature sensor that you can use for testing the API.