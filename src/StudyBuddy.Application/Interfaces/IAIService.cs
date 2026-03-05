namespace StudyBuddy.Application.Interfaces;

public interface IAIService
{
    Task<AIResult> GenerateSummaryAsync(string lectureContent, CancellationToken cancellationToken = default);
    Task<AIResult> GenerateQuizAsync(string lectureContent, CancellationToken cancellationToken = default);
    Task<AIResult> ChatWithLectureAsync(
        string lectureContent,
        string userQuestion,
        IEnumerable<ChatHistoryItem> history,
        CancellationToken cancellationToken = default);
}

public record AIResult(string Content, int TokensUsed, string ModelUsed, bool IsSuccess, string? ErrorMessage = null)
{
    public static AIResult Success(string content, int tokensUsed, string modelUsed) =>
        new(content, tokensUsed, modelUsed, true);

    public static AIResult Failure(string errorMessage) =>
        new(string.Empty, 0, string.Empty, false, errorMessage);
}

public record ChatHistoryItem(string Role, string Content);
