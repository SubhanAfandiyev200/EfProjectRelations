using EfProjectRelations.Models;
using EfProjectRelations.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static Azure.Core.HttpHeader;

namespace EfProjectRelations.Controllers
{
    internal class StudentController
    {
        private readonly IStudentService _stService;
        public StudentController(IStudentService stService)
        {
            _stService = stService;
        }
        public async Task Create()
        {
            Console.WriteLine("enter students name");
            string name = Console.ReadLine();
            await _stService.CreateAsync(new Student
            {
                FullName = name,
            });
            Console.WriteLine("Successfully created");
        }
        public async Task AddStudentToGroup()
        {
            Console.WriteLine("Enter student Id");
            string studentIdStr = Console.ReadLine();
            bool studentIdIsCorrectFormat = int.TryParse(studentIdStr, out int studentId);
            Console.WriteLine("Enter groups id:");
            string groupIdStr = Console.ReadLine();
            bool groupIdIsCorrectFormat = int.TryParse(groupIdStr, out int groupId);
            await _stService.AddStudentToGroupAsync(studentId, groupId);
            Console.WriteLine("succes");
        }
        public async Task RemoveStudentFromGroup()
        {
            Console.Write("Enter Student ID: ");
            int studentId = int.Parse(Console.ReadLine());

            Console.Write("Enter Group ID: ");
            int groupId = int.Parse(Console.ReadLine());

            // Calling the service method safely
            await _stService.RemoveStudentFromGroupAsync(studentId, groupId);

            Console.WriteLine("Process completed successfully.");
        }
    }
}
