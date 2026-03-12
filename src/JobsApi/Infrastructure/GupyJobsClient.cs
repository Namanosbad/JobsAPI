using System.Net.Http.Json;
using System.Text.Json;
using JobsApi.Application;
using JobsApi.Domain;

namespace JobsApi.Infrastructure;

public sealed class GupyJobsClient : IGupyJobsClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<GupyJobsClient> _logger;

    public GupyJobsClient(HttpClient httpClient, ILogger<GupyJobsClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<JobOpportunity>> SearchJobsAsync(string? query, string[] companyBoards, string[] locations, CancellationToken cancellationToken)
    {
        var jobs = new List<JobOpportunity>();

        foreach (var board in companyBoards)
        {
            var url = $"/api/job?jobBoard={Uri.EscapeDataString(board)}";
            if (!string.IsNullOrWhiteSpace(query))
            {
                url += $"&q={Uri.EscapeDataString(query)}";
            }

            using var response = await _httpClient.GetAsync(url, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Busca no board {Board} retornou status {Status}", board, response.StatusCode);
                continue;
            }

            using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var jsonDocument = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            var root = jsonDocument.RootElement;

            if (!root.TryGetProperty("data", out var dataNode) || dataNode.ValueKind != JsonValueKind.Array)
            {
                continue;
            }

            foreach (var item in dataNode.EnumerateArray())
            {
                var location = item.GetProperty("workplaceType").GetString() ?? "Não informado";
                if (locations.Length > 0 && !locations.Any(city => location.Contains(city, StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                jobs.Add(new JobOpportunity(
                    item.GetProperty("id").GetString() ?? Guid.NewGuid().ToString("N"),
                    board,
                    item.GetProperty("name").GetString() ?? "Sem título",
                    location,
                    item.GetProperty("jobUrl").GetString() ?? string.Empty,
                    item.GetProperty("description").GetString() ?? string.Empty,
                    Array.Empty<string>()));
            }
        }

        return jobs;
    }

    public async Task<bool> ApplyAsync(JobOpportunity job, string resumePath, Dictionary<string, string> candidatePayload, bool dryRun, CancellationToken cancellationToken)
    {
        if (dryRun)
        {
            _logger.LogInformation("[DRY_RUN] Aplicação simulada para {JobId} - {Title}", job.ExternalId, job.Title);
            return true;
        }

        if (!File.Exists(resumePath))
        {
            _logger.LogWarning("Arquivo de currículo não encontrado: {Path}", resumePath);
            return false;
        }

        var endpoint = $"/api/job/{job.ExternalId}/apply";
        using var multipart = new MultipartFormDataContent();
        foreach (var item in candidatePayload)
        {
            multipart.Add(new StringContent(item.Value), item.Key);
        }

        await using var file = File.OpenRead(resumePath);
        multipart.Add(new StreamContent(file), "resume", Path.GetFileName(resumePath));

        using var response = await _httpClient.PostAsync(endpoint, multipart, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>(cancellationToken);
            _logger.LogWarning("Falha ao aplicar na vaga {Job}. Resposta: {Error}", job.ExternalId, JsonSerializer.Serialize(error));
            return false;
        }

        return true;
    }
}
