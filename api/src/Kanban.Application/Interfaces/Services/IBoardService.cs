using Kanban.Application.DTOs.Board;
using Kanban.Application.DTOs.Boards;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kanban.Application.Interfaces.Services
{
    public interface IBoardService
    {
        Task<BoardResponse?> GetByIdAsync(int id, string userId);
        Task<List<BoardResponse>> GetAllAsync(string userId);
        Task<BoardResponse> CreateAsync(BoardRequest request, string userId);
        Task<BoardResponse?> UpdateAsync(int id, BoardRequest request, string userId);
        Task<bool> DeleteAsync(int id, string userId);
        Task<BoardDetailsResponse?> GetDetailsAsync(int boardId, string userId);
    }
}
