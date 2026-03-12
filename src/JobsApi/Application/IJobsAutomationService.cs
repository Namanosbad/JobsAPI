using JobsApi.Contracts;
using JobsApi.Domain;

namespace JobsApi.Application;

public interface IJobsAutomationService
{
    Task<IReadOnlyCollection<JobOpportunity>> SearchAsync(string? query, string[]? companyBoards, string[]? locations, CancellationToken cancellationToken);
    Task<AutomationRunResponse> RunAsync(bool forceDryRun, string[]? specificJobIds, CancellationToken cancellationToken);
}
