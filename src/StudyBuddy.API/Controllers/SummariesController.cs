using Microsoft.AspNetCore.Mvc;
using StudyBuddy.Application.DTOs.Responses;
using StudyBuddy.Application.Interfaces;

namespace StudyBuddy.API.Controllers;

[ApiController]
[Route("api/v1/lectures/{lectureId:guid}/summaries")]
[Produces("application/json")]
public sealed class SummariesController : ControllerBase
{
    private readonly ISummaryService _service;

    public SummariesController(ISummaryService service) => _service = service;

    [HttpPost("generate")]
    [ProducesResponseType(typeof(ApiResponse<SummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<SummaryResponse>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<SummaryResponse>), StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> Generate(Guid lectureId, CancellationToken ct)
    {
        var result = await _service.GenerateSummaryAsync(lectureId, ct);
        if (!result.Success)
        {
            if (result.Message?.Contains("not found") == true) return NotFound(result);
            return StatusCode(StatusCodes.Status502BadGateway, result);
        }
        return Ok(result);
    }

    [HttpGet("latest")]
    [ProducesResponseType(typeof(ApiResponse<SummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<SummaryResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetLatest(Guid lectureId, CancellationToken ct)
    {
        var result = await _service.GetLatestByLectureIdAsync(lectureId, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<SummaryResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<SummaryResponse>>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll(Guid lectureId, CancellationToken ct)
    {
        var result = await _service.GetAllByLectureIdAsync(lectureId, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }
}
