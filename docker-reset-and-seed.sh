#!/bin/bash
#
# NexusCore Docker Environment Reset and Seed Script
#
# This script resets the Docker environment (API, SQL Server, RabbitMQ), 
# applies migrations, and seeds data. It's designed to be production-ready
# and reads configuration from environment variables.
#
# Usage:
#   ./docker-reset-and-seed.sh [ENVIRONMENT_FILE] [--force]
#
# Examples:
#   ./docker-reset-and-seed.sh
#   ./docker-reset-and-seed.sh .env.production
#   ./docker-reset-and-seed.sh .env --force
#

set -euo pipefail

# Colors for output
readonly RED='\033[0;31m'
readonly GREEN='\033[0;32m'
readonly YELLOW='\033[1;33m'
readonly BLUE='\033[0;34m'
readonly CYAN='\033[0;36m'
readonly GRAY='\033[0;37m'
readonly NC='\033[0m' # No Color

# Configuration
ENVIRONMENT_FILE="${1:-.env}"
FORCE=false

# Parse command line arguments
if [[ "$#" -gt 0 ]]; then
    if [[ "$1" == "--force" ]]; then
        FORCE=true
        ENVIRONMENT_FILE="${2:-.env}"
    elif [[ "$2" == "--force" ]]; then
        FORCE=true
    fi
fi

# Function to print colored output
print_message() {
    local level="$1"
    local message="$2"
    local timestamp=$(date '+%H:%M:%S')
    
    case "$level" in
        "INFO")
            echo -e "[$timestamp] ${BLUE}INFO${NC}: $message"
            ;;
        "SUCCESS")
            echo -e "[$timestamp] ${GREEN}SUCCESS${NC}: $message"
            ;;
        "WARNING")
            echo -e "[$timestamp] ${YELLOW}WARNING${NC}: $message"
            ;;
        "ERROR")
            echo -e "[$timestamp] ${RED}ERROR${NC}: $message"
            ;;
        "DEBUG")
            echo -e "[$timestamp] ${GRAY}DEBUG${NC}: $message"
            ;;
        *)
            echo -e "[$timestamp] $message"
            ;;
    esac
}

# Function to load environment variables
load_environment_file() {
    local env_file="$1"
    
    if [[ ! -f "$env_file" ]]; then
        print_message "ERROR" "Environment file '$env_file' not found!"
        print_message "WARNING" "Please create a .env file with the required configuration."
        exit 1
    fi
    
    print_message "INFO" "Loading environment from '$env_file'..."
    
    # Export variables from .env file
    set -a
    source "$env_file"
    set +a
    
    print_message "SUCCESS" "Environment loaded successfully"
}

# Function to validate required environment variables
validate_required_environment_variables() {
    local required_vars=(
        "SA_PASSWORD"
        "SQL_SERVER_USER"
        "SQL_SERVER_PORT"
        "SQL_SERVER_CONTAINER"
        "RABBITMQ_USER"
        "RABBITMQ_PASS"
        "RABBITMQ_PORT"
        "RABBITMQ_CONTAINER"
        "API_CONTAINER"
        "API_PORT"
    )
    
    local missing_vars=()
    
    for var in "${required_vars[@]}"; do
        if [[ -z "${!var:-}" ]]; then
            missing_vars+=("$var")
        fi
    done
    
    if [[ ${#missing_vars[@]} -gt 0 ]]; then
        print_message "ERROR" "Missing required environment variables:"
        for var in "${missing_vars[@]}"; do
            print_message "ERROR" "  - $var"
        done
        print_message "WARNING" "Please check your .env file."
        exit 1
    fi
    
    print_message "SUCCESS" "All required environment variables are set"
}

# Function to get environment variable with fallback
get_env_var() {
    local name="$1"
    local default="${2:-}"
    local value="${!name:-}"
    
    if [[ -z "$value" ]]; then
        value="$default"
    fi
    
    echo "$value"
}

# Function to wait for SQL Server to be ready
wait_for_sql_server() {
    local max_attempts=15
    local attempt=1
    
    print_message "INFO" "Waiting for SQL Server to be ready..."
    sleep 30
    
    print_message "INFO" "Checking SQL Server status..."
    
    while [[ $attempt -le $max_attempts ]]; do
        print_message "INFO" "  Attempt $attempt/$max_attempts - Checking SQL Server connection..."
        
        if docker exec "$SQL_SERVER_CONTAINER" /opt/mssql-tools/bin/sqlcmd \
            -S localhost \
            -U "$SQL_SERVER_USER" \
            -P "$SA_PASSWORD" \
            -Q "SELECT 1" \
            -h -1 >/dev/null 2>&1; then
            print_message "SUCCESS" "  SQL Server is ready!"
            return 0
        else
            print_message "WARNING" "  SQL Server not ready yet..."
        fi
        
        if [[ $attempt -lt $max_attempts ]]; then
            print_message "INFO" "  Waiting 10 seconds before next attempt..."
            sleep 10
        fi
        
        ((attempt++))
    done
    
    print_message "ERROR" "SQL Server failed to start within expected time ($((max_attempts * 10)) seconds)"
    return 1
}

# Function to apply seed data
apply_seed_data() {
    print_message "INFO" "Applying seed data..."
    
    if docker exec -i "$SQL_SERVER_CONTAINER" /opt/mssql-tools/bin/sqlcmd \
        -S localhost \
        -U "$SQL_SERVER_USER" \
        -P "$SA_PASSWORD" \
        -i /tmp/seed-data.sql; then
        print_message "SUCCESS" "Seed data applied successfully!"
    else
        print_message "WARNING" "Could not apply seed data via SQL script, but C# seeding should handle it"
    fi
}

# Function to show container status
show_container_status() {
    print_message "INFO" "Container Status:"
    docker-compose ps
}

# Function to show API logs
show_api_logs() {
    print_message "INFO" "Recent API Logs:"
    if ! docker logs "$API_CONTAINER" --tail 20; then
        print_message "WARNING" "Could not retrieve API logs"
    fi
}

# Function to show connection information
show_connection_info() {
    print_message "SUCCESS" "Setup completed successfully!"
    echo
    print_message "INFO" "Connection Information:"
    print_message "SUCCESS" "  API: http://localhost:$API_PORT"
    print_message "SUCCESS" "  RabbitMQ Management: http://localhost:$RABBITMQ_PORT ($RABBITMQ_USER/$RABBITMQ_PASS)"
    print_message "SUCCESS" "  SQL Server: localhost,$SQL_SERVER_PORT ($SQL_SERVER_USER/$SA_PASSWORD)"
    echo
    print_message "INFO" "Useful Commands:"
    print_message "INFO" "  View real-time logs: docker-compose logs -f"
    print_message "INFO" "  Stop containers: docker-compose down"
    print_message "INFO" "  View container status: docker-compose ps"
    print_message "INFO" "  Test API health: curl http://localhost:$API_PORT/health"
}

# Main execution
main() {
    print_message "SUCCESS" "Starting NexusCore Docker Reset and Seed Process..."
    print_message "INFO" "Environment: $ENVIRONMENT_FILE"
    
    # Load and validate environment
    load_environment_file "$ENVIRONMENT_FILE"
    validate_required_environment_variables
    
    # Set configuration from environment
    SA_PASSWORD="${SA_PASSWORD}"
    SQL_SERVER_USER="$(get_env_var 'SQL_SERVER_USER' 'sa')"
    SQL_SERVER_PORT="$(get_env_var 'SQL_SERVER_PORT' '1433')"
    SQL_SERVER_CONTAINER="$(get_env_var 'SQL_SERVER_CONTAINER' 'nexuscore-sqlserver')"
    RABBITMQ_USER="$(get_env_var 'RABBITMQ_USER' 'guest')"
    RABBITMQ_PASS="$(get_env_var 'RABBITMQ_PASS' 'guest')"
    RABBITMQ_PORT="$(get_env_var 'RABBITMQ_PORT' '15672')"
    RABBITMQ_CONTAINER="$(get_env_var 'RABBITMQ_CONTAINER' 'nexuscore-rabbitmq')"
    API_CONTAINER="$(get_env_var 'API_CONTAINER' 'nexuscore-api')"
    API_PORT="$(get_env_var 'API_PORT' '5000')"
    
    print_message "INFO" "SQL Server: $SQL_SERVER_CONTAINER:$SQL_SERVER_PORT"
    print_message "INFO" "RabbitMQ: $RABBITMQ_CONTAINER:$RABBITMQ_PORT"
    print_message "INFO" "API: $API_CONTAINER:$API_PORT"
    
    # Confirmation prompt (unless --force is used)
    if [[ "$FORCE" != "true" ]]; then
        print_message "WARNING" "This will reset your entire Docker environment and delete all data!"
        read -p "Are you sure you want to continue? (y/N): " -n 1 -r
        echo
        if [[ ! $REPLY =~ ^[Yy]$ ]]; then
            print_message "WARNING" "Operation cancelled by user"
            exit 0
        fi
    fi
    
    # Stop and remove existing containers
    print_message "INFO" "Stopping existing containers..."
    if ! docker-compose down; then
        print_message "WARNING" "Warning: docker-compose down returned exit code $?"
    fi
    
    # Remove existing volumes to start fresh
    print_message "INFO" "Removing existing volumes..."
    local volumes=("nexuscore_sqlserver-data" "nexuscore_rabbitmq-data")
    
    for volume in "${volumes[@]}"; do
        if docker volume rm "$volume" 2>/dev/null; then
            print_message "SUCCESS" "  Removed volume: $volume"
        else
            print_message "INFO" "  Volume not found: $volume"
        fi
    done
    
    # Start fresh containers
    print_message "INFO" "Starting fresh containers..."
    if ! docker-compose up -d; then
        print_message "ERROR" "Failed to start containers with docker-compose up -d"
        exit 1
    fi
    
    # Wait for SQL Server to be ready
    if ! wait_for_sql_server; then
        exit 1
    fi
    
    # Wait for API to start and apply migrations
    print_message "INFO" "Waiting for API to start and apply migrations..."
    sleep 90
    
    # Apply seed data
    apply_seed_data
    
    # Show status and logs
    show_container_status
    show_api_logs
    
    # Show connection information
    show_connection_info
}

# Error handling
trap 'print_message "ERROR" "An error occurred on line $LINENO. Exit code: $?" >&2' ERR

# Run main function
main "$@"

