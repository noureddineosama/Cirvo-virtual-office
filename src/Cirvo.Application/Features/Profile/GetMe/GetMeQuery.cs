using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Application.Features.Profile;

public sealed record GetMeQuery : IQuery<MeBootstrapDto>, IPlatformScoped;
