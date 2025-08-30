# NexusCore Production-Ready Docker Scripts

## نظرة عامة / Overview

This repository contains production-ready scripts for managing the NexusCore Docker environment. The scripts are designed to be secure, configurable, and suitable for both development and production use.

## الملفات / Files

### Core Scripts
- **`docker-reset-and-seed.ps1`** - PowerShell script for Windows developers
- **`docker-reset-and-seed.sh`** - Bash script for Linux/macOS developers
- **`env.template`** - Environment configuration template
- **`docker-compose.yml`** - Updated Docker Compose with environment variables

### Documentation
- **`PRODUCTION_SCRIPTS_README.md`** - This file
- **`SEEDING_TROUBLESHOOTING.md`** - Troubleshooting guide for seeding issues

## المميزات / Features

### ✅ Production-Ready
- **Environment Variables**: No hardcoded secrets
- **Error Handling**: Comprehensive error handling and logging
- **Validation**: Required environment variable validation
- **Logging**: Structured logging with timestamps and colors
- **Safety**: Confirmation prompts (can be bypassed with --force)

### ✅ Cross-Platform
- **PowerShell**: Windows developers
- **Bash**: Linux/macOS developers
- **Same Logic**: Both scripts implement identical functionality

### ✅ DevOps Best Practices
- **Fail Fast**: Scripts fail quickly on errors
- **Retry Logic**: Intelligent retry for SQL Server startup
- **Status Reporting**: Container status and health checks
- **Logging**: Comprehensive logging for debugging

## الإعداد / Setup

### 1. إنشاء ملف البيئة / Create Environment File

```bash
# Copy the template
cp env.template .env

# Edit the .env file with your values
nano .env
```

### 2. تحديث القيم / Update Values

```bash
# Required variables (update these)
SA_PASSWORD=YourSecurePassword123
SQL_SERVER_USER=sa
SQL_SERVER_PORT=1433
SQL_SERVER_CONTAINER=nexuscore-sqlserver

RABBITMQ_USER=admin
RABBITMQ_PASS=SecurePassword456
RABBITMQ_PORT=15672
RABBITMQ_CONTAINER=nexuscore-rabbitmq

API_CONTAINER=nexuscore-api
API_PORT=5000
```

### 3. تعيين الصلاحيات / Set Permissions

```bash
# For Linux/macOS
chmod +x docker-reset-and-seed.sh

# For Windows (PowerShell)
# No additional permissions needed
```

## الاستخدام / Usage

### PowerShell (Windows)

```powershell
# Basic usage
.\docker-reset-and-seed.ps1

# With custom environment file
.\docker-reset-and-seed.ps1 -Environment .env.production

# Skip confirmation prompt
.\docker-reset-and-seed.ps1 -Force

# Custom environment with force
.\docker-reset-and-seed.ps1 -Environment .env.staging -Force
```

### Bash (Linux/macOS)

```bash
# Basic usage
./docker-reset-and-seed.sh

# With custom environment file
./docker-reset-and-seed.sh .env.production

# Skip confirmation prompt
./docker-reset-and-seed.sh --force

# Custom environment with force
./docker-reset-and-seed.sh .env.staging --force
```

## المتغيرات البيئية / Environment Variables

### Required Variables

| Variable | Description | Default | Example |
|----------|-------------|---------|---------|
| `SA_PASSWORD` | SQL Server SA password | - | `SecurePass123!` |
| `SQL_SERVER_USER` | SQL Server username | `sa` | `sa` |
| `SQL_SERVER_PORT` | SQL Server port | `1433` | `1433` |
| `SQL_SERVER_CONTAINER` | SQL Server container name | `nexuscore-sqlserver` | `nexuscore-sqlserver` |
| `RABBITMQ_USER` | RabbitMQ username | `guest` | `admin` |
| `RABBITMQ_PASS` | RabbitMQ password | `guest` | `SecurePass456!` |
| `RABBITMQ_PORT` | RabbitMQ management port | `15672` | `15672` |
| `RABBITMQ_CONTAINER` | RabbitMQ container name | `nexuscore-rabbitmq` | `nexuscore-rabbitmq` |
| `API_CONTAINER` | API container name | `nexuscore-api` | `nexuscore-api` |
| `API_PORT` | API port | `5000` | `5000` |

### Optional Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `DB_ENABLED` | Enable database operations | `true` |
| `NEXUSCORE_CONNECTION_STRING` | Custom connection string | Auto-generated |

## ما يفعله السكريبت / What the Script Does

### 1. **Environment Setup**
- Loads configuration from `.env` file
- Validates all required environment variables
- Sets up configuration object

### 2. **Container Management**
- Stops existing containers (`docker-compose down`)
- Removes volumes for fresh start
- Starts fresh containers (`docker-compose up -d`)

### 3. **Health Checks**
- Waits for SQL Server to be ready (retry logic)
- Waits for API migrations to complete
- Validates container health

### 4. **Data Seeding**
- Applies SQL seed data via `sqlcmd`
- Falls back to C# seeding if SQL fails
- Reports seeding status

### 5. **Status Reporting**
- Shows container status
- Displays recent API logs
- Provides connection information

## أمثلة على الاستخدام / Usage Examples

### Development Environment

```bash
# Create development environment
cp env.template .env.dev

# Edit .env.dev with development values
SA_PASSWORD=DevPassword123
RABBITMQ_USER=dev
RABBITMQ_PASS=devpass

# Run with development config
./docker-reset-and-seed.sh .env.dev
```

### Production Environment

```bash
# Create production environment
cp env.template .env.prod

# Edit .env.prod with production values
SA_PASSWORD=ProdSecurePassword789!
RABBITMQ_USER=prodadmin
RABBITMQ_PASS=ProdSecurePass456!

# Run with production config (force to skip prompts)
./docker-reset-and-seed.sh .env.prod --force
```

### Staging Environment

```bash
# Create staging environment
cp env.template .env.staging

# Edit .env.staging with staging values
SA_PASSWORD=StagingPass456
RABBITMQ_USER=staging
RABBITMQ_PASS=stagingpass

# Run with staging config
./docker-reset-and-seed.sh .env.staging
```

## الأمان / Security

### ✅ Security Features
- **No Hardcoded Secrets**: All secrets come from environment variables
- **Environment Isolation**: Different configs for different environments
- **Secure Defaults**: Sensible defaults that can be overridden
- **Input Validation**: Validates all environment variables before use

### 🔒 Security Best Practices
1. **Never commit `.env` files** to version control
2. **Use strong passwords** for production environments
3. **Rotate credentials** regularly
4. **Limit access** to production environment files
5. **Use secrets management** for production deployments

## استكشاف الأخطاء / Troubleshooting

### Common Issues

#### 1. **Environment File Not Found**
```bash
ERROR: Environment file '.env' not found!
```
**Solution**: Create `.env` file from `env.template`

#### 2. **Missing Environment Variables**
```bash
ERROR: Missing required environment variables:
  - SA_PASSWORD
```
**Solution**: Add missing variables to `.env` file

#### 3. **SQL Server Connection Failed**
```bash
ERROR: SQL Server failed to start within expected time
```
**Solution**: Check Docker resources, increase wait time

#### 4. **Permission Denied (Linux/macOS)**
```bash
bash: ./docker-reset-and-seed.sh: Permission denied
```
**Solution**: `chmod +x docker-reset-and-seed.sh`

### Debug Mode

```bash
# PowerShell (Windows)
$env:PSDebugPreference = "Continue"
.\docker-reset-and-seed.ps1

# Bash (Linux/macOS)
bash -x ./docker-reset-and-seed.sh
```

## التطوير / Development

### Adding New Features

1. **Update both scripts** (PowerShell and Bash)
2. **Add new environment variables** to `env.template`
3. **Update validation** in both scripts
4. **Test on both platforms**
5. **Update documentation**

### Script Structure

```
Script Structure:
├── Configuration & Setup
├── Environment Loading
├── Variable Validation
├── Main Execution
│   ├── Container Management
│   ├── Health Checks
│   ├── Data Seeding
│   └── Status Reporting
└── Error Handling
```

## الدعم / Support

### Getting Help

1. **Check logs**: Scripts provide detailed logging
2. **Review environment**: Ensure all variables are set
3. **Check Docker**: Ensure Docker is running
4. **Review documentation**: Check this README and troubleshooting guide

### Contributing

1. **Follow patterns**: Maintain consistency between PowerShell and Bash
2. **Add validation**: Validate new environment variables
3. **Update docs**: Keep documentation current
4. **Test thoroughly**: Test on both platforms

## الخلاصة / Summary

These production-ready scripts provide:

- ✅ **Security**: No hardcoded secrets
- ✅ **Flexibility**: Environment-based configuration
- ✅ **Reliability**: Comprehensive error handling
- ✅ **Cross-Platform**: Works on Windows, Linux, and macOS
- ✅ **Production-Ready**: Suitable for staging and production use

### Quick Start

```bash
# 1. Copy environment template
cp env.template .env

# 2. Edit .env with your values
nano .env

# 3. Run the script
./docker-reset-and-seed.sh  # Linux/macOS
# or
.\docker-reset-and-seed.ps1  # Windows
```

---

**تم إنشاء هذه السكريبتات بواسطة NexusCore AI Assistant** 🚀

