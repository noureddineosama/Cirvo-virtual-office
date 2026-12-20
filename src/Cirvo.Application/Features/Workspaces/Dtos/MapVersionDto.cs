namespace Cirvo.Application.Features.Workspaces;

public sealed record MapVersionDto(
    Guid Id,
    Guid WorkspaceId,
    int VersionNumber,
    int SchemaVersion,
    int GridWidth,
    int GridHeight,
    DateTimeOffset? PublishedAt);
