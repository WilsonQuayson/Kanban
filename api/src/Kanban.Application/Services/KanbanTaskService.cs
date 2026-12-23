using Kanban.Application.DTOs.KanbanTask;
using Kanban.Application.Interfaces.Repositories;
using Kanban.Application.Interfaces.Services;
using Kanban.Domain.Entities;

namespace Kanban.Application.Services;

public class KanbanTaskService(IKanbanTaskRepository taskRepository, IBoardColumnRepository columnRepository, IBoardRepository boardRepository) : IKanbanTaskService
{
    public async Task<List<KanbanTaskResponse>?> GetAllAsync(int columnId, string userId)
    {
        var column = await columnRepository.GetByIdAsync(columnId);

        if (column is null || !await HasBoardAccessAsync(column.BoardId, userId))
            return null;

        var tasks = await taskRepository.GetAllByColumnIdAsync(columnId);

        return tasks.Select(DtoResponseMapper).ToList();
    }

    public async Task<KanbanTaskResponse?> CreateAsync(int columnId, KanbanTaskRequest request, string userId)
    {
        var column = await columnRepository.GetByIdAsync(columnId);

        if (column is null || !await HasBoardAccessAsync(column.BoardId, userId))
            return null;

        var task = new KanbanTask
        {
            Title = request.Title,
            Description = request.Description,
            BoardColumnId = columnId,
            Position = await taskRepository.GetNextPositionAsync(columnId)
        };

        taskRepository.Add(task);
        await taskRepository.SaveChangesAsync();

        return DtoResponseMapper(task);
    }

    public async Task<KanbanTaskResponse?> UpdateAsync(int id, KanbanTaskRequest request, string userId)
    {
        var task = await taskRepository.GetByIdAsync(id);

        if (task is null)
            return null;

        var column = await columnRepository.GetByIdAsync(task.BoardColumnId);

        if (column is null || !await HasBoardAccessAsync(column.BoardId, userId))
            return null;

        task.Title = request.Title;
        task.Description = request.Description;

        await taskRepository.SaveChangesAsync();

        return DtoResponseMapper(task);
    }

    public async Task<bool> DeleteAsync(int id, string userId)
    {
        var task = await taskRepository.GetByIdAsync(id);

        if (task is null)
            return false;

        var column = await columnRepository.GetByIdAsync(task.BoardColumnId);

        if (column is null || !await HasBoardAccessAsync(column.BoardId, userId))
            return false;

        taskRepository.Delete(task);
        await taskRepository.SaveChangesAsync();

        return true;
    }

    private async Task<bool> HasBoardAccessAsync(int boardId, string userId)
    {
        var board = await boardRepository.GetByIdAsync(boardId);

        return board is not null &&
            (board.OwnerId == userId || board.Members.Any(m => m.UserId == userId));
    }

    private static KanbanTaskResponse DtoResponseMapper(KanbanTask task)
    {
        return new KanbanTaskResponse
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Position = task.Position,
            CreatedAt = task.CreatedAt,
            BoardColumnId = task.BoardColumnId
        };
    }
}