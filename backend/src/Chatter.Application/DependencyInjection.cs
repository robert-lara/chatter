using Chatter.Application.Abstractions;
using Chatter.Application.Audit;
using Chatter.Application.Chats;
using Chatter.Application.Flows;
using Chatter.Application.Health;
using Chatter.Application.Invitations;
using Chatter.Application.Providers;
using Chatter.Application.Security;
using Chatter.Application.TwoFactor;
using Chatter.Application.Users;
using Chatter.Application.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace Chatter.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IQueryHandler<GetHealthQuery, HealthDto>, GetHealthQueryHandler>();
        services.AddScoped<IQueryHandler<GetReadinessQuery, ReadinessDto>, GetReadinessQueryHandler>();
        services.AddScoped<FlowRunner>();
        services.AddScoped<IQueryHandler<ListChatsQuery, IReadOnlyList<ChatSummaryDto>>, ListChatsQueryHandler>();
        services.AddScoped<IQueryHandler<GetChatByIdQuery, ChatDetailDto>, GetChatByIdQueryHandler>();
        services.AddValidatedCommandHandler<
            CreateChatCommand,
            Guid,
            CreateChatCommandHandler,
            CreateChatCommandValidator>();
        services.AddCommandHandler<ChangeChatHistoryCommand, Unit, ChangeChatHistoryCommandHandler>();
        services.AddCommandHandler<DeleteChatCommand, Unit, DeleteChatCommandHandler>();
        services.AddValidatedCommandHandler<
            RenameChatCommand,
            Unit,
            RenameChatCommandHandler,
            RenameChatCommandValidator>();
        services.AddValidatedCommandHandler<
            SendMessageCommand,
            SendMessageResult,
            SendMessageCommandHandler,
            SendMessageCommandValidator>();
        services.AddScoped<IQueryHandler<GetFlowQuery, FlowDto>, GetFlowQueryHandler>();
        services.AddValidatedCommandHandler<
            SaveFlowCommand,
            int,
            SaveFlowCommandHandler,
            SaveFlowCommandValidator>();
        services.AddAdminQueryHandler<ListAuditLogQuery, IReadOnlyList<AuditEntryDto>, ListAuditLogQueryHandler>();
        services.AddUsers();
        return services;
    }

    private static void AddUsers(this IServiceCollection services)
    {
        services.AddQueryHandler<GetCurrentUserQuery, CurrentUserDto, GetCurrentUserQueryHandler>();
        services.AddQueryHandler<GetTwoFactorStatusQuery, TwoFactorStatusDto, GetTwoFactorStatusQueryHandler>();
        services.AddAdminQueryHandler<ListUsersQuery, IReadOnlyList<UserDto>, ListUsersQueryHandler>();
        services.AddCommandHandler<InviteFirstAdminCommand, Unit, InviteFirstAdminCommandHandler>();
        services.AddCommandHandler<RequestPasswordResetCommand, Unit, RequestPasswordResetCommandHandler>();
        services.AddCommandHandler<ResetPasswordCommand, Unit, ResetPasswordCommandHandler>();
        services.AddCommandHandler<LoginCommand, LoginResultDto, LoginCommandHandler>();
        services.AddCommandHandler<CompleteTwoFactorLoginCommand, UserDto, CompleteTwoFactorLoginCommandHandler>();
        services.AddCommandHandler<CompleteRecoveryCodeLoginCommand, UserDto, CompleteRecoveryCodeLoginCommandHandler>();
        services.AddCommandHandler<BeginTwoFactorSetupCommand, TwoFactorSetupDto, BeginTwoFactorSetupCommandHandler>();
        services.AddCommandHandler<EnableTwoFactorCommand, RecoveryCodesDto, EnableTwoFactorCommandHandler>();
        services.AddCommandHandler<DisableTwoFactorCommand, Unit, DisableTwoFactorCommandHandler>();
        services.AddCommandHandler<LogoutCommand, Unit, LogoutCommandHandler>();
        services.AddCommandHandler<ChangeOwnPasswordCommand, Unit, ChangeOwnPasswordCommandHandler>();
        services.AddCommandHandler<AcceptInvitationCommand, UserDto, AcceptInvitationCommandHandler>();
        services.AddAdminCommandHandler<ChangeUserRoleCommand, Unit, ChangeUserRoleCommandHandler>();
        services.AddAdminCommandHandler<SetUserActiveCommand, Unit, SetUserActiveCommandHandler>();
        services.AddValidatedAdminCommandHandler<
            CreateInvitationCommand,
            InvitationLinkDto,
            CreateInvitationCommandHandler,
            CreateInvitationCommandValidator>();
    }
}
