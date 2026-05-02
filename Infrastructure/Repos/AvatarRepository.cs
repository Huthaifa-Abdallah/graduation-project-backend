using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions;
using AvatarEntity = Domain.Entities.Avatar.Avatar;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repos
{
    public class AvatarRepository : IAvatarRepository
    {
        private readonly ApplicationDbContext _context;

        public AvatarRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<AvatarEntity>> GetAllAsync(CancellationToken ct)
        {
            return await _context.Avatars
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<List<AvatarEntity>> GetActiveAsync(CancellationToken ct)
        {
            return await _context.Avatars
                .AsNoTracking()
                .Where(a => a.IsActive)
                .ToListAsync(ct);
        }

        public async Task<AvatarEntity?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _context.Avatars
                .FirstOrDefaultAsync(a => a.Id == id, ct);
        }

        public async Task AddAsync(AvatarEntity avatar, CancellationToken ct)
        {
            await _context.Avatars.AddAsync(avatar, ct);
        }

        public void Remove(AvatarEntity avatar)
        {
            _context.Avatars.Remove(avatar);
        }
    }
}
