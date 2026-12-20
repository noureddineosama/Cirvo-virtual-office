namespace Cirvo.Application.Common.Models;

public sealed record StreamMessage(string Id, IReadOnlyDictionary<string, string> Fields);
