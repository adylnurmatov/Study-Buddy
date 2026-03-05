using StudyBuddy.Domain.Common;

namespace StudyBuddy.Domain.Entities;

public class Quiz : BaseEntity
{
    public Guid LectureId { get; private set; }
    public string QuestionsJson { get; private set; } = string.Empty;
    public int QuestionCount { get; private set; }
    public int TokensUsed { get; private set; }
    public string ModelUsed { get; private set; } = string.Empty;

    public Lecture Lecture { get; private set; } = null!;

    private Quiz() { }

    public static Quiz Create(Guid lectureId, string questionsJson, int questionCount, int tokensUsed, string modelUsed)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(questionsJson, nameof(questionsJson));
        ArgumentException.ThrowIfNullOrWhiteSpace(modelUsed, nameof(modelUsed));

        return new Quiz
        {
            LectureId = lectureId,
            QuestionsJson = questionsJson,
            QuestionCount = questionCount,
            TokensUsed = tokensUsed,
            ModelUsed = modelUsed
        };
    }
}
