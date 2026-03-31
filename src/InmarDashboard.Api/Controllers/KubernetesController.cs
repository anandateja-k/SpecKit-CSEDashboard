using InmarDashboard.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InmarDashboard.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KubernetesController : ControllerBase
{
    private readonly IKubernetesLiveService _k8sService;

    public KubernetesController(IKubernetesLiveService k8sService)
    {
        _k8sService = k8sService;
    }

    /// <summary>
    /// Gets available Kubernetes contexts from kubeconfig
    /// </summary>
    [HttpGet("contexts")]
    public async Task<IActionResult> GetContexts()
    {
        var contexts = await _k8sService.GetAvailableContextsAsync();
        return Ok(contexts);
    }

    /// <summary>
    /// Gets live CronJobs from Kubernetes clusters
    /// </summary>
    [HttpGet("cronjobs")]
    public async Task<IActionResult> GetCronJobs([FromQuery] string? context, [FromQuery] string? ns)
    {
        var cronJobs = await _k8sService.GetCronJobsAsync(context, ns);
        return Ok(cronJobs);
    }

    /// <summary>
    /// Gets live Services from Kubernetes clusters
    /// </summary>
    [HttpGet("services")]
    public async Task<IActionResult> GetServices([FromQuery] string? context, [FromQuery] string? ns)
    {
        var services = await _k8sService.GetServicesAsync(context, ns);
        return Ok(services);
    }

    /// <summary>
    /// Gets pod logs for a deployment or cronjob
    /// </summary>
    [HttpGet("logs")]
    public async Task<IActionResult> GetPodLogs(
        [FromQuery] string name,
        [FromQuery] string ns,
        [FromQuery] string context,
        [FromQuery] string type = "Deployment",
        [FromQuery] int tailLines = 200)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(ns) || string.IsNullOrWhiteSpace(context))
            return BadRequest("name, ns, and context are required");

        var logs = await _k8sService.GetPodLogsAsync(name, ns, context, type, tailLines);
        return Ok(logs);
    }
}
