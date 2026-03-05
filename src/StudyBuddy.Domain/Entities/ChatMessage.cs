using StudyBuddy.Domain.Common;
using StudyBuddy.Domain.Enums;

namespace StudyBuddy.Domain.Entities;

public class ChatMessage : BaseEntity
{
    public Guid LectureId { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public MessageRole Role { get; private set; }
    public int? TokensUsed { get; private set; }
    public string? ModelUsed { get; private set; }
    public Guid SessionId { get; private set; }

    public Lecture Lecture { get; private set; } = null!;

    private ChatMessage() { }

    public static ChatMessage CreateUserMessage(Guid lectureId, string content, Guid sessionId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(content, nameof(content));
        return new ChatMessage
        {
            LectureId = lectureId,
            Content = content.Trim(),
            Role = MessageRole.User,
            SessionId = sessionId
        };
    }

    public static ChatMessage CreateAssistantMessage(
        Guid lectureId, string content, Guid sessionId, int tokensUsed, string modelUsed)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(content, nameof(content));
        ArgumentException.ThrowIfNullOrWhiteSpace(modelUsed, nameof(modelUsed));
        return new ChatMessage
        {
            LectureId = lectureId,
            Content = content.Trim(),
            Role = MessageRole.Assistant,
            SessionId = sessionId,
            TokensUsed = tokensUsed,
            ModelUsed = modelUsed
        };
    }
}
