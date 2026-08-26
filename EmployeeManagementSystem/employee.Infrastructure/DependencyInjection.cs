using Employee.Application.Interfaces;
using Employee.Infrastructure.Repositories;
using Employee.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Employee.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
            ?? configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<EmployeeDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IEmployeeRepository, EmployeeRepository>();

        var identityGrpcAddress = Environment.GetEnvironmentVariable("IDENTITY_GRPC_ADDRESS") ?? "http://localhost:5001";
        services.AddGrpcClient<Identity.API.IdentityGrpc.IdentityGrpcClient>(options =>
        {
            options.Address = new Uri(identityGrpcAddress);
        });
        services.AddScoped<IIdentityGrpcService, IdentityGrpcClientAdapter>();

        var notificationGrpcAddress = Environment.GetEnvironmentVariable("NOTIFICATION_GRPC_ADDRESS") ?? "http://localhost:5003";
        services.AddGrpcClient<Notification.API.NotificationGrpc.NotificationGrpcClient>(options =>
        {
            options.Address = new Uri(notificationGrpcAddress);
        });
        services.AddScoped<INotificationGrpcService, NotificationGrpcClientAdapter>();

        return services;
    }
}
