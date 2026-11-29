using AiDocumentManager.Api.Contracts;
using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace AiDocumentManager.Api.OAuth;

internal sealed class ConnectedAppDirectory
{
    private readonly IOpenIddictApplicationManager _applications;
    private readonly IOpenIddictAuthorizationManager _authorizations;
    private readonly IOpenIddictTokenManager _tokens;

    public ConnectedAppDirectory(
        IOpenIddictApplicationManager applications,
        IOpenIddictAuthorizationManager authorizations,
        IOpenIddictTokenManager tokens)
    {
        _applications = applications;
        _authorizations = authorizations;
        _tokens = tokens;
    }

    public async Task<string?> FindAppNameAsync(string clientId, CancellationToken cancellationToken)
    {
        var application = await _applications.FindByClientIdAsync(clientId, cancellationToken);

        return application is null ? null : await _applications.GetDisplayNameAsync(application, cancellationToken);
    }

    public async Task<IReadOnlyList<ConnectedAppResponse>> ListAsync(Guid userId, CancellationToken cancellationToken)
    {
        var connected = new List<ConnectedAppResponse>();

        await foreach (var authorization in _authorizations.FindBySubjectAsync(userId.ToString(), cancellationToken))
        {
            if (!await _authorizations.HasStatusAsync(authorization, Statuses.Valid, cancellationToken))
            {
                continue;
            }

            var applicationId = await _authorizations.GetApplicationIdAsync(authorization, cancellationToken);
            var application = applicationId is null ? null : await _applications.FindByIdAsync(applicationId, cancellationToken);

            connected.Add(new ConnectedAppResponse(
                await _authorizations.GetIdAsync(authorization, cancellationToken) ?? string.Empty,
                application is null ? "Unknown app" : await _applications.GetDisplayNameAsync(application, cancellationToken) ?? "Unknown app",
                await _authorizations.GetScopesAsync(authorization, cancellationToken),
                (await _authorizations.GetCreationDateAsync(authorization, cancellationToken))?.UtcDateTime));
        }

        return [.. connected.OrderByDescending(app => app.ConnectedAtUtc)];
    }

    public async Task<bool> DisconnectAsync(Guid userId, string authorizationId, CancellationToken cancellationToken)
    {
        var authorization = Guid.TryParse(authorizationId, out _)
            ? await _authorizations.FindByIdAsync(authorizationId, cancellationToken)
            : null;

        if (authorization is null || await _authorizations.GetSubjectAsync(authorization, cancellationToken) != userId.ToString())
        {
            return false;
        }

        await _authorizations.TryRevokeAsync(authorization, cancellationToken);
        await _tokens.RevokeByAuthorizationIdAsync(authorizationId, cancellationToken);

        return true;
    }
}
