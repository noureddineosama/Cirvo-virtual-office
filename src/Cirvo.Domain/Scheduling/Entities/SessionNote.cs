using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Scheduling.Entities;

/// <summary>Mentor note/announcement shown to the students of a session.</summary>
public sealed class SessionNote : TenantEntity<SessionNoteId>
{
    private SessionNote()
    {
    }

    public ScheduledSession? Session { get; private set; }

    public ScheduledSessionId SessionId { get; private set; }

    public MemberId AuthorMemberId { get; private set; }

    public string Body { get; private set; } = string.Empty;

    public static SessionNote Write(ScheduledSessionId sessionId, MemberId author, string body) => new()
    {
        Id = SessionNoteId.New(),
        SessionId = sessionId,
        AuthorMemberId = author,
        Body = Guard.AgainstNullOrWhiteSpace(body),
    };
}
