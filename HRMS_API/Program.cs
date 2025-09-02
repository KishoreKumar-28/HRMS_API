using HRMS_Infrastructure.Repository.CompanyRepo;
using HRMS_Domain.Context;
using HRMS_Domain.Utilities.ErrorHandling;
using HRMS_Domain.Utilities.RateLimiting;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using HRMS_Infrastructure.Interfaces.ICompanyrepository;
using HRMS_Application.Interfaces.ICompanyService;
using HRMS_Application.Services.CompanyService;
using HRMS_Infrastructure.Interfaces.ICompanyBranchRepository;
using HRMS_Infrastructure.Repository.CompanyBranchRepository;
using HRMS_Application.Interfaces;
using HRMS_Application.Services;

var builder = WebApplication.CreateBuilder(args);


#region DB connection
builder.Services.AddDbContext<HRMSDbContext>(options =>
options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
#endregion

// Add services to the container.
builder.Services.AddGlobalExceptionHandling();
builder.Services.AddHrmsRateLimiting();
builder.Services.AddControllers();

#region Dependency Injection
builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
builder.Services.AddScoped<ICompanyService, CompanyService>();

builder.Services.AddScoped<ICompanyBranchRepository, CompanyBranchRepository>();
builder.Services.AddScoped<ICompanyBranchService, CompanyBranchService>();
#endregion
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
