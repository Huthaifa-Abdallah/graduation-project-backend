using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Abstractions;
using Domain.Entities.AuthorProfile;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;


namespace Infrastructure.Repos
{
    public class AuthorProfileRepository : IAuthorProfileRepository
    {
        private readonly ApplicationDbContext _db;

        public AuthorProfileRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public Task<AuthorProfile?> GetByIdAsync(int id, CancellationToken ct)
        {
            return _db.AuthorProfiles
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.Id == id, ct);
        }

        public Task<AuthorProfile?> GetByUserIdAsync(int userId, CancellationToken ct)
        {
            return _db.AuthorProfiles
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.UserId == userId, ct);
        }

        public async Task AddAsync(AuthorProfile authorProfile, CancellationToken ct)
        {
            await _db.AuthorProfiles.AddAsync(authorProfile, ct);
        }

        public void Remove(AuthorProfile authorProfile)
        {
            _db.AuthorProfiles.Remove(authorProfile);
        }

        public Task SaveChangesAsync(CancellationToken ct)
        {
            return _db.SaveChangesAsync(ct);
        }
    }
}