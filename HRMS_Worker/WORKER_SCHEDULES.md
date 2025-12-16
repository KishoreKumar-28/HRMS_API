# HRMS Worker Service - Schedule Configuration

## All Workers Run in IST (India Standard Time) ?

All background workers are configured to run in **Asia/Kolkata** timezone (IST) for consistency and business requirements.

---

## Worker Schedule Summary

| Worker | Schedule | Timezone | Frequency | Description |
|--------|----------|----------|-----------|-------------|
| **AttendanceRecalculationWorker** | 08:00 | Asia/Kolkata (IST) | Daily | Recalculates day and night shift attendance |
| **LeaveManagementWorker** | 00:00 | Asia/Kolkata (IST) | Daily | Monthly accrual, yearly reset/carry-forward |
| **LogSyncWorker** | Every 5 min | N/A (Interval-based) | Continuous | Syncs logs to Azure Blob Storage |
| **RegularizationReminderWorker** | 09:00 | Asia/Kolkata (IST) | Daily | Sends attendance regularization reminders |

---

## Detailed Worker Schedules

### 1. **AttendanceRecalculationWorker** ??
- **Run Time**: 08:00 AM IST (Daily)
- **Timezone**: `Asia/Kolkata`
- **Purpose**: Recalculates attendance for day shift and night shift
- **Target Date**: Previous day's attendance
- **Health Check**: Unhealthy if no run in 26+ hours

**Configuration:**
```json
"AttendanceRecalculation": {
  "Enabled": true,
  "Schedule": "08:00",
  "Timezone": "Asia/Kolkata"
}
```

**Business Logic:**
- Day Shift: 06:00 AM - 03:00 PM IST
- Night Shift: 06:00 PM - 03:00 AM IST (next day)
- Processes punches, calculates work hours, determines attendance status

---

### 2. **LeaveManagementWorker** ??
- **Run Time**: 00:00 AM IST (Midnight Daily)
- **Timezone**: `Asia/Kolkata`
- **Purpose**: Handles leave accruals, resets, and carry-forwards
- **Health Check**: Unhealthy if no run in 26+ hours

**Configuration:**
```json
"LeaveManagement": {
  "Enabled": true,
  "Schedule": "00:00",
  "Timezone": "Asia/Kolkata"
}
```

**Date-Specific Tasks:**
- **1st of Every Month**: Monthly leave accrual credits
- **January 1st**: Yearly entitlement reset
- **December 31st**: Yearly carry-forward processing

**Why Midnight IST?**
- Ensures leave calculations start at beginning of business day
- Aligns with fiscal calendar (IST-based)
- No overlap with business hours

---

### 3. **LogSyncWorker** ??
- **Run Time**: Every 5 minutes (Continuous)
- **Timezone**: N/A (Interval-based, not time-specific)
- **Purpose**: Syncs application logs to Azure Blob Storage
- **Development**: Runs every 2 minutes
- **Health Check**: Unhealthy if no run in 15+ minutes

**Configuration:**
```json
"LogSync": {
  "Enabled": true,
  "IntervalMinutes": 5
}
```

**Azure Blob Settings:**
```json
"AzureBlob": {
  "ConnectionString": "<Azure Storage Connection>",
  "LogContainerName": "app-log",
  "Hrms": "hrms",
  "Enabled": true
}
```

**Log Management:**
- Production: Syncs to Azure Blob Storage
- Development: Can use local emulator (Azurite)
- Final sync on shutdown to prevent log loss

---

### 4. **RegularizationReminderWorker** ??
- **Run Time**: 09:00 AM IST (Daily)
- **Timezone**: `Asia/Kolkata`
- **Purpose**: Sends reminders for pending attendance regularization
- **Target Date**: Yesterday's pending regularization
- **Health Check**: Unhealthy if no run in 26+ hours

**Configuration:**
```json
"RegularizationReminder": {
  "Enabled": true,
  "Schedule": "09:00",
  "Timezone": "Asia/Kolkata"
}
```

**Reminder Process:**
1. Queries employees with pending regularization (yesterday)
2. Filters out holidays, week-offs, approved leaves
3. Sends email reminders via SendGrid
4. Sends in-app notifications via Firebase
5. Logs all activities to audit trail

**Template Variables:**
- `{{UserName}}`: Employee name
- `{{RosterDate}}`: Attendance date
- `{{RegularizationRows}}`: Table of pending requests
- `{{PortalUrl}}`: Portal base URL
- `{{CurrentYear}}`: Current year

---

## Timezone Handling Architecture

### **Why IST for All Workers?**

1. **Business Alignment**: Company operates primarily in India
2. **Consistency**: All schedules reference same timezone
3. **User Expectations**: Employees expect IST-based processing
4. **Regulatory Compliance**: Labor laws reference IST calendar days
5. **Simplified Operations**: No timezone conversion confusion

### **Implementation Details**

All timezone-aware workers use this pattern:

```csharp
private DateTime NowLocal()
{
    if (string.IsNullOrWhiteSpace(_timeZoneId))
        return DateTime.Now;

    try
    {
        var tz = TimeZoneInfo.FindSystemTimeZoneById(_timeZoneId);
        return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);
    }
    catch (Exception ex)
    {
        _logger.LogWarning(ex, "Failed to convert to timezone {TimeZone}", _timeZoneId);
        return DateTime.Now; // Fallback to local time
    }
}

private static DateTime NextRun(DateTime now, TimeSpan at)
{
    var target = now.Date.Add(at);
    return now <= target ? target : target.AddDays(1);
}
```

**Timezone Safety:**
- Uses `TimeZoneInfo.ConvertTimeFromUtc` for accurate conversion
- Handles daylight saving time automatically (IST doesn't observe DST)
- Graceful fallback to local time if timezone ID is invalid
- All timestamps logged for audit trail

---

## Daily Schedule Timeline (IST)

### Typical Execution Flow:

| Time (IST) | Event |
|------------|-------|
| **00:00 AM** | ?? **LeaveManagementWorker runs** - Processes monthly/yearly leave tasks |
| 00:05 AM | ?? LogSyncWorker (continuous every 5 min) |
| 00:10 AM | ?? LogSyncWorker |
| ... | ... |
| **08:00 AM** | ?? **AttendanceRecalculationWorker runs** - Recalculates previous day attendance |
| 08:05 AM | ?? LogSyncWorker |
| ... | ... |
| **09:00 AM** | ?? **RegularizationReminderWorker runs** - Sends pending regularization reminders |
| 09:05 AM | ?? LogSyncWorker |
| ... | ... |
| Throughout Day | ?? LogSyncWorker continues every 5 minutes |

---

## Configuration Management

### **Base Configuration** (`appsettings.json`)
Production defaults for all workers.

### **Development Overrides** (`appsettings.Development.json`)
```json
{
  "WorkerSchedules": {
    "LogSync": {
      "IntervalMinutes": 2  // Faster sync for testing
    }
  },
  "AzureBlob": {
    "Enabled": false  // Disable cloud sync in dev
  }
}
```

### **Production Overrides** (`appsettings.Production.json`)
Uses environment variables for all sensitive settings:
- `POSTGRESQL_CONNECTION_STRING`
- `AZURE_BLOB_CONNECTION_STRING`
- `SENDGRID_API_KEY`
- `FIREBASE_PROJECT_ID`
- `PORTAL_BASE_URL`

---

## Worker Control

### **Enable/Disable Workers**

You can enable/disable any worker without code changes:

```json
"WorkerSchedules": {
  "AttendanceRecalculation": {
    "Enabled": false,  // ? This worker will not run
    "Schedule": "08:00",
    "Timezone": "Asia/Kolkata"
  }
}
```

### **Change Schedule**

Modify run time without code changes:

```json
"RegularizationReminder": {
  "Enabled": true,
  "Schedule": "10:30",  // Changed from 09:00 to 10:30 AM
  "Timezone": "Asia/Kolkata"
}
```

### **Change Timezone**

Switch to different timezone if needed:

```json
"LeaveManagement": {
  "Schedule": "00:00",
  "Timezone": "America/New_York"  // Would run at midnight EST/EDT
}
```

**Note**: While timezone can be changed, **IST is recommended** for business consistency.

---

## Health Monitoring

Each worker reports health status:

### **Health Check Endpoints**
- **URL**: `http://localhost:5001/health` (Development)
- **URL**: `http://localhost:8080/health` (Production)

### **Health Status Indicators**

| Status | Condition | Description |
|--------|-----------|-------------|
| ? **Healthy** | Last run < 26 hours ago | Worker running normally |
| ?? **Degraded** | 3+ consecutive failures | Worker experiencing issues |
| ? **Unhealthy** | Last run > 26 hours ago | Worker not running |

### **Monitored Metrics**
- Last successful run timestamp
- Last failed run timestamp
- Consecutive failure count
- Database connectivity
- Azure Blob Storage connectivity (if enabled)

---

## Troubleshooting

### **Worker Not Running?**

1. **Check Configuration**: Verify `Enabled: true` in config
2. **Check Logs**: Look for startup messages and errors
3. **Check Health Endpoint**: Verify worker status
4. **Check Timezone**: Ensure timezone ID is valid (`Asia/Kolkata`)
5. **Check Database**: Verify PostgreSQL connection
6. **Check Dependencies**: Ensure all services are registered in DI

### **Wrong Run Time?**

1. **Verify Timezone**: Check `Timezone` setting in config
2. **Check Server Time**: Ensure server clock is accurate
3. **Check Logs**: Look for "Next run at" messages
4. **Test Locally**: Run worker in Development mode

### **Common Issues**

**Q: Worker runs at wrong time**
- Check `Schedule` configuration
- Verify `Timezone` is `Asia/Kolkata`
- Check server system time

**Q: Worker doesn't run at all**
- Check `Enabled` flag
- Check connection strings
- Check application logs

**Q: Health check shows Unhealthy**
- Check if worker crashed
- Check recent error logs
- Restart Worker Service

---

## Deployment Checklist

Before deploying Worker Service:

- [ ] ? All connection strings configured
- [ ] ? Environment variables set (Production)
- [ ] ? Azure Blob Storage accessible
- [ ] ? SendGrid API key configured
- [ ] ? Firebase credentials configured
- [ ] ? Database connectivity verified
- [ ] ? Worker schedules reviewed
- [ ] ? Health check endpoint accessible
- [ ] ? All workers enabled (unless intentionally disabled)
- [ ] ? Timezone set to `Asia/Kolkata` for all workers
- [ ] ? Logging configured appropriately

---

## Performance Considerations

### **Database Load**
- Attendance recalculation queries large datasets
- Leave processing touches many employee records
- Consider database indexing on frequently queried columns

### **Email Volume**
- Regularization reminders send emails to multiple users
- SendGrid rate limits apply
- Monitor email delivery success rate

### **Log Volume**
- LogSyncWorker uploads every 5 minutes
- Large log files may take time to upload
- Azure Blob Storage costs apply

---

## Summary

? **All workers now run in IST (Asia/Kolkata timezone)**

- **Attendance Recalculation**: 08:00 AM IST daily
- **Leave Management**: 00:00 AM IST daily (midnight)
- **Log Sync**: Every 5 minutes (continuous)
- **Regularization Reminder**: 09:00 AM IST daily

This ensures:
- Consistent business day alignment
- Predictable execution times
- Simplified operations and monitoring
- Compliance with business requirements

?? **Your Worker Service is production-ready with IST scheduling!**
