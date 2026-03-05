using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using StudyBuddy.Application.Interfaces;

namespace StudyBuddy.Infrastructure.AI;

public sealed class SemanticKernelAIService : IAIService
{
    private readonly Kernel _kernel;
    private readonly IChatCompletionService _chat;
    private readonly OpenAISettings _settings;
    private readonly ILogger<SemanticKernelAIService> _logger;

    public SemanticKernelAIService(
        Kernel kernel,
        IChatCompletionService chat,
        IOptions<OpenAISettings> settings,
        ILogger<SemanticKernelAIService> logger)
    {
        _kernel = kernel;
        _chat = chat;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<AIResult> GenerateSummaryAsync(string lectureContent, CancellationToken ct = default)
    {
        const string system = """
            You are an expert educational assistant specialising in creating clear, concise lecture summaries.

            Rules:
            - Base your summary ONLY on the provided lecture content.
            - Structure: ## Overview, ## Key Points (bullet list), ## Conclusion
            - Length: 200–400 words
            - Use plain language; retain domain-specific terms with brief explanations
            """;

        var user = $"""
            Summarise the following lecture:

            ---BEGIN LECTURE---
            {Truncate(lectureContent, 12_000)}
            ---END LECTURE---
            """;

        return await CompleteAsync(system, user, _settings.MaxSummaryTokens, ct);
    }

    public async Task<AIResult> GenerateQuizAsync(string lectureContent, CancellationToken ct = default)
    {
        const string system = """
            You are an expert quiz designer for educational content.

            STRICT RULES:
            - Generate EXACTLY 5 multiple-choice questions based SOLELY on the lecture content.
            - Each question has EXACTLY 4 options (A, B, C, D).
            - Only ONE option is correct per question.
            - Include a one-sentence explanation for the correct answer.
            - Vary difficulty: 2 easy, 2 medium, 1 hard.

            OUTPUT FORMAT — respond with ONLY a valid JSON array, no markdown fences, no preamble:
            [
              {
                "question": "Question text?",
                "options": ["Option A", "Option B", "Option C", "Option D"],
                "correctAnswer": "Option A",
                "explanation": "Brief explanation."
              }
            ]
            """;

        var user = $"""
            Generate 5 multiple-choice questions for the following lecture:

            ---BEGIN LECTURE---
            {Truncate(lectureContent, 10_000)}
            ---END LECTURE---

            Return ONLY the JSON array. No markdown, no extra text.
            """;

        return await CompleteAsync(system, user, _settings.MaxQuizTokens, ct);
    }

    public async Task<AIResult> ChatWithLectureAsync(
        string lectureContent,
        string userQuestion,
        IEnumerable<ChatHistoryItem> history,
        CancellationToken ct = default)
    {
        var system = $"""
            You are a knowledgeable study assistant helping a student understand a specific lecture.

            CRITICAL RULES:
            - Answer ONLY from the lecture content provided below.
            - If the question cannot be answered from the lecture, respond exactly:
              "I can only answer questions based on the provided lecture. This topic is not covered in the lecture."
            - Cite specific parts of the lecture to support your answers.
            - Be clear, concise, and encouraging.

            ---BEGIN LECTURE---
            {Truncate(lectureContent, 8_000)}
            ---END LECTURE---
            """;

        var chatHistory = new ChatHistory(system);

        foreach (var item in history)
        {
            if (item.Role.Equals("user", StringComparison.OrdinalIgnoreCase))
                chatHistory.AddUserMessage(item.Content);
            else if (item.Role.Equals("assistant", StringComparison.OrdinalIgnoreCase))
                chatHistory.AddAssistantMessage(item.Content);
        }

        chatHistory.AddUserMessage(userQuestion);

        try
        {
            var execSettings = new OpenAIPromptExecutionSettings
            {
                Temperature = _settings.Temperature,
                MaxTokens = _settings.MaxChatTokens
            };

            _logger.LogDebug("Chat request → model={Model} historyCount={Count}", _settings.ModelId, history.Count());

            var result = await _chat.GetChatMessageContentAsync(chatHistory, execSettings, _kernel, ct);
            var content = result.Content ?? string.Empty;
            var tokens = ExtractTokens(result);

            _logger.LogDebug("Chat response received. Tokens={Tokens}", tokens);
            return AIResult.Success(content, tokens, _settings.ModelId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling OpenAI chat completion");
            return AIResult.Failure(ex.Message);
        }
    }

    private async Task<AIResult> CompleteAsync(string system, string user, int maxTokens, CancellationToken ct)
    {
        try
        {
            var history = new ChatHistory(system);
            history.AddUserMessage(user);

            var execSettings = new OpenAIPromptExecutionSettings
            {
                Temperature = _settings.Temperature,
                MaxTokens = maxTokens
            };

            _logger.LogDebug("Completion request → model={Model} maxTokens={Max}", _settings.ModelId, maxTokens);

            var result = await _chat.GetChatMessageContentAsync(history, execSettings, _kernel, ct);
            var content = result.Content ?? string.Empty;
            var tokens = ExtractTokens(result);

            _logger.LogDebug("Completion received. Tokens={Tokens}", tokens);
            return AIResult.Success(content, tokens, _settings.ModelId);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error communicating with OpenAI");
            return AIResult.Failure($"Network error: {ex.Message}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during OpenAI completion");
            return AIResult.Failure(ex.Message);
        }
    }

    private static int ExtractTokens(ChatMessageContent result)
    {
        if (result.Metadata is not null &&
            result.Metadata.TryGetValue("Usage", out var obj) &&
            obj is OpenAI.Chat.ChatTokenUsage u)
            return u.TotalTokens;
        return 0;
    }

    private static string Truncate(string content, int maxChars) =>
        content.Length <= maxChars
            ? content
            : content[..maxChars] + "\n... [content truncated]";
}
