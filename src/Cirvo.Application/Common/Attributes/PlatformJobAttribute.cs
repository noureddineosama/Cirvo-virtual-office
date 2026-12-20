namespace Cirvo.Application.Common.Attributes;

/// <summary>
/// Marks a job that does not belong to a tenant (platform maintenance). Every other job must be enqueued inside a tenant
/// context: the tenant id travels with the job, is restored before it runs, and a job without one fails closed.
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public sealed class PlatformJobAttribute : Attribute;
