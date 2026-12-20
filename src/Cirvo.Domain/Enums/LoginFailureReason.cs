namespace Cirvo.Domain.Enums;

public enum LoginFailureReason { None, UnknownPhone, WrongPassword, Locked, RateLimited, CaptchaFailed, OrganizationPending, OrganizationRejected, Disabled }
