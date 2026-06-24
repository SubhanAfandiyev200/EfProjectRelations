using EfProjectRelations.Dtos.Groups;
using EfProjectRelations.Dtos.Rooms;
using EfProjectRelations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfProjectRelations.Services.Interfaces
{
    internal interface IRoomService
    {
        Task<IEnumerable<RoomListDto>> GetAllAsync();
        Task CreateAsync(Room room);
        Task DeleteAsync(int id);
        Task<RoomListDto> GetByIdAsync(int id);
        Task<RoomListDto> SearchByNameAsync(string text);
    }
}
