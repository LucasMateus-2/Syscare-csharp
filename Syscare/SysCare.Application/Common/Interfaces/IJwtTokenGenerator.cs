using SysCare.Domain.Enums;

namespace SysCare.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(Guid userId, string email, UserRole role);
}