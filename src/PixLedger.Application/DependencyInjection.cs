using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using PixLedger.Application.Services;
using PixLedger.Domain.PixKeys;

namespace PixLedger.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<AccountAppService>();
        services.AddSingleton(PixKeyNormalizerFactory.CreateDefault());
        services.AddScoped<AccountAppService>();
        services.AddScoped<PixTransferAppService>();
        return services;
    }
}
