using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using HRMS_API.Extensions;
using HRMS_Application.Configuration.NewFolder;
using HRMS_Application.Services.BackgroundService;
using HRMS_Domain.Configuration;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Models.DTOs.Email;
using HRMS_Domain.Utilities.API;
using HRMS_Domain.Utilities.ExceptionHandling;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.RateLimiting;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Configuration.Masters;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Reflection;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.WriteIndented = true;
});

builder.Services.AddDbContext<HRMSDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddJwtAuth(builder.Configuration);
builder.Services.AddGlobalExceptionHandling();
builder.Services.AddHrmsRateLimiting();

// Note: Background services moved to HRMS_Worker project
// These services now run in a separate Worker Service for better scalability and fault tolerance
// To enable, we should deploy and run the HRMS_Worker project
// builder.Services.AddHostedService<LogSyncService>();
// builder.Services.AddHostedService<DailyRegularizationReminderService>();
// builder.Services.AddHostedService<AttendanceUnifiedScheduler>();

builder.Services.Configure<AttendanceRulesOptions>(builder.Configuration.GetSection("AttendanceRules"));
builder.Services.Configure<PasswordResetOptions>(builder.Configuration.GetSection("PasswordReset"));
builder.Services.Configure<SendGridOptions>(builder.Configuration.GetSection("SendGrid"));
builder.Services.Configure<PermissionSettings>(builder.Configuration.GetSection("Permissions"));
builder.Services.Configure<IntervalsApiSettings>(builder.Configuration.GetSection("IntervalsApi"));
builder.Services.Configure<PasswordResetRateLimitOptions>(builder.Configuration.GetSection("PasswordResetRateLimit"));

builder.Services.AddSingleton(sp =>
{
    var cfg = builder.Configuration.GetSection("Firebase");
    var credPath = cfg["CredentialsPath"];

    if (string.IsNullOrEmpty(credPath) || !File.Exists(credPath))
        throw new FileNotFoundException($"Firebase credentials not found at: {credPath}");

    var cred = GoogleCredential.FromFile(credPath);
    var options = new AppOptions
    {
        ProjectId = cfg["ProjectId"],
        Credential = cred
    };

    return FirebaseApp.Create(options);
});


builder.Services.AddMasterRepository();
// Register service layer
builder.Services.AddMasterServices();
builder.Services.AddApplicationServices();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost", policy =>
    {
        policy.WithOrigins(
                "http://localhost:3000",
                "https://localhost:3000",
                "http://127.0.0.1:3000",
                "https://kryptosportal-brgsgphsfng0edga.canadacentral-01.azurewebsites.net",
                "https://kryptosportal-brgsgphsfng0edga.canadacentral-01.azurewebsites.net/en/login",
                "http://kryptosportal-brgsgphsfng0edga.canadacentral-01.azurewebsites.net",
                "http://kryptosportal-brgsgphsfng0edga.canadacentral-01.azurewebsites.net/en/login",
                "https://kryptosportal-brgsgphsfng0edga.centralindia-01.azurewebsites.net/en/login",
                "https://kryptosportal-brgsgphsfng0edga.centralindia-01.azurewebsites.net",
                "https://app-kryptosportal-prd-cin-01-bbhee0ghf8hwakbu.centralindia-01.azurewebsites.net/en/login",
                "https://app-kryptosportal-prd-cin-01-bbhee0ghf8hwakbu.centralindia-01.azurewebsites.net",
                "http://app-kryptosportal-prd-cin-01-bbhee0ghf8hwakbu.centralindia-01.azurewebsites.net/en/login",
                "http://app-kryptosportal-prd-cin-01-bbhee0ghf8hwakbu.centralindia-01.azurewebsites.net")
              .AllowAnyHeader()
              .AllowAnyMethod() // This should include OPTIONS
              .AllowCredentials();
    });
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "HRMS API", Version = "v1" });

    var jwtScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Paste your JWT here (no need to type 'Bearer ')."
    };
    c.AddSecurityDefinition("Bearer", jwtScheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
    c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory,
        $"{Assembly.GetExecutingAssembly().GetName().Name}.xml"));
});
builder.Services.AddHttpClient<ApiClientHelper>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(120);
});
builder.Services.AddScoped<ApiClientHelper>();
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "HRMS API V1");
        c.RoutePrefix = string.Empty;
    });
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "HRMS API V1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowLocalhost");
app.UseHrmsRateLimiting();

app.UseGlobalExceptionHandling();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
