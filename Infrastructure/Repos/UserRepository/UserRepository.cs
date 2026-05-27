using Application.Abstractions;
using Domain.Entities;
using Domain.Entities.UserEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Repos
{
    public class UserRepository : IUserRepository
    {

        private readonly ApplicationDbContext _db;

        public UserRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public Task<User?> GetByIdAsync(int id, CancellationToken ct)
        {
            return _db.Users
                .Include(u => u.Avatar)
                .FirstOrDefaultAsync(u => u.Id == id, ct);
        }

        public Task<User?> GetByIdWithProfilesAsync(int id, CancellationToken ct)
        {
            return _db.Users
                .Include(u => u.ReaderProfile)
                .Include(u => u.AuthorProfile)
                .Include(u => u.Avatar)
                .FirstOrDefaultAsync(u => u.Id == id, ct);
        }

        public Task<User?> GetByEmailAsync(string email, CancellationToken ct)
        {
            return _db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);
        }

        public Task<List<User>> GetAllAsync(CancellationToken ct)
        {
            return _db.Users
                      .Include(u => u.Avatar)
                      .Include(u => u.ReaderProfile)
                      .Include(u => u.AuthorProfile)
                      .AsNoTracking()
                      .ToListAsync(ct);
        }

        public Task<List<User>> GetByRoleAsync(UserRole role, CancellationToken ct)
        {
            return _db.Users
                      .Include(u => u.Avatar)
                      .Include(u => u.ReaderProfile)
                      .Include(u => u.AuthorProfile)
                      .Where(u => u.Role == role)
                      .AsNoTracking()
                      .ToListAsync(ct);
        }

        public Task<int> CountUsersByRoleAsync(UserRole role, CancellationToken ct)
        {
            return _db.Users.CountAsync(u => u.Role == role, ct);
        }

        public Task AddAsync(User user, CancellationToken ct)
        {
            return _db.Users.AddAsync(user, ct).AsTask();
        }

        public void Remove(User user)
        {
            _db.Users.Remove(user);
        }

        public Task<bool> EmailExistsAsync(string email, int? excludeUserId, CancellationToken ct)
        {
            var query = _db.Users.Where(u => u.Email == email);

            if (excludeUserId.HasValue)
                query = query.Where(u => u.Id != excludeUserId.Value);

            return query.AnyAsync(ct);
        }

        public Task SaveChangesAsync(CancellationToken ct)
        {
            return _db.SaveChangesAsync(ct);
        }
    }
}