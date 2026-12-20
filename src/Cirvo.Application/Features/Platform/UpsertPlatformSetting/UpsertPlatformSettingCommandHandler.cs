using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Platform;

internal sealed class UpsertPlatformSettingCommandHandler(IPlatformStore platformStore)
    : ICommandHandler<UpsertPlatformSettingCommand, PlatformSettingDto>
{
    public async Task<Result<PlatformSettingDto>> Handle(UpsertPlatformSettingCommand request, CancellationToken cancellationToken)
    {
        var existing = await platformStore.FindSettingAsync(request.Key.Trim(), cancellationToken);
        if (existing is not null)
        {
            existing.Update(request.Value);
        }
        else
        {
            existing = PlatformSetting.Set(request.Key.Trim(), request.Value);
            platformStore.AddSetting(existing);
        }

        await platformStore.SaveChangesAsync(cancellationToken);
        return new PlatformSettingDto(existing.Key, existing.Value, existing.UpdatedAt);
    }
}
