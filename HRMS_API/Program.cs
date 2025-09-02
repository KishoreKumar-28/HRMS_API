using HRMS_Application.Configuration.NewFolder;
using HRMS_Domain.Context;
using HRMS_Domain.Utilities.ErrorHandling;
using HRMS_Domain.Utilities.RateLimiting;
using HRMS_Infrastructure.Configuration.Masters;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGlobalExceptionHandling();
builder.Services.AddHrmsRateLimiting();
builder.Services.AddControllers();
builder.Services.AddMasterRepository();

// Register service layer
builder.Services.AddMasterServices();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "HRMS API",
        Version = "v1"
    });
});

builder.Services.AddDbContext<HRMSDbContext>(options =>
options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
var app = builder.Build();
app.UseGlobalExceptionHandling();
app.UseHrmsRateLimiting();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "HRMS API V1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
