using DogGroomingQueue.Application.DTOs.Requests;
using DogGroomingQueue.Application.DTOs.Responses;

namespace DogGroomingQueue.Application.Services;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
}
