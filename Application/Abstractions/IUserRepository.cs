using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Entities.UserEntity;

// Alias to avoid naming conflicts with potential User class in other namespaces
using DomainUser = Domain.Entities.UserEntity.User;

namespace Application.Abstractions
{
    public interface IUserRepository
    {
                
        Task<DomainUser?> GetByIdAsync(int id, CancellationToken ct);

        /// <summary>
        /// Returns the user with both ReaderProfile and AuthorProfile eagerly loaded.
        /// Exactly one of the two will be populated depending on the user's role.
        /// </summary>
        Task<DomainUser?> GetByIdWithProfilesAsync(int id, CancellationToken ct);
        
        Task<DomainUser?> GetByEmailAsync(string email, CancellationToken ct);

        Task<List<DomainUser>> GetAllAsync(CancellationToken ct);
        Task<List<DomainUser>> GetByRoleAsync(UserRole role, CancellationToken ct);
        Task<int> CountUsersByRoleAsync(UserRole role, CancellationToken ct);

        Task AddAsync(DomainUser user, CancellationToken ct);
        void Remove(DomainUser user);

        Task<bool> EmailExistsAsync(string email, int? excludeUserId, CancellationToken ct);

        Task SaveChangesAsync(CancellationToken ct);
    }
}
