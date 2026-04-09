using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Core.DTOs;
using StudentManagementSystem.Core.Entities;
using StudentManagementSystem.Core.Interfaces;

namespace StudentManagementSystem.API.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(IStudentService studentService, ILogger<StudentsController> logger)
        {
            _studentService = studentService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _studentService.GetAllStudentsAsync();
            _logger.LogInformation("Retrieved {Count} students", students.Count());
            return Ok(students);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            return Ok(student);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateStudent([FromBody] CreateStudentDto createStudentDto)
        {
            var student = new Student
            {
                Name = createStudentDto.Name,
                Email = createStudentDto.Email,
                Age = createStudentDto.Age,
                Course = createStudentDto.Course
            };

            var createdStudent = await _studentService.AddStudentAsync(student);
            _logger.LogInformation("Created student: {Name}", createdStudent.Name);
            
            return CreatedAtAction(nameof(GetStudentById), new { id = createdStudent.Id }, createdStudent);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] UpdateStudentDto updateStudentDto)
        {
            var student = new Student
            {
                Name = updateStudentDto.Name,
                Email = updateStudentDto.Email,
                Age = updateStudentDto.Age,
                Course = updateStudentDto.Course
            };

            var updatedStudent = await _studentService.UpdateStudentAsync(id, student);
            _logger.LogInformation("Updated student ID: {Id}", id);
            
            return Ok(updatedStudent);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            await _studentService.DeleteStudentAsync(id);
            _logger.LogInformation("Deleted student ID: {Id}", id);
            
            return NoContent();
        }
    }
}