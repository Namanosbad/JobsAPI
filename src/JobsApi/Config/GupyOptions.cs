namespace JobsApi.Config;

public sealed class GupyOptions
{
    public const string SectionName = "Gupy";

    public string BaseUrl { get; init; } = "https://portal.api.gupy.io";
    public string[] CompanyJobBoards { get; init; } = [];
    public string[] IncludeLocations { get; init; } = [];
    public string[] ExcludeKeywords { get; init; } = [];
}
