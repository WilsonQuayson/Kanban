using Kanban.Application.Common;
using Kanban.Application.DTOs.KanbanTask;
using Kanban.Application.DTOs.KanbanTasks;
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

        var tasks = await taskRepository.GetAllByColumnIdAsync(column.Id);

        taskRepository.Delete(task);

        var remainingTasks = tasks
            .Where(t => t.Id != id)
            .ToList();

        for (int i = 0; i < remainingTasks.Count; i++)
        {
            remainingTasks[i].Position = i;
        }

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
            BoardColumnId = task.BoardColumnId,
            AssignedUserId = task.AssignedUserId
        };
    }

    public async Task<Result<KanbanTaskResponse>> MoveAsync(int id, MoveTaskRequest request, string userId)
    {
        var task = await taskRepository.GetByIdAsync(id);

        if (task is null)
        {
            return Result<KanbanTaskResponse>.Failure(
                ErrorType.NotFound,
                "Task or destination column not found."
            );
        }

        var sourceColumn = await columnRepository.GetByIdAsync(task.BoardColumnId);
        var destinationColumn = await columnRepository.GetByIdAsync(request.DestinationColumnId);

        if (sourceColumn is null || destinationColumn is null)
        {
            return Result<KanbanTaskResponse>.Failure(
                ErrorType.NotFound,
                "Task or destination column not found."
            );
        }


        if (sourceColumn.BoardId != destinationColumn.BoardId)
        {
            return Result<KanbanTaskResponse>.Failure(
                ErrorType.Validation,
                "Tasks cannot be moved between different boards."
            );
        }

        if (!await HasBoardAccessAsync(sourceColumn.BoardId, userId))
            return Result<KanbanTaskResponse>.Failure(
                ErrorType.NotFound,
                "Task or destination column not found."
            );

        var sourceTasks = await taskRepository.GetAllByColumnIdAsync(sourceColumn.Id);

        var destinationTasks = sourceColumn.Id == destinationColumn.Id
            ? sourceTasks
            : await taskRepository.GetAllByColumnIdAsync(destinationColumn.Id);

        sourceTasks.RemoveAll(t => t.Id == task.Id);

        var position = Math.Clamp(request.Position, 0, destinationTasks.Count);

        destinationTasks.Insert(position, task);

        task.BoardColumnId = destinationColumn.Id;

        for (int i = 0; i < sourceTasks.Count; i++)
        {
            sourceTasks[i].Position = i;
        }

        for (int i = 0; i < destinationTasks.Count; i++)
        {
            destinationTasks[i].Position = i;
        }

        await taskRepository.SaveChangesAsync();

        return Result<KanbanTaskResponse>.Success(DtoResponseMapper(task));
    }

    public async Task<Result<KanbanTaskResponse>> UpdateAssigneeAsync(int id, UpdateTaskAssigneeRequest request, string userId)
    {
        var task = await taskRepository.GetByIdAsync(id);

        if (task is null)
            return Result<KanbanTaskResponse>.Failure(ErrorType.NotFound, "Task not found.");

        var column = await columnRepository.GetByIdAsync(task.BoardColumnId);

        if (column is null)
            return Result<KanbanTaskResponse>.Failure(ErrorType.NotFound, "Task not found.");

        var board = await boardRepository.GetByIdAsync(column.BoardId);

        if (board is null)
            return Result<KanbanTaskResponse>.Failure(ErrorType.NotFound, "Board not found.");

        var hasAccess = board.OwnerId == userId ||
            board.Members.Any(m => m.UserId == userId);

        if (!hasAccess)
            return Result<KanbanTaskResponse>.Failure(ErrorType.NotFound, "Task not found.");

        if (request.UserId is not null)
        {
            var isValidAssignee = board.OwnerId == request.UserId ||
                board.Members.Any(m => m.UserId == request.UserId);

            if (!isValidAssignee)
            {
                return Result<KanbanTaskResponse>.Failure(
                    ErrorType.Validation,
                    "The selected user is not a member of this board."
                );
            }
        }

        task.AssignedUserId = request.UserId;

        await taskRepository.SaveChangesAsync();

        return Result<KanbanTaskResponse>.Success(DtoResponseMapper(task));
    }
}