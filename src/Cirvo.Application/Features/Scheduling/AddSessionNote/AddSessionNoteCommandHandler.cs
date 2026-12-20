using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

internal sealed class AddSessionNoteCommandHandler(
    ISchedulingStore store,
    ICurrentUser currentUser)
    : ICommandHandler<AddSessionNoteCommand, Guid>
{
    public async Task<Result<Guid>> Handle(AddSessionNoteCommand request, CancellationToken cancellationToken)
    {
        var session = await store.FindSessionByIdAsync(request.SessionId, cancellationToken);
        if (session is null)
        {
            return Error.NotFound(ErrorCodes.Scheduling.SessionNotFound, "Scheduled session not found.");
        }

        if (currentUser.UserId is not { } userId)
        {
            return Error.Unauthorized(ErrorCodes.Auth.Unauthenticated, "Sign in required.");
        }

        var member = await store.GetMemberByUserIdAsync(userId, cancellationToken);
        if (member is null)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Member not found in organization.");
        }

        var note = SessionNote.Write(session.Id, member.Id, request.Body);
        store.AddSessionNote(note);
        await store.SaveChangesAsync(cancellationToken);
        return note.Id.Value;
    }
}
