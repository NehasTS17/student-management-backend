using StudentManagementAPI.DTOs;
using StudentManagementAPI.Models;
using StudentManagementAPI.Repository;

namespace StudentManagementAPI.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<StudentDto>> GetAllAsync()
        {
            var students = await _repository.GetAllAsync();

            return students.Select(s => new StudentDto
            {
                Id = s.Id,
                StudentName = s.StudentName,
                Tamil = s.Tamil,
                English = s.English,
                Maths = s.Maths,
                Science = s.Science,
                SocialScience = s.SocialScience,
                Total = s.Total,
                Percentage = s.Percentage,
                Grade = s.Grade
            });
        }

        public async Task<StudentDto?> GetByIdAsync(int id)
        {
            var student = await _repository.GetByIdAsync(id);

            if (student == null)
                return null;

            return new StudentDto
            {
                Id = student.Id,
                StudentName = student.StudentName,
                Tamil = student.Tamil,
                English = student.English,
                Maths = student.Maths,
                Science = student.Science,
                SocialScience = student.SocialScience,
                Total = student.Total,
                Percentage = student.Percentage,
                Grade= student.Grade
            };
        }

        public async Task<StudentDto> AddAsync(StudentDto dto)
        {
            int total = dto.Tamil + dto.English + dto.Maths + dto.Science + dto.SocialScience;
            double percentage = (double)total / 500 * 100;
            string grade = GetGrade(percentage);
            var student = new Student
            {
                StudentName = dto.StudentName,
                Tamil = dto.Tamil,
                English = dto.English,
                Maths = dto.Maths,
                Science = dto.Science,
                SocialScience = dto.SocialScience,
                Total = total,
                Percentage = Math.Round(percentage, 2),
                Grade = grade
            };

            var result = await _repository.AddAsync(student);

            dto.Id = result.Id;
            dto.Total = result.Total;
            dto.Percentage = result.Percentage;
            dto.Grade = result.Grade;

            return dto;
        }

        public async Task<StudentDto?> UpdateAsync(StudentDto dto)
        {
            int total = dto.Tamil + dto.English + dto.Maths + dto.Science + dto.SocialScience;
            double percentage = (double)total / 500 * 100;

            var student = new Student
            {
                Id = dto.Id,
                StudentName = dto.StudentName,
                Tamil = dto.Tamil,
                English = dto.English,
                Maths = dto.Maths,
                Science = dto.Science,
                SocialScience = dto.SocialScience,
                Total = total,
                Percentage = Math.Round(percentage, 2),
                Grade = GetGrade(percentage)
            };

            var updated = await _repository.UpdateAsync(student);

            if (updated == null)
                return null;

            dto.Total = updated.Total;
            dto.Percentage = updated.Percentage;

            return dto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        private string GetGrade(double percentage)
        {
            if (percentage >= 90)
                return "A+";

            if (percentage >= 80)
                return "A";

            if (percentage >= 70)
                return "B";

            if (percentage >= 60)
                return "C";

            if (percentage >= 50)
                return "D";

            return "Fail";
        }

    }
}