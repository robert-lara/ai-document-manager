using AiDocumentManager.Api.Contracts;
using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Invitations;
using AiDocumentManager.Application.Invitations.CreateInvitation;
using AiDocumentManager.Application.Invitations.ListInvitations;
using AiDocumentManager.Application.Invitations.RevokeInvitation;
using AiDocumentManager.Application.Users;
using AiDocumentManager.Application.Users.ChangeUserRole;
using AiDocumentManager.Application.Users.ListUsers;
using AiDocumentManager.Application.Users.SetUserActive;
using AiDocumentManager.Application.Users.TwoFactor.ResetUserTwoFactor;

namespace AiDocumentManager.Api.Endpoints;

internal static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder routes)
    {
        var users = routes.MapGroup("/api/users");

        users.MapGet("/", ListUsersAsync);
        users.MapPut("/{userId:guid}/role", ChangeRoleAsync);
        users.MapPut("/{userId:guid}/active", SetActiveAsync);
        users.MapPost("/{userId:guid}/two-factor/reset", ResetTwoFactorAsync);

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

    private static async Task<IResult> ResetTwoFactorAsync(
        Guid userId,
        ICommandHandler<ResetUserTwoFactorCommand, Unit> handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new ResetUserTwoFactorCommand(userId), cancellationToken);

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
