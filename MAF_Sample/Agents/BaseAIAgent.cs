using Microsoft.Agents.AI;

namespace MAF_Sample.Agents;

public abstract class BaseAIAgent
{
    protected readonly string? _apiKey;
    protected readonly string? _model;
    protected readonly string? _endpoint;
    protected readonly string? _agentName;
    protected readonly string? _instruction;
    protected AIAgent aiAgent;

    protected BaseAIAgent(string agentName, string instruction, string? apiKey, string? model, string? endpoint)
    {
        _apiKey = apiKey;
        _model = model;
        _endpoint = endpoint;
        _agentName = agentName;
        _instruction = instruction;
        CreateAgent();
    }

    protected abstract void CreateAgent();
    public async Task<AgentRunResponse> RunAsync(string message) => await aiAgent.RunAsync(message);
    public IAsyncEnumerable<AgentRunResponseUpdate> RunStreamingAsync(string message) => aiAgent.RunStreamingAsync(message);
}
