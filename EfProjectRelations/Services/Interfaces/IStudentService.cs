using EfProjectRelations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfProjectRelations.Services.Interfaces
{
    internal interface IStudentService
    {
        Task CreateAsync(Student student);
        Task DeleteAsync(int id);
        Task<Student> GetByIdAsync(int id);
        Task<Student> SearchByNameAsync(string text);
        Task<IEnumerable<Student>> GetAllAsync();
        Task AddStudentToGroupAsync(int studentId, int groupId);
        Task RemoveStudentFromGroupAsync(int studentId, int groupId);
    }
}
