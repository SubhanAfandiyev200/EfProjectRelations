using EfProjectRelations.Models;
using EfProjectRelations.Services;
using EfProjectRelations.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.EntityFrameworkCore;

using System.Threading.Tasks;

namespace EfProjectRelations.Controllers
{
    internal class GroupController
    {
        private readonly IGroupService _grService;
        public GroupController(IGroupService grService)
        {
            _grService = grService;
        }
        public async Task Create()
        {
            Console.WriteLine("Enter name:");
            string grName = Console.ReadLine();
            Console.WriteLine("Enter Room id:");
            string roomId = Console.ReadLine();
            bool roomIdIsCorrectFormat = int.TryParse(roomId, out int id);
            await _grService.CreateAsync(new Group
            {
                Name = grName,
                RoomId = id
            });
            Console.WriteLine("Successfully created");

        }
        public async Task GetAll()
        {
            var groups = await _grService.GetAllAsync();
            foreach(var item in groups)
            {
                Console.WriteLine($"Group : {item.Name}, Room : {item?.RoomName}");
            }
        }
        public async Task Delete()
        {
            Console.WriteLine("enter the id which you want do delete:");
            string idStr = Console.ReadLine();
            bool idisCorrectFormat = int.TryParse(idStr, out int id);
            await _grService.DeleteAsync(id);
            Console.WriteLine("Succesfully deleted"); 
        }
        public async Task GetById()
        {
            Console.WriteLine("Enter the id which you want to get");
            string idStr = Console.ReadLine();
            bool idisCorrectFormat = int.TryParse(idStr, out int id);
           var result = await _grService.GetByIdAsync(id);
            Console.WriteLine($"{result.Name} - {result.RoomName}");
        }
        public async Task SearchByName()
        {
            Console.WriteLine("Enter the name which you want to search");
            string name = Console.ReadLine();
            var result = await _grService.SearchByNameAsync(name);
            Console.WriteLine($"{result.Name} - {result.RoomName}");  
        }
    }
}
