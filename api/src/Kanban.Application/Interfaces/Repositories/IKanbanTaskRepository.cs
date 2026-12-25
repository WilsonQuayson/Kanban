using Kanban.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kanban.Application.Interfaces.Repositories
{
    public interface IKanbanTaskRepository
    {
        Task<List<KanbanTask>> GetAllByColumnIdAsync(int columnId);
        Task<KanbanTask?> GetByIdAsync(int id);
        Task<int> GetNextPositionAsync(int columnId);
        void Add(KanbanTask task);
        void Delete(KanbanTask task);
        Task SaveChangesAsync();
        Task<List<KanbanTask>> GetAllByBoardIdAsync(int boardId);
    }
}
