// Application/Auth/AuthUseCase.cs

using FluentValidation;
using SysCare.Application.Auth.DTOs;

using SysCare.Application.Common.Interfaces;
using SysCare.Domain.Auth;
using SysCare.Domain.Enums;
using SysCare.Domain.Exceptions;
using UserEntity = SysCare.Domain.Auth.User;

namespace SysCare.Application.Auth;

public sealed class AuthUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthUseCase(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResultDto> RegisterAsync(RegisterUserRequest request)
    {
        var alreadyExists = await _userRepository.ExistsByEmailAsync(request.Email);
        if (alreadyExists)
            throw new ConflictException("Já existe um usuário cadastrado com este email.");

        if (!Enum.TryParse<UserRole>(request.Role, ignoreCase: true, out var role))
            throw new ValidationException("Papel (role) inválido.");

        var passwordHash = _passwordHasher.Hash(request.Password);

        var user = UserEntity.Create(
            request.Email,
            passwordHash,
            role,
            request.RelatedPatientId,
            request.RelatedProfessionalId);

        await _userRepository.AddAsync(user);

        var token = _jwtTokenGenerator.GenerateToken(user.Id, user.Email.Value, user.Role);

        return new AuthResultDto(user.Id, user.Email.Value, user.Role.ToString(), token);
    }

    public async Task<AuthResultDto> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email)
            ?? throw new UnauthorizedAccessException("Email ou senha inválidos.");

        if (!user.IsActive)
            throw new UnauthorizedAccessException("Usuário inativo.");

        var passwordMatches = _passwordHasher.Verify(request.Password, user.PasswordHash);
        if (!passwordMatches)
            throw new UnauthorizedAccessException("Email ou senha inválidos.");

        var token = _jwtTokenGenerator.GenerateToken(user.Id, user.Email.Value, user.Role);

        return new AuthResultDto(user.Id, user.Email.Value, user.Role.ToString(), token);
    }
}