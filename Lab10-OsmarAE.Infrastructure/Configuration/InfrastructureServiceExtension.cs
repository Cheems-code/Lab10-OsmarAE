using Lab10_OsmarAE.Domain.Interfaces;
using Lab10_OsmarAE.Infrastructure.Persistence;
using Lab10_OsmarAE.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Lab10_OsmarAE.Infrastructure.Configuration;

public static class InfrastructureServicesExtension
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<Lab10DbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            options.UseNpgsql(connectionString);
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddTransient<IUserRepository, UserRepository>();
        services.AddTransient<ITicketRepository, TicketRepository>();
        services.AddTransient<IRoleRepository, RoleRepository>();
        services.AddTransient<IResponseRepository, ResponseRepository>();

        return services;
    }
}