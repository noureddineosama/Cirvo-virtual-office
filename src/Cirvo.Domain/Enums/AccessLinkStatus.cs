namespace Cirvo.Domain.Enums;

/// <summary>Derived from timestamps/counters when read; persisted values are only written by explicit transitions.</summary>
public enum AccessLinkStatus { Active, Used, Expired, Revoked }
