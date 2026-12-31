using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PixLedger.Application.Abstractions;
using PixLedger.Infrastructure.Persistence;
using PixLedger.Infrastructure.Time;

namespace PixLedger.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("PixLedger");
        services.AddDbContext<PixLedgerDbContext>(options =>
        {
            if (string.IsNullOrWhiteSpace(connectionString) || connectionString.Contains("InMemory", StringComparison.OrdinalIgnoreCase))
            {
                options.UseInMemoryDatabase("pix-ledger");
            }
            else
            {
                options.UseNpgsql(connectionString);
            }
        });

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<PixLedgerDbContext>());
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IPixKeyRepository, PixKeyRepository>();
        services.AddScoped<ITransferRepository, TransferRepository>();
        services.AddScoped<ILedgerRepository, LedgerRepository>();
        services.AddScoped<IOutboxStore, OutboxStore>();
        services.AddSingleton<IClock, SystemClock>();
        return services;
    }
}
