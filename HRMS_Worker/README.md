# HRMS Worker Service

> A lightweight .NET 9 Worker Service that orchestrates scheduled background tasks for the HRMS (Human Resource Management System) by calling API endpoints.

[![.NET Version](https://img.shields.io/badge/.NET-9.0-512BD4)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

## ?? Table of Contents

- [Overview](#overview)
- [Architecture](#architecture)
- [Features](#features)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Configuration](#configuration)
- [Workers](#workers)
- [Deployment](#deployment)
- [Monitoring](#monitoring)
- [Troubleshooting](#troubleshooting)
- [Development](#development)

## ?? Overview

HRMS Worker is a standalone background service that acts as a **scheduler** for recurring tasks in the HRMS system. Instead of duplicating business logic, it makes authenticated HTTP calls to the HRMS API, ensuring:

- ? **Single Source of Truth**: Business logic lives only in the API
- ? **Lightweight Design**: Minimal dependencies and resource usage
- ? **Easy Maintenance**: Changes to business logic don't require worker updates
- ? **Better Security**: Token-based authentication with service accounts
- ? **Scalability**: API and Worker can scale independently

## ??? Architecture

```
??????????????????????????????????????????????
?  HRMS_Worker (.NET 9 Worker Service)       ?
?                                            ?
?  ???????????????????????????????????????? ?
?  ?  Background Workers                  ? ?
?  ?  • AttendanceRecalculationWorker    ? ?
?  ?  • RegularizationReminderWorker     ? ?
?  ?  • LeaveManagementWorker            ? ?
?  ?  • LogSyncWorker                    ? ?
?  ???????????????????????????????????????? ?
?                 ?                          ?
?  ???????????????????????????????????????? ?
?  ?  HttpClient (Named Client)           ? ?
?  ?  • Authentication: Bearer Token      ? ?
?  ?  • Timeout: 10 minutes               ? ?
?  ???????????????????????????????????????? ?
????????????????????????????????????????????
                  ?
                  ? HTTPS + JWT Token
                  ?
??????????????????????????????????????????????
?  HRMS_API (.NET 9 Web API)                 ?
?                                            ?
?  ???????????????????????????????????????? ?
?  ?  Background Job Controllers          ? ?
?  ?  • /api/schedulers/run-attendance-   ? ?
?  ?    recalc                             ? ?
?  ?  • /api/schedulers/run-              ? ?
?  ?    regularization-reminder           ? ?
?  ?  • /api/leave/background-jobs/*      ? ?
?  ???????????????????????????????????????? ?
?                 ?                          ?
?  ???????????????????????????????????????? ?
?  ?  Application Services                ? ?
?  ???????????????????????????????????????? ?
?                 ?                          ?
?  ???????????????????????????????????????? ?
?  ?  Data Repositories                   ? ?
?  ???????????????????????????????????????? ?
?                 ?                          ?
?  ???????????????????????????????????????? ?
?  ?  PostgreSQL Database                 ? ?
?  ???????????????????????????????????????? ?
??????????????????????????????????????????????
```

## ? Features

### Core Capabilities

- **Time-based Scheduling**: Execute tasks at specific times with timezone support
- **Graceful Shutdown**: Proper cancellation token handling for safe stops
- **Retry Logic**: Automatic retry on transient failures
- **Comprehensive Logging**: Structured logging with multiple log levels
- **Cross-Platform**: Runs on Windows, Linux, and containers

### Supported Background Jobs

1. **Attendance Recalculation** - Daily recalculation of employee attendance
2. **Regularization Reminders** - Automated reminders for pending attendance regularizations
3. **Leave Management** - Monthly accruals and yearly entitlement processes
4. **Log Sync** - (Optional) Sync application logs to external storage

## ?? Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) or later
- Access to HRMS API (running and accessible)
- Service account credentials with appropriate permissions

## ?? Getting Started

### 1. Clone the Repository

```bash
git clone https://dev.azure.com/KryptosPOC/Kryptos_HRMS/_git/Kryptos_HRMS_API
cd Kryptos_HRMS_API/HRMS_Worker
```

### 2. Configure Application Settings

Edit `appsettings.json`:

```json
{
  "HrmsApi": {
    "BaseUrl": "https://your-api-domain.com",
    "ServiceAccountToken": "YOUR_SERVICE_ACCOUNT_JWT_TOKEN"
  },
  "WorkerSchedules": {
    "AttendanceRecalculation": {
      "Enabled": true,
      "Schedule": "08:00",
      "Timezone": "Asia/Kolkata"
    },
    "RegularizationReminder": {
      "Enabled": true,
      "Schedule": "09:00",
      "Timezone": "Asia/Kolkata"
    },
    "LeaveManagement": {
      "Enabled": true,
      "Schedule": "00:00",
      "Timezone": "Asia/Kolkata"
    },
    "LogSync": {
      "Enabled": false
    }
  }
}
```

### 3. Generate Service Account Token

Create a system user in your HRMS database and generate a JWT token:

```bash
# Call your API's auth endpoint
curl -X POST https://your-api-domain.com/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "username": "system.worker@company.com",
    "password": "secure-password"
  }'
```

Copy the `accessToken` from the response and use it in `appsettings.json`.

### 4. Run Locally

```bash
# Build the project
dotnet build

# Run the worker
dotnet run
```

Or with hot reload during development:

```bash
dotnet watch run
```

## ?? Configuration

### API Configuration

| Setting | Description | Required | Default |
|---------|-------------|----------|---------|
| `HrmsApi:BaseUrl` | Base URL of the HRMS API | Yes | - |
| `HrmsApi:ServiceAccountToken` | JWT token for authentication | Yes | - |

### Worker Schedules

Each worker can be configured with:

| Setting | Description | Format | Example |
|---------|-------------|--------|---------|
| `Enabled` | Enable/disable the worker | boolean | `true` |
| `Schedule` | Time to run (24-hour format) | HH:mm | `"08:00"` |
| `Timezone` | IANA timezone identifier | string | `"Asia/Kolkata"` |

### Logging Configuration

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.Hosting.Lifetime": "Information",
      "System.Net.Http.HttpClient": "Information",
      "HRMS_Worker": "Information"
    }
  }
}
```

## ?? Workers

### 1. AttendanceRecalculationWorker

**Purpose**: Recalculates employee attendance for the previous day

**Default Schedule**: 08:00 IST  
**API Endpoint**: `POST /api/schedulers/run-attendance-recalc`

**What it does**:
- Runs daily at configured time
- Sends request to API with previous day's date
- API processes attendance records, merges biometric and web punches
- Calculates working hours, break hours, and attendance status

**Configuration**:
```json
{
  "AttendanceRecalculation": {
    "Enabled": true,
    "Schedule": "08:00",
    "Timezone": "Asia/Kolkata"
  }
}
```

### 2. RegularizationReminderWorker

**Purpose**: Sends reminders to employees with pending attendance regularizations

**Default Schedule**: 09:00 IST  
**API Endpoint**: `POST /api/schedulers/run-regularization-reminder`

**What it does**:
- Identifies employees with attendance irregularities
- Sends email and push notifications
- Provides links to regularization portal

**Configuration**:
```json
{
  "RegularizationReminder": {
    "Enabled": true,
    "Schedule": "09:00",
    "Timezone": "Asia/Kolkata"
  }
}
```

### 3. LeaveManagementWorker

**Purpose**: Handles scheduled leave management tasks

**Default Schedule**: 00:00 IST (Midnight)  
**API Endpoints**:
- `POST /api/leave/background-jobs/monthly-accrual-credits` (1st of month)
- `POST /api/leave/background-jobs/yearly-entitlement-reset` (Jan 1st)
- `POST /api/leave/background-jobs/yearly-carry-forward` (Dec 31st)

**What it does**:
- **Monthly (Day 1)**: Credits monthly leave accruals to all employees
- **Yearly (Jan 1)**: Resets annual leave entitlements
- **Yearly (Dec 31)**: Processes carry-forward leaves to next year

**Configuration**:
```json
{
  "LeaveManagement": {
    "Enabled": true,
    "Schedule": "00:00",
    "Timezone": "Asia/Kolkata"
  }
}
```

### 4. LogSyncWorker

**Purpose**: Placeholder for log synchronization

**Status**: Currently disabled  
**Note**: Can be implemented when log sync API endpoint is available

## ?? Deployment

### Option 1: Windows Service

1. **Publish the application**:
```powershell
dotnet publish -c Release -o C:\HRMS\Worker
```

2. **Install as Windows Service**:
```powershell
sc.exe create "HRMS Worker Service" binPath="C:\HRMS\Worker\HRMS_Worker.exe"
sc.exe start "HRMS Worker Service"
```

3. **Configure to start automatically**:
```powershell
sc.exe config "HRMS Worker Service" start=auto
```

### Option 2: Linux systemd Service

1. **Publish the application**:
```bash
dotnet publish -c Release -o /opt/hrms-worker
```

2. **Create systemd service file** (`/etc/systemd/system/hrms-worker.service`):
```ini
[Unit]
Description=HRMS Worker Service
After=network.target

[Service]
Type=notify
WorkingDirectory=/opt/hrms-worker
ExecStart=/opt/hrms-worker/HRMS_Worker
Restart=always
RestartSec=10
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=DOTNET_PRINT_TELEMETRY_MESSAGE=false

[Install]
WantedBy=multi-user.target
```

3. **Enable and start**:
```bash
sudo systemctl daemon-reload
sudo systemctl enable hrms-worker
sudo systemctl start hrms-worker
sudo systemctl status hrms-worker
```

### Option 3: Docker Container

1. **Create Dockerfile**:
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["HRMS_Worker/HRMS_Worker.csproj", "HRMS_Worker/"]
RUN dotnet restore "HRMS_Worker/HRMS_Worker.csproj"
COPY . .
WORKDIR "/src/HRMS_Worker"
RUN dotnet build "HRMS_Worker.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "HRMS_Worker.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HRMS_Worker.dll"]
```

2. **Build and run**:
```bash
docker build -t hrms-worker:latest .
docker run -d --name hrms-worker \
  -e HrmsApi__BaseUrl=https://api.example.com \
  -e HrmsApi__ServiceAccountToken=your-token \
  --restart unless-stopped \
  hrms-worker:latest
```

### Option 4: Kubernetes

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: hrms-worker
spec:
  replicas: 1
  selector:
    matchLabels:
      app: hrms-worker
  template:
    metadata:
      labels:
        app: hrms-worker
    spec:
      containers:
      - name: hrms-worker
        image: hrms-worker:latest
        env:
        - name: HrmsApi__BaseUrl
          valueFrom:
            configMapKeyRef:
              name: hrms-config
              key: api-url
        - name: HrmsApi__ServiceAccountToken
          valueFrom:
            secretKeyRef:
              name: hrms-secrets
              key: worker-token
        resources:
          requests:
            memory: "128Mi"
            cpu: "100m"
          limits:
            memory: "256Mi"
            cpu: "500m"
```

## ?? Monitoring

### View Logs

**Windows Service**:
```powershell
# View logs in Event Viewer
eventvwr.msc
# Navigate to: Windows Logs > Application
```

**Linux systemd**:
```bash
# View real-time logs
sudo journalctl -u hrms-worker -f

# View recent logs
sudo journalctl -u hrms-worker -n 100

# Filter by date
sudo journalctl -u hrms-worker --since "2024-01-01" --until "2024-01-02"
```

**Docker**:
```bash
# View real-time logs
docker logs -f hrms-worker

# View last 100 lines
docker logs --tail 100 hrms-worker
```

### Log Levels

The application uses structured logging:

- **Information**: Normal operation, worker execution status
- **Warning**: Non-critical issues (e.g., timezone conversion failures)
- **Error**: Failed API calls, exceptions during execution
- **Critical**: Fatal errors preventing worker startup

### Key Metrics to Monitor

- Worker execution count and success rate
- API response times
- Failed API calls and retry attempts
- Worker process uptime

## ?? Troubleshooting

### Worker Not Starting

**Problem**: Service fails to start

**Solutions**:
1. Check configuration file exists and is valid JSON
2. Verify `HrmsApi:BaseUrl` is accessible from worker environment
3. Validate `HrmsApi:ServiceAccountToken` is present
4. Review logs for startup errors

```bash
# Test configuration
dotnet run --environment Development
```

### API Authentication Failures

**Problem**: HTTP 401 Unauthorized errors

**Solutions**:
1. Verify token is valid and not expired
2. Check token has required permissions
3. Ensure API is configured to accept the service account
4. Generate new token if expired

```bash
# Test API authentication
curl -H "Authorization: Bearer YOUR_TOKEN" \
  https://your-api-domain.com/api/health
```

### Worker Not Executing at Scheduled Time

**Problem**: Tasks not running when expected

**Solutions**:
1. Verify `Enabled` is set to `true`
2. Check `Schedule` format is correct (HH:mm)
3. Confirm timezone is valid
4. Review logs for scheduler information

```json
{
  "WorkerSchedules": {
    "AttendanceRecalculation": {
      "Enabled": true,
      "Schedule": "08:00",
      "Timezone": "Asia/Kolkata"
    }
  }
}
```

### High API Timeout Errors

**Problem**: Frequent timeout errors

**Solutions**:
1. Increase `HttpClient` timeout in `WorkerServiceExtensions.cs`
2. Check API performance and database response times
3. Reduce data processing batch sizes in API
4. Consider running jobs during off-peak hours

### Memory Issues

**Problem**: Worker consuming too much memory

**Solutions**:
1. Monitor API response sizes
2. Check for memory leaks in custom code
3. Adjust Docker/container memory limits
4. Review API pagination settings

## ??? Development

### Project Structure

```
HRMS_Worker/
??? Extensions/
?   ??? WorkerServiceExtensions.cs    # HTTP client configuration
??? Workers/
?   ??? AttendanceRecalculationWorker.cs
?   ??? LeaveManagementWorker.cs
?   ??? LogSyncWorker.cs
?   ??? RegularizationReminderWorker.cs
??? Program.cs                         # Application entry point
??? appsettings.json                   # Configuration
??? appsettings.Development.json       # Dev overrides
??? HRMS_Worker.csproj                 # Project file
```

### Adding a New Worker

1. **Create worker class**:

```csharp
public sealed class MyCustomWorker : BackgroundService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<MyCustomWorker> _logger;

    public MyCustomWorker(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<MyCustomWorker> logger)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            // Your scheduling logic here
            await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken);
        }
    }
}
```

2. **Register in Program.cs**:

```csharp
builder.Services.AddHostedService<MyCustomWorker>();
```

3. **Add configuration**:

```json
{
  "WorkerSchedules": {
    "MyCustomWorker": {
      "Enabled": true,
      "Schedule": "10:00",
      "Timezone": "Asia/Kolkata"
    }
  }
}
```

### Testing Locally

For immediate testing without waiting for scheduled time:

```json
{
  "WorkerSchedules": {
    "AttendanceRecalculation": {
      "Schedule": "14:35",  // Set to current time + 1 minute
      "Enabled": true
    }
  }
}
```

### Debugging

1. **Enable verbose logging**:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "HRMS_Worker": "Trace"
    }
  }
}
```

2. **Use development environment**:

```bash
export ASPNETCORE_ENVIRONMENT=Development
dotnet run
```

## ?? Security Best Practices

1. **Never commit tokens**: Use environment variables or secrets management
   ```bash
   # Use environment variables
   export HrmsApi__ServiceAccountToken="your-token"
   ```

2. **Rotate tokens regularly**: Generate new service account tokens periodically
   ```bash
   # Create a script to rotate tokens monthly
   ```

3. **Use HTTPS only**: Always communicate with API over encrypted connections
   ```json
   {
     "HrmsApi": {
       "BaseUrl": "https://api.example.com"  // Always use https://
     }
   }
   ```

4. **Minimal permissions**: Service account should only have background job permissions

5. **Network security**: Use firewall rules to restrict worker-to-API communication
   ```bash
   # Allow only specific IPs
   sudo ufw allow from WORKER_IP to API_IP port 443
   ```

## ?? Performance Optimization

- **Lightweight by design**: No database connections, minimal memory footprint
- **Efficient HTTP client**: Named clients with connection pooling
- **Async operations**: All I/O operations are asynchronous
- **Graceful shutdown**: Proper cancellation token handling
- **Resource limits**: Configure memory/CPU limits in container environments

## ?? License

This project is licensed under the MIT License - see the LICENSE file for details.

## ?? Contributing

This is an internal project. For changes:

1. Create a feature branch from `main`
2. Make your changes
3. Submit a pull request to `main`
4. Request review from team members

## ?? Support

For issues or questions:
- **Azure DevOps**: [Create a work item](https://dev.azure.com/KryptosPOC/Kryptos_HRMS/_workitems)
- **Documentation**: Check the [Wiki](https://dev.azure.com/KryptosPOC/Kryptos_HRMS/_wiki)
- **Team Contact**: hrms-dev@kryptosinfosys.com

---

**Built with ?? using .NET 9 by the Kryptos HRMS Team**
