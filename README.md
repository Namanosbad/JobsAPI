# JobsAPI - Automação de busca e candidatura (Gupy)

API em ASP.NET Core para centralizar:
- busca de vagas por múltiplos job boards;
- filtragem por perfil técnico;
- envio de candidatura (com `dry run` por padrão);
- execução manual via endpoint e automática via `BackgroundService`.

> **Importante:** esta implementação é para uso pessoal e estudo. Sempre respeite os termos de uso da plataforma alvo.

## Arquitetura

```
src/JobsApi
├── Application      # contratos e orquestração
├── Config           # options tipadas
├── Contracts        # DTOs de request/response
├── Controllers      # API HTTP
├── Domain           # entidades de negócio
└── Infrastructure   # client HTTP, factory de payload, scheduler
```

## Endpoints

### POST `/api/automation/search`
Busca vagas usando filtro opcional.

```json
{
  "query": "dotnet",
  "companyBoards": ["gupybr"],
  "locations": ["São Paulo", "Remoto"]
}
```

### POST `/api/automation/run`
Executa o pipeline completo: busca, elegibilidade e candidatura.

```json
{
  "jobIds": ["123", "456"],
  "dryRun": true
}
```

## Configuração rápida

1. Ajuste `CandidateProfile.ResumeFilePath` para o PDF local.
2. Atualize os `CompanyJobBoards` com empresas que você quer monitorar.
3. Mantenha `Automation.DryRun = true` até validar o fluxo.
4. Para agendamento automático, use `Automation.AutoApplyEnabled = true`.

## Fluxo recomendado

1. Executar `search` e validar vagas retornadas.
2. Rodar `run` em `dryRun` para conferir logs.
3. Somente depois setar `dryRun=false` para envio real.
