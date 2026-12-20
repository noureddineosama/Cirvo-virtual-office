using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Application.Features.Billing;

public sealed record ListPlansQuery : IQuery<IReadOnlyList<PlanDto>>, IAllowAnonymous;
