namespace Cirvo.Application.Features.Workspaces;

public sealed record WorkspaceDto(
    Guid Id,
    string Name,
    string Slug,
    bool IsDefault,
    Guid? CurrentMapVersionId,
    DateTimeOffset CreatedAt);
