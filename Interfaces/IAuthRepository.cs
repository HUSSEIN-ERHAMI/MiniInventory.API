using MiniInventory.API.DTOs.Auth;

namespace MiniInventory.API.Interfaces;

public interface IAuthRepository
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);
    Task<bool> UsernameExistsAsync(string username);
}