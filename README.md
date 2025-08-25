# NexusCore - Enterprise Industrial IoT Platform

## Overview
NexusCore is a sophisticated Industrial IoT platform designed to provide comprehensive machine monitoring, management, and automation capabilities. Built with modern architecture principles and robust technologies, it offers a scalable and reliable solution for industrial automation needs.

## Key Features
- **Machine Management**
  - Real-time monitoring and control
  - Serial number-based identification
  - Automatic Registration
  - Temperature and status tracking
  - Company/branch association

- **Data Processing**
  - Real-time data collection and analysis
  - Caching mechanism for optimal performance
  - Comprehensive machine details querying
  - Temperature data representation

- **Integration**
  - RabbitMQ messaging system
  - ESP32 device support
  - Recipe machine integration
  - API endpoints for external systems

## Architecture
- Domain-Driven Design (DDD)
- Clean Architecture
- CQRS Pattern
- Event-Driven Architecture

## Technology Stack
- **.NET 9.0**
- **SQL Server**
- **RabbitMQ**
- **Docker**
- **GitLab CI/CD**

## Getting Started

### Prerequisites
- .NET 9.0 SDK
- SQL Server
- RabbitMQ Server
- Docker (optional)

### Installation
1. Clone the repository:
```bash
git clone https://gitlab.com/nawafmahsoun/nexuscore.git
cd NexusCore
```

2. Configure the environment:
- Copy `.env.example` to `.env`
- Update database connection strings
- Configure RabbitMQ settings

3. Run the application:
```bash
dotnet restore
dotnet build
dotnet run --project src/NexusCore.AppHost/NexusCore.AppHost.csproj
```

### Docker Setup
```bash
docker-compose -f docker-compose.dev.yml up -d
```

## Project Structure
```
NexusCore/
├── src/
│   ├── Core/
│   │   ├── NexusCore.Application/
│   │   ├── NexusCore.Core/
│   │   ├── NexusCore.Domain/
│   │   └── NexusCore.Utilities/
│   ├── Infrastructure/
│   │   ├── NexusCore.Infrastructure/
│   │   └── NexusCore.Messaging.RabbitMQ/
│   ├── NexusCore.AppHost/
│   ├── NexusCore.Dashboard.API/
│   └── NexusCore.Query/
└── Tests/
    ├── NexusCore.Application.Tests/
    ├── NexusCore.Dashboard.API.Tests/
    └── NexusCore.Tests/
```

## Development

### API Documentation
API documentation and testing guides are available in:
- `API_TESTING_GUIDE.md`
- `API_TESTING_README.md`

### Integration Guides
- ESP32 Integration: `ESP32_RabbitMQ_Integration_Guide.md`
- Recipe Machine Integration: `RECIPE_MACHINE_INTEGRATION_IMPLEMENTATION.md`

### Testing
```bash
# Run all tests
dotnet test

# Run specific test suite
./Tests/run-machine-monitoring-tests.ps1
```

## Deployment

### Docker Deployment
Refer to `DOCKER_DEVELOPMENT_SETUP.md` for detailed Docker deployment instructions.

### CI/CD
The project uses GitLab CI/CD for automated testing and deployment. Pipeline configurations are available in `.gitlab-ci.yml`.

## Monitoring and Maintenance

### Performance Monitoring
- Built-in performance monitoring tools
- Machine status tracking
- Temperature monitoring
- Connection state management

### Logging
Comprehensive logging implementation as documented in `LOG_MESSAGES_IMPLEMENTATION_SUMMARY.md`.

## License
Proprietary - All rights reserved

## Support
For support and inquiries, please contact the development team or create an issue in the GitLab repository.

## Contributing
Please read our contributing guidelines before submitting pull requests to the project.

## Acknowledgments
Special thanks to all contributors and team members who have helped make NexusCore a robust Industrial IoT platform.