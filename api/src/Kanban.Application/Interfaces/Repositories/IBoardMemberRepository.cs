using Kanban.Application.DTOs.BoardMembers;
using Kanban.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kanban.Application.Interfaces.Repositories
{
    public interface IBoardMemberRepository
    {
        Task<string?> FindUserIdByEmailAsync(string email);
        Task<List<BoardMemberResponse>> GetMembersAsync(int boardId);
        Task<List<KanbanTask>> GetAssignedTasksAsync(int boardId, string userId);
        void Add(BoardMember member);
        void Delete(BoardMember member);
        Task SaveChangesAsync();
    }
}
