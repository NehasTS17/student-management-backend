using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;
        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

       public async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _context.Students.ToListAsync();
        }
        public async Task<Student?> GetByIdAsync(int id)
        {
            return await _context.Students.FindAsync(id);
        }
        public async Task<Student> AddAsync(Student student)
        {
           await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
            return student;
        }
        public async Task<Student?> UpdateAsync(Student student)
        {
            var existingStudent = await _context.Students.FindAsync(student.Id);
            if (existingStudent == null)
            
                return null;
            
            existingStudent.StudentName = student.StudentName;
            existingStudent.Tamil = student.Tamil;
            existingStudent.English = student.English;
            existingStudent.Maths = student.Maths;
            existingStudent.Science = student.Science;
            existingStudent.SocialScience = student.SocialScience;
            existingStudent.Total = student.Total;
            existingStudent.Percentage = student.Percentage;
            existingStudent.Grade = student.Grade;
            await _context.SaveChangesAsync();
            return existingStudent;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return false;
            }
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
