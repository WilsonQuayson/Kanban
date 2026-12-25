using Kanban.Application.Common;
using Kanban.Application.DTOs.KanbanTask;
using Kanban.Application.DTOs.KanbanTasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kanban.Application.Interfaces.Services
{
    public interface IKanbanTaskService
    {
        Task<List<KanbanTaskResponse>?> GetAllAsync(int columnId, string userId);
        Task<KanbanTaskResponse?> CreateAsync(int columnId, KanbanTaskRequest request, string userId);
        Task<KanbanTaskResponse?> UpdateAsync(int id, KanbanTaskRequest request, string userId);
        Task<bool> DeleteAsync(int id, string userId);
        Task<Result<KanbanTaskResponse>> MoveAsync(int id, MoveTaskRequest request, string userId);
        Task<Result<KanbanTaskResponse>> UpdateAssigneeAsync(int id, UpdateTaskAssigneeRequest request, string userId);
    }
}
