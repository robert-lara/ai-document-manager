using DocuVault.Domain.Users;

namespace DocuVault.Application.Abstractions;

public interface IUserRepository
{
    Task<AppUser> GetAsync(Guid userId, CancellationToken cancellationToken);

    Task<AppUser?> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken);

    Task<IReadOnlyList<AppUser>> ListAllAsync(CancellationToken cancellationToken);

    Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken);

    Task AddAsync(AppUser user, CancellationToken cancellationToken);

    Task UpdateAsync(AppUser user, CancellationToken cancellationToken);
}
