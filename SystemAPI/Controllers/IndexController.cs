using ApiUserManagement.Handlers.Authorizers;
using Application.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Domain.Entities.Microservice;
using System.Text.Json;
using Domain.Containers;

namespace ApiUserManagement.Controllers;

[Route("/")]
[ApiController]

public class IndexController : ControllerBase
{
    private readonly HealthCheckService _healthCheckService;
    private readonly ApiEventContainer _apiEventContainer;

    public IndexController(HealthCheckService healthCheckService, ApiEventContainer apiEvent)
    {
        _healthCheckService = healthCheckService;
        _apiEventContainer = apiEvent;
    }

    //[Authorize(Policy = "ReadScope")] // validate by JWT claim
    //[ArixAuthorize("WriteSetProf")] //Validate Scope by axscope HEADER
    [HttpGet]
    public IActionResult GetInfo()
    {
        return Ok(EasyResponseHelper.EasySuccessRespond(new {info = "Template for System Layer API", status="Service Running ..." }));
    }

    [HttpGet("health")]
    public IActionResult Health()
    {
        var healthData = new
        {
            status = "Healthy",
            timestamp = DateTime.UtcNow,
            uptime = Process.GetCurrentProcess().StartTime,
            version = GetType().Assembly.GetName().Version?.ToString() ?? "1.0.0",
            environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development"
        };
        
        return Ok(EasyResponseHelper.EasySuccessRespond(healthData));
    }

    [Authorize(Policy = "ReadScope")] // validate by JWT claim
    [HttpGet("health/detailed")]
    public async Task<IActionResult> HealthDetailed()
    {
        var healthReport = await _healthCheckService.CheckHealthAsync();

        //------ Ejemplo de creación de un evento API (simulado)
        var evt = new MicroserviceApiEventEntity
        {
            Identity = "671c0a2f9b1a4c0f9c5e1234",
            MainIdentity = "671c0a2f9b1a4c0f9c5e5678",
            TraceId = Guid.NewGuid().ToString(),
            Keyword = "dni:12345678",
            MicroserviceId = 101,
            ChannelId = 2,
            RequestUri = "https://api.empresa.com/customer/v1/validate",
            RequestHeader = JsonSerializer.Serialize(new
            {
                Authorization = "Bearer ***redacted***",
                CorrelationId = Guid.NewGuid().ToString(),
                UserAgent = "AppCliente/1.2.3 (Android 14)",
                ContentType = "application/json"
            }),
            RequestPayload = JsonSerializer.Serialize(new
            {
                documentType = "DNI",
                documentNumber = "12345678"
            }),
            RequestDatetime = DateTime.UtcNow,
            ResponseCode = 200,
            ResponsePayload = JsonSerializer.Serialize(new
            {
                status = "OK",
                score = 0.97
            }),
            ResponseDatetime = DateTime.UtcNow
        };

        await _apiEventContainer.PushAsync(evt);
        // ------- FIN EJEMPLO -------

        var healthData = new
        {
            status = healthReport.Status.ToString(),
            timestamp = DateTime.UtcNow,
            uptime = Process.GetCurrentProcess().StartTime,
            version = GetType().Assembly.GetName().Version?.ToString() ?? "1.0.0",
            environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development",
            checks = healthReport.Entries.Select(entry => new
            {
                name = entry.Key,
                status = entry.Value.Status.ToString(),
                description = entry.Value.Description,
                duration = entry.Value.Duration.TotalMilliseconds
            }).ToList()
        };
        
        return Ok(EasyResponseHelper.EasySuccessRespond(healthData));
    }

    [HttpGet("ping")]
    public IActionResult Ping()
    {
        return Ok(new { message = "pong", timestamp = DateTime.UtcNow });
    }

    [Authorize] // Solo requiere autenticación, no scope específico
    [HttpGet("debug-claims")]
    public IActionResult DebugClaims()
    {
        var claims = User.Claims.Select(c => new { 
            Type = c.Type, 
            Value = c.Value 
        }).ToList();
        
        var scopeClaim = User.FindFirst("scope")?.Value;
        var scopes = scopeClaim?.Split(' ', StringSplitOptions.RemoveEmptyEntries) ?? new string[0];
        
        return Ok(new { 
            message = "JWT Claims Debug", 
            isAuthenticated = User.Identity.IsAuthenticated,
            claims = claims,
            scopeClaim = scopeClaim,
            scopesArray = scopes,
            hasReadScope = scopes.Contains("api/r:correspd"),
            requiredScope = "api/r:correspd"
        });
    }

    [HttpGet("health/ready")]
    public async Task<IActionResult> HealthReady()
    {
        var healthReport = await _healthCheckService.CheckHealthAsync(reg => reg.Tags.Contains("ready"));
        
        if (healthReport.Status == HealthStatus.Healthy)
        {
            return Ok(new { status = "Ready", timestamp = DateTime.UtcNow });
        }
        
        return StatusCode(503, new { status = "Not Ready", timestamp = DateTime.UtcNow });
    }

    [HttpGet("health/live")]
    public async Task<IActionResult> HealthLive()
    {
        var healthReport = await _healthCheckService.CheckHealthAsync(reg => reg.Tags.Contains("live"));
        
        if (healthReport.Status == HealthStatus.Healthy)
        {
            return Ok(new { status = "Alive", timestamp = DateTime.UtcNow });
        }
        
        return StatusCode(503, new { status = "Not Alive", timestamp = DateTime.UtcNow });
    }

    [HttpGet("healthcheck")]
    public IActionResult HealthCheck()
    {
        return Health();
    }
}
