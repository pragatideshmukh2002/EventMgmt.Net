using StudentManagementSystem.DTO;
//using StudentManagementSystem.DTOs;

namespace StudentManagementSystem.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> AuthenticateAsync(LoginDto loginDto);
    }
}