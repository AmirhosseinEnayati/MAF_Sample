using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

namespace MAF_Sample.Agents;

public class GithubAIAgent : BaseAIAgent
{
    public GithubAIAgent(string agentName, string instruction, string? apiKey = null, string? model = null, string? endpoint = null) : base(agentName, instruction, apiKey, model, endpoint)
    {
    }

    protected override void CreateAgent()
    {
        var chatClient = new ChatClient(_model, new ApiKeyCredential(_apiKey), new OpenAIClientOptions()
        {
            Endpoint = new Uri(_endpoint)
        }).AsIChatClient();

        aiAgent = new ChatClientAgent(chatClient, new ChatClientAgentOptions()
        {
            Name = _agentName,
            Instructions = _instruction
        });
    }
}