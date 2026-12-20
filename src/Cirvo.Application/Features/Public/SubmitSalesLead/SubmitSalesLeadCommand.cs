using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Public;

public sealed record SubmitSalesLeadCommand(
    string ContactName,
    string PhoneE164,
    string? Email,
    string? Notes) : ICommand<Guid>, IAllowAnonymous;
