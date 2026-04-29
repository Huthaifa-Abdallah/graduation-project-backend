using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AppSettingEntity = Domain.Entities.AppSetting.AppSetting;

namespace Application.Abstractions
{
    public interface IAppSettingRepository
    {
        Task<AppSettingEntity?> GetByKeyAsync(string key, CancellationToken ct);
        Task<List<AppSettingEntity>> GetAllAsync(CancellationToken ct);
        void Update(AppSettingEntity setting);
    }
}
