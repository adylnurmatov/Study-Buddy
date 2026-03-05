using Microsoft.AspNetCore.Mvc;
using StudyBuddy.Application.DTOs.Requests;
using StudyBuddy.Application.DTOs.Responses;
using StudyBuddy.Application.Interfaces;

namespace StudyBuddy.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public sealed class LecturesController : ControllerBase
{
    private readonly ILectureService _service;
    private readonly ILogger<LecturesController> _logger;

    public LecturesController(ILectureService service, ILogger<LecturesController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<LectureDetailResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<LectureDetailResponse>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateLectureRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(BuildValidationError<LectureDetailResponse>());

        var result = await _service.CreateAsync(request, ct);
        if (!result.Success) return BadRequest(result);

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<LectureDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LectureDetailResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResponse<LectureResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] PagedRequest request, CancellationToken ct)
        => Ok(await _service.GetAllAsync(request, ct));

    [HttpPut("{id:guid}/content")]
    [ProducesResponseType(typeof(ApiResponse<LectureDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LectureDetailResponse>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<LectureDetailResponse>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateContent(Guid id, [FromBody] UpdateLectureContentRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(BuildValidationError<LectureDetailResponse>());

        var result = await _service.UpdateContentAsync(id, request, ct);
        if (!result.Success)
            return result.Message?.Contains("not found") == true ? NotFound(result) : BadRequest(result);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await _service.DeleteAsync(id, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    private ApiResponse<T> BuildValidationError<T>() =>
        ApiResponse<T>.Fail("Validation failed.",
            ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
}
