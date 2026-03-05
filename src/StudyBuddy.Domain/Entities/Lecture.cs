using StudyBuddy.Domain.Common;

namespace StudyBuddy.Domain.Entities;

public class Lecture : BaseEntity
{
    public string Title { get; private set; } = string.Empty;
    public string Content { get; private set; } = string.Empty;
    public long ContentLength { get; private set; }
    public string? Description { get; private set; }

    private readonly List<Summary> _summaries = new();
    private readonly List<Quiz> _quizzes = new();
    private readonly List<ChatMessage> _chatMessages = new();

    public IReadOnlyCollection<Summary> Summaries => _summaries.AsReadOnly();
    public IReadOnlyCollection<Quiz> Quizzes => _quizzes.AsReadOnly();
    public IReadOnlyCollection<ChatMessage> ChatMessages => _chatMessages.AsReadOnly();

    private Lecture() { }

    public static Lecture Create(string title, string content, string? description = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title, nameof(title));
        ArgumentException.ThrowIfNullOrWhiteSpace(content, nameof(content));

        return new Lecture
        {
            Title = title.Trim(),
            Content = content.Trim(),
            ContentLength = content.Length,
            Description = description?.Trim()
        };
    }

    public void UpdateContent(string content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(content, nameof(content));
        Content = content.Trim();
        ContentLength = content.Length;
        SetUpdatedAt();
    }
}
