using DocuVault.Application.Abstractions;
using DocuVault.Domain.Exceptions;
using DocuVault.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace DocuVault.Infrastructure.Persistence.Repositories;

internal sealed class UserRepository : IUserRepository
{
    private readonly DocuVaultDbContext _context;

    public UserRepository(DocuVaultDbContext context)
    {
        _context = context;
    }

    public async Task<AppUser> GetAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(item => item.Id == userId, cancellationToken);

        return user ?? throw new UserNotFoundException(userId);
    }

    public Task<AppUser?> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken)
    {
        return _context.Users.FirstOrDefaultAsync(item => item.Email == normalizedEmail, cancellationToken);
    }

    public async Task<IReadOnlyList<AppUser>> ListAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Users.AsNoTracking().ToListAsync(cancellationToken);
    }

    public Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken)
    {
        return _context.Users.AnyAsync(item => item.Email == normalizedEmail, cancellationToken);
    }

    public async Task AddAsync(AppUser user, CancellationToken cancellationToken)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(AppUser user, CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
