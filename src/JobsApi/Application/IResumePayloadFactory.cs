namespace JobsApi.Application;

public interface IResumePayloadFactory
{
    Dictionary<string, string> Build();
}
