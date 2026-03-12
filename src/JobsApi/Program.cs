using JobsApi.Application;
using JobsApi.Config;
using JobsApi.Infrastructure;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<CandidateProfileOptions>(builder.Configuration.GetSection(CandidateProfileOptions.SectionName));
builder.Services.Configure<GupyOptions>(builder.Configuration.GetSection(GupyOptions.SectionName));
builder.Services.Configure<AutomationOptions>(builder.Configuration.GetSection(AutomationOptions.SectionName));

builder.Services.AddHttpClient<IGupyJobsClient, GupyJobsClient>((serviceProvider, client) =>
{
    var options = serviceProvider.GetRequiredService<IOptions<GupyOptions>>().Value;
    client.BaseAddress = new Uri(options.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddSingleton<IResumePayloadFactory, ResumePayloadFactory>();
builder.Services.AddScoped<IJobsAutomationService, JobsAutomationService>();
builder.Services.AddHostedService<AutomationBackgroundService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
