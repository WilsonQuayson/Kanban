using Kanban.Application.Interfaces.Repositories;
using Kanban.Domain.Entities;
using Kanban.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.Repositories
{
    public class BoardRepository(AppDbContext context) : IBoardRepository
    {
        public void Add(Board board)
        {
            context.Boards.Add(board);
        }

        public void Delete(Board board)
        {
            context.Boards.Remove(board);
        }

        public async Task<List<Board>> GetAllByUserIdAsync(string userId)
        {
            return await context.Boards
                .Where(b => b.OwnerId == userId || b.Members.Any(m => m.UserId == userId))
                .ToListAsync();
        }

        public async Task<Board?> GetByIdAsync(int id)
        {
            return await context.Boards
                .Include(b => b.Members)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
