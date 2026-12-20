namespace Cirvo.Application.Common.Interfaces;

/// <summary>Request that only works while a feature flag is on; otherwise it fails with <c>feature.disabled</c>.</summary>
public interface IRequireFeature
{
    string Feature { get; }
}
