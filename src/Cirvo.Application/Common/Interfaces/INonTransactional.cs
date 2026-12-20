namespace Cirvo.Application.Common.Interfaces;

/// <summary>Command that must not open a transaction (e.g. calls external systems only).</summary>
public interface INonTransactional;
