using Microsoft.Extensions.Logging;
using StudyBuddy.Application.DTOs.Requests;
using StudyBuddy.Application.DTOs.Responses;
using StudyBuddy.Application.Interfaces;
using StudyBuddy.Domain.Entities;

namespace StudyBuddy.Application.Services;

public sealed class LectureService : ILectureService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<LectureService> _logger;

    public LectureService(IUnitOfWork uow, ILogger<LectureService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<ApiResponse<LectureDetailResponse>> CreateAsync(CreateLectureRequest request, CancellationToken ct = default)
    {
        try
        {
            var lecture = Lecture.Create(request.Title, request.Content, request.Description);
            await _uow.Lectures.AddAsync(lecture, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("Lecture created. Id={Id} Title={Title}", lecture.Id, lecture.Title);
            return ApiResponse<LectureDetailResponse>.Ok(ToDetail(lecture), "Lecture created successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating lecture");
            return ApiResponse<LectureDetailResponse>.Fail("An error occurred while creating the lecture.");
        }
    }

    public async Task<ApiResponse<LectureDetailResponse>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var lecture = await _uow.Lectures.GetByIdAsync(id, ct);
            if (lecture is null) return ApiResponse<LectureDetailResponse>.Fail($"Lecture '{id}' not found.");
            return ApiResponse<LectureDetailResponse>.Ok(ToDetail(lecture));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving lecture {Id}", id);
            return ApiResponse<LectureDetailResponse>.Fail("An error occurred while retrieving the lecture.");
        }
    }

    public async Task<ApiResponse<PagedResponse<LectureResponse>>> GetAllAsync(PagedRequest request, CancellationToken ct = default)
    {
        try
        {
            var lectures = await _uow.Lectures.GetPagedAsync(request.Page, request.PageSize, ct);
            var total = await _uow.Lectures.GetTotalCountAsync(ct);
            var totalPages = (int)Math.Ceiling(total / (double)request.PageSize);
            var paged = new PagedResponse<LectureResponse>(lectures.Select(ToResponse), total, request.Page, request.PageSize, totalPages);
            return ApiResponse<PagedResponse<LectureResponse>>.Ok(paged);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving lectures");
            return ApiResponse<PagedResponse<LectureResponse>>.Fail("An error occurred while retrieving lectures.");
        }
    }

    public async Task<ApiResponse<LectureDetailResponse>> UpdateContentAsync(Guid id, UpdateLectureContentRequest request, CancellationToken ct = default)
    {
        try
        {
            var lecture = await _uow.Lectures.GetByIdAsync(id, ct);
            if (lecture is null) return ApiResponse<LectureDetailResponse>.Fail($"Lecture '{id}' not found.");
            lecture.UpdateContent(request.Content);
            await _uow.SaveChangesAsync(ct);
            _logger.LogInformation("Lecture content updated. Id={Id}", id);
            return ApiResponse<LectureDetailResponse>.Ok(ToDetail(lecture), "Content updated successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating lecture {Id}", id);
            return ApiResponse<LectureDetailResponse>.Fail("An error occurred while updating the lecture.");
        }
    }

    public async Task<ApiResponse<bool>> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var lecture = await _uow.Lectures.GetByIdAsync(id, ct);
            if (lecture is null) return ApiResponse<bool>.Fail($"Lecture '{id}' not found.");
            await _uow.Lectures.DeleteAsync(lecture, ct);
            await _uow.SaveChangesAsync(ct);
            _logger.LogInformation("Lecture deleted. Id={Id}", id);
            return ApiResponse<bool>.Ok(true, "Lecture deleted successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting lecture {Id}", id);
            return ApiResponse<bool>.Fail("An error occurred while deleting the lecture.");
        }
    }

    private static LectureResponse ToResponse(Lecture l) =>
        new(l.Id, l.Title, l.Description, l.ContentLength, l.CreatedAt, l.UpdatedAt);

    private static LectureDetailResponse ToDetail(Lecture l) =>
        new(l.Id, l.Title, l.Content, l.Description, l.ContentLength, l.CreatedAt, l.UpdatedAt);
}
