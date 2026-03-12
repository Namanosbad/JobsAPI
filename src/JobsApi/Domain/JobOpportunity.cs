namespace JobsApi.Domain;

public sealed record JobOpportunity(
    string ExternalId,
    string Company,
    string Title,
    string Location,
    string Url,
    string Description,
    string[] Tags);
