namespace JobsApi.Domain;

public sealed record ApplicationDecision(
    JobOpportunity Job,
    bool IsEligible,
    string Reason);
