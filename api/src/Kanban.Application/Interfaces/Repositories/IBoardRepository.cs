using Kanban.Application.DTOs.Board;
using Kanban.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kanban.Application.Interfaces.Repositories
{
    public interface IBoardRepository
    {
        Task<Board?> GetByIdAsync(int id);
        Task<List<Board>> GetAllByUserIdAsync(string userId);
        void Add(Board board);
        void Delete(Board board);
        Task SaveChangesAsync();
    }
}
