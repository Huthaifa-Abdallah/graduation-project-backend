using Application.Abstractions;
using Application.Exceptions;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Admin.Settings
{
    public record AppSettingResponse(string Key, string Value);

    public class GetAppSettingsHandler
    {
        private readonly IAppSettingRepository _settingRepo;

        public GetAppSettingsHandler(IAppSettingRepository settingRepo)
        {
            _settingRepo = settingRepo;
        }

        public async Task<List<AppSettingResponse>> Handle(CancellationToken ct)
        {
            var settings = await _settingRepo.GetAllAsync(ct);
            var responses = new List<AppSettingResponse>();

            foreach (var s in settings)
                responses.Add(new AppSettingResponse(s.Key, s.Value));

            return responses;
        }
    }
}
