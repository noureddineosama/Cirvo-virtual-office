namespace Cirvo.Infrastructure.Recordings;

public sealed class GoogleDriveOptions
{
    public const string SectionName = "GoogleDrive";

    public string ClientId { get; set; } = "cirvo-dev-client-id";

    public string ClientSecret { get; set; } = "cirvo-dev-client-secret";

    public string AuthorizationEndpoint { get; set; } = "https://accounts.google.com/o/oauth2/v2/auth";

    public string TokenEndpoint { get; set; } = "https://oauth2.googleapis.com/token";

    public string UserInfoEndpoint { get; set; } = "https://www.googleapis.com/oauth2/v2/userinfo";

    public string DriveApiBaseUrl { get; set; } = "https://www.googleapis.com/drive/v3";

    public string DriveUploadBaseUrl { get; set; } = "https://www.googleapis.com/upload/drive/v3";

    public string Scope { get; set; } = "https://www.googleapis.com/auth/drive.file";

    public string TempStoragePath { get; set; } = Path.Combine(Path.GetTempPath(), "cirvo-recordings");
}
