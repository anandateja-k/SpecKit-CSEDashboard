using InmarDashboard.Application.Deployments.Queries.GetAllDeployments;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InmarDashboard.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
// [Authorize(Policy = "RequireAuthenticatedUser")]
public class DeploymentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public DeploymentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Gets all deployments across all clusters
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllDeploymentsQuery());
        return Ok(result);
    }
}
