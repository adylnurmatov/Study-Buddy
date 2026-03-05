using StudyBuddy.Application.DTOs.Requests;
using StudyBuddy.Application.DTOs.Responses;

namespace StudyBuddy.Application.Interfaces;

public interface ILectureService
{
    Task<ApiResponse<LectureDetailResponse>> CreateAsync(CreateLectureRequest request, CancellationToken ct = default);
    Task<ApiResponse<LectureDetailResponse>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ApiResponse<PagedResponse<LectureResponse>>> GetAllAsync(PagedRequest request, CancellationToken ct = default);
    Task<ApiResponse<LectureDetailResponse>> UpdateContentAsync(Guid id, UpdateLectureContentRequest request, CancellationToken ct = default);
    Task<ApiResponse<bool>> DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface ISummaryService
{
    Task<ApiResponse<SummaryResponse>> GenerateSummaryAsync(Guid lectureId, CancellationToken ct = default);
    Task<ApiResponse<SummaryResponse>> GetLatestByLectureIdAsync(Guid lectureId, CancellationToken ct = default);
    Task<ApiResponse<IEnumerable<SummaryResponse>>> GetAllByLectureIdAsync(Guid lectureId, CancellationToken ct = default);
}

public interface IQuizService
{
    Task<ApiResponse<QuizResponse>> GenerateQuizAsync(Guid lectureId, CancellationToken ct = default);
    Task<ApiResponse<QuizResponse>> GetLatestByLectureIdAsync(Guid lectureId, CancellationToken ct = default);
    Task<ApiResponse<IEnumerable<QuizResponse>>> GetAllByLectureIdAsync(Guid lectureId, CancellationToken ct = default);
}

public interface IChatService
{
    Task<ApiResponse<ChatResponse>> SendMessageAsync(Guid lectureId, ChatRequest request, CancellationToken ct = default);
    Task<ApiResponse<IEnumerable<ChatMessageResponse>>> GetSessionHistoryAsync(Guid lectureId, Guid sessionId, CancellationToken ct = default);
    Task<ApiResponse<IEnumerable<ChatMessageResponse>>> GetAllMessagesAsync(Guid lectureId, CancellationToken ct = default);
}
