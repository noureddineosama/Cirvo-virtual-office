namespace Cirvo.Api.Contracts.Common;

/// <summary>Body returned by every <c>201 Created</c> endpoint: the id of the new resource.</summary>
public sealed record CreatedResponse(Guid Id);
