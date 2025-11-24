using Microsoft.Extensions.AI;
using OllamaSharp;
using OpenAI;

namespace MAF_Sample.Agents;

public class OllamaAIAgent : BaseAIAgent
{
    public OllamaAIAgent(string agentName, string instruction, string? apiKey = null, string? model = null, string? endpoint = null) : base(agentName, instruction, apiKey, model, endpoint)
    {
    }

    protected override void CreateAgent()
    {
        var chatClient = new OllamaApiClient(_endpoint, _model);

        aiAgent = chatClient.CreateAIAgent(instructions: _instruction, name: _agentName);
    }
}