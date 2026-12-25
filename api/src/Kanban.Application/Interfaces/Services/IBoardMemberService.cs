using Kanban.Application.DTOs.BoardMembers;
using Kanban.Application.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kanban.Application.Interfaces.Services
{
    public interface IBoardMemberService
    {
        Task<List<BoardMemberResponse>?> GetAllAsync(int boardId, string userId);
        Task<AddBoardMemberResult> AddAsync(int boardId, AddBoardMemberRequest request, string userId);
        Task<bool> DeleteAsync(int boardId, string memberUserId, string userId);
    }
}
