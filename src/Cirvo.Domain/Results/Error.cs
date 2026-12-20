namespace Cirvo.Domain.Results;

public enum ErrorType
{
    Failure = 0,
    Validation = 1,
    NotFound = 2,
    Conflict = 3,
    Unauthorized = 4,
    Forbidden = 5,
    TooManyRequests = 6,
}

/// <summary>Typed, stable error. <see cref="Code"/> is part of the public API contract (error catalogue).</summary>
public sealed record Error(string Code, string Description, ErrorType Type = ErrorType.Failure)
{
    public static readonly Error None = new(string.Empty, string.Empty);

    public IReadOnlyDictionary<string, string[]>? Details { get; init; }

    /// <summary>Optional wait duration in seconds emitted as the HTTP <c>Retry-After</c> header on 429 responses.</summary>
    public int? RetryAfterSeconds { get; init; }

    public static Error Failure(string code, string description) => new(code, description, ErrorType.Failure);

    public static Error Validation(string code, string description, IReadOnlyDictionary<string, string[]>? details = null) =>
        new(code, description, ErrorType.Validation) { Details = details };

    public static Error NotFound(string code, string description) => new(code, description, ErrorType.NotFound);

    public static Error Conflict(string code, string description) => new(code, description, ErrorType.Conflict);

    public static Error Unauthorized(string code, string description) => new(code, description, ErrorType.Unauthorized);

    public static Error Forbidden(string code, string description) => new(code, description, ErrorType.Forbidden);

    public static Error TooManyRequests(string code, string description, int? retryAfterSeconds = null) =>
        new(code, description, ErrorType.TooManyRequests) { RetryAfterSeconds = retryAfterSeconds };
}
