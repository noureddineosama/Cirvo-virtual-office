using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Platform;

public sealed record ListPlatformSettingsQuery : IQuery<IReadOnlyList<PlatformSettingDto>>, IPlatformScoped, IRequirePermission
{
    public string Permission => Permissions.PlatformSettingsManage;
}
