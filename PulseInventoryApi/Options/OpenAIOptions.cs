namespace PulseInventoryApi.Options;

public class OpenAIOptions
{
    public const string SectionName = "OpenAI";

    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "gpt-4o-mini";
    public string Endpoint { get; set; } = "https://api.openai.com/v1/chat/completions";
    public double Temperature { get; set; } = 0.7;
    public int MaxTokens { get; set; } = 500;
    public int TimeoutSeconds { get; set; } = 30;
}
