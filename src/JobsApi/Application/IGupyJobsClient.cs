using JobsApi.Domain;

namespace JobsApi.Application;

public interface IGupyJobsClient
{
    Task<IReadOnlyCollection<JobOpportunity>> SearchJobsAsync(string? query, string[] companyBoards, string[] locations, CancellationToken cancellationToken);
    Task<bool> ApplyAsync(JobOpportunity job, string resumePath, Dictionary<string, string> candidatePayload, bool dryRun, CancellationToken cancellationToken);
}
