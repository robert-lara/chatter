using Chatter.Application.Abstractions;
using Chatter.Application.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace Chatter.Application.Security;

public static class HandlerRegistration
{
    public static void AddQueryHandler<TQuery, TResult, THandler>(this IServiceCollection services)
        where THandler : class, IQueryHandler<TQuery, TResult>
    {
        services.AddScoped<IQueryHandler<TQuery, TResult>, THandler>();
    }

    public static void AddAdminQueryHandler<TQuery, TResult, THandler>(this IServiceCollection services)
        where THandler : class, IQueryHandler<TQuery, TResult>
    {
        services.AddScoped<THandler>();
        services.AddScoped<IQueryHandler<TQuery, TResult>>(provider =>
            new AdminOnlyQueryHandler<TQuery, TResult>(
                provider.GetRequiredService<ICurrentUser>(),
                provider.GetRequiredService<THandler>()));
    }

    public static void AddCommandHandler<TCommand, TResult, THandler>(this IServiceCollection services)
        where THandler : class, ICommandHandler<TCommand, TResult>
    {
        services.AddScoped<ICommandHandler<TCommand, TResult>, THandler>();
    }

    public static void AddAdminCommandHandler<TCommand, TResult, THandler>(this IServiceCollection services)
        where THandler : class, ICommandHandler<TCommand, TResult>
    {
        services.AddScoped<THandler>();
        services.AddScoped<ICommandHandler<TCommand, TResult>>(provider =>
            new AdminOnlyCommandHandler<TCommand, TResult>(
                provider.GetRequiredService<ICurrentUser>(),
                provider.GetRequiredService<THandler>()));
    }

    public static void AddValidatedCommandHandler<TCommand, TResult, THandler, TValidator>(
        this IServiceCollection services)
        where THandler : class, ICommandHandler<TCommand, TResult>
        where TValidator : class, IValidator<TCommand>
    {
        services.AddScoped<THandler>();
        services.AddScoped<IValidator<TCommand>, TValidator>();
        services.AddScoped<ICommandHandler<TCommand, TResult>>(provider =>
            new ValidatingCommandHandler<TCommand, TResult>(
                provider.GetRequiredService<IValidator<TCommand>>(),
                provider.GetRequiredService<THandler>()));
    }

    public static void AddValidatedAdminCommandHandler<TCommand, TResult, THandler, TValidator>(
        this IServiceCollection services)
        where THandler : class, ICommandHandler<TCommand, TResult>
        where TValidator : class, IValidator<TCommand>
    {
        services.AddScoped<THandler>();
        services.AddScoped<IValidator<TCommand>, TValidator>();
        services.AddScoped<ICommandHandler<TCommand, TResult>>(provider =>
            new AdminOnlyCommandHandler<TCommand, TResult>(
                provider.GetRequiredService<ICurrentUser>(),
                new ValidatingCommandHandler<TCommand, TResult>(
                    provider.GetRequiredService<IValidator<TCommand>>(),
                    provider.GetRequiredService<THandler>())));
    }
}
