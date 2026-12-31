using Microsoft.EntityFrameworkCore;
using PixLedger.Application.Abstractions;
using PixLedger.Domain.Entities;

namespace PixLedger.Infrastructure.Persistence;

public sealed class PixLedgerDbContext : DbContext, IUnitOfWork
{
    public PixLedgerDbContext(DbContextOptions<PixLedgerDbContext> options) : base(options)
    {
    }

    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<PixKey> PixKeys => Set<PixKey>();
    public DbSet<PixTransfer> Transfers => Set<PixTransfer>();
    public DbSet<LedgerEntry> LedgerEntries => Set<LedgerEntry>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Document).IsUnique();
            entity.Property(x => x.HolderName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Document).HasMaxLength(11).IsRequired();
            entity.Property(x => x.Balance).HasPrecision(18, 2);
        });

        modelBuilder.Entity<PixKey>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Value).IsUnique();
            entity.Property(x => x.Value).HasMaxLength(140).IsRequired();
        });

        modelBuilder.Entity<PixTransfer>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.IdempotencyKey).IsUnique();
            entity.Property(x => x.IdempotencyKey).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Amount).HasPrecision(18, 2);
        });

        modelBuilder.Entity<LedgerEntry>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.AccountId);
            entity.Property(x => x.Amount).HasPrecision(18, 2);
        });

        modelBuilder.Entity<OutboxMessage>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Type).HasMaxLength(80).IsRequired();
        });
    }
}
