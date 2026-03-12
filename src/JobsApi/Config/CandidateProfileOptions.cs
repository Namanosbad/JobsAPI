namespace JobsApi.Config;

public sealed class CandidateProfileOptions
{
    public const string SectionName = "CandidateProfile";

    public required string FullName { get; init; }
    public required string Email { get; init; }
    public required string Phone { get; init; }
    public required string LinkedInUrl { get; init; }
    public required string PortfolioUrl { get; init; }
    public required string GitHubUrl { get; init; }
    public required string City { get; init; }
    public required string State { get; init; }
    public required string ResumeFilePath { get; init; }
    public string[] Keywords { get; init; } = [];
    public string[] PreferredRoles { get; init; } = [];
}
