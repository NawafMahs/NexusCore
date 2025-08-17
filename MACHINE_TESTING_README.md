 # Testing Machine Communication with RabbitMQ

This guide explains how to test the RabbitMQ integration between your NexusCore system and machines written in Golang.

## Prerequisites

1. **RabbitMQ Server** - Make sure you have RabbitMQ installed and running
   - Download: https://www.rabbitmq.com/download.html
   - Default credentials: guest/guest
   - Default port: 5672

2. **Go Language** - Required to run the machine simulator
   - Download: https://go.dev/dl/
   - Minimum version: 1.16+

3. **NexusCore built successfully** - Make sure your project builds with no errors

## Testing Steps

### Option 1: Using the provided script

1. Run the `test-rabbitmq.bat` script which will:
   - Start the C# RabbitMQ service
   - Install necessary Go packages
   - Start the Golang machine client

### Option 2: Manual testing

1. Start RabbitMQ server if not already running
2. In one terminal, run the C# service:
   ```bash
   dotnet run --project src/Infrastructure/NexusCore.Infrastructure/NexusCore.Infrastructure.csproj
   ```
3. In another terminal, install Go dependencies and run the machine client:
   ```bash
   go get github.com/rabbitmq/amqp091-go
   go run machine-client.go
   ```

## What to expect

When running properly, you should see:

1. The machine client sending telemetry data every 5 seconds with:
   - Temperature readings
   - Pressure readings
   - Humidity readings
   - Vibration readings

2. The C# service receiving and processing this data

3. When temperature exceeds 48°C, the machine will send an error code "TEMP_HIGH"

4. You can also send commands from the C# service to the machine

## Messages Explained

### Telemetry Message (Machine → C#)
```json
{
  "messageId": "msg-12345678",
  "timestamp": "2023-08-18T15:04:05Z",
  "machineId": "machine-001",
  "status": "RUNNING",
  "sensorReadings": {
    "temperature": 42.5,
    "pressure": 75.3,
    "humidity": 55.2,
    "vibration": 0.3
  },
  "errorCodes": []
}
```

### Command Message (C# → Machine)
```json
{
  "messageId": "cmd-12345678",
  "timestamp": "2023-08-18T15:05:00Z",
  "machineId": "machine-001",
  "commandType": "START",
  "parameters": {
    "speed": 100,
    "mode": "automatic"
  },
  "initiatedBy": "admin@nexuscore.com"
}
```

### Command Acknowledgment (Machine → C#)
```json
{
  "messageId": "ack-12345678",
  "timestamp": "2023-08-18T15:05:01Z",
  "machineId": "machine-001",
  "commandMessageId": "cmd-12345678",
  "success": true,
  "errorMessage": ""
}
```

## Troubleshooting

1. **Connection issues**: Make sure RabbitMQ is running and accessible on localhost:5672
2. **Exchange/queue errors**: Check that both applications are using the same exchange names
3. **Message format issues**: Ensure JSON message formats match between C# and Go code
4. **Library issues**: Make sure the Go AMQP library is correctly installed

## Extending the machine client

To add more sensors or different machine behaviors:

1. Modify the `sendTelemetry` function in `machine-client.go` to include additional sensor readings
2. Add more command handling logic in the `consumeCommands` function
3. Implement additional error conditions and status codes as needed
