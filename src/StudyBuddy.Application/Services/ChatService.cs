using Microsoft.Extensions.Logging;
using StudyBuddy.Application.DTOs.Requests;
using StudyBuddy.Application.DTOs.Responses;
using StudyBuddy.Application.Interfaces;
using StudyBuddy.Domain.Entities;

namespace StudyBuddy.Application.Services;

public sealed class ChatService : IChatService
{
    private readonly IUnitOfWork _uow;
    private readonly IAIService _ai;
    private readonly ILogger<ChatService> _logger;

    public ChatService(IUnitOfWork uow, IAIService ai, ILogger<ChatService> logger)
    {
        _uow = uow;
        _ai = ai;
        _logger = logger;
    }

    public async Task<ApiResponse<ChatResponse>> SendMessageAsync(Guid lectureId, ChatRequest request, CancellationToken ct = default)
    {
        try
        {
            var lecture = await _uow.Lectures.GetByIdAsync(lectureId, ct);
            if (lecture is null) return ApiResponse<ChatResponse>.Fail($"Lecture '{lectureId}' not found.");

            var sessionId = request.SessionId ?? Guid.NewGuid();

            var history = await _uow.ChatMessages.GetSessionHistoryAsync(lectureId, sessionId, limit: 10, ct);
            var historyItems = history
                .OrderBy(m => m.CreatedAt)
                .Select(m => new ChatHistoryItem(m.Role.ToString().ToLower(), m.Content))
                .ToList();

            _logger.LogInformation("Processing chat. LectureId={LectureId} SessionId={SessionId} HistoryItems={Count}",
                lectureId, sessionId, historyItems.Count);

            var result = await _ai.ChatWithLectureAsync(lecture.Content, request.Question, historyItems, ct);

            if (!result.IsSuccess)
            {
                _logger.LogError("AI chat failed. LectureId={LectureId}: {Error}", lectureId, result.ErrorMessage);
                return ApiResponse<ChatResponse>.Fail($"Failed to process your question: {result.ErrorMessage}");
            }

            var userMsg = ChatMessage.CreateUserMessage(lectureId, request.Question, sessionId);
            var assistantMsg = ChatMessage.CreateAssistantMessage(lectureId, result.Content, sessionId,
                result.TokensUsed, result.ModelUsed);

            await _uow.ChatMessages.AddAsync(userMsg, ct);
            await _uow.ChatMessages.AddAsync(assistantMsg, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("Chat saved. SessionId={SessionId} Tokens={Tokens}", sessionId, result.TokensUsed);

            return ApiResponse<ChatResponse>.Ok(new ChatResponse(ToMsg(userMsg), ToMsg(assistantMsg), sessionId));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing chat for lecture {LectureId}", lectureId);
            return ApiResponse<ChatResponse>.Fail("An error occurred while processing your question.");
        }
    }

    public async Task<ApiResponse<IEnumerable<ChatMessageResponse>>> GetSessionHistoryAsync(
        Guid lectureId, Guid sessionId, CancellationToken ct = default)
    {
        try
        {
            if (!await _uow.Lectures.ExistsAsync(lectureId, ct))
                return ApiResponse<IEnumerable<ChatMessageResponse>>.Fail($"Lecture '{lectureId}' not found.");

            var messages = await _uow.ChatMessages.GetBySessionIdAsync(sessionId, ct);
            return ApiResponse<IEnumerable<ChatMessageResponse>>.Ok(
                messages.OrderBy(m => m.CreatedAt).Select(ToMsg));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving session history. LectureId={LectureId} SessionId={SessionId}",
                lectureId, sessionId);
            return ApiResponse<IEnumerable<ChatMessageResponse>>.Fail("An error occurred while retrieving chat history.");
        }
    }

    public async Task<ApiResponse<IEnumerable<ChatMessageResponse>>> GetAllMessagesAsync(Guid lectureId, CancellationToken ct = default)
    {
        try
        {
            if (!await _uow.Lectures.ExistsAsync(lectureId, ct))
                return ApiResponse<IEnumerable<ChatMessageResponse>>.Fail($"Lecture '{lectureId}' not found.");

            var messages = await _uow.ChatMessages.GetByLectureIdAsync(lectureId, ct);
            return ApiResponse<IEnumerable<ChatMessageResponse>>.Ok(
                messages.OrderBy(m => m.CreatedAt).Select(ToMsg));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving messages for lecture {LectureId}", lectureId);
            return ApiResponse<IEnumerable<ChatMessageResponse>>.Fail("An error occurred while retrieving messages.");
        }
    }

    private static ChatMessageResponse ToMsg(ChatMessage m) =>
        new(m.Id, m.LectureId, m.Content, m.Role.ToString().ToLower(),
            m.SessionId, m.TokensUsed, m.ModelUsed, m.CreatedAt);
}
