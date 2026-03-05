namespace StudyBuddy.Infrastructure.AI;

public sealed class OpenAISettings
{
    public const string SectionName = "OpenAI";

    public string ApiKey { get; init; } = string.Empty;
    public string ModelId { get; init; } = "gpt-4.1-mini";
    public double Temperature { get; init; } = 0.3;
    public int MaxSummaryTokens { get; init; } = 1000;
    public int MaxQuizTokens { get; init; } = 2000;
    public int MaxChatTokens { get; init; } = 800;
}
