// Auto-aligned TypeScript contract for Cirvo World Server SignalR Hub (/hubs/world).
// Connect using a one-time ticket from POST /api/v1/realtime/ticket (?ticket=...).

export interface MoveIntentDto {
  targetX: number;
  targetY: number;
  facing?: string | null;
}

export interface ParticipantStateDto {
  participantId: string;
  displayName: string;
  roleCode: string;
  isGuest: boolean;
  x: number;
  y: number;
  facing: string;
  roomId: string | null;
  presenceState: string;
  onBreak: boolean;
}

export interface WorkspaceSnapshotDto {
  workspaceId: string;
  sequence: number;
  resumeToken: string;
  participants: ParticipantStateDto[];
}

export interface PresenceChangedDto {
  participantId: string;
  state: string;
  onBreak: boolean;
  updatedAt: string;
}

export interface ProximityChangedDto {
  participantId: string;
  nearbyParticipantIds: string[];
}

export interface RecordingStateChangedDto {
  roomId: string;
  recordingId: string;
  isRecording: boolean;
  consentRequired: boolean;
  noticeVersion: string | null;
}

export interface GuestRequestEventDto {
  requestId: string;
  roomId: string;
  guestId: string;
  displayName: string;
  status: string;
}

export interface PolicyChangedDto {
  heartbeatSeconds: number;
  reconnectGraceSeconds: number;
}

export interface RealtimeNotificationDto {
  notificationId: string;
  type: string;
  title: string;
  body: string;
  createdAt: string;
}

export interface WorldHubClientMethods {
  JoinWorkspace(resumeToken?: string | null): Promise<WorkspaceSnapshotDto>;
  Move(intent: MoveIntentDto): Promise<void>;
  EnterRoom(roomId: string): Promise<void>;
  LeaveRoom(roomId: string): Promise<void>;
  SetPresence(state: 'Online' | 'Away' | 'InMeeting' | 'DoNotDisturb'): Promise<void>;
  StartBreak(): Promise<void>;
  EndBreak(): Promise<void>;
  RequestGuestAccess(roomId: string): Promise<void>;
  Heartbeat(): Promise<void>;
  JoinChannel(channelId: string): Promise<void>;
  LeaveChannel(channelId: string): Promise<void>;
  SendChannelMessage(channelId: string, body: string): Promise<void>;
  SendTyping(channelId: string, isTyping: boolean): Promise<void>;
}

export interface WorldHubServerEvents {
  Snapshot(diff: WorkspaceSnapshotDto): void;
  PresenceChanged(payload: PresenceChangedDto): void;
  ProximityChanged(payload: ProximityChangedDto): void;
  AccessDenied(roomId: string, reason: string): void;
  ConnectionLost(): void;
  Reconnected(resumeToken: string): void;
  RecordingStateChanged(payload: RecordingStateChangedDto): void;
  GuestRequestPending(payload: GuestRequestEventDto): void;
  GuestRequestApproved(payload: GuestRequestEventDto): void;
  GuestRequestDenied(payload: GuestRequestEventDto): void;
  Kicked(reason: string): void;
  PolicyChanged(payload: PolicyChangedDto): void;
  NotificationReceived(payload: RealtimeNotificationDto): void;
  MessageReceived(payload: ChatMessageDto): void;
  TypingChanged(payload: TypingChangedDto): void;
}

export interface ChatMessageDto {
  channelId: string;
  messageId: string;
  senderMemberId: string;
  body: string;
  sentAt: string;
  editedAt: string | null;
  isDeleted: boolean;
}

export interface TypingChangedDto {
  channelId: string;
  participantId: string;
  displayName: string;
  isTyping: boolean;
}
