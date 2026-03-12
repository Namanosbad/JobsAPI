namespace JobsApi.Config;

public sealed class AutomationOptions
{
    public const string SectionName = "Automation";

    public bool AutoApplyEnabled { get; init; }
    public bool DryRun { get; init; } = true;
    public int MaxApplicationsPerRun { get; init; } = 3;
    public int IntervalMinutes { get; init; } = 240;
}
