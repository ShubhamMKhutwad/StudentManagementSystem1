using StudentManagementSystem.Core.Entities;
using StudentManagementSystem.Core.Interfaces;

namespace StudentManagementSystem.Infrastructure.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            return await _studentRepository.GetAllStudentsAsync();
        }

        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            var student = await _studentRepository.GetStudentByIdAsync(id);
            if (student == null)
                throw new KeyNotFoundException($"Student with ID {id} not found");
            return student;
        }

        public async Task<Student> AddStudentAsync(Student student)
        {
            if (!IsValidEmail(student.Email))
                throw new ArgumentException("Invalid email format");

            if (student.Age < 16 || student.Age > 100)
                throw new ArgumentException("Age must be between 16 and 100");

            return await _studentRepository.AddStudentAsync(student);
        }

        public async Task<Student> UpdateStudentAsync(int id, Student student)
        {
            var existingStudent = await _studentRepository.GetStudentByIdAsync(id);
            if (existingStudent == null)
                throw new KeyNotFoundException($"Student with ID {id} not found");

            existingStudent.Name = student.Name;
            existingStudent.Email = student.Email;
            existingStudent.Age = student.Age;
            existingStudent.Course = student.Course;

            return await _studentRepository.UpdateStudentAsync(existingStudent);
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            var deleted = await _studentRepository.DeleteStudentAsync(id);
            if (!deleted)
                throw new KeyNotFoundException($"Student with ID {id} not found");
            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}