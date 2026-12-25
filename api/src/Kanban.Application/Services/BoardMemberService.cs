using Kanban.Application.DTOs.BoardMembers;
using Kanban.Application.Enums;
using Kanban.Application.Interfaces.Repositories;
using Kanban.Application.Interfaces.Services;
using Kanban.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kanban.Application.Services
{
    public class BoardMemberService(IBoardMemberRepository memberRepository, IBoardRepository boardRepository) : IBoardMemberService
    {
        public async Task<List<BoardMemberResponse>?> GetAllAsync(int boardId, string userId)
        {
            var board = await boardRepository.GetByIdAsync(boardId);

            if (board is null)
                return null;

            var hasAccess = board.OwnerId == userId ||
                board.Members.Any(m => m.UserId == userId);

            if (!hasAccess)
                return null;

            return await memberRepository.GetMembersAsync(boardId);
        }

        public async Task<AddBoardMemberResult> AddAsync(int boardId, AddBoardMemberRequest request, string userId)
        {
            var board = await boardRepository.GetByIdAsync(boardId);

            if (board is null || board.OwnerId != userId)
                return AddBoardMemberResult.NotFound;

            var memberUserId = await memberRepository.FindUserIdByEmailAsync(request.Email);

            if (memberUserId is null)
                return AddBoardMemberResult.NotFound;

            var alreadyMember = board.OwnerId == memberUserId ||
                board.Members.Any(m => m.UserId == memberUserId);

            if (alreadyMember)
                return AddBoardMemberResult.AlreadyMember;

            memberRepository.Add(new BoardMember
            {
                BoardId = boardId,
                UserId = memberUserId
            });

            await memberRepository.SaveChangesAsync();

            return AddBoardMemberResult.Success;
        }

        public async Task<bool> DeleteAsync(int boardId, string memberUserId, string userId)
        {
            var board = await boardRepository.GetByIdAsync(boardId);

            if (board is null || board.OwnerId != userId)
                return false;

            if (board.OwnerId == memberUserId)
                return false;

            var member = board.Members.FirstOrDefault(m => m.UserId == memberUserId);

            if (member is null)
                return false;

            var assignedTasks = await memberRepository.GetAssignedTasksAsync(boardId, memberUserId);

            foreach (var task in assignedTasks)
            {
                task.AssignedUserId = null;
            }

            memberRepository.Delete(member);

            await memberRepository.SaveChangesAsync();

            return true;
        }
    }
}
