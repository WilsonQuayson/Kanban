using Kanban.Application.DTOs.BoardMembers;
using Kanban.Application.Enums;
using Kanban.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Kanban.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/boards/{boardId}/members")]
    public class BoardMemberController(IBoardMemberService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<BoardMemberResponse>>> GetAllAsync(int boardId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId is null)
                return Unauthorized();

            var members = await service.GetAllAsync(boardId, userId);

            if (members is null)
                return NotFound();

            return Ok(members);
        }

        [HttpPost]
        public async Task<IActionResult> AddAsync(int boardId, [FromBody] AddBoardMemberRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId is null)
                return Unauthorized();

            var result = await service.AddAsync(boardId, request, userId);

            return result switch
            {
                AddBoardMemberResult.Success => NoContent(),
                AddBoardMemberResult.AlreadyMember => Conflict("User is already a board member."),
                _ => NotFound()
            };
        }

        [HttpDelete("{memberUserId}")]
        public async Task<IActionResult> DeleteAsync(int boardId, string memberUserId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId is null)
                return Unauthorized();

            var deleted = await service.DeleteAsync(boardId, memberUserId, userId);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
