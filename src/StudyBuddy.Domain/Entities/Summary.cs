using StudyBuddy.Domain.Common;

namespace StudyBuddy.Domain.Entities;

public class Summary : BaseEntity
{
    public Guid LectureId { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public int TokensUsed { get; private set; }
    public string ModelUsed { get; private set; } = string.Empty;

    public Lecture Lecture { get; private set; } = null!;

    private Summary() { }

    public static Summary Create(Guid lectureId, string content, int tokensUsed, string modelUsed)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(content, nameof(content));
        ArgumentException.ThrowIfNullOrWhiteSpace(modelUsed, nameof(modelUsed));

        return new Summary
        {
            LectureId = lectureId,
            Content = content.Trim(),
            TokensUsed = tokensUsed,
            ModelUsed = modelUsed
        };
    }
}
