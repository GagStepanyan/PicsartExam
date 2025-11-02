using Users.Domain.Entities;

namespace Users.Domain.Interfaces;
public interface IJwtProvider
{
    string GenerateToken(User user);
}