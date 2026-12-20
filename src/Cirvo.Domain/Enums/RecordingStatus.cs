namespace Cirvo.Domain.Enums;

/// <summary>Queued and Pending are one state (design contradiction C-06 resolved as Queued).</summary>
public enum RecordingStatus { Recording, Finalizing, Queued, Uploading, Retrying, Uploaded, Failed, Deleted }
