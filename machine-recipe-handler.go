package main

import (
	"encoding/json"
	"log"
	"time"

	amqp "github.com/rabbitmq/amqp091-go"
)

// Recipe represents a chocolate tempering recipe stored on the machine
type Recipe struct {
	ID                string  `json:"id"`
	Name              string  `json:"name"`
	Code              string  `json:"code"`
	HeatingGoal       float64 `json:"heatingGoal"`
	CoolingGoal       float64 `json:"coolingGoal"`
	PouringGoal       float64 `json:"pouringGoal"`
	MixerSpeed        float64 `json:"mixerSpeed"`
	VibrationIntensity float64 `json:"vibrationIntensity"`
	Description       string  `json:"description"`
	IsActive          bool    `json:"isActive"`
	Version           string  `json:"version"`
}

// Command represents a command received from the NexusCore system
type Command struct {
	CommandType string    `json:"commandType"`
	MachineId   string    `json:"machineId"`
	Timestamp   time.Time `json:"timestamp"`
	RequestId   string    `json:"requestId"`
}

// HandleRecipeCommands processes recipe-related commands from NexusCore
func HandleRecipeCommands(ch *amqp.Channel, msg amqp.Delivery, machineID string) {
	var command Command
	if err := json.Unmarshal(msg.Body, &command); err != nil {
		log.Printf("Failed to unmarshal command: %v", err)
		msg.Nack(false, false)
		return
	}

	log.Printf("Received command: %s for machine %s (RequestID: %s)", 
		command.CommandType, command.MachineId, command.RequestId)

	// Process GET_RECIPES command
	if command.CommandType == "GET_RECIPES" {
		log.Printf("Processing GET_RECIPES command...")
		
		// Get recipes stored on the machine
		recipes := GetStoredRecipes()
		
		// Convert recipes to JSON
		recipesJSON, err := json.Marshal(recipes)
		if err != nil {
			log.Printf("Failed to marshal recipes: %v", err)
			msg.Nack(false, false)
			return
		}
		
		// Determine response routing key
		routingKey := "machine.responses." + machineID + ".recipes"
		
		// Send response
		err = ch.Publish(
			"nexuscore.machines", // exchange
			routingKey,           // routing key
			false,                // mandatory
			false,                // immediate
			amqp.Publishing{
				ContentType:   "application/json",
				CorrelationId: msg.CorrelationId, // Use the same correlation ID from the request
				Body:          recipesJSON,
			})
			
		if err != nil {
			log.Printf("Failed to publish recipe response: %v", err)
			msg.Nack(false, false)
			return
		}
		
		log.Printf("Sent %d recipes as response to request %s", len(recipes), msg.CorrelationId)
		msg.Ack(false)
		return
	}
	
	// If we reach here, the command was not handled
	log.Printf("Unhandled command type: %s", command.CommandType)
	msg.Nack(false, false)
}

// GetStoredRecipes retrieves recipes stored on the machine
func GetStoredRecipes() []Recipe {
	// In a real implementation, these would be stored in a database or file
	// This is just a sample implementation
	return []Recipe{
		{
			ID:                "recipe-001",
			Name:              "Dark Chocolate Tempering",
			Code:              "DC-001",
			HeatingGoal:       45.0,
			CoolingGoal:       28.0,
			PouringGoal:       32.0,
			MixerSpeed:        60.0,
			VibrationIntensity: 35.0,
			Description:       "Standard recipe for dark chocolate tempering",
			IsActive:          true,
			Version:           "1.0",
		},
		{
			ID:                "recipe-002",
			Name:              "Milk Chocolate Tempering",
			Code:              "MC-002",
			HeatingGoal:       42.0,
			CoolingGoal:       27.0,
			PouringGoal:       30.0,
			MixerSpeed:        55.0,
			VibrationIntensity: 30.0,
			Description:       "Standard recipe for milk chocolate tempering",
			IsActive:          true,
			Version:           "1.0",
		},
		{
			ID:                "recipe-003",
			Name:              "White Chocolate Tempering",
			Code:              "WC-003",
			HeatingGoal:       40.0,
			CoolingGoal:       26.0,
			PouringGoal:       28.0,
			MixerSpeed:        50.0,
			VibrationIntensity: 25.0,
			Description:       "Standard recipe for white chocolate tempering",
			IsActive:          true,
			Version:           "1.0",
		},
	}
}

// Example usage in machine-client.go:
/*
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
        // Check if it's a recipe command
        var command map[string]interface{}
        if err := json.Unmarshal(msg.Body, &command); err == nil {
            if commandType, ok := command["CommandType"].(string); ok {
                if commandType == "GET_RECIPES" {
                    HandleRecipeCommands(ch, msg, machineID)
                    continue
                }
            }
        }
        
        // Handle other commands as before...
    }
}
*/

