package main

import (
	"bytes"
	"crypto/tls"
	"encoding/json"
	"fmt"
	"log"
	"math/rand"
	"net/http"
	"time"
)

// MachineTelemetryDto represents telemetry data sent from the machine to the API
type MachineTelemetryDto struct {
	MessageId      string             `json:"messageId"`
	Timestamp      time.Time          `json:"timestamp"`
	MachineId      string             `json:"machineId"`
	Status         string             `json:"status"`
	SensorReadings map[string]float64 `json:"sensorReadings"`
	ErrorCodes     []string           `json:"errorCodes"`
}

// MachineTelemetryResponseDto represents the API response
type MachineTelemetryResponseDto struct {
	Success     bool      `json:"success"`
	Message     string    `json:"message"`
	ProcessedAt time.Time `json:"processedAt"`
	TelemetryId string    `json:"telemetryId"`
}

func main() {
	// Define your machine ID and API endpoint
	machineID := "machine-001"
	apiEndpoint := "https://localhost:5001/api/MachineTelemetry"

	// Initialize random number generator
	rand.Seed(time.Now().UnixNano())

	fmt.Println("Machine Client HTTP - Starting to send telemetry data...")
	fmt.Println("Press Ctrl+C to exit")

	// Send telemetry data every few seconds
	ticker := time.NewTicker(5 * time.Second)
	defer ticker.Stop()

	for range ticker.C {
		// Generate random sensor data
		temperature := 35.0 + rand.Float64()*15.0 // Between 35-50 degrees
		pressure := 70.0 + rand.Float64()*10.0    // Between 70-80 PSI
		humidity := 40.0 + rand.Float64()*30.0    // Between 40-70%
		vibration := 0.1 + rand.Float64()*0.4     // Between 0.1-0.5 units

		// Create telemetry message
		telemetry := MachineTelemetryDto{
			MessageId:  fmt.Sprintf("msg-%d", time.Now().UnixNano()),
			Timestamp:  time.Now().UTC(),
			MachineId:  machineID,
			Status:     "RUNNING",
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

		// Send telemetry to API
		sendTelemetryToAPI(apiEndpoint, telemetry)
	}
}

func sendTelemetryToAPI(apiEndpoint string, telemetry MachineTelemetryDto) {
	// Serialize to JSON
	body, err := json.Marshal(telemetry)
	if err != nil {
		log.Printf("Failed to marshal telemetry: %v", err)
		return
	}

	// Create HTTP request
	req, err := http.NewRequest("POST", apiEndpoint, bytes.NewBuffer(body))
	if err != nil {
		log.Printf("Failed to create request: %v", err)
		return
	}

	// Set headers
	req.Header.Set("Content-Type", "application/json")

	// Send the request
	client := &http.Client{
		Timeout: 10 * time.Second,
		// Skip TLS verification for development
		Transport: &http.Transport{
			TLSClientConfig: &tls.Config{InsecureSkipVerify: true},
		},
	}
	
	resp, err := client.Do(req)
	if err != nil {
		log.Printf("Failed to send telemetry: %v", err)
		return
	}
	defer resp.Body.Close()

	// Check response status
	if resp.StatusCode != http.StatusOK {
		log.Printf("API returned non-OK status: %d", resp.StatusCode)
		return
	}

	// Parse response
	var response MachineTelemetryResponseDto
	if err := json.NewDecoder(resp.Body).Decode(&response); err != nil {
		log.Printf("Failed to decode response: %v", err)
		return
	}

	// Log success
	log.Printf("Telemetry sent successfully: %s", response.Message)
}