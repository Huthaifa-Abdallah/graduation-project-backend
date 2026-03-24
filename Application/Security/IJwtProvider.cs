using DomainUser = Domain.Entities.UserEntity.User;

namespace Application.Security
{
    public interface IJwtProvider
    {
        string GenerateToken(DomainUser user);
    }
}
