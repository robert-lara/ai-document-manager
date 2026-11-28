using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Application.Setup.GetSetupStatus;

public sealed class GetSetupStatusQueryHandler : IQueryHandler<GetSetupStatusQuery, SetupStatusDto>
{
    private readonly IUserDirectory _directory;

    public GetSetupStatusQueryHandler(IUserDirectory directory)
    {
        _directory = directory;
    }

    public async Task<SetupStatusDto> HandleAsync(GetSetupStatusQuery query, CancellationToken cancellationToken)
    {
        var stage = await _directory.AnyAsync(cancellationToken) ? SetupStage.Ready : SetupStage.NeedsAdministrator;

        return new SetupStatusDto(stage);
    }
}
