using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kanban.Application.DTOs.KanbanTask
{
    public class KanbanTaskResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Position { get; set; }
        public DateTime CreatedAt { get; set; }
        public int BoardColumnId { get; set; }

        public string? AssignedUserId { get; set; }
    }
}
