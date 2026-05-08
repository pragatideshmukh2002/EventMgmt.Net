using StudentManagementSystem.DTO;
//using StudentManagementSystem.DTOs;

namespace StudentManagementSystem.Service
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentDto>> GetAllStudentsAsync();
        Task<StudentDto?> GetStudentByIdAsync(int id);
        Task<StudentDto> CreateStudentAsync(CreateStudentDto createDto);
        Task<StudentDto?> UpdateStudentAsync(int id, UpdateStudentDto updateDto);
        Task<bool> DeleteStudentAsync(int id);
    }
}