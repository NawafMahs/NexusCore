# ESP32 RabbitMQ Integration Guide for Message-First Registration

## 🎯 **Overview**

Your ESP32 machine (`ESP32_TEMP_CONTROL_003`) has successfully established a RabbitMQ connection and is now in the **pending registrations** list. To trigger database registration and appear in the API, your ESP32 must send actual messages to the RabbitMQ queues.

## 📡 **Required RabbitMQ Configuration**

### **Connection Details**
- **RabbitMQ Server**: `192.168.10.44:5672`
- **Username**: `guest`
- **Password**: `guest`
- **Exchange**: `nexuscore.machines`
- **Exchange Type**: `topic`

### **Your Machine's Queues**
Based on your successful connection, these queues are created:
- **Command Queue**: `machine-commands-ESP32_TEMP_CONTROL_003`
- **Status Queue**: `machine-status-ESP32_TEMP_CONTROL_003`
- **Telemetry Queue**: `machine-telemetry-ESP32_TEMP_CONTROL_003`

## 🚀 **ESP32 Implementation Steps**

### **Step 1: Install Required Libraries**
```cpp
// Add to your platformio.ini or Arduino IDE
#include <WiFi.h>
#include <ArduinoJson.h>
#include <PubSubClient.h>  // For MQTT (RabbitMQ supports MQTT)
// OR
#include <amqp_client.h>   // For native AMQP (more complex)
```

### **Step 2: Basic RabbitMQ Connection (MQTT Protocol)**
```cpp
#include <WiFi.h>
#include <PubSubClient.h>
#include <ArduinoJson.h>

// WiFi credentials
const char* ssid = "your_wifi_ssid";
const char* password = "your_wifi_password";

// RabbitMQ MQTT settings
const char* mqtt_server = "192.168.10.44";
const int mqtt_port = 1883;  // MQTT port (RabbitMQ MQTT plugin)
const char* mqtt_user = "guest";
const char* mqtt_password = "guest";

// Machine identification
const char* machine_id = "ESP32_TEMP_CONTROL_003";

WiFiClient espClient;
PubSubClient client(espClient);

void setup() {
    Serial.begin(115200);
    
    // Connect to WiFi
    WiFi.begin(ssid, password);
    while (WiFi.status() != WL_CONNECTED) {
        delay(500);
        Serial.print(".");
    }
    Serial.println("WiFi connected");
    
    // Setup MQTT client
    client.setServer(mqtt_server, mqtt_port);
    client.setCallback(onMessageReceived);
    
    // Connect to RabbitMQ
    connectToRabbitMQ();
    
    // Send initial status message to trigger registration
    sendStatusMessage();
}

void connectToRabbitMQ() {
    while (!client.connected()) {
        Serial.print("Attempting MQTT connection...");
        
        // Create unique client ID
        String clientId = "ESP32Client-";
        clientId += String(random(0xffff), HEX);
        
        if (client.connect(clientId.c_str(), mqtt_user, mqtt_password)) {
            Serial.println("connected");
            
            // Subscribe to command queue
            String commandTopic = "machine-commands-" + String(machine_id);
            client.subscribe(commandTopic.c_str());
            
        } else {
            Serial.print("failed, rc=");
            Serial.print(client.state());
            Serial.println(" try again in 5 seconds");
            delay(5000);
        }
    }
}

void loop() {
    if (!client.connected()) {
        connectToRabbitMQ();
    }
    client.loop();
    
    // Send telemetry every 30 seconds
    static unsigned long lastTelemetry = 0;
    if (millis() - lastTelemetry > 30000) {
        sendTelemetryMessage();
        lastTelemetry = millis();
    }
    
    delay(100);
}
```

### **Step 3: Message Sending Functions**

```cpp
void sendStatusMessage() {
    DynamicJsonDocument doc(1024);
    
    doc["MachineId"] = machine_id;
    doc["MessageType"] = "STATUS";
    doc["Timestamp"] = WiFi.getTime();
    doc["Status"] = "Connected";
    doc["FirmwareVersion"] = "1.0.0";
    doc["Temperature"] = 25.5;
    doc["Humidity"] = 60.0;
    doc["Message"] = "ESP32 machine is operational and ready";
    
    String jsonString;
    serializeJson(doc, jsonString);
    
    // Publish to status queue
    String statusTopic = "machine-status-" + String(machine_id);
    client.publish(statusTopic.c_str(), jsonString.c_str());
    
    Serial.println("Status message sent: " + jsonString);
}

void sendTelemetryMessage() {
    DynamicJsonDocument doc(1024);
    
    doc["MachineId"] = machine_id;
    doc["MessageType"] = "TELEMETRY";
    doc["Timestamp"] = WiFi.getTime();
    doc["Temperature"] = random(200, 300) / 10.0;  // 20.0 - 30.0°C
    doc["Humidity"] = random(400, 800) / 10.0;     // 40.0 - 80.0%
    doc["Pressure"] = random(9800, 10200) / 100.0; // 98.0 - 102.0 kPa
    doc["Status"] = "Running";
    
    String jsonString;
    serializeJson(doc, jsonString);
    
    // Publish to telemetry queue
    String telemetryTopic = "machine-telemetry-" + String(machine_id);
    client.publish(telemetryTopic.c_str(), jsonString.c_str());
    
    Serial.println("Telemetry sent: " + jsonString);
}

void onMessageReceived(char* topic, byte* payload, unsigned int length) {
    String message;
    for (int i = 0; i < length; i++) {
        message += (char)payload[i];
    }
    
    Serial.println("Received command: " + message);
    
    // Parse and handle commands from NexusCore
    DynamicJsonDocument doc(1024);
    deserializeJson(doc, message);
    
    String command = doc["command"];
    if (command == "GET_STATUS") {
        sendStatusMessage();
    } else if (command == "SET_TEMPERATURE") {
        float targetTemp = doc["value"];
        // Handle temperature setting
        Serial.println("Setting temperature to: " + String(targetTemp));
    }
}
```

## 🎯 **Critical Message Format**

Your ESP32 **MUST** send messages with this exact format to trigger registration:

### **Status Message (Triggers Registration)**
```json
{
  "MachineId": "ESP32_TEMP_CONTROL_003",
  "MessageType": "STATUS",
  "Timestamp": "2025-08-19T16:30:00.000Z",
  "Status": "Connected",
  "FirmwareVersion": "1.0.0",
  "Temperature": 25.5,
  "Humidity": 60.0,
  "Message": "ESP32 machine is operational and ready"
}
```

### **Telemetry Message (Also Triggers Registration)**
```json
{
  "MachineId": "ESP32_TEMP_CONTROL_003",
  "MessageType": "TELEMETRY",
  "Timestamp": "2025-08-19T16:30:00.000Z",
  "Temperature": 25.5,
  "Humidity": 60.0,
  "Pressure": 101.3,
  "Status": "Running"
}
```

## 📋 **Queue Publishing Requirements**

### **Topic Names**
- **Status Messages**: `machine-status-ESP32_TEMP_CONTROL_003`
- **Telemetry Messages**: `machine-telemetry-ESP32_TEMP_CONTROL_003`

### **Message Properties**
- **Content-Type**: `application/json`
- **Delivery Mode**: `2` (persistent)
- **Exchange**: `nexuscore.machines`

## 🔧 **Alternative: HTTP-based Message Sending**

If MQTT is complex, you can also send messages via HTTP to trigger registration:

```cpp
#include <HTTPClient.h>

void sendMessageViaHTTP() {
    HTTPClient http;
    http.begin("http://192.168.10.44:5071/api/MTI/simulate-machine-message/ESP32_TEMP_CONTROL_003?messageType=STATUS");
    http.addHeader("Content-Type", "application/json");
    
    int httpResponseCode = http.POST("");
    
    if (httpResponseCode > 0) {
        String response = http.getString();
        Serial.println("HTTP Response: " + response);
    }
    
    http.end();
}
```

## ✅ **Expected Results**

Once your ESP32 sends the first message:

1. **Message-Triggered Registration Service** will detect the message
2. **Database registration** will be triggered automatically
3. **Machine will appear** in `/api/Machines` and `/api/Machines/all`
4. **Dashboard will show** your ESP32 machine
5. **Logs will show**: `✅ تم تسجيل الآلة ESP32_TEMP_CONTROL_003 في قاعدة البيانات بنجاح`

## 🚨 **Troubleshooting**

### **If messages aren't working:**
1. Check RabbitMQ Management UI for message activity
2. Verify topic names match exactly
3. Ensure JSON format is correct
4. Check WiFi connectivity
5. Monitor Serial output for errors

### **Test with curl:**
```bash
# Test message sending manually
curl -X POST "http://localhost:5071/api/MTI/simulate-machine-message/ESP32_TEMP_CONTROL_003?messageType=STATUS"
```

## 🎉 **Success Indicators**

You'll know it's working when:
- ✅ ESP32 connects to RabbitMQ/MQTT
- ✅ Messages appear in RabbitMQ Management UI
- ✅ API logs show message processing
- ✅ Machine appears in `/api/Machines/all`
- ✅ Dashboard shows your ESP32 machine

The key is that your ESP32 must **actively send messages** to the RabbitMQ queues to trigger the Message-First Registration system!
