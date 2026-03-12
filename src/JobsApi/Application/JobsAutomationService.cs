using JobsApi.Config;
using JobsApi.Contracts;
using JobsApi.Domain;
using Microsoft.Extensions.Options;

namespace JobsApi.Application;

public sealed class JobsAutomationService : IJobsAutomationService
{
    private readonly IGupyJobsClient _gupyJobsClient;
    private readonly IResumePayloadFactory _resumePayloadFactory;
    private readonly CandidateProfileOptions _candidate;
    private readonly GupyOptions _gupy;
    private readonly AutomationOptions _automation;
    private readonly ILogger<JobsAutomationService> _logger;

    public JobsAutomationService(
        IGupyJobsClient gupyJobsClient,
        IResumePayloadFactory resumePayloadFactory,
        IOptions<CandidateProfileOptions> candidateOptions,
        IOptions<GupyOptions> gupyOptions,
        IOptions<AutomationOptions> automationOptions,
        ILogger<JobsAutomationService> logger)
    {
        _gupyJobsClient = gupyJobsClient;
        _resumePayloadFactory = resumePayloadFactory;
        _candidate = candidateOptions.Value;
        _gupy = gupyOptions.Value;
        _automation = automationOptions.Value;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<JobOpportunity>> SearchAsync(string? query, string[]? companyBoards, string[]? locations, CancellationToken cancellationToken)
    {
        var boards = companyBoards is { Length: > 0 } ? companyBoards : _gupy.CompanyJobBoards;
        var cities = locations is { Length: > 0 } ? locations : _gupy.IncludeLocations;

        var jobs = await _gupyJobsClient.SearchJobsAsync(query, boards, cities, cancellationToken);
        return jobs.Where(IsInterestingJob).ToArray();
    }

    public async Task<AutomationRunResponse> RunAsync(bool forceDryRun, string[]? specificJobIds, CancellationToken cancellationToken)
    {
        var logs = new List<string>();
        var effectiveDryRun = forceDryRun || _automation.DryRun;

        var jobs = await SearchAsync(null, null, null, cancellationToken);
        if (specificJobIds is { Length: > 0 })
        {
            jobs = jobs.Where(job => specificJobIds.Contains(job.ExternalId, StringComparer.OrdinalIgnoreCase)).ToArray();
            logs.Add($"Filtro por IDs aplicado: {specificJobIds.Length} IDs recebidos.");
        }

        var decisions = jobs.Select(Evaluate).ToArray();
        var eligibleJobs = decisions.Where(x => x.IsEligible).Select(x => x.Job).Take(_automation.MaxApplicationsPerRun).ToArray();

        var applied = 0;
        foreach (var job in eligibleJobs)
        {
            var success = await _gupyJobsClient.ApplyAsync(
                job,
                _candidate.ResumeFilePath,
                _resumePayloadFactory.Build(),
                effectiveDryRun,
                cancellationToken);

            if (success)
            {
                applied++;
                logs.Add($"Aplicação enviada para {job.Title} ({job.Company}).");
            }
            else
            {
                logs.Add($"Falha ao aplicar para {job.Title} ({job.Company}).");
            }
        }

        logs.Add($"Finalizado: encontradas {jobs.Count}, elegíveis {eligibleJobs.Length}, aplicadas {applied}.");
        _logger.LogInformation("Execução finalizada em modo {Mode}. Aplicadas: {Applied}", effectiveDryRun ? "DRY_RUN" : "LIVE", applied);

        return new AutomationRunResponse(
            DateTimeOffset.UtcNow,
            jobs.Count,
            eligibleJobs.Length,
            applied,
            effectiveDryRun ? "DRY_RUN" : "LIVE",
            logs);
    }

    private bool IsInterestingJob(JobOpportunity job)
    {
        var normalized = $"{job.Title} {job.Description} {string.Join(' ', job.Tags)}";
        if (_gupy.ExcludeKeywords.Any(keyword => normalized.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        return _candidate.PreferredRoles.Any(role => normalized.Contains(role, StringComparison.OrdinalIgnoreCase));
    }

    private static ApplicationDecision Evaluate(JobOpportunity job)
    {
        if (job.Title.Contains("senior", StringComparison.OrdinalIgnoreCase))
        {
            return new ApplicationDecision(job, false, "Vaga acima do nível desejado");
        }

        return new ApplicationDecision(job, true, "Aderente ao perfil");
    }
}
