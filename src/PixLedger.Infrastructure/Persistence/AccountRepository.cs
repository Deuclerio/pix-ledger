using Microsoft.EntityFrameworkCore;
using PixLedger.Application.Abstractions;
using PixLedger.Domain.Entities;

namespace PixLedger.Infrastructure.Persistence;

public sealed class AccountRepository : IAccountRepository
{
    private readonly PixLedgerDbContext _db;

    public AccountRepository(PixLedgerDbContext db) => _db = db;

    public Task AddAsync(Account account, CancellationToken cancellationToken = default) =>
        _db.Accounts.AddAsync(account, cancellationToken).AsTask();

    public Task<Account?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _db.Accounts.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<Account?> GetByDocumentAsync(string document, CancellationToken cancellationToken = default) =>
        _db.Accounts.FirstOrDefaultAsync(x => x.Document == document, cancellationToken);
}
