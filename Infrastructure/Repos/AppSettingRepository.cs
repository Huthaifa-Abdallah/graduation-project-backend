using Application.Abstractions;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AppSettingEntity = Domain.Entities.AppSetting.AppSetting;

namespace Infrastructure.Repos
{
    public class AppSettingRepository : IAppSettingRepository
    {
        private readonly ApplicationDbContext _db;

        public AppSettingRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public Task<AppSettingEntity?> GetByKeyAsync(string key, CancellationToken ct)
        {
            return _db.AppSettings
                .FirstOrDefaultAsync(s => s.Key == key, ct);
        }

        public Task<List<AppSettingEntity>> GetAllAsync(CancellationToken ct)
        {
            return _db.AppSettings
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public void Update(AppSettingEntity setting)
        {
            _db.AppSettings.Update(setting);
        }
    }
}
