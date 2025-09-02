using HRMS_Domain.Models.DTOs.JWT;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Utilities.Security
{
    public static class JwtExtensions
    {
        public static IServiceCollection AddJwtAuth(this IServiceCollection services, IConfiguration config, string sectionName = JwtOptions.SectionName)
        {
            var section = config.GetSection(sectionName);
            services.Configure<JwtOptions>(section);
            services.AddSingleton<IJwtService, JwtService>();
            services.AddHttpContextAccessor();
            services.AddScoped<CurrentUserAccessor>();

            var tmp = new JwtOptions();
            section.Bind(tmp);
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tmp.SigningKey ?? ""));

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(o =>
                {
                    o.MapInboundClaims = false;
                    o.RequireHttpsMetadata = true;
                    o.TokenValidationParameters = new()
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = key,
                        ValidateIssuer = tmp.ValidateIssuer,
                        ValidIssuer = tmp.Issuer,
                        ValidateAudience = tmp.ValidateAudience,
                        ValidAudience = tmp.Audience,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromSeconds(tmp.ClockSkewSeconds)
                    };
                    // Optional: read from cookie if no header
                    o.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = ctx =>
                        {
                            if (string.IsNullOrEmpty(ctx.Token) &&
                                ctx.Request.Cookies.TryGetValue("hrms_auth", out var t))
                                ctx.Token = t;
                            return Task.CompletedTask;
                        }
                    };
                });

            services.AddAuthorization();
            return services;
        }
    }
}
