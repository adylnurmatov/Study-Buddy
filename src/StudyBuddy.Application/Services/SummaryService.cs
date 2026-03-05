using Microsoft.Extensions.Logging;
using StudyBuddy.Application.DTOs.Responses;
using StudyBuddy.Application.Interfaces;
using StudyBuddy.Domain.Entities;

namespace StudyBuddy.Application.Services;

public sealed class SummaryService : ISummaryService
{
    private readonly IUnitOfWork _uow;
    private readonly IAIService _ai;
    private readonly ILogger<SummaryService> _logger;

    public SummaryService(IUnitOfWork uow, IAIService ai, ILogger<SummaryService> logger)
    {
        _uow = uow;
        _ai = ai;
        _logger = logger;
    }

    public async Task<ApiResponse<SummaryResponse>> GenerateSummaryAsync(Guid lectureId, CancellationToken ct = default)
    {
        try
        {
            var lecture = await _uow.Lectures.GetByIdAsync(lectureId, ct);
            if (lecture is null) return ApiResponse<SummaryResponse>.Fail($"Lecture '{lectureId}' not found.");

            _logger.LogInformation("Generating summary for lecture {LectureId}", lectureId);
            var result = await _ai.GenerateSummaryAsync(lecture.Content, ct);

            if (!result.IsSuccess)
            {
                _logger.LogError("AI summary failed for {LectureId}: {Error}", lectureId, result.ErrorMessage);
                return ApiResponse<SummaryResponse>.Fail($"Failed to generate summary: {result.ErrorMessage}");
            }

            var summary = Summary.Create(lectureId, result.Content, result.TokensUsed, result.ModelUsed);
            await _uow.Summaries.AddAsync(summary, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("Summary created. SummaryId={Id} Tokens={Tokens}", summary.Id, result.TokensUsed);
            return ApiResponse<SummaryResponse>.Ok(ToResponse(summary), "Summary generated successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating summary for lecture {LectureId}", lectureId);
            return ApiResponse<SummaryResponse>.Fail("An error occurred while generating the summary.");
        }
    }

    public async Task<ApiResponse<SummaryResponse>> GetLatestByLectureIdAsync(Guid lectureId, CancellationToken ct = default)
    {
        try
        {
            if (!await _uow.Lectures.ExistsAsync(lectureId, ct))
                return ApiResponse<SummaryResponse>.Fail($"Lecture '{lectureId}' not found.");

            var summary = await _uow.Summaries.GetLatestByLectureIdAsync(lectureId, ct);
            if (summary is null) return ApiResponse<SummaryResponse>.Fail("No summary found. Please generate one first.");
            return ApiResponse<SummaryResponse>.Ok(ToResponse(summary));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving summary for lecture {LectureId}", lectureId);
            return ApiResponse<SummaryResponse>.Fail("An error occurred while retrieving the summary.");
        }
    }

    public async Task<ApiResponse<IEnumerable<SummaryResponse>>> GetAllByLectureIdAsync(Guid lectureId, CancellationToken ct = default)
    {
        try
        {
            if (!await _uow.Lectures.ExistsAsync(lectureId, ct))
                return ApiResponse<IEnumerable<SummaryResponse>>.Fail($"Lecture '{lectureId}' not found.");

            var summaries = await _uow.Summaries.GetByLectureIdAsync(lectureId, ct);
            return ApiResponse<IEnumerable<SummaryResponse>>.Ok(summaries.Select(ToResponse));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving summaries for lecture {LectureId}", lectureId);
            return ApiResponse<IEnumerable<SummaryResponse>>.Fail("An error occurred while retrieving summaries.");
        }
    }

    private static SummaryResponse ToResponse(Summary s) =>
        new(s.Id, s.LectureId, s.Content, s.TokensUsed, s.ModelUsed, s.CreatedAt);
}
