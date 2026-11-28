using DocuVault.Api.Contracts;
using DocuVault.Application.Abstractions;
using DocuVault.Application.Invitations;
using DocuVault.Application.Invitations.CreateInvitation;
using DocuVault.Application.Invitations.ListInvitations;
using DocuVault.Application.Invitations.RevokeInvitation;
using DocuVault.Application.Users;
using DocuVault.Application.Users.ChangeUserRole;
using DocuVault.Application.Users.ListUsers;
using DocuVault.Application.Users.SetUserActive;

namespace DocuVault.Api.Endpoints;

internal static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder routes)
    {
        var users = routes.MapGroup("/api/users");

        users.MapGet("/", ListUsersAsync);
        users.MapPut("/{userId:guid}/role", ChangeRoleAsync);
        users.MapPut("/{userId:guid}/active", SetActiveAsync);

        var invitations = routes.MapGroup("/api/invitations");

        invitations.MapGet("/", ListInvitationsAsync);
        invitations.MapPost("/", CreateInvitationAsync);
        invitations.MapDelete("/{invitationId:guid}", RevokeInvitationAsync);

        return routes;
    }

    private static async Task<IResult> ListUsersAsync(
        IQueryHandler<ListUsersQuery, IReadOnlyList<UserDto>> handler,
        CancellationToken cancellationToken)
    {
        return Results.Ok(await handler.HandleAsync(new ListUsersQuery(), cancellationToken));
    }

    private static async Task<IResult> ChangeRoleAsync(
        Guid userId,
        ChangeUserRoleRequest request,
        ICommandHandler<ChangeUserRoleCommand, Unit> handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new ChangeUserRoleCommand(userId, request.Role), cancellationToken);

        return Results.NoContent();
    }

    private static async Task<IResult> SetActiveAsync(
        Guid userId,
        SetUserActiveRequest request,
        ICommandHandler<SetUserActiveCommand, Unit> handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new SetUserActiveCommand(userId, request.IsActive), cancellationToken);

        return Results.NoContent();
    }

    private static async Task<IResult> ListInvitationsAsync(
        IQueryHandler<ListInvitationsQuery, IReadOnlyList<InvitationDto>> handler,
        CancellationToken cancellationToken)
    {
        return Results.Ok(await handler.HandleAsync(new ListInvitationsQuery(), cancellationToken));
    }

    private static async Task<IResult> CreateInvitationAsync(
        CreateInvitationRequest request,
        ICommandHandler<CreateInvitationCommand, InvitationCreatedDto> handler,
        CancellationToken cancellationToken)
    {
        var created = await handler.HandleAsync(new CreateInvitationCommand(request.Email, request.Role), cancellationToken);

        return Results.Created($"/api/invitations/{created.Id}", created);
    }

    private static async Task<IResult> RevokeInvitationAsync(
        Guid invitationId,
        ICommandHandler<RevokeInvitationCommand, Unit> handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new RevokeInvitationCommand(invitationId), cancellationToken);

        return Results.NoContent();
    }
}
