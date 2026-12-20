using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

internal sealed class ListSessionNotesQueryHandler(ISchedulingStore store)
    : IQueryHandler<ListSessionNotesQuery, IReadOnlyList<SessionNoteDto>>
{
    public async Task<Result<IReadOnlyList<SessionNoteDto>>> Handle(ListSessionNotesQuery request, CancellationToken cancellationToken)
    {
        var notes = await store.ListSessionNotesAsync(request.SessionId, cancellationToken);
        return notes.Select(n => new SessionNoteDto(n.Id.Value, n.SessionId.Value, n.AuthorMemberId.Value, n.Body, n.CreatedAt)).ToList();
    }
}
