using Chatter.Application.Abstractions;

namespace Chatter.Application.Health;

public sealed class GetReadinessQueryHandler : IQueryHandler<GetReadinessQuery, ReadinessDto>
{
    private const string ReadyStatus = "Ready";
    private const string NotReadyStatus = "NotReady";

    private readonly IReadinessCheck _readinessCheck;

    public GetReadinessQueryHandler(IReadinessCheck readinessCheck)
    {
        _readinessCheck = readinessCheck;
    }

    public async Task<ReadinessDto> HandleAsync(GetReadinessQuery query, CancellationToken cancellationToken)
    {
        var isReady = await _readinessCheck.IsReadyAsync(cancellationToken);
        return new ReadinessDto(isReady, isReady ? ReadyStatus : NotReadyStatus);
    }
}
