using EfProjectRelations.Data;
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
    internal class StudentService : IStudentService
    {
        private readonly AppDbContext _context;
        public StudentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(Student student)
        {
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _context.Students.ToListAsync();
        }

        public async Task<Student> GetByIdAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            return student;
        }

        public async Task<Student> SearchByNameAsync(string text)
        {
            var student = await _context.Students.FirstOrDefaultAsync(m => m.FullName.Contains(text.Trim()));
            return student;
        }
        public async Task AddStudentToGroupAsync(int studentId, int groupId)
        {
            var student = await _context.Students.FindAsync(studentId);
            var group = await _context.Groups.FindAsync(groupId);
            await _context.StudentGroups.AddAsync(new StudentGroup
            {
                GroupId = groupId,
                StudentId = studentId
            });
            await _context.SaveChangesAsync();
        }
        public async Task RemoveStudentFromGroupAsync(int studentId, int groupId)
        {
            var student = await _context.Students.FindAsync(studentId);
            var group = await _context.Groups.FindAsync(groupId);
            var studentGroup = await _context.StudentGroups.FirstOrDefaultAsync(m => m.StudentId == studentId && m.GroupId == groupId);
            _context.StudentGroups.Remove(studentGroup);
            await _context.SaveChangesAsync();
        }
    }
}
