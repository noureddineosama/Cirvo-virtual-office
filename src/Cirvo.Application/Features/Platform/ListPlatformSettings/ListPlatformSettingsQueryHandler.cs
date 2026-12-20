using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Platform;

internal sealed class ListPlatformSettingsQueryHandler(IPlatformStore platformStore)
    : IQueryHandler<ListPlatformSettingsQuery, IReadOnlyList<PlatformSettingDto>>
{
    public async Task<Result<IReadOnlyList<PlatformSettingDto>>> Handle(ListPlatformSettingsQuery request, CancellationToken cancellationToken)
    {
        var settings = await platformStore.ListSettingsAsync(cancellationToken);
        return settings.Select(s => new PlatformSettingDto(s.Key, s.Value, s.UpdatedAt)).ToList();
    }
}
