using EfProjectRelations.Data;
using EfProjectRelations.Dtos.Groups;
using EfProjectRelations.Models;
using EfProjectRelations.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfProjectRelations.Services
{
    internal class GroupService : IGroupService
    {
        private readonly AppDbContext _context;
        public GroupService(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateAsync(Group group)
        {
            await _context.Groups.AddAsync(group);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
           var group = await _context.Groups.FindAsync(id);
            _context.Groups.Remove(group);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<GroupDto>> GetAllAsync()
        {
            return await _context.Groups.Include(m => m.Room).Select(m => new GroupDto
                {
                      Id = m.Id,
                      Name = m.Name,
                      RoomName = m.Room.Name
                }).ToListAsync();

        }

        public async Task<GroupDto> GetByIdAsync(int id)
        {
            var group = await _context.Groups.Include(m => m.Room).FirstOrDefaultAsync(m => m.Id == id);
            return new GroupDto
            {
                Id = group.Id,
                Name = group.Name,
                RoomName = group.Room.Name
            };
        }

        public async Task<GroupDto> SearchByNameAsync(string text)
        {
            var group = await _context.Groups.Include(m => m.Room).FirstOrDefaultAsync(m => m.Name.Contains(text.Trim()));
            return new GroupDto
            {
                Id = group.Id,
                Name = group.Name,
                RoomName = group.Room.Name
            };
        }
    }
}
