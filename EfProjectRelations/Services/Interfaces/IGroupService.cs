using EfProjectRelations.Dtos.Groups;
using EfProjectRelations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfProjectRelations.Services.Interfaces
{
    internal interface IGroupService
    {
        Task CreateAsync(Group group);
        Task DeleteAsync(int id);
        Task<GroupDto> GetByIdAsync(int id);
        Task<GroupDto> SearchByNameAsync(string text);
        Task<IEnumerable<GroupDto>> GetAllAsync();
    }
}
