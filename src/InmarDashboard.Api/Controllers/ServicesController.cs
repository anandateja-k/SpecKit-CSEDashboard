using InmarDashboard.Application.Services.Commands.CreateService;
using InmarDashboard.Application.Services.Queries.GetAllServices;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InmarDashboard.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
// [Authorize(Policy = "RequireAuthenticatedUser")]
public class ServicesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ServicesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Gets all registered services (APIs, CronJobs, WebApps, Functions)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? type, [FromQuery] string? environment, [FromQuery] string? category)
    {
        var result = await _mediator.Send(new GetAllServicesQuery(type, environment, category));
        return Ok(result);
    }

    /// <summary>
    /// Gets all registered APIs
    /// </summary>
    [HttpGet("apis")]
    public async Task<IActionResult> GetApis([FromQuery] string? environment)
    {
        var result = await _mediator.Send(new GetAllServicesQuery("API", environment));
        return Ok(result);
    }

    /// <summary>
    /// Gets all registered CronJobs
    /// </summary>
    [HttpGet("cronjobs")]
    public async Task<IActionResult> GetCronJobs([FromQuery] string? environment)
    {
        var result = await _mediator.Send(new GetAllServicesQuery("CronJob", environment));
        return Ok(result);
    }

    /// <summary>
    /// Gets all registered WebApps
    /// </summary>
    [HttpGet("webapps")]
    public async Task<IActionResult> GetWebApps([FromQuery] string? environment)
    {
        var result = await _mediator.Send(new GetAllServicesQuery("WebApp", environment));
        return Ok(result);
    }

    /// <summary>
    /// Creates a new service registration
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateServiceCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetAll), new { id = result.Id }, result);
    }
}
