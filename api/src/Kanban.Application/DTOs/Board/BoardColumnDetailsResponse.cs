using Kanban.Application.DTOs.KanbanTask;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kanban.Application.DTOs.Board
{
    public class BoardColumnDetailsResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Position { get; set; }
        public int BoardId { get; set; }

        public List<KanbanTaskResponse> Tasks { get; set; } = [];
    }
}
