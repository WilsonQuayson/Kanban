using Kanban.Application.DTOs.BoardColumn;
using Kanban.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[ApiController]
[Route("api")]
[Authorize]
public class BoardColumnController(IBoardColumnService service) : ControllerBase
{
    [HttpGet("boards/{boardId}/columns")]
    public async Task<ActionResult<List<BoardColumnResponse>>> GetAllAsync(int boardId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId is null)
            return Unauthorized();

        var columns = await service.GetAllAsync(boardId, userId);

        if (columns is null)
            return NotFound();

        return Ok(columns);
    }

    [HttpPost("boards/{boardId}/columns")]
    public async Task<ActionResult<BoardColumnResponse>> CreateAsync(int boardId, [FromBody] BoardColumnRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId is null)
            return Unauthorized();

        var column = await service.CreateAsync(boardId, request, userId);

        if (column is null)
            return NotFound();

        return StatusCode(201, column);
    }

    [HttpPut("columns/{id}")]
    public async Task<ActionResult<BoardColumnResponse>> UpdateAsync(int id, [FromBody] BoardColumnRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId is null)
            return Unauthorized();

        var column = await service.UpdateAsync(id, request, userId);

        if (column is null)
            return NotFound();

        return Ok(column);
    }

    [HttpDelete("columns/{id}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId is null)
            return Unauthorized();

        var deleted = await service.DeleteAsync(id, userId);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}