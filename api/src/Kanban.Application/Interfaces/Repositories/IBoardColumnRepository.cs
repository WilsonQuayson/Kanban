using Kanban.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kanban.Application.Interfaces.Repositories
{
    public interface IBoardColumnRepository
    {
        Task<List<BoardColumn>> GetAllByBoardIdAsync(int boardId);
        Task<BoardColumn?> GetByIdAsync(int id);
        Task<int> GetNextPositionAsync(int boardId);
        void Add(BoardColumn column);
        void Delete(BoardColumn column);
        Task SaveChangesAsync();
    }
}
