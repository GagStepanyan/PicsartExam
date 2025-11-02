using AutoMapper;
using Users.Application.DTOs;
using Users.Domain.Common;
using Users.Domain.Entities;
using Users.Domain.Interfaces;

namespace Users.Application.Services;

public class AuthService
{
    private readonly IUserRepository _users;
    private readonly IMapper _mapper; 
    private readonly IJwtProvider _jwtProvider;
    public AuthService(IUserRepository users, IMapper mapper, IJwtProvider jwtProvider)
    {
        _users = users;
        _mapper = mapper;
        _jwtProvider = jwtProvider;
    }

    public async Task<Result<MeResponse>> RegisterAsync(
    RegisterRequest request,
    CancellationToken cancellationToken = default)
    {
        if (await _users.GetByEmailAsync(request.Email, cancellationToken) is not null)
            return Result<MeResponse>.Failure("Email already registered.");

        if (await _users.GetByUsernameAsync(request.Username, cancellationToken) is not null)
            return Result<MeResponse>.Failure("Username already taken.");

        var role = string.IsNullOrWhiteSpace(request.Role) ? "User" : request.Role!;

        var user = new User
        {
            Email = request.Email,
            Username = request.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = role
        };

        await _users.AddAsync(user, cancellationToken);

        var response = _mapper.Map<MeResponse>(user);
        return Result<MeResponse>.Success(response);
    }

    public async Task<Result<string>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _users.GetByEmailAsync(request.Email, cancellationToken);

        if (user is null)
            return Result<string>.Failure("Invalid email or password.");

        var passwordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

        if (!passwordValid)
            return Result<string>.Failure("Invalid email or password.");

        var token = _jwtProvider.GenerateToken(user);

        return Result<string>.Success(token);
    }

    public async Task<Result<MeResponse>> GetMeAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _users.GetByIdAsync(userId, cancellationToken);

        if (user is null)
            return Result<MeResponse>.Failure("User not found.");

        var response = _mapper.Map<MeResponse>(user);
        return Result<MeResponse>.Success(response);
    }
}