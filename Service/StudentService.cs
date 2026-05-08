using AutoMapper;
using StudentManagementSystem.DTO;
//using StudentManagementSystem.DTOs;
using StudentManagementSystem.Model;
//using StudentManagementSystem.Models;
using StudentManagementSystem.Repositorie;
//using StudentManagementSystem.Repositories;
using StudentManagementSystem.Service;

namespace StudentManagementSystem.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;
        private readonly IMapper _mapper;

        public StudentService(IStudentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<StudentDto>> GetAllStudentsAsync()
        {
            var students = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<StudentDto>>(students);
        }

        public async Task<StudentDto?> GetStudentByIdAsync(int id)
        {
            var student = await _repository.GetByIdAsync(id);
            return student == null ? null : _mapper.Map<StudentDto>(student);
        }

        public async Task<StudentDto> CreateStudentAsync(CreateStudentDto createDto)
        {
            if (await _repository.EmailExistsAsync(createDto.Email))
                throw new InvalidOperationException("Student with this email already exists");

            var student = _mapper.Map<Student>(createDto);
            var created = await _repository.AddAsync(student);
            return _mapper.Map<StudentDto>(created);
        }

        public async Task<StudentDto?> UpdateStudentAsync(int id, UpdateStudentDto updateDto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                return null;

            if (await _repository.EmailExistsAsync(updateDto.Email, id))
                throw new InvalidOperationException("Email already exists for another student");

            _mapper.Map(updateDto, existing);
            var updated = await _repository.UpdateAsync(existing);
            return _mapper.Map<StudentDto>(updated);
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}