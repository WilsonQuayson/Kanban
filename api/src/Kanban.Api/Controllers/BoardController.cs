using Kanban.Application.DTOs.Board;
using Kanban.Application.DTOs.Boards;
using Kanban.Application.Interfaces.Repositories;
using Kanban.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Kanban.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BoardController(IBoardService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<BoardResponse>>> GetAllAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId is null)
                return Unauthorized();

            var boards = await service.GetAllAsync(userId);

            return Ok(boards);
        }

        [HttpGet("{id}", Name = "GetBoardById")]
        public async Task<ActionResult<BoardResponse>> GetByIdAsync(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId is null)
                return Unauthorized();

            var board = await service.GetByIdAsync(id, userId);

            if (board is null)
                return NotFound();

            return Ok(board);
        }

        [HttpGet("{id}/details")]
        public async Task<ActionResult<BoardDetailsResponse>> GetDetailsAsync(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId is null)
                return Unauthorized();

            var board = await service.GetDetailsAsync(id, userId);

            if (board is null)
                return NotFound();

            return Ok(board);
        }

        [HttpPost]
        public async Task<ActionResult<BoardResponse>> CreateAsync([FromBody] BoardRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId is null)
                return Unauthorized();

            var board = await service.CreateAsync(request, userId);

            return CreatedAtRoute("GetBoardById", new { id = board.Id }, board);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<BoardResponse>> UpdateAsync(int id, [FromBody] BoardRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId is null)
                return Unauthorized();

            var board = await service.UpdateAsync(id, request, userId);

            if (board is null)
                return NotFound();

            return Ok(board);
        }

        [HttpDelete("{id}")]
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
}
