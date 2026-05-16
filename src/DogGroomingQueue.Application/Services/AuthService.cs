using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DogGroomingQueue.Application.DTOs.Requests;
using DogGroomingQueue.Application.DTOs.Responses;
using DogGroomingQueue.Application.Exceptions;
using DogGroomingQueue.Domain.Entities;
using DogGroomingQueue.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace DogGroomingQueue.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IConfiguration _configuration;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        ValidateRegistration(request);

        var existingUser = await _userRepository.GetByUsernameAsync(request.Username);
        if (existingUser is not null)
        {
            throw new ConflictException("Username already exists");
        }

        var user = new User
        {
            Username = request.Username,
            PasswordHash = _passwordHasher.Hash(request.Password),
            FirstName = request.FirstName,
            CreatedAt = DateTime.UtcNow
        };

        var createdUser = await _userRepository.CreateAsync(user);
        var token = GenerateJwtToken(createdUser);

        return new AuthResponse { Token = token };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            throw new UnauthorizedException();
        }

        var user = await _userRepository.GetByUsernameAsync(request.Username);
        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException();
        }

        var token = GenerateJwtToken(user);
        return new AuthResponse { Token = token };
    }

    private void ValidateRegistration(RegisterRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.Username))
            errors["Username"] = ["Username is required"];
        else if (request.Username.Length > 50)
            errors["Username"] = ["Username must not exceed 50 characters"];

        if (string.IsNullOrWhiteSpace(request.FirstName))
            errors["FirstName"] = ["First name is required"];
        else if (request.FirstName.Length > 50)
            errors["FirstName"] = ["First name must not exceed 50 characters"];

        if (string.IsNullOrWhiteSpace(request.Password))
            errors["Password"] = ["Password is required"];
        else if (request.Password.Length < 6 || request.Password.Length > 128)
            errors["Password"] = ["Password must be between 6 and 128 characters"];

        if (errors.Count > 0)
        {
            throw new Exceptions.ValidationException("Validation failed", errors);
        }
    }

    private string GenerateJwtToken(User user)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Secret"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.GivenName, user.FirstName)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(60),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
