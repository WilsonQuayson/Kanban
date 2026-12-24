using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kanban.Application.DTOs.KanbanTasks;

public class UpdateTaskAssigneeRequest
{
    public string? UserId { get; set; }
}
