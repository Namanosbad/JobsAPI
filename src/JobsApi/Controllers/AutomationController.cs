using JobsApi.Application;
using JobsApi.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace JobsApi.Controllers;

[ApiController]
[Route("api/automation")]
public sealed class AutomationController : ControllerBase
{
    private readonly IJobsAutomationService _automationService;

    public AutomationController(IJobsAutomationService automationService)
    {
        _automationService = automationService;
    }

    [HttpPost("search")]
    public async Task<IActionResult> Search([FromBody] SearchJobsRequest request, CancellationToken cancellationToken)
    {
        var jobs = await _automationService.SearchAsync(request.Query, request.CompanyBoards, request.Locations, cancellationToken);
        return Ok(jobs);
    }

    [HttpPost("run")]
    public async Task<IActionResult> Run([FromBody] ApplyNowRequest request, CancellationToken cancellationToken)
    {
        var result = await _automationService.RunAsync(request.DryRun ?? false, request.JobIds, cancellationToken);
        return Ok(result);
    }
}
