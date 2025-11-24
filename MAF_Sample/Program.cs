using MAF_Sample.Agents;

var agnetName = "story-teller";
var instructions = "You are good at telling jokes.";

Console.WriteLine("### GithubAIAgent ### start");
#region Github Agent
var githubAgent = new GithubAIAgent(
apiKey: "",
model: "openai/gpt-4.1",
endpoint: "https://models.github.ai/inference",
agentName: agnetName,
instruction: instructions);

await foreach (var response in githubAgent.RunStreamingAsync("Tell me a joke about Mr.Trump."))
{
    Console.Write(response);
}
#endregion Github Agent
Console.WriteLine("\n### GithubAIAgent ### end\n\n");

Console.WriteLine("### OllamaAIAgent ### start");
#region Ollama Agent
var ollamaAgent = new OllamaAIAgent(
model: "llama3.2",
endpoint: "http://localhost:11434",
agentName: agnetName,
instruction: instructions);

await foreach (var response in ollamaAgent.RunStreamingAsync("Tell me a joke about Mr.Trump."))
{
    Console.Write(response);
} 
#endregion
Console.WriteLine("\n### OllamaAIAgent ### end\n\n");