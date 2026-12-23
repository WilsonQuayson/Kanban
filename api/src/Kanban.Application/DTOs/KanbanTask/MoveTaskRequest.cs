using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kanban.Application.DTOs.KanbanTasks;

public class MoveTaskRequest
{
    [Range(1, int.MaxValue)]
    public int DestinationColumnId { get; set; }

    [Range(0, int.MaxValue)]
    public int Position { get; set; }
}
