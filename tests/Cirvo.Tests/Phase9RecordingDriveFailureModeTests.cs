using System.Net;
using System.Text;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Recordings.Entities;
using Cirvo.Domain.Results;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Infrastructure.Recordings;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;

namespace Cirvo.Tests;

/// <summary>
/// Phase 9 failure-mode verification (ADR-005):
/// 429 rate-limit backoff, 403 storage quota exceeded, 401 revoked grant -> DriveConnection Expired + admin alert,
/// mid-upload network drop resuming from persisted UploadSessionUri, and duplicate trigger -> zero duplicate Drive files.
/// </summary>
public class Phase9RecordingDriveFailureModeTests
{
    private static (
        RecordingUploadProcessor Processor,
        Recording Recording,
        DriveConnection Drive,
        IRecordingStore Store,
        ITempRecordingStorage TempStorage,
        IGoogleOAuthService OAuth,
        IGoogleDriveClient DriveClient,
        INotificationService Notifications,
        IBackgroundJobs Jobs,
        FakeTimeProvider Clock) CreateFixture()
    {
        var now = new DateTimeOffset(2026, 12, 20, 18, 0, 0, TimeSpan.Zero);
        var clock = new FakeTimeProvider(now);
        var org = Organization.Provision("Nile School", "nile-school", "Africa/Cairo", "en", OrganizationStatus.Active);
        var recording = Recording.Start(null, RoomId.New(), null, MemberId.New(), now);
        recording.QueueForUpload("recordings/t1/rec1.mp4", "lesson-1.mp4", 1024, now.AddMinutes(30));

        var drive = DriveConnection.NotConnected();
        drive.Connect("admin@nileschool.edu", "ENC:refresh-token", "https://www.googleapis.com/auth/drive.file", null, null, MemberId.New(), now);

        var store = Substitute.For<IRecordingStore>();
        store.FindRecordingByIdAsync(recording.Id, Arg.Any<CancellationToken>()).Returns(recording);
        store.GetDriveConnectionAsync(Arg.Any<CancellationToken>()).Returns(drive);
        store.GetCurrentOrganizationAsync(Arg.Any<CancellationToken>()).Returns(org);
        store.ListOrgAdminUserIdsAsync(Arg.Any<CancellationToken>()).Returns([UserId.New()]);

        var tempStorage = Substitute.For<ITempRecordingStorage>();
        tempStorage.ExistsAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(true);
        tempStorage.GetLengthAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(1024L);
        tempStorage.OpenReadAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(_ => Task.FromResult<Stream>(new MemoryStream(Encoding.UTF8.GetBytes("fake-mp4-bytes"))));

        var oauth = Substitute.For<IGoogleOAuthService>();
        oauth.RefreshAccessTokenAsync("refresh-token", Arg.Any<CancellationToken>()).Returns("access-token");

        var protector = Substitute.For<IDriveTokenProtector>();
        protector.Unprotect("ENC:refresh-token").Returns("refresh-token");

        var driveClient = Substitute.For<IGoogleDriveClient>();
        var notifications = Substitute.For<INotificationService>();
        var jobs = Substitute.For<IBackgroundJobs>();

        var processor = new RecordingUploadProcessor(
            store, tempStorage, oauth, driveClient, protector, notifications, jobs, clock,
            NullLogger<RecordingUploadProcessor>.Instance);

        return (processor, recording, drive, store, tempStorage, oauth, driveClient, notifications, jobs, clock);
    }

    [Fact]
    public async Task Google_429_rate_limit_transitions_to_retrying_and_fails_after_5_attempts()
    {
        var ct = TestContext.Current.CancellationToken;
        var (processor, recording, _, _, _, _, driveClient, notifications, _, _) = CreateFixture();

        driveClient.FindFileByRecordingIdAsync("access-token", recording.Id.Value, ct).Returns((DriveFileInfo?)null);
        driveClient.EnsureFolderPathAsync("access-token", "Nile School", 2026, 12, ct).Returns("folder-1");
        driveClient.InitiateResumableUploadAsync("access-token", "folder-1", "lesson-1.mp4", "video/mp4", recording.Id.Value, ct)
            .Returns("https://upload.googleapis.com/resumable/session-1");
        driveClient.UploadResumableContentAsync("https://upload.googleapis.com/resumable/session-1", Arg.Any<Stream>(), 1024L, ct)
            .Returns<DriveFileInfo>(_ => throw new DriveApiException("Rate limit exceeded", HttpStatusCode.TooManyRequests, "rateLimitExceeded"));

        for (var attempt = 1; attempt <= 4; attempt++)
        {
            await processor.ProcessAsync(recording.Id, ct);
            recording.Status.Should().Be(RecordingStatus.Retrying);
            recording.AttemptCount.Should().Be(attempt);
            recording.NextRetryAt.Should().NotBeNull();
        }

        // 5th attempt exhausts MaxAttempts -> Failed + admin notification.
        await processor.ProcessAsync(recording.Id, ct);
        recording.Status.Should().Be(RecordingStatus.Failed);
        recording.AttemptCount.Should().Be(5);
        await notifications.Received(1).DispatchManyAsync(
            Arg.Any<IEnumerable<UserId>>(),
            NotificationType.UploadFailed,
            "recording.upload_failed",
            Arg.Any<IReadOnlyDictionary<string, string>?>(),
            Arg.Any<string?>(),
            ct);
    }

    [Fact]
    public async Task Google_403_quota_exceeded_surfaces_storage_full_error_and_alerts_admin()
    {
        var ct = TestContext.Current.CancellationToken;
        var (processor, recording, _, _, _, _, driveClient, notifications, _, _) = CreateFixture();

        driveClient.FindFileByRecordingIdAsync("access-token", recording.Id.Value, ct).Returns((DriveFileInfo?)null);
        driveClient.EnsureFolderPathAsync("access-token", "Nile School", 2026, 12, ct).Returns("folder-1");
        driveClient.InitiateResumableUploadAsync("access-token", "folder-1", "lesson-1.mp4", "video/mp4", recording.Id.Value, ct)
            .Returns<string>(_ => throw new DriveApiException("Storage quota exceeded", HttpStatusCode.Forbidden, "storageQuotaExceeded"));

        await processor.ProcessAsync(recording.Id, ct);

        recording.Status.Should().Be(RecordingStatus.Failed);
        recording.FailureCode.Should().Be(ErrorCodes.Recording.DriveStorageFull);
        recording.FailureMessage.Should().Contain("storage is full");
        await notifications.Received(1).DispatchManyAsync(
            Arg.Any<IEnumerable<UserId>>(),
            NotificationType.UploadFailed,
            "recording.upload_failed",
            Arg.Any<IReadOnlyDictionary<string, string>?>(),
            Arg.Any<string?>(),
            ct);
    }

    [Fact]
    public async Task Google_401_revoked_grant_marks_drive_connection_expired_and_alerts_admins()
    {
        var ct = TestContext.Current.CancellationToken;
        var (processor, recording, drive, _, _, oauth, _, notifications, _, _) = CreateFixture();

        oauth.RefreshAccessTokenAsync("refresh-token", ct)
            .Returns<string>(_ => throw new DriveApiException("Token revoked", HttpStatusCode.Unauthorized, "invalid_grant"));

        await processor.ProcessAsync(recording.Id, ct);

        drive.Status.Should().Be(DriveConnectionStatus.Expired);
        drive.ErrorCode.Should().Be(ErrorCodes.Recording.DriveExpired);
        recording.Status.Should().Be(RecordingStatus.Failed);
        recording.FailureCode.Should().Be(ErrorCodes.Recording.DriveExpired);
        await notifications.Received(1).DispatchManyAsync(
            Arg.Any<IEnumerable<UserId>>(),
            NotificationType.UploadFailed,
            "recording.upload_failed",
            Arg.Any<IReadOnlyDictionary<string, string>?>(),
            Arg.Any<string?>(),
            ct);
    }

    [Fact]
    public async Task Network_drop_mid_upload_persists_resumable_session_uri_and_resumes_without_recreating_session()
    {
        var ct = TestContext.Current.CancellationToken;
        var (processor, recording, _, _, tempStorage, _, driveClient, _, _, _) = CreateFixture();

        driveClient.FindFileByRecordingIdAsync("access-token", recording.Id.Value, ct).Returns((DriveFileInfo?)null);
        driveClient.EnsureFolderPathAsync("access-token", "Nile School", 2026, 12, ct).Returns("folder-1");
        driveClient.InitiateResumableUploadAsync("access-token", "folder-1", "lesson-1.mp4", "video/mp4", recording.Id.Value, ct)
            .Returns("https://upload.googleapis.com/resumable/persisted-uri");

        var callCount = 0;
        driveClient.UploadResumableContentAsync("https://upload.googleapis.com/resumable/persisted-uri", Arg.Any<Stream>(), 1024L, ct)
            .Returns(_ =>
            {
                callCount++;
                if (callCount == 1)
                {
                    throw new DriveApiException("Connection reset by peer", isTransientNetwork: true);
                }

                return new DriveFileInfo("drive-file-99", "https://drive.google.com/file/d/drive-file-99/view");
            });

        // Attempt 1: drops mid-upload -> session URI persisted, status Retrying.
        await processor.ProcessAsync(recording.Id, ct);
        recording.Status.Should().Be(RecordingStatus.Retrying);
        recording.UploadSessionUri.Should().Be("https://upload.googleapis.com/resumable/persisted-uri");

        // Attempt 2: resumes on the SAME persisted session URI without initiating a second session!
        await processor.ProcessAsync(recording.Id, ct);
        recording.Status.Should().Be(RecordingStatus.Uploaded);
        recording.DriveFileId.Should().Be("drive-file-99");
        recording.TempObjectKey.Should().BeNull();
        await driveClient.Received(1).InitiateResumableUploadAsync(
            Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<Guid>(), ct);
        await tempStorage.Received(1).DeleteAsync("recordings/t1/rec1.mp4", ct);
    }

    [Fact]
    public async Task Duplicate_trigger_finds_existing_file_via_appProperties_and_creates_zero_duplicates()
    {
        var ct = TestContext.Current.CancellationToken;
        var (processor, recording, _, _, tempStorage, _, driveClient, _, _, _) = CreateFixture();

        driveClient.FindFileByRecordingIdAsync("access-token", recording.Id.Value, ct)
            .Returns(new DriveFileInfo("existing-drive-file", "https://drive.google.com/file/d/existing-drive-file/view"));

        await processor.ProcessAsync(recording.Id, ct);

        recording.Status.Should().Be(RecordingStatus.Uploaded);
        recording.DriveFileId.Should().Be("existing-drive-file");
        await driveClient.DidNotReceive().InitiateResumableUploadAsync(
            Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<Guid>(), ct);
        await driveClient.DidNotReceive().UploadResumableContentAsync(
            Arg.Any<string>(), Arg.Any<Stream>(), Arg.Any<long>(), ct);
        await tempStorage.Received(1).DeleteAsync("recordings/t1/rec1.mp4", ct);
    }
}
