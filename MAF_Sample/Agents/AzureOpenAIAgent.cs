using Azure.AI.OpenAI;
using OpenAI;
using System.ClientModel;

namespace MAF_Sample.Agents;

public class AzureOpenAIAgent : BaseAIAgent
{
    public AzureOpenAIAgent(string agentName, string instruction, string? apiKey = null, string? model = null, string? endpoint = null) : base(agentName, instruction, apiKey, model, endpoint)
    {
    }

    protected override void CreateAgent()
    {
        aiAgent = new AzureOpenAIClient(new Uri(_endpoint), new ApiKeyCredential(_apiKey))
          .GetChatClient(_model)
          .CreateAIAgent(instructions: "You are good at telling jokes.", name: "Joker");
    }
}