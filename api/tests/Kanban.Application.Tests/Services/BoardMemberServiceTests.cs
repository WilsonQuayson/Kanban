using Kanban.Application.DTOs.BoardMembers;
using Kanban.Application.Enums;
using Kanban.Application.Interfaces.Repositories;
using Kanban.Application.Services;
using Kanban.Domain.Entities;
using Moq;

namespace Kanban.Application.Tests.Services;

public class BoardMemberServiceTests
{
    [Fact]
    public async Task AddAsync_WhenUserIsNotOwner_ReturnsNotFound()
    {
        // Arrange
        var boardId = 1;
        var ownerId = "owner-123";
        var requestingUserId = "other-user-456";

        var board = new Board
        {
            Id = boardId,
            Name = "Test Board",
            OwnerId = ownerId
        };

        var boardRepository = new Mock<IBoardRepository>();
        var memberRepository = new Mock<IBoardMemberRepository>();

        boardRepository
            .Setup(r => r.GetByIdAsync(boardId))
            .ReturnsAsync(board);

        var service = new BoardMemberService(
            memberRepository.Object,
            boardRepository.Object
        );

        var request = new AddBoardMemberRequest
        {
            Email = "test@example.com"
        };

        // Act
        var result = await service.AddAsync(boardId, request, requestingUserId);

        // Assert
        Assert.Equal(AddBoardMemberResult.NotFound, result);

        memberRepository.Verify(
            r => r.Add(It.IsAny<BoardMember>()),
            Times.Never
        );

        memberRepository.Verify(
            r => r.SaveChangesAsync(),
            Times.Never
        );
    }

    [Fact]
    public async Task AddAsync_WhenOwnerAddsValidUser_ReturnsSuccess()
    {
        // Arrange
        var boardId = 1;
        var ownerId = "owner-123";
        var newUserId = "user-456";

        var board = new Board
        {
            Id = boardId,
            Name = "Test Board",
            OwnerId = ownerId
        };

        var boardRepository = new Mock<IBoardRepository>();
        var memberRepository = new Mock<IBoardMemberRepository>();

        boardRepository
            .Setup(r => r.GetByIdAsync(boardId))
            .ReturnsAsync(board);

        memberRepository
            .Setup(r => r.FindUserIdByEmailAsync("user@example.com"))
            .ReturnsAsync(newUserId);

        var service = new BoardMemberService(
            memberRepository.Object,
            boardRepository.Object
        );

        var request = new AddBoardMemberRequest
        {
            Email = "user@example.com"
        };

        // Act
        var result = await service.AddAsync(boardId, request, ownerId);

        // Assert
        Assert.Equal(AddBoardMemberResult.Success, result);

        memberRepository.Verify(
            r => r.Add(It.Is<BoardMember>(m =>
                m.BoardId == boardId &&
                m.UserId == newUserId)),
            Times.Once
        );

        memberRepository.Verify(
            r => r.SaveChangesAsync(),
            Times.Once
        );
    }

    [Fact]
    public async Task AddAsync_WhenUserAlreadyMember_ReturnsAlreadyMember()
    {
        // Arrange
        var boardId = 1;
        var ownerId = "owner-123";
        var existingUserId = "user-456";

        var board = new Board
        {
            Id = boardId,
            Name = "Test Board",
            OwnerId = ownerId,
            Members =
            [
                new BoardMember
            {
                BoardId = boardId,
                UserId = existingUserId
            }
            ]
        };

        var boardRepository = new Mock<IBoardRepository>();
        var memberRepository = new Mock<IBoardMemberRepository>();

        boardRepository
            .Setup(r => r.GetByIdAsync(boardId))
            .ReturnsAsync(board);

        memberRepository
            .Setup(r => r.FindUserIdByEmailAsync("user@example.com"))
            .ReturnsAsync(existingUserId);

        var service = new BoardMemberService(memberRepository.Object, boardRepository.Object);

        // Act
        var result = await service.AddAsync(
            boardId,
            new AddBoardMemberRequest { Email = "user@example.com" },
            ownerId
        );

        // Assert
        Assert.Equal(AddBoardMemberResult.AlreadyMember, result);

        memberRepository.Verify(
            r => r.Add(It.IsAny<BoardMember>()),
            Times.Never
        );

        memberRepository.Verify(
            r => r.SaveChangesAsync(),
            Times.Never
        );
    }

    [Fact]
    public async Task DeleteAsync_WhenRemovingMember_UnassignsTheirTasks()
    {
        // Arrange
        var boardId = 1;
        var ownerId = "owner-123";
        var memberUserId = "user-456";

        var member = new BoardMember
        {
            BoardId = boardId,
            UserId = memberUserId
        };

        var board = new Board
        {
            Id = boardId,
            Name = "Test Board",
            OwnerId = ownerId,
            Members = [member]
        };

        var assignedTasks = new List<KanbanTask>
        {
            new() { Id = 1, Title = "Task A", AssignedUserId = memberUserId },
            new() { Id = 2, Title = "Task B", AssignedUserId = memberUserId }
        };

        var boardRepository = new Mock<IBoardRepository>();
        var memberRepository = new Mock<IBoardMemberRepository>();

        boardRepository
            .Setup(r => r.GetByIdAsync(boardId))
            .ReturnsAsync(board);

        memberRepository
            .Setup(r => r.GetAssignedTasksAsync(boardId, memberUserId))
            .ReturnsAsync(assignedTasks);

        var service = new BoardMemberService(memberRepository.Object, boardRepository.Object);

        // Act
        var result = await service.DeleteAsync(boardId, memberUserId, ownerId);

        // Assert
        Assert.True(result);
        Assert.All(assignedTasks, task => Assert.Null(task.AssignedUserId));

        memberRepository.Verify(r => r.Delete(member), Times.Once);
        memberRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
    }
}