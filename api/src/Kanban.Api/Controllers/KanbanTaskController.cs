using Kanban.Application.Common;
using Kanban.Application.DTOs.KanbanTask;
using Kanban.Application.DTOs.KanbanTasks;
using Kanban.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Kanban.Api.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class KanbanTaskController(IKanbanTaskService service) : ControllerBase
{
    [HttpGet("columns/{columnId}/tasks")]
    public async Task<ActionResult<List<KanbanTaskResponse>>> GetAllAsync(int columnId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId is null)
            return Unauthorized();

        var tasks = await service.GetAllAsync(columnId, userId);

        if (tasks is null)
            return NotFound();

        return Ok(tasks);
    }

    [HttpPost("columns/{columnId}/tasks")]
    public async Task<ActionResult<KanbanTaskResponse>> CreateAsync(int columnId, [FromBody] KanbanTaskRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId is null)
            return Unauthorized();

        var task = await service.CreateAsync(columnId, request, userId);

        if (task is null)
            return NotFound();

        return StatusCode(201, task);
    }

    [HttpPut("tasks/{id}")]
    public async Task<ActionResult<KanbanTaskResponse>> UpdateAsync(int id, [FromBody] KanbanTaskRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId is null)
            return Unauthorized();

        var task = await service.UpdateAsync(id, request, userId);

        if (task is null)
            return NotFound();

        return Ok(task);
    }

    [HttpDelete("tasks/{id}")]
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

    [HttpPatch("tasks/{id}/move")]
    public async Task<ActionResult<KanbanTaskResponse>> MoveAsync(int id, [FromBody] MoveTaskRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId is null)
            return Unauthorized();

        var result = await service.MoveAsync(id, request, userId);

        if (result.IsSuccess)
            return Ok(result.Value);

        return result.Error switch
        {
            ErrorType.Validation => BadRequest(new { message = result.Message }),
            ErrorType.Conflict => Conflict(new { message = result.Message }),
            _ => NotFound(new { message = result.Message })
        };
    }

    [HttpPatch("tasks/{id}/assignee")]
    public async Task<ActionResult<KanbanTaskResponse>> UpdateAssigneeAsync(int id, [FromBody] UpdateTaskAssigneeRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId is null)
            return Unauthorized();

        var result = await service.UpdateAssigneeAsync(id, request, userId);

        if (result.IsSuccess)
            return Ok(result.Value);

        return result.Error switch
        {
            ErrorType.Validation => BadRequest(new { message = result.Message }),
            ErrorType.Conflict => Conflict(new { message = result.Message }),
            _ => NotFound(new { message = result.Message })
        };
    }
}