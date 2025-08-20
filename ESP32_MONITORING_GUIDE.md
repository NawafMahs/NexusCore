# ESP32 Temperature Control Machine - RabbitMQ Monitoring Guide

## 🎯 **Your Machine Details**
- **Machine ID**: `ESP32_TEMP_CONTROL_001`
- **Connection Type**: Serial (Type 1)
- **Database ID**: `6988d75b-7ce3-40e6-bfe3-533f64113692`
- **Response Time**: 2510ms
- **Status**: ✅ Connected and Registered

## 🔍 **Queue Structure for Your ESP32**

Based on your successful connection, these queues should exist in RabbitMQ:

### **Command Queue** (ESP32 receives commands)
- **Queue Name**: `machine-commands-ESP32_TEMP_CONTROL_001`
- **Routing Key**: `machine.commands.ESP32_TEMP_CONTROL_001`
- **Purpose**: Dashboard → ESP32 commands

### **Status Queue** (ESP32 sends status updates)
- **Queue Name**: `machine-status-ESP32_TEMP_CONTROL_001`
- **Routing Key**: `machine.status.ESP32_TEMP_CONTROL_001`
- **Purpose**: ESP32 → Dashboard status updates

### **Telemetry Queue** (ESP32 sends sensor data)
- **Queue Name**: `machine-telemetry-ESP32_TEMP_CONTROL_001`
- **Routing Key**: `machine.telemetry.ESP32_TEMP_CONTROL_001`
- **Purpose**: ESP32 → Dashboard temperature/sensor data

## 🧪 **Step-by-Step Verification**

### **Step 1: Run the Automated Test**
```bash
./test-esp32-rabbitmq.sh
```

### **Step 2: Manual API Testing**

#### Test RabbitMQ Connection
```bash
curl -X GET "http://localhost:5071/api/Machines/test-rabbitmq"
```

#### Check Your ESP32 Connection Status
```bash
curl -X GET "http://localhost:5071/api/Machines/ESP32_TEMP_CONTROL_001/connection-status"
```

#### Send Test Command to ESP32
```bash
curl -X POST "http://localhost:5071/api/Machines/ESP32_TEMP_CONTROL_001/send-test-command" \
  -H "Content-Type: application/json" \
  -d '{
    "action": "GET_TEMPERATURE",
    "parameters": {
      "sensor": "primary",
      "units": "celsius",
      "includeHumidity": true
    }
  }'
```

#### View Queue Messages
```bash
# All messages
curl -X GET "http://localhost:5071/api/Machines/ESP32_TEMP_CONTROL_001/queue-messages"

# Only status messages
curl -X GET "http://localhost:5071/api/Machines/ESP32_TEMP_CONTROL_001/queue-messages?messageType=status"

# Only commands
curl -X GET "http://localhost:5071/api/Machines/ESP32_TEMP_CONTROL_001/queue-messages?messageType=commands"
```

### **Step 3: RabbitMQ Management UI Monitoring**

Open http://localhost:15672 and check:

#### **Queues Tab**
Look for these queues:
- `machine-commands-ESP32_TEMP_CONTROL_001`
- `machine-status-ESP32_TEMP_CONTROL_001` 
- `machine-telemetry-ESP32_TEMP_CONTROL_001`

**What to Monitor**:
- **Ready**: Number of messages waiting to be consumed
- **Unacked**: Messages delivered but not acknowledged
- **Total**: Total messages in queue
- **Message rates**: Messages per second (in/out)

#### **Exchanges Tab**
- Verify `nexuscore.machines` exchange exists
- Check message routing rates

#### **Connections Tab**
- Look for your ESP32 device connection
- Verify connection is active and stable

## 📊 **Expected Message Flow**

### **Dashboard → ESP32 (Commands)**
1. API sends command to `nexuscore.machines` exchange
2. Routed to `machine-commands-ESP32_TEMP_CONTROL_001` queue
3. ESP32 consumes command from queue
4. ESP32 processes command and sends acknowledgment

### **ESP32 → Dashboard (Status/Telemetry)**
1. ESP32 publishes to `nexuscore.machines` exchange
2. Routed to appropriate queue based on message type
3. Dashboard background service consumes messages
4. Messages stored/processed by API

## 🔧 **Troubleshooting Guide**

### **Issue 1: No Messages in Queues**
**Symptoms**: All message counts are 0 in RabbitMQ UI

**Possible Causes**:
- ESP32 not connected to RabbitMQ
- ESP32 using wrong exchange/routing keys
- Network connectivity issues

**Solutions**:
1. Check ESP32 RabbitMQ client logs
2. Verify ESP32 is connecting to `192.168.10.44:5672`
3. Ensure ESP32 uses exchange `nexuscore.machines`
4. Test with the send-test-command endpoint

### **Issue 2: Commands Not Reaching ESP32**
**Symptoms**: Commands sent via API but ESP32 doesn't respond

**Check**:
1. Queue `machine-commands-ESP32_TEMP_CONTROL_001` has messages
2. ESP32 is consuming from correct queue
3. ESP32 RabbitMQ consumer is active

### **Issue 3: ESP32 Messages Not Reaching API**
**Symptoms**: ESP32 sends data but API doesn't receive

**Check**:
1. ESP32 publishing to correct routing keys
2. Background service is running and consuming
3. Check API logs for message processing

## 📱 **ESP32 Code Requirements**

Your ESP32 should:

### **Connect to RabbitMQ**
```cpp
// Connect to RabbitMQ broker
// Host: 192.168.10.44 (as per your request)
// Port: 5672
// Exchange: nexuscore.machines
```

### **Consume Commands**
```cpp
// Listen on queue: machine-commands-ESP32_TEMP_CONTROL_001
// Process commands like:
// - GET_TEMPERATURE
// - SET_TEMPERATURE  
// - GET_STATUS
```

### **Publish Status Updates**
```cpp
// Publish to routing key: machine.status.ESP32_TEMP_CONTROL_001
// Include: temperature, humidity, status, timestamp
```

### **Publish Telemetry Data**
```cpp
// Publish to routing key: machine.telemetry.ESP32_TEMP_CONTROL_001
// Include: sensor readings, performance metrics
```

## 🎯 **Success Indicators**

You'll know everything is working when:

1. ✅ **API Test**: `test-rabbitmq` endpoint returns connected status
2. ✅ **Queue Activity**: Message counts > 0 in RabbitMQ UI
3. ✅ **Command Response**: ESP32 responds to test commands
4. ✅ **Data Flow**: Temperature data appears in queue messages
5. ✅ **Health Check**: `/health` endpoint shows RabbitMQ as healthy

## 📈 **Real-time Monitoring**

### **Continuous Monitoring Script**
```bash
# Monitor queue activity every 5 seconds
watch -n 5 'curl -s -u guest:guest http://localhost:15672/api/queues | jq -r ".[] | select(.name | contains(\"ESP32_TEMP_CONTROL_001\")) | \"\(.name): \(.messages) messages\""'
```

### **API Log Monitoring**
```bash
# Watch API logs for RabbitMQ activity
tail -f /path/to/api/logs | grep -i "ESP32_TEMP_CONTROL_001\|rabbitmq"
```

Your ESP32 machine is successfully registered! Now use these tools to verify the complete message flow and ensure your temperature control system is communicating properly with the Dashboard API.
