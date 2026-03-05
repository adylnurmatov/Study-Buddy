using System.ComponentModel.DataAnnotations;

namespace StudyBuddy.Application.DTOs.Requests;

public record CreateLectureRequest
{
    [Required(ErrorMessage = "Title is required.")]
    [StringLength(500, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 500 characters.")]
    public string Title { get; init; } = string.Empty;

    [Required(ErrorMessage = "Content is required.")]
    [StringLength(200_000, MinimumLength = 50, ErrorMessage = "Content must be between 50 and 200,000 characters.")]
    public string Content { get; init; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
    public string? Description { get; init; }
}

public record UpdateLectureContentRequest
{
    [Required(ErrorMessage = "Content is required.")]
    [StringLength(200_000, MinimumLength = 50, ErrorMessage = "Content must be between 50 and 200,000 characters.")]
    public string Content { get; init; } = string.Empty;
}

public record ChatRequest
{
    [Required(ErrorMessage = "Question is required.")]
    [StringLength(2000, MinimumLength = 3, ErrorMessage = "Question must be between 3 and 2000 characters.")]
    public string Question { get; init; } = string.Empty;

    public Guid? SessionId { get; init; }
}

public record PagedRequest
{
    private int _page = 1;
    private int _pageSize = 20;

    public int Page
    {
        get => _page;
        init => _page = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        init => _pageSize = value is < 1 or > 100 ? 20 : value;
    }
}
