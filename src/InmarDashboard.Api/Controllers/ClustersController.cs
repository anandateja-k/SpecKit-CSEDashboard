using InmarDashboard.Application.Clusters.Queries.GetAllClusters;
using InmarDashboard.Application.Clusters.Queries.GetClusterById;
using InmarDashboard.Application.Deployments.Queries.GetDeploymentsByCluster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InmarDashboard.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
// [Authorize(Policy = "RequireAuthenticatedUser")]
public class ClustersController : ControllerBase
{
    private readonly IMediator _mediator;

    public ClustersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Gets all AKS clusters
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllClustersQuery());
        return Ok(result);
    }

    /// <summary>
    /// Gets a specific cluster by ID with full details
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetClusterByIdQuery(id));
        if (result == null) return NotFound();
        return Ok(result);
    }

    /// <summary>
    /// Gets all deployments for a specific cluster
    /// </summary>
    [HttpGet("{id:guid}/deployments")]
    public async Task<IActionResult> GetDeployments(Guid id)
    {
        var result = await _mediator.Send(new GetDeploymentsByClusterQuery(id));
        return Ok(result);
    }
}
