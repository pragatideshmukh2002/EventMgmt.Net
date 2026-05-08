using AutoMapper;
using StudentManagementSystem.DTO;
//using StudentManagementSystem.DTOs;
using StudentManagementSystem.Model;
//using StudentManagementSystem.Models;

namespace StudentManagementSystem.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Student, StudentDto>();
            CreateMap<CreateStudentDto, Student>();
            CreateMap<UpdateStudentDto, Student>();
        }
    }
}