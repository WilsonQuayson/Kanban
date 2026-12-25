using Kanban.Application.DTOs.BoardMembers;
using Kanban.Application.Interfaces.Repositories;
using Kanban.Domain.Entities;
using Kanban.Infrastructure.Data;
using Kanban.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kanban.Infrastructure.Repositories
{
    public class BoardMemberRepository(AppDbContext context, UserManager<ApplicationUser> userManager) : IBoardMemberRepository
    {
        public async Task<string?> FindUserIdByEmailAsync(string email)
        {
            var user = await userManager.FindByEmailAsync(email.Trim());
            return user?.Id;
        }

        public async Task<List<BoardMemberResponse>> GetMembersAsync(int boardId)
        {
            return await (
                from member in context.BoardMembers
                join user in context.Users on member.UserId equals user.Id
                join board in context.Boards on member.BoardId equals board.Id
                where member.BoardId == boardId
                select new BoardMemberResponse
                {
                    UserId = member.UserId,
                    Email = user.Email ?? string.Empty,
                    IsOwner = board.OwnerId == member.UserId
                }
            ).ToListAsync();
        }

        public async Task<List<KanbanTask>> GetAssignedTasksAsync(int boardId, string userId)
        {
            return await context.KanbanTasks
                .Where(t => t.BoardColumn.BoardId == boardId &&
                            t.AssignedUserId == userId)
                .ToListAsync();
        }

        public void Add(BoardMember member)
        {
            context.BoardMembers.Add(member);
        }

        public void Delete(BoardMember member)
        {
            context.BoardMembers.Remove(member);
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
