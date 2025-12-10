using FileBox.Application.DTOs.Requests.Auth;
using FileBox.Application.DTOs.Responses.Auth;

namespace FileBox.Application.Services.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto loginDto);
}