using Kanban.Application.DTOs.Board;
using Kanban.Application.DTOs.Boards;
using Kanban.Application.DTOs.KanbanTask;
using Kanban.Application.Interfaces.Repositories;
using Kanban.Application.Interfaces.Services;
using Kanban.Domain.Entities;


namespace Kanban.Application.Services
{
    public class BoardService(IBoardRepository repository, IBoardColumnRepository columnRepository, IKanbanTaskRepository taskRepository) : IBoardService
    {
        public async Task<BoardResponse> CreateAsync(BoardRequest request, string userId)
        {
            var board = new Board
            {
                Name = request.Name,
                Description = request.Description,
                OwnerId = userId
            };

            board.Members.Add(new BoardMember
            {
                UserId = userId
            });

            repository.Add(board);
            await repository.SaveChangesAsync();

            return DtoResponseMapper(board);
        }

        public async Task<bool> DeleteAsync(int id, string userId)
        {
            var board = await repository.GetByIdAsync(id);

            if(board == null || board.OwnerId != userId)
            {
                return false;
            }

            repository.Delete(board);
            await repository.SaveChangesAsync();
            return true;
        }

        public async Task<List<BoardResponse>> GetAllAsync(string userId)
        {
            var boards = await repository.GetAllByUserIdAsync(userId);

            return boards.Select(DtoResponseMapper).ToList();
        }

        public async Task<BoardResponse?> GetByIdAsync(int id, string userId)
        {
            var board = await repository.GetByIdAsync(id);

            if (board is null)
            {
                return null;
            }

            if (board.OwnerId != userId && !board.Members.Any(m => m.UserId == userId))
            {
                return null;
            }

            return DtoResponseMapper(board);
        }

        public async Task<BoardResponse?> UpdateAsync(int id, BoardRequest request, string userId)
        {
            var board = await repository.GetByIdAsync(id);

            if(board == null || board.OwnerId != userId)
            {
                return null;
            }

            board.Name = request.Name;
            board.Description = request.Description;

            await repository.SaveChangesAsync();
            return DtoResponseMapper(board);
        }

        private static BoardResponse DtoResponseMapper(Board board)
        {
            return new BoardResponse
            {
                Id = board.Id,
                Name = board.Name,
                Description = board.Description,
                CreatedAt = board.CreatedAt,
                OwnerId = board.OwnerId
            };
        }

        public async Task<BoardDetailsResponse?> GetDetailsAsync(int boardId, string userId)
        {
            var board = await repository.GetByIdAsync(boardId);

            if (board is null)
                return null;

            var hasAccess = board.OwnerId == userId ||
                board.Members.Any(m => m.UserId == userId);

            if (!hasAccess)
                return null;

            var columns = await columnRepository.GetAllByBoardIdAsync(boardId);
            var tasks = await taskRepository.GetAllByBoardIdAsync(boardId);

            var tasksByColumn = tasks
                .GroupBy(t => t.BoardColumnId)
                .ToDictionary(g => g.Key, g => g.ToList());

            return new BoardDetailsResponse
            {
                Id = board.Id,
                Name = board.Name,
                Description = board.Description,
                CreatedAt = board.CreatedAt,
                OwnerId = board.OwnerId,

                Columns = columns.Select(column => new BoardColumnDetailsResponse
                {
                    Id = column.Id,
                    Name = column.Name,
                    Position = column.Position,
                    BoardId = column.BoardId,

                    Tasks = tasksByColumn
                        .GetValueOrDefault(column.Id, [])
                        .Select(task => new KanbanTaskResponse
                        {
                            Id = task.Id,
                            Title = task.Title,
                            Description = task.Description,
                            Position = task.Position,
                            CreatedAt = task.CreatedAt,
                            BoardColumnId = task.BoardColumnId,
                            AssignedUserId = task.AssignedUserId
                        })
                        .ToList()
                }).ToList()
            };
        }
    }
}
