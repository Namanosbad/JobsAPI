namespace JobsApi.Contracts;

public sealed record SearchJobsRequest(string? Query, string[]? CompanyBoards, string[]? Locations);
public sealed record ApplyNowRequest(string[] JobIds, bool? DryRun);
public sealed record AutomationRunResponse(DateTimeOffset ExecutedAt, int Found, int Eligible, int Applied, string Mode, IReadOnlyCollection<string> Logs);
