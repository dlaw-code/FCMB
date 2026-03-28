using FCMB.Application.Interfaces;
using FCMB.Application.Services;
using FCMB.Infrastructure.Data;
using FCMB.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace FCMB.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<DapperContext>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<ITransactionService, TransactionService>();

        return services;
    }
}
