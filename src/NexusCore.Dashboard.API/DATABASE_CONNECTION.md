# Database Connection Configuration

This application supports SQL Server connections on both Windows and Linux platforms.

## Connection String Format

The connection string follows the standard SQL Server format:
```
Server=<server>,<port>;Database=<database>;User Id=<user>;Password=<password>;MultipleActiveResultSets=true;TrustServerCertificate=True;
```

## Platform-Specific Differences

### Windows
- Default port notation: `Server=localhost,1433`
- Named instances: `Server=localhost\SQLEXPRESS`

### Linux
- Default port notation: `Server=localhost` or `Server=localhost,1433`
- For Docker containers: `Server=host.docker.internal,1433`

## Configuration Methods

### Method 1: Environment Variable (Recommended)
Set the `NEXUSCORE_CONNECTION_STRING` environment variable:

**Windows (PowerShell):**
```powershell
$env:NEXUSCORE_CONNECTION_STRING="Server=localhost,1433;Database=NexusCore;User Id=sa;Password=YourPassword;MultipleActiveResultSets=true;TrustServerCertificate=True;"
```

**Linux/macOS (Bash):**
```bash
export NEXUSCORE_CONNECTION_STRING="Server=localhost;Database=NexusCore;User Id=sa;Password=YourPassword;MultipleActiveResultSets=true;TrustServerCertificate=True;"
```

### Method 2: appsettings.json
Update the connection string in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=NexusCore;User Id=sa;Password=YourPassword;MultipleActiveResultSets=true;TrustServerCertificate=True;"
  }
}
```

### Method 3: User Secrets (Development Only)
For development, use .NET user secrets:
```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=NexusCore;User Id=sa;Password=YourPassword;MultipleActiveResultSets=true;TrustServerCertificate=True;"
```

## Docker Considerations

When running the application in Docker:

### From Windows Docker Desktop
```yaml
environment:
  - NEXUSCORE_CONNECTION_STRING=Server=host.docker.internal,1433;Database=NexusCore;User Id=sa;Password=YourPassword;MultipleActiveResultSets=true;TrustServerCertificate=True;
```

### From Linux Docker
```yaml
environment:
  - NEXUSCORE_CONNECTION_STRING=Server=172.17.0.1,1433;Database=NexusCore;User Id=sa;Password=YourPassword;MultipleActiveResultSets=true;TrustServerCertificate=True;
```

## SQL Server in Docker

To run SQL Server in Docker (works on both platforms):

```bash
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourStrongPassword!" \
   -p 1433:1433 --name sql-server \
   -d mcr.microsoft.com/mssql/server:2022-latest
```

## Security Notes

1. **Never commit passwords to source control**
2. Use environment variables or user secrets for sensitive data
3. Consider using Azure Key Vault or similar services in production
4. Use strong passwords (mix of uppercase, lowercase, numbers, and symbols)

## Troubleshooting

### Connection Refused
- Ensure SQL Server is running
- Check if port 1433 is open
- On Linux, ensure SQL Server is configured to accept TCP/IP connections

### Authentication Failed
- Verify username and password
- Ensure SQL Server authentication is enabled (not just Windows authentication)
- Check if the user has proper permissions

### Certificate Issues
- `TrustServerCertificate=True` bypasses certificate validation (development only)
- For production, use proper SSL certificates
