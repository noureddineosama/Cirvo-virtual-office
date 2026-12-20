using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Application.Features.Realtime;

public sealed record ProcessLiveKitWebhookCommand(
    string RawBody,
    string? SignatureHeader) : ICommand<LiveKitWebhookResultDto>, IAllowAnonymous, IPlatformScoped;
