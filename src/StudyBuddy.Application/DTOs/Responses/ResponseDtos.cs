namespace StudyBuddy.Application.DTOs.Responses;

public record LectureResponse(
    Guid Id, string Title, string? Description,
    long ContentLength, DateTime CreatedAt, DateTime? UpdatedAt);

public record LectureDetailResponse(
    Guid Id, string Title, string Content, string? Description,
    long ContentLength, DateTime CreatedAt, DateTime? UpdatedAt);

public record SummaryResponse(
    Guid Id, Guid LectureId, string Content,
    int TokensUsed, string ModelUsed, DateTime CreatedAt);

public record QuizResponse(
    Guid Id, Guid LectureId, List<QuizQuestion> Questions,
    int QuestionCount, int TokensUsed, string ModelUsed, DateTime CreatedAt);

public record QuizQuestion(
    int Number, string Question, List<string> Options,
    string CorrectAnswer, string? Explanation);

public record ChatMessageResponse(
    Guid Id, Guid LectureId, string Content, string Role,
    Guid SessionId, int? TokensUsed, string? ModelUsed, DateTime CreatedAt);

public record ChatResponse(
    ChatMessageResponse UserMessage,
    ChatMessageResponse AssistantMessage,
    Guid SessionId);

public record PagedResponse<T>(
    IEnumerable<T> Items, int TotalCount, int Page, int PageSize, int TotalPages);

public record ApiResponse<T>(
    bool Success, T? Data, string? Message, IEnumerable<string>? Errors = null)
{
    public static ApiResponse<T> Ok(T data, string? message = null) =>
        new(true, data, message);

    public static ApiResponse<T> Fail(string message, IEnumerable<string>? errors = null) =>
        new(false, default, message, errors);
}
