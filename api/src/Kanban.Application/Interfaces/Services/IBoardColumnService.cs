using Kanban.Application.DTOs.BoardColumn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kanban.Application.Interfaces.Services
{
    public interface IBoardColumnService
    {
        Task<List<BoardColumnResponse>?> GetAllAsync(int boardId, string userId);
        Task<BoardColumnResponse?> CreateAsync(int boardId, BoardColumnRequest request, string userId);
        Task<BoardColumnResponse?> UpdateAsync(int id, BoardColumnRequest request, string userId);
        Task<bool> DeleteAsync(int id, string userId);
    }
}
