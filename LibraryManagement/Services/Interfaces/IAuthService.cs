using LibraryManagement.Models.DTOs;

namespace LibraryManagement.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthReponseDTO> LoginAsync(LoginRequestDTO loginRequest);
        Task RegisterAsync(RegisterRequestDTO registerRequest);
    }
}
