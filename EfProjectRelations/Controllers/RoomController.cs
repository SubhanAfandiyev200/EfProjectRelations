using EfProjectRelations.Models;
using EfProjectRelations.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EfProjectRelations.Controllers
{
    internal class RoomController
    {
        private readonly IRoomService _roomService;
        public RoomController(IRoomService roomService)
        {
            _roomService = roomService;
        }
        public async Task GetAll()
        {
            var rooms = await _roomService.GetAllAsync();
            foreach (var item in rooms)
            {
                Console.WriteLine($"Room : {item.Id} ,{item.Name}, Group : {string.Join(',',item?.Groups)}");
            }
        }
        public async Task Create()
        {
            Console.WriteLine("enter rooms name:");
            string name = Console.ReadLine();
            await _roomService.CreateAsync(new Room
            {
                Name = name,
            });
            Console.WriteLine("Successfully created");
        }
        public async Task Delete()
        {
            Console.WriteLine("enter the id which you want to delete");
            string idStr = Console.ReadLine();
            bool idIsCorrectFormat = int.TryParse(idStr, out int id);
            await _roomService.DeleteAsync(id);
            Console.WriteLine("Deledet successfully");
        }
        public async Task GetById()
        {
            Console.WriteLine("Enter the id which you want to get");
            string idStr = Console.ReadLine();
            bool idIsCorrectFormat = int.TryParse(idStr, out int id);
            var result = await _roomService.GetByIdAsync(id);
            Console.WriteLine($"{result.Name} ,Group : {string.Join(',', result?.Groups)}");
        }
        //Search by id
    }
}
