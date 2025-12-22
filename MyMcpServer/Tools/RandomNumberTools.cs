/// <summary>
/// Sample MCP tools for demonstration purposes.
/// These tools can be invoked by MCP clients to perform various operations.
/// </summary>
internal class RandomNumberTools
{
    [McpServerTool]
    [Description("Generates a random number between the specified minimum and maximum values.")]
    public int GetRandomNumber(
        [Description("Minimum value (inclusive)")] int min = 0,
        [Description("Maximum value (exclusive)")] int max = 100)
    {
        return Random.Shared.Next(min, max);
    }

    [McpServerTool, Description("A tool that echoes back the input message")]
    public static string Echo(
      [Description("The message to echo back")] string message,
      [Description("Whether to uppercase the message")] bool uppercase =
false)
    {
        if (string.IsNullOrEmpty(message))
        {
            return "No message provided";
        }

        var result = uppercase ? message.ToUpper() : message;
        return $"Echo: {result}";
    }
}