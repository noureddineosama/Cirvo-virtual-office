using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Public;

public sealed record SubmitContactLeadCommand(
    string Name,
    string? Organization,
    string PhoneE164,
    string? Email,
    string? TeamSizeBand,
    string Message) : ICommand<Guid>, IAllowAnonymous;
