using EfProjectRelations.Data;
using EfProjectRelations.Dtos.Groups;
using EfProjectRelations.Dtos.Rooms;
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
    internal class RoomService : IRoomService
    {
        private readonly AppDbContext _context;
        public RoomService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<RoomListDto>> GetAllAsync()
        {
            return await _context.Rooms.Include(m => m.Groups).Select(m => new RoomListDto
                                                {
                                                       Id = m.Id,
                                                       Name = m.Name,
                                                       Groups = m.Groups.Select(m => m.Name).ToArray()
                                                }).ToListAsync();
        }
        public async Task CreateAsync(Room room)
        {
            await _context.Rooms.AddAsync(room);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var result = await _context.Rooms.FindAsync(id);
            _context.Rooms.Remove(result);
            await _context.SaveChangesAsync();
        }
        public async Task<RoomListDto> GetByIdAsync(int id)
        {
            var room = await _context.Rooms.Include(m => m.Groups).FirstOrDefaultAsync(m => m.Id == id);
            return new RoomListDto
            {
                Id = room.Id,
                Name = room.Name,
                Groups = room.Groups.Select(m => m.Name).ToArray()
            };
        }
        public async Task<RoomListDto> SearchByNameAsync(string text)
        {
            var room = await _context.Rooms.Include(m => m.Groups).FirstOrDefaultAsync(m => m.Name == text.Trim());
            return new RoomListDto
            {
                Id = room.Id,
                Name = room.Name,
                Groups = room.Groups.Select(m => m.Name).ToArray()
            };
        }
    }
}