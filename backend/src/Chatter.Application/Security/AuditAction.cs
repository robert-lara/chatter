namespace Chatter.Application.Security;

public enum AuditAction
{
    LoginSucceeded,
    LoginFailed,
    LoginRejected,
    AccountLocked,
    PasswordChanged,
    InvitationCreated,
    InvitationRevoked,
    InvitationAccepted,
    RoleChanged,
    UserActivated,
    UserDeactivated,
    ChatCreated,
    ChatRenamed,
    ChatDeleted,
    FlowSaved,
    TwoFactorEnabled,
    TwoFactorDisabled,
    PasswordResetRequested,
    PasswordReset,
}
