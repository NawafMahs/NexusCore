package main

import (
	"encoding/json"
	"fmt"
	"log"
	"math/rand"
	"time"

	amqp "github.com/rabbitmq/amqp091-go"
)

// MachineTelemetryMessage represents telemetry data sent from the machine
type MachineTelemetryMessage struct {
	MessageId      string             `json:"messageId"`
	Timestamp      string             `json:"timestamp"`
	MachineId      string             `json:"machineId"`
	Status         string             `json:"status"`
	SensorReadings map[string]float64 `json:"sensorReadings"`
	ErrorCodes     []string           `json:"errorCodes"`
}

// MachineCommandAckMessage represents an acknowledgment for a received command
type MachineCommandAckMessage struct {
	MessageId        string `json:"messageId"`
	Timestamp        string `json:"timestamp"`
	MachineId        string `json:"machineId"`
	CommandMessageId string `json:"commandMessageId"`
	Success          bool   `json:"success"`
	ErrorMessage     string `json:"errorMessage"`
}

// MachineCommandMessage represents a command received from the system
type MachineCommandMessage struct {
	MessageId   string                 `json:"messageId"`
	Timestamp   string                 `json:"timestamp"`
	MachineId   string                 `json:"machineId"`
	CommandType string                 `json:"commandType"`
	Parameters  map[string]interface{} `json:"parameters"`
	InitiatedBy string                 `json:"initiatedBy"`
}

func main() {
	// Define your machine ID and RabbitMQ connection info
	machineID := "machine-001"
	rabbitMQURL := "amqp://guest:guest@localhost:5672/"

	// Connect to RabbitMQ
	conn, err := amqp.Dial(rabbitMQURL)
	if err != nil {
		log.Fatalf("Failed to connect to RabbitMQ: %v", err)
	}
	defer conn.Close()

	// Create a channel
	ch, err := conn.Channel()
	if err != nil {
		log.Fatalf("Failed to open a channel: %v", err)
	}
	defer ch.Close()

	// Declare exchanges
	exchangeName := "machine.telemetry"
	commandExchangeName := "machine.commands"
	ackExchangeName := "machine.acks"

	// Declare telemetry exchange
	err = ch.ExchangeDeclare(
		exchangeName, // name
		"topic",      // type
		true,         // durable
		false,        // auto-deleted
		false,        // internal
		false,        // no-wait
		nil,          // arguments
	)
	if err != nil {
		log.Fatalf("Failed to declare exchange: %v", err)
	}

	// Declare command exchange
	err = ch.ExchangeDeclare(
		commandExchangeName, // name
		"topic",             // type
		true,                // durable
		false,               // auto-deleted
		false,               // internal
		false,               // no-wait
		nil,                 // arguments
	)
	if err != nil {
		log.Fatalf("Failed to declare command exchange: %v", err)
	}

	// Declare acknowledgment exchange
	err = ch.ExchangeDeclare(
		ackExchangeName, // name
		"topic",         // type
		true,            // durable
		false,           // auto-deleted
		false,           // internal
		false,           // no-wait
		nil,             // arguments
	)
	if err != nil {
		log.Fatalf("Failed to declare ack exchange: %v", err)
	}

	// Declare a queue for this machine's commands
	commandQueue, err := ch.QueueDeclare(
		fmt.Sprintf("commands.%s", machineID), // name
		true,  // durable
		false, // delete when unused
		false, // exclusive
		false, // no-wait
		nil,   // arguments
	)
	if err != nil {
		log.Fatalf("Failed to declare queue: %v", err)
	}

	// Bind the queue to the command exchange
	err = ch.QueueBind(
		commandQueue.Name,    // queue name
		machineID,            // routing key
		commandExchangeName,  // exchange
		false,                // no-wait
		nil,                  // arguments
	)
	if err != nil {
		log.Fatalf("Failed to bind queue: %v", err)
	}

	// Start consuming commands in a goroutine
	go consumeCommands(ch, commandQueue.Name, machineID, ackExchangeName)

	// Start sending telemetry data periodically
	sendTelemetry(ch, exchangeName, machineID)
}

func sendTelemetry(ch *amqp.Channel, exchange, machineID string) {
	// Send telemetry data every few seconds
	ticker := time.NewTicker(5 * time.Second)
	defer ticker.Stop()

	fmt.Println("Starting to send telemetry data...")

	for range ticker.C {
		// Generate random sensor data
		temperature := 35.0 + rand.Float64()*15.0      // Between 35-50 degrees
		pressure := 70.0 + rand.Float64()*10.0         // Between 70-80 PSI
		humidity := 40.0 + rand.Float64()*30.0         // Between 40-70%
		vibration := 0.1 + rand.Float64()*0.4          // Between 0.1-0.5 units

		// Create telemetry message
		telemetry := MachineTelemetryMessage{
			MessageId: fmt.Sprintf("msg-%d", time.Now().UnixNano()),
			Timestamp: time.Now().UTC().Format(time.RFC3339),
			MachineId: machineID,
			Status:    "RUNNING",
			SensorReadings: map[string]float64{
				"temperature": temperature,
				"pressure":    pressure,
				"humidity":    humidity,
				"vibration":   vibration,
			},
			ErrorCodes: []string{},
		}

		// If temperature is too high, add error code
		if temperature > 48.0 {
			telemetry.Status = "WARNING"
			telemetry.ErrorCodes = append(telemetry.ErrorCodes, "TEMP_HIGH")
			fmt.Printf("WARNING: Temperature high at %.2f°C\n", temperature)
		} else {
			fmt.Printf("Normal operation - Temperature: %.2f°C\n", temperature)
		}

		// Serialize to JSON
		body, err := json.Marshal(telemetry)
		if err != nil {
			log.Printf("Failed to marshal telemetry: %v", err)
			continue
		}

		// Publish telemetry
		err = ch.Publish(
			exchange,  // exchange
			machineID, // routing key
			false,     // mandatory
			false,     // immediate
			amqp.Publishing{
				ContentType: "application/json",
				Body:        body,
			})
		if err != nil {
			log.Printf("Failed to publish telemetry: %v", err)
			continue
		}
	}
}

func consumeCommands(ch *amqp.Channel, queueName, machineID, ackExchange string) {
	msgs, err := ch.Consume(
		queueName, // queue
		"",        // consumer
		false,     // auto-ack
		false,     // exclusive
		false,     // no-local
		false,     // no-wait
		nil,       // args
	)
	if err != nil {
		log.Fatalf("Failed to register a consumer: %v", err)
	}

	fmt.Println("Listening for commands...")

	for msg := range msgs {
		// Parse the command message
		var command MachineCommandMessage
		if err := json.Unmarshal(msg.Body, &command); err != nil {
			log.Printf("Failed to unmarshal command: %v", err)
			msg.Nack(false, false)
			continue
		}

		// Process the command
		fmt.Printf("Received command: %s from %s\n", command.CommandType, command.InitiatedBy)

		// Create acknowledgment message
		ack := MachineCommandAckMessage{
			MessageId:        fmt.Sprintf("ack-%d", time.Now().UnixNano()),
			Timestamp:        time.Now().UTC().Format(time.RFC3339),
			MachineId:        machineID,
			CommandMessageId: command.MessageId,
			Success:          true,
			ErrorMessage:     "",
		}

		// For demonstration, simulate success/failure based on command type
		if command.CommandType == "STOP" {
			ack.Success = false
			ack.ErrorMessage = "Cannot stop machine while batch is in progress"
		}

		// Serialize acknowledgment
		ackBody, err := json.Marshal(ack)
		if err != nil {
			log.Printf("Failed to marshal ack: %v", err)
			msg.Nack(false, false)
			continue
		}

		// Publish acknowledgment
		err = ch.Publish(
			ackExchange, // exchange
			machineID,   // routing key
			false,       // mandatory
			false,       // immediate
			amqp.Publishing{
				ContentType: "application/json",
				Body:        ackBody,
			})
		if err != nil {
			log.Printf("Failed to publish ack: %v", err)
			msg.Nack(false, false)
			continue
		}

		// Acknowledge the message
		msg.Ack(false)
	}
}
