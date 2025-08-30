#!/bin/bash
#
# NexusCore CI/CD Setup Script
# This script sets up the environment for CI/CD pipelines
#

set -euo pipefail

# Colors for output
readonly RED='\033[0;31m'
readonly GREEN='\033[0;32m'
readonly YELLOW='\033[1;33m'
readonly BLUE='\033[0;34m'
readonly NC='\033[0m' # No Color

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
        *)
            echo -e "[$timestamp] $message"
            ;;
    esac
}

# Function to check prerequisites
check_prerequisites() {
    print_message "INFO" "Checking prerequisites..."
    
    # Check Docker
    if ! command -v docker &> /dev/null; then
        print_message "ERROR" "Docker is not installed or not in PATH"
        exit 1
    fi
    
    # Check Docker Compose
    if ! command -v docker-compose &> /dev/null; then
        print_message "ERROR" "Docker Compose is not installed or not in PATH"
        exit 1
    fi
    
    # Check if Docker is running
    if ! docker info &> /dev/null; then
        print_message "ERROR" "Docker daemon is not running"
        exit 1
    fi
    
    print_message "SUCCESS" "All prerequisites are met"
}

# Function to setup environment files
setup_environment_files() {
    print_message "INFO" "Setting up environment files..."
    
    # Create .env.dev if it doesn't exist
    if [[ ! -f ".env.dev" ]]; then
        cp env.template .env.dev
        print_message "SUCCESS" "Created .env.dev"
    else
        print_message "INFO" ".env.dev already exists"
    fi
    
    # Create .env.staging if it doesn't exist
    if [[ ! -f ".env.staging" ]]; then
        cp env.template .env.staging
        print_message "SUCCESS" "Created .env.staging"
    else
        print_message "INFO" ".env.staging already exists"
    fi
    
    # Create .env.production if it doesn't exist
    if [[ ! -f ".env.production" ]]; then
        cp env.template .env.production
        print_message "SUCCESS" "Created .env.production"
    else
        print_message "INFO" ".env.production already exists"
    fi
    
    print_message "SUCCESS" "Environment files setup completed"
}

# Function to setup Git hooks
setup_git_hooks() {
    print_message "INFO" "Setting up Git hooks..."
    
    if [[ ! -d ".git" ]]; then
        print_message "WARNING" "Not a Git repository, skipping Git hooks setup"
        return
    fi
    
    # Create pre-commit hook
    cat > .git/hooks/pre-commit << 'EOF'
#!/bin/bash
# Pre-commit hook to check for sensitive files

echo "Running pre-commit checks..."

# Check for .env files
if git diff --cached --name-only | grep -E '\.env$|\.env\..*$'; then
    echo "ERROR: Environment files (.env*) should not be committed!"
    echo "Please remove them from staging area:"
    echo "  git reset HEAD .env*"
    exit 1
fi

# Check for hardcoded secrets
if git diff --cached | grep -i "password\|secret\|key" | grep -v "example\|template\|test"; then
    echo "WARNING: Potential hardcoded secrets detected!"
    echo "Please review the changes before committing."
    read -p "Continue anyway? (y/N): " -n 1 -r
    echo
    if [[ ! $REPLY =~ ^[Yy]$ ]]; then
        exit 1
    fi
fi

echo "Pre-commit checks passed!"
EOF

    chmod +x .git/hooks/pre-commit
    print_message "SUCCESS" "Git hooks setup completed"
}

# Function to setup CI/CD configuration
setup_cicd_config() {
    print_message "INFO" "Setting up CI/CD configuration..."
    
    # Create GitHub Actions workflow
    mkdir -p .github/workflows
    
    cat > .github/workflows/ci-cd.yml << 'EOF'
name: NexusCore CI/CD Pipeline

on:
  push:
    branches: [ main, develop ]
  pull_request:
    branches: [ main, develop ]

jobs:
  build:
    runs-on: ubuntu-latest
    
    steps:
    - uses: actions/checkout@v4
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v4
      with:
        dotnet-version: '9.0.x'
    
    - name: Restore dependencies
      run: dotnet restore
    
    - name: Build
      run: dotnet build --no-restore --configuration Release
    
    - name: Test
      run: dotnet test --no-build --verbosity normal --configuration Release
    
    - name: Build Docker image
      run: docker build -t nexuscore-api .
    
    - name: Run Docker container tests
      run: |
        docker run --rm nexuscore-api dotnet test
    
  deploy-staging:
    needs: build
    runs-on: ubuntu-latest
    if: github.ref == 'refs/heads/develop'
    
    steps:
    - uses: actions/checkout@v4
    
    - name: Deploy to staging
      run: |
        echo "Deploying to staging environment..."
        # Add your staging deployment logic here
    
  deploy-production:
    needs: build
    runs-on: ubuntu-latest
    if: github.ref == 'refs/heads/main'
    environment: production
    
    steps:
    - uses: actions/checkout@v4
    
    - name: Deploy to production
      run: |
        echo "Deploying to production environment..."
        # Add your production deployment logic here
EOF

    print_message "SUCCESS" "CI/CD configuration setup completed"
}

# Function to create deployment scripts
create_deployment_scripts() {
    print_message "INFO" "Creating deployment scripts..."
    
    # Create deployment script for staging
    cat > deploy-staging.sh << 'EOF'
#!/bin/bash
# NexusCore Staging Deployment Script

set -euo pipefail

echo "🚀 Deploying to staging environment..."

# Load staging environment
source .env.staging

# Build and deploy
docker-compose -f docker-compose.yml --env-file .env.staging up -d --build

echo "✅ Staging deployment completed!"
echo "🌐 API: http://localhost:$API_PORT"
echo "🐰 RabbitMQ: http://localhost:$RABBITMQ_PORT"
EOF

    chmod +x deploy-staging.sh
    
    # Create deployment script for production
    cat > deploy-production.sh << 'EOF'
#!/bin/bash
# NexusCore Production Deployment Script

set -euo pipefail

echo "🚀 Deploying to production environment..."

# Load production environment
source .env.production

# Build and deploy
docker-compose -f docker-compose.yml --env-file .env.production up -d --build

echo "✅ Production deployment completed!"
echo "🌐 API: http://localhost:$API_PORT"
echo "🐰 RabbitMQ: http://localhost:$RABBITMQ_PORT"
EOF

    chmod +x deploy-production.sh
    
    print_message "SUCCESS" "Deployment scripts created"
}

# Function to create monitoring setup
create_monitoring_setup() {
    print_message "INFO" "Creating monitoring setup..."
    
    # Create docker-compose override for monitoring
    cat > docker-compose.monitoring.yml << 'EOF'
# NexusCore Monitoring Stack
version: '3.8'

services:
  # Prometheus for metrics collection
  prometheus:
    image: prom/prometheus:latest
    container_name: nexuscore-prometheus
    ports:
      - "9090:9090"
    volumes:
      - ./monitoring/prometheus.yml:/etc/prometheus/prometheus.yml
      - prometheus-data:/prometheus
    command:
      - '--config.file=/etc/prometheus/prometheus.yml'
      - '--storage.tsdb.path=/prometheus'
      - '--web.console.libraries=/etc/prometheus/console_libraries'
      - '--web.console.templates=/etc/prometheus/consoles'
      - '--storage.tsdb.retention.time=200h'
      - '--web.enable-lifecycle'
    networks:
      - nexuscore-network
    restart: unless-stopped

  # Grafana for visualization
  grafana:
    image: grafana/grafana:latest
    container_name: nexuscore-grafana
    ports:
      - "3000:3000"
    environment:
      - GF_SECURITY_ADMIN_PASSWORD=admin
    volumes:
      - grafana-data:/var/lib/grafana
      - ./monitoring/grafana/dashboards:/etc/grafana/provisioning/dashboards
      - ./monitoring/grafana/datasources:/etc/grafana/provisioning/datasources
    networks:
      - nexuscore-network
    restart: unless-stopped
    depends_on:
      - prometheus

volumes:
  prometheus-data:
  grafana-data:

networks:
  nexuscore-network:
    external: true
EOF

    # Create monitoring directories
    mkdir -p monitoring/grafana/dashboards
    mkdir -p monitoring/grafana/datasources
    
    # Create Prometheus configuration
    cat > monitoring/prometheus.yml << 'EOF'
global:
  scrape_interval: 15s

scrape_configs:
  - job_name: 'nexuscore-api'
    static_configs:
      - targets: ['nexuscore-api:5000']
    metrics_path: '/metrics'
    scrape_interval: 5s

  - job_name: 'nexuscore-sqlserver'
    static_configs:
      - targets: ['nexuscore-sqlserver:1433']

  - job_name: 'nexuscore-rabbitmq'
    static_configs:
      - targets: ['nexuscore-rabbitmq:15672']
EOF

    print_message "SUCCESS" "Monitoring setup completed"
}

# Main execution
main() {
    print_message "SUCCESS" "Starting NexusCore CI/CD setup..."
    
    check_prerequisites
    setup_environment_files
    setup_git_hooks
    setup_cicd_config
    create_deployment_scripts
    create_monitoring_setup
    
    print_message "SUCCESS" "CI/CD setup completed successfully!"
    echo
    print_message "INFO" "Next steps:"
    print_message "INFO" "1. Edit environment files (.env.dev, .env.staging, .env.production)"
    print_message "INFO" "2. Customize CI/CD pipeline in .github/workflows/ci-cd.yml"
    print_message "INFO" "3. Configure monitoring in docker-compose.monitoring.yml"
    print_message "INFO" "4. Test deployment scripts: ./deploy-staging.sh"
    echo
    print_message "INFO" "Files created:"
    print_message "INFO" "  - .env.dev, .env.staging, .env.production"
    print_message "INFO" "  - .github/workflows/ci-cd.yml"
    print_message "INFO" "  - deploy-staging.sh, deploy-production.sh"
    print_message "INFO" "  - docker-compose.monitoring.yml"
    print_message "INFO" "  - monitoring/prometheus.yml"
}

# Run main function
main "$@"

