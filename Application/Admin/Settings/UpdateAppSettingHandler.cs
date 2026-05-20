using Application.Abstractions;
using Application.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Admin.Settings
{
    public record UpdateAppSettingRequest(string Value);

    public class UpdateAppSettingHandler
    {
        private readonly IAppSettingRepository _settingRepo;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateAppSettingHandler(IAppSettingRepository settingRepo, IUnitOfWork unitOfWork)
        {
            _settingRepo = settingRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task<AppSettingResponse> Handle(string key, UpdateAppSettingRequest request, CancellationToken ct)
        {
            var setting = await _settingRepo.GetByKeyAsync(key, ct);
            if (setting is null)
                throw new NotFoundException($"Setting '{key}' not found.");

            // Validate numeric settings
            if (key == AppSettingKeys.TokensPerHour)
            {
                if (!int.TryParse(request.Value, out var parsed) || parsed < 0)
                    throw new ValidationException($"'{AppSettingKeys.TokensPerHour}' must be a non-negative integer.");
            }
            else if (key == AppSettingKeys.TokensPerUSD)
            {
                if (!decimal.TryParse(request.Value, out var parsed) || parsed <= 0)
                    throw new ValidationException($"'{AppSettingKeys.TokensPerUSD}' must be a positive number.");
            }

            setting.UpdateValue(request.Value);
            _settingRepo.Update(setting);
            await _unitOfWork.SaveChangesAsync(ct);

            return new AppSettingResponse(setting.Key, setting.Value);
        }
    }
}
