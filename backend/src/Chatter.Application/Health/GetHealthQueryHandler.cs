using Chatter.Application.Abstractions;

namespace Chatter.Application.Health;

public sealed class GetHealthQueryHandler : IQueryHandler<GetHealthQuery, HealthDto>
{
    private const string HealthyStatus = "Healthy";

    public Task<HealthDto> HandleAsync(GetHealthQuery query, CancellationToken cancellationToken)
    {
        return Task.FromResult(new HealthDto(HealthyStatus));
    }
}
