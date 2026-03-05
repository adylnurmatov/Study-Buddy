using Microsoft.AspNetCore.Mvc;
using StudyBuddy.Application.DTOs.Requests;
using StudyBuddy.Application.DTOs.Responses;
using StudyBuddy.Application.Interfaces;

namespace StudyBuddy.API.Controllers;

[ApiController]
[Route("api/v1/lectures/{lectureId:guid}/chat")]
[Produces("application/json")]
public sealed class ChatController : ControllerBase
{
    private readonly IChatService _service;

    public ChatController(IChatService service) => _service = service;
    
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ChatResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ChatResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<ChatResponse>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<ChatResponse>), StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> Send(Guid lectureId, [FromBody] ChatRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<ChatResponse>.Fail("Validation failed.",
                ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));

        var result = await _service.SendMessageAsync(lectureId, request, ct);

        if (!result.Success)
        {
            if (result.Message?.Contains("not found") == true) return NotFound(result);
            return StatusCode(StatusCodes.Status502BadGateway, result);
        }

        return Ok(result);
    }

    [HttpGet("sessions/{sessionId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ChatMessageResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ChatMessageResponse>>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSession(Guid lectureId, Guid sessionId, CancellationToken ct)
    {
        var result = await _service.GetSessionHistoryAsync(lectureId, sessionId, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ChatMessageResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ChatMessageResponse>>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll(Guid lectureId, CancellationToken ct)
    {
        var result = await _service.GetAllMessagesAsync(lectureId, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }
}
