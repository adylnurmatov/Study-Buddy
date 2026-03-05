using System.Text.Json;
using Microsoft.Extensions.Logging;
using StudyBuddy.Application.DTOs.Responses;
using StudyBuddy.Application.Interfaces;
using StudyBuddy.Domain.Entities;

namespace StudyBuddy.Application.Services;

public sealed class QuizService : IQuizService
{
    private readonly IUnitOfWork _uow;
    private readonly IAIService _ai;
    private readonly ILogger<QuizService> _logger;

    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    public QuizService(IUnitOfWork uow, IAIService ai, ILogger<QuizService> logger)
    {
        _uow = uow;
        _ai = ai;
        _logger = logger;
    }

    public async Task<ApiResponse<QuizResponse>> GenerateQuizAsync(Guid lectureId, CancellationToken ct = default)
    {
        try
        {
            var lecture = await _uow.Lectures.GetByIdAsync(lectureId, ct);
            if (lecture is null) return ApiResponse<QuizResponse>.Fail($"Lecture '{lectureId}' not found.");

            _logger.LogInformation("Generating quiz for lecture {LectureId}", lectureId);
            var result = await _ai.GenerateQuizAsync(lecture.Content, ct);

            if (!result.IsSuccess)
            {
                _logger.LogError("AI quiz failed for {LectureId}: {Error}", lectureId, result.ErrorMessage);
                return ApiResponse<QuizResponse>.Fail($"Failed to generate quiz: {result.ErrorMessage}");
            }

            var questions = ParseQuestions(result.Content);
            if (questions is null || questions.Count == 0)
            {
                _logger.LogError("Failed to parse quiz JSON for lecture {LectureId}", lectureId);
                return ApiResponse<QuizResponse>.Fail("Failed to parse quiz response from AI. Please try again.");
            }

            var quiz = Quiz.Create(lectureId, result.Content, questions.Count, result.TokensUsed, result.ModelUsed);
            await _uow.Quizzes.AddAsync(quiz, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("Quiz created. QuizId={Id} Questions={Count} Tokens={Tokens}",
                quiz.Id, questions.Count, result.TokensUsed);

            return ApiResponse<QuizResponse>.Ok(
                new QuizResponse(quiz.Id, lectureId, questions, questions.Count, result.TokensUsed, result.ModelUsed, quiz.CreatedAt),
                "Quiz generated successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating quiz for lecture {LectureId}", lectureId);
            return ApiResponse<QuizResponse>.Fail("An error occurred while generating the quiz.");
        }
    }

    public async Task<ApiResponse<QuizResponse>> GetLatestByLectureIdAsync(Guid lectureId, CancellationToken ct = default)
    {
        try
        {
            if (!await _uow.Lectures.ExistsAsync(lectureId, ct))
                return ApiResponse<QuizResponse>.Fail($"Lecture '{lectureId}' not found.");

            var quiz = await _uow.Quizzes.GetLatestByLectureIdAsync(lectureId, ct);
            if (quiz is null) return ApiResponse<QuizResponse>.Fail("No quiz found. Please generate one first.");
            return ApiResponse<QuizResponse>.Ok(ToResponse(quiz));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving quiz for lecture {LectureId}", lectureId);
            return ApiResponse<QuizResponse>.Fail("An error occurred while retrieving the quiz.");
        }
    }

    public async Task<ApiResponse<IEnumerable<QuizResponse>>> GetAllByLectureIdAsync(Guid lectureId, CancellationToken ct = default)
    {
        try
        {
            if (!await _uow.Lectures.ExistsAsync(lectureId, ct))
                return ApiResponse<IEnumerable<QuizResponse>>.Fail($"Lecture '{lectureId}' not found.");

            var quizzes = await _uow.Quizzes.GetByLectureIdAsync(lectureId, ct);
            return ApiResponse<IEnumerable<QuizResponse>>.Ok(quizzes.Select(ToResponse));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving quizzes for lecture {LectureId}", lectureId);
            return ApiResponse<IEnumerable<QuizResponse>>.Fail("An error occurred while retrieving quizzes.");
        }
    }
    
    private QuizResponse ToResponse(Quiz quiz)
    {
        var questions = ParseQuestions(quiz.QuestionsJson) ?? new List<QuizQuestion>();
        return new QuizResponse(quiz.Id, quiz.LectureId, questions, quiz.QuestionCount,
            quiz.TokensUsed, quiz.ModelUsed, quiz.CreatedAt);
    }

    private List<QuizQuestion>? ParseQuestions(string json)
    {
        try
        {
            var clean = json.Trim();
            if (clean.StartsWith("```"))
            {
                var nl = clean.IndexOf('\n');
                var last = clean.LastIndexOf("```");
                if (nl > 0 && last > nl)
                    clean = clean[(nl + 1)..last].Trim();
            }

            var raw = JsonSerializer.Deserialize<List<RawQuestion>>(clean, JsonOpts);
            return raw?.Select((q, i) => new QuizQuestion(
                i + 1,
                q.Question ?? string.Empty,
                q.Options ?? new List<string>(),
                q.CorrectAnswer ?? string.Empty,
                q.Explanation
            )).ToList();
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Quiz JSON deserialization failed");
            return null;
        }
    }

    private sealed class RawQuestion
    {
        public string? Question { get; set; }
        public List<string>? Options { get; set; }
        public string? CorrectAnswer { get; set; }
        public string? Explanation { get; set; }
    }
}
