using Kanban.Application.Common;
using Kanban.Application.DTOs.KanbanTasks;
using Kanban.Application.Interfaces.Repositories;
using Kanban.Application.Services;
using Kanban.Domain.Entities;
using Moq;
using Xunit;

namespace Kanban.Application.Tests.Services;

public class KanbanTaskServiceTests
{
    [Fact]
    public async Task UpdateAssigneeAsync_WhenBothUsersAreMembers_ReturnsSuccess()
    {
        // Arrange
        var boardId = 1;
        var columnId = 10;
        var taskId = 100;
        var requestingUserId = "user-a";
        var assigneeUserId = "user-b";

        var board = new Board
        {
            Id = boardId,
            Name = "Test Board",
            OwnerId = "owner",
            Members =
            [
                new BoardMember { BoardId = boardId, UserId = requestingUserId },
                new BoardMember { BoardId = boardId, UserId = assigneeUserId }
            ]
        };

        var column = new BoardColumn
        {
            Id = columnId,
            Name = "To Do",
            BoardId = boardId
        };

        var task = new KanbanTask
        {
            Id = taskId,
            Title = "Test Task",
            BoardColumnId = columnId
        };

        var taskRepository = new Mock<IKanbanTaskRepository>();
        var columnRepository = new Mock<IBoardColumnRepository>();
        var boardRepository = new Mock<IBoardRepository>();

        taskRepository
            .Setup(r => r.GetByIdAsync(taskId))
            .ReturnsAsync(task);

        columnRepository
            .Setup(r => r.GetByIdAsync(columnId))
            .ReturnsAsync(column);

        boardRepository
            .Setup(r => r.GetByIdAsync(boardId))
            .ReturnsAsync(board);

        var service = new KanbanTaskService(
            taskRepository.Object,
            columnRepository.Object,
            boardRepository.Object
        );

        var request = new UpdateTaskAssigneeRequest
        {
            UserId = assigneeUserId
        };

        // Act
        var result = await service.UpdateAssigneeAsync(
            taskId,
            request,
            requestingUserId
        );

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(assigneeUserId, result.Value?.AssignedUserId);
        Assert.Equal(assigneeUserId, task.AssignedUserId);

        taskRepository.Verify(
            r => r.SaveChangesAsync(),
            Times.Once
        );
    }

    [Fact]
    public async Task UpdateAssigneeAsync_WhenAssigneeIsNotMember_ReturnsValidationError()
    {
        // Arrange
        var boardId = 1;
        var columnId = 10;
        var taskId = 100;
        var requestingUserId = "owner";
        var invalidAssigneeId = "outsider";

        var board = new Board
        {
            Id = boardId,
            Name = "Test Board",
            OwnerId = requestingUserId
        };

        var column = new BoardColumn
        {
            Id = columnId,
            Name = "To Do",
            BoardId = boardId
        };

        var task = new KanbanTask
        {
            Id = taskId,
            Title = "Test Task",
            BoardColumnId = columnId
        };

        var taskRepository = new Mock<IKanbanTaskRepository>();
        var columnRepository = new Mock<IBoardColumnRepository>();
        var boardRepository = new Mock<IBoardRepository>();

        taskRepository
            .Setup(r => r.GetByIdAsync(taskId))
            .ReturnsAsync(task);

        columnRepository
            .Setup(r => r.GetByIdAsync(columnId))
            .ReturnsAsync(column);

        boardRepository
            .Setup(r => r.GetByIdAsync(boardId))
            .ReturnsAsync(board);

        var service = new KanbanTaskService(
            taskRepository.Object,
            columnRepository.Object,
            boardRepository.Object
        );

        var request = new UpdateTaskAssigneeRequest
        {
            UserId = invalidAssigneeId
        };

        // Act
        var result = await service.UpdateAssigneeAsync(
            taskId,
            request,
            requestingUserId
        );

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error);
        Assert.Null(task.AssignedUserId);

        taskRepository.Verify(
            r => r.SaveChangesAsync(),
            Times.Never
        );
    }
}