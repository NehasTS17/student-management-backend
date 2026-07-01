using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.DTOs;
using StudentManagementAPI.Services;

namespace StudentManagementAPI.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _service;
        public StudentController(IStudentService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var studnets = await _service.GetAllAsync();
            return Ok(studnets);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _service.GetByIdAsync(id);
            if (student == null) 
                return NotFound();
            return Ok(student);
        }
        [HttpPost]
        public async Task<IActionResult> Craete(StudentDto studentDto)
        {
            var student = await _service.AddAsync(studentDto);
            return CreatedAtAction(
                nameof(GetById),
                new { id = student.Id },
                student);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, StudentDto studentDto)
        {
            if (id != studentDto.Id)
                return BadRequest("Id mismatch.");

            var student = await _service.UpdateAsync(studentDto);

            if (student == null)
                return NotFound();

            return Ok(student);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return Ok(new
            {
                message = "Student deleted successfully."
            });
        }
    }
}
