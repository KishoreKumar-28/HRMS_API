using HRMS_Domain.Utilities.ExceptionHandling;
using HRMS_Domain.Utilities.RateLimiting;
using HRMS_Domain.Utilities.Security;
using Microsoft.AspNetCore.Builder;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddJwtAuth(builder.Configuration);
builder.Services.AddGlobalExceptionHandling();
builder.Services.AddHrmsRateLimiting();
builder.Services.AddControllers();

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
