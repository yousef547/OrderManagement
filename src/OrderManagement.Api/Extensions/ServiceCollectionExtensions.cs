using OrderManagement.Application;
using OrderManagement.Infrastructure;

namespace OrderManagement.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public const string DefaultCorsPolicyName = "Default";

    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(environment);

        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerDocumentation();
        services.AddProblemDetails();
        services.AddCors(options =>
        {
            options.AddPolicy(DefaultCorsPolicyName, policy =>
            {
                policy.AllowAnyOrigin()
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });
        services.AddInfrastructure(configuration.GetConnectionString("DefaultConnection"));
        services.AddApplication();
        services.AddInfrastructure(configuration.GetConnectionString("DefaultConnection") ?? string.Empty, environment.IsDevelopment());
        services.AddInfrastructure(
    configuration.GetConnectionString("DefaultConnection")!,
    environment.IsDevelopment());
        services.AddApplication();
        return services;
    }
}
