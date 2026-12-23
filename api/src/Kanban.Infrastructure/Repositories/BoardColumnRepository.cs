using Kanban.Application.Interfaces.Repositories;
using Kanban.Domain.Entities;
using Kanban.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

public class BoardColumnRepository(AppDbContext context) : IBoardColumnRepository
{
    public async Task<List<BoardColumn>> GetAllByBoardIdAsync(int boardId)
    {
        return await context.BoardColumns
            .Where(c => c.BoardId == boardId)
            .OrderBy(c => c.Position)
            .ToListAsync();
    }

    public async Task<BoardColumn?> GetByIdAsync(int id)
    {
        return await context.BoardColumns.FindAsync(id);
    }

    public async Task<int> GetNextPositionAsync(int boardId)
    {
        var maxPosition = await context.BoardColumns
            .Where(c => c.BoardId == boardId)
            .Select(c => (int?)c.Position)
            .MaxAsync();

        return (maxPosition ?? -1) + 1;
    }

    public void Add(BoardColumn column)
    {
        context.BoardColumns.Add(column);
    }

    public void Delete(BoardColumn column)
    {
        context.BoardColumns.Remove(column);
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}