using ApiUserManagement.Handlers.Authorizers;
using Application.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Diagnostics;

namespace ApiUserManagement.Controllers;

[Route("/")]
[ApiController]

public class IndexController : ControllerBase
{
    private readonly HealthCheckService _healthCheckService;
    
    public IndexController(HealthCheckService healthCheckService)
    {
        _healthCheckService = healthCheckService;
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

    [HttpGet("health/detailed")]
    public async Task<IActionResult> HealthDetailed()
    {
        var healthReport = await _healthCheckService.CheckHealthAsync();
        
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
