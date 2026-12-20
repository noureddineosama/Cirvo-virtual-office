using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Application.Features.Scheduling;

public sealed record SessionNoteDto(
    Guid Id,
    Guid SessionId,
    Guid AuthorMemberId,
    string Body,
    DateTimeOffset CreatedAt);
