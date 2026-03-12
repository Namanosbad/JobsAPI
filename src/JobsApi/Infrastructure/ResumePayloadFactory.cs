using JobsApi.Application;
using JobsApi.Config;
using Microsoft.Extensions.Options;

namespace JobsApi.Infrastructure;

public sealed class ResumePayloadFactory : IResumePayloadFactory
{
    private readonly CandidateProfileOptions _candidate;

    public ResumePayloadFactory(IOptions<CandidateProfileOptions> candidateOptions)
    {
        _candidate = candidateOptions.Value;
    }

    public Dictionary<string, string> Build() => new()
    {
        ["fullName"] = _candidate.FullName,
        ["email"] = _candidate.Email,
        ["phone"] = _candidate.Phone,
        ["linkedin"] = _candidate.LinkedInUrl,
        ["portfolio"] = _candidate.PortfolioUrl,
        ["github"] = _candidate.GitHubUrl,
        ["city"] = _candidate.City,
        ["state"] = _candidate.State,
        ["keywords"] = string.Join(",", _candidate.Keywords)
    };
}
