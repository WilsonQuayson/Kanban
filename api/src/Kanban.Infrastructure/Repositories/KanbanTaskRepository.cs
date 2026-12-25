using Kanban.Application.Interfaces.Repositories;
using Kanban.Domain.Entities;
using Kanban.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.Repositories;

public class KanbanTaskRepository(AppDbContext context) : IKanbanTaskRepository
{
    public async Task<List<KanbanTask>> GetAllByColumnIdAsync(int columnId)
    {
        return await context.KanbanTasks
            .Where(t => t.BoardColumnId == columnId)
            .OrderBy(t => t.Position)
            .ToListAsync();
    }

    public async Task<KanbanTask?> GetByIdAsync(int id)
    {
        return await context.KanbanTasks.FindAsync(id);
    }

    public async Task<int> GetNextPositionAsync(int columnId)
    {
        var maxPosition = await context.KanbanTasks
            .Where(t => t.BoardColumnId == columnId)
            .Select(t => (int?)t.Position)
            .MaxAsync();

        return (maxPosition ?? -1) + 1;
    }

    public void Add(KanbanTask task)
    {
        context.KanbanTasks.Add(task);
    }

    public void Delete(KanbanTask task)
    {
        context.KanbanTasks.Remove(task);
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }

    public async Task<List<KanbanTask>> GetAllByBoardIdAsync(int boardId)
    {
        return await context.KanbanTasks
            .Where(t => t.BoardColumn.BoardId == boardId)
            .OrderBy(t => t.Position)
            .ToListAsync();
    }
}