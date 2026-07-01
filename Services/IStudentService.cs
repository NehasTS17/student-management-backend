using StudentManagementAPI.DTOs;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Services
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentDto>> GetAllAsync();
        Task<StudentDto?> GetByIdAsync(int id);
        Task<StudentDto> AddAsync(StudentDto studentDto);
        Task<StudentDto?> UpdateAsync(StudentDto studentDto);
        Task<bool> DeleteAsync(int id);

    }
}
