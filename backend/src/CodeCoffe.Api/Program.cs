using System.Text;
using Carter;
using CodeCoffe.Application;
using CodeCoffe.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add layers dependency injection
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Add Carter for Minimal APIs
builder.Services.AddCarter();

// Add Authentication & Authorization
var jwtSecret = builder.Configuration["Jwt:Secret"] ?? throw new InvalidOperationException("JWT Secret is missing.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
        };
        // SignalR Auth configuration
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("StreamerOnly", policy => policy.RequireRole("Streamer", "Admin"))
    .AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));

using CodeCoffe.Api.Extensions;

builder.AddObservability();
builder.AddHardening();

var app = builder.Build();

app.UseRateLimiter();
app.MapHealthChecks("/health");

app.UseAuthentication();
app.UseAuthorization();
app.MapCarter();

app.Run();
