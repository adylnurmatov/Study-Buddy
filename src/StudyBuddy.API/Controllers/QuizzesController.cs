using Microsoft.AspNetCore.Mvc;
using StudyBuddy.Application.DTOs.Responses;
using StudyBuddy.Application.Interfaces;

namespace StudyBuddy.API.Controllers;

[ApiController]
[Route("api/v1/lectures/{lectureId:guid}/quizzes")]
[Produces("application/json")]
public sealed class QuizzesController : ControllerBase
{
    private readonly IQuizService _service;

    public QuizzesController(IQuizService service) => _service = service;

    [HttpPost("generate")]
    [ProducesResponseType(typeof(ApiResponse<QuizResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<QuizResponse>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<QuizResponse>), StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> Generate(Guid lectureId, CancellationToken ct)
    {
        var result = await _service.GenerateQuizAsync(lectureId, ct);
        if (!result.Success)
        {
            if (result.Message?.Contains("not found") == true) return NotFound(result);
            return StatusCode(StatusCodes.Status502BadGateway, result);
        }
        return Ok(result);
    }

    [HttpGet("latest")]
    [ProducesResponseType(typeof(ApiResponse<QuizResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<QuizResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetLatest(Guid lectureId, CancellationToken ct)
    {
        var result = await _service.GetLatestByLectureIdAsync(lectureId, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<QuizResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<QuizResponse>>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll(Guid lectureId, CancellationToken ct)
    {
        var result = await _service.GetAllByLectureIdAsync(lectureId, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }
}
