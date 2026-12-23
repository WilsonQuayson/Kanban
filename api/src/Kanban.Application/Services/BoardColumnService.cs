using Kanban.Application.DTOs.BoardColumn;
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
    public class BoardColumnService(IBoardColumnRepository columnRepository, IBoardRepository boardRepository) : IBoardColumnService
    {
        public async Task<List<BoardColumnResponse>?> GetAllAsync(int boardId, string userId)
        {
            var board = await boardRepository.GetByIdAsync(boardId);

            if (board is null || (board.OwnerId != userId && !board.Members.Any(m => m.UserId == userId)))
                return null;

            var columns = await columnRepository.GetAllByBoardIdAsync(boardId);

            return columns.Select(DtoResponseMapper).ToList();
        }

        public async Task<BoardColumnResponse?> CreateAsync(int boardId, BoardColumnRequest request, string userId)
        {
            var board = await boardRepository.GetByIdAsync(boardId);

            if (board is null || board.OwnerId != userId)
                return null;

            var column = new BoardColumn
            {
                Name = request.Name,
                BoardId = boardId,
                Position = await columnRepository.GetNextPositionAsync(boardId)
            };

            columnRepository.Add(column);
            await columnRepository.SaveChangesAsync();

            return DtoResponseMapper(column);
        }

        public async Task<BoardColumnResponse?> UpdateAsync(int id, BoardColumnRequest request, string userId)
        {
            var column = await columnRepository.GetByIdAsync(id);

            if (column is null)
                return null;

            var board = await boardRepository.GetByIdAsync(column.BoardId);

            if (board is null || board.OwnerId != userId)
                return null;

            column.Name = request.Name;

            await columnRepository.SaveChangesAsync();

            return DtoResponseMapper(column);
        }

        public async Task<bool> DeleteAsync(int id, string userId)
        {
            var column = await columnRepository.GetByIdAsync(id);

            if (column is null)
                return false;

            var board = await boardRepository.GetByIdAsync(column.BoardId);

            if (board is null || board.OwnerId != userId)
                return false;

            columnRepository.Delete(column);
            await columnRepository.SaveChangesAsync();

            return true;
        }

        private static BoardColumnResponse DtoResponseMapper(BoardColumn column)
        {
            return new BoardColumnResponse
            {
                Id = column.Id,
                Name = column.Name,
                Position = column.Position,
                BoardId = column.BoardId
            };
        }
    }
}
