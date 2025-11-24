using Microsoft.Agents.AI;
using OllamaSharp.Models;
using OpenAI;
namespace MAF_Sample.Agents;

public class OpenAIAgent : BaseAIAgent
{
    public OpenAIAgent(string agentName, string instruction, string? apiKey = null, string? model = null, string? endpoint = null) : base(agentName, instruction, apiKey, model, endpoint)
    {
    }

    protected override void CreateAgent()
    {
        var chatClient = new OpenAIClient(_apiKey).GetChatClient(_model);
        aiAgent = chatClient.CreateAIAgent(instructions: _instruction, name: _agentName);
    }
}