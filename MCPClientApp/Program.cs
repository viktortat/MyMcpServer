using DotNetEnv;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using OpenAI;
using System.Runtime.CompilerServices;

// Load .env file from the application directory
string envPath = Path.Combine(AppContext.BaseDirectory, ".env");
if (!File.Exists(envPath))
{
    // Try current directory if not found in base directory
    envPath = ".env";
}

// Load .env file from the project directory (where Program.cs is located)
string GetProjectDirectory([CallerFilePath] string path = "") => Path.GetDirectoryName(path)!;
var projectDirectory = GetProjectDirectory();
//string envPath = Path.Combine(GetProjectDirectory(), ".env");

Env.Load(envPath);

// Get your API key from https://platform.openai.com/api-keys
string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY") 
    ?? throw new InvalidOperationException("OPENAI_API_KEY not found in .env file");

string mcpServerProject2 = Environment.GetEnvironmentVariable("MCP_SERVER_PROJECT")
    ?? throw new InvalidOperationException("MCP_SERVER_PROJECT not found in .env file");

var mcpServerProject = Path.Combine(projectDirectory + "\\..\\" + "\\MyMcpServer\\MyMcpServer.csproj");


IChatClient client =
    new ChatClientBuilder(
        new OpenAIClient(apiKey)
        .GetChatClient("gpt-4o").AsIChatClient())
    .UseFunctionInvocation()
    .Build();

// Create the MCP client
// Configure it to start and connect to your MCP server.
McpClient mcpClient = await McpClient.CreateAsync(
    new StdioClientTransport(new()
    {
        Command = "dotnet run",
        Arguments = ["--project", mcpServerProject],
        Name = "Minimal MCP Server",
    }));

// List all available tools from the MCP server.
Console.WriteLine("Available tools:");
IList<McpClientTool> tools = await mcpClient.ListToolsAsync();
foreach (McpClientTool tool in tools)
{
    Console.WriteLine($"{tool}");
}
Console.WriteLine();

// Conversational loop that can utilize the tools via prompts.
List<ChatMessage> messages = [];
while (true)
{
    Console.Write("Prompt: ");
    messages.Add(new(ChatRole.User, Console.ReadLine()));

    List<ChatResponseUpdate> updates = [];
    await foreach (ChatResponseUpdate update in client
        .GetStreamingResponseAsync(messages, new() { Tools = [.. tools] }))
    {
        Console.Write(update);
        updates.Add(update);
    }
    Console.WriteLine();

    messages.AddMessages(updates);
}