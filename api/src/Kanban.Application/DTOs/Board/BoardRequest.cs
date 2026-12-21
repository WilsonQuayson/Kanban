using Kanban.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kanban.Application.DTOs.Boards
{
    public class BoardRequest
    {
        [Required]
        [MaxLength(100)]
        [RegularExpression(@".*\S.*", ErrorMessage = "Board name cannot be empty or whitespace.")]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
