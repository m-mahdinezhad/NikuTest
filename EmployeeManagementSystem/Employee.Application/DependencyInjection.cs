using Employee.Application.Behaviors;
using Employee.Application.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Employee.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<ValidationFilter>();
        services.AddScoped<EmployeeService>();
        return services;
    }
}
