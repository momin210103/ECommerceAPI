
using eCommerce.SharedLibrary.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderApi.Application.Interfaces;
using OrderApi.Infrastructure.Data;
using OrderApi.Infrastructure.Repositories;

namespace OrderApi.Infrastructure.DependencyInjection
{
    public static class ServiceContainer
    {
        public static IServiceCollection AddInfrastructureService(this IServiceCollection services,IConfiguration config)
        {
            // Add Database Connectivity
            // Add authentication scheme
            SharedServiceContainer.AddSharedServices<OrderDbContext>(services, config, config["MySerilog:FileName"]!);

            // Create Dependency Injection
            services.AddScoped<IOrder, OrderRepository>();
            return services;
        }
        public static IApplicationBuilder UseInfrastructurePolicy(this IApplicationBuilder app)
        {
            //app.Use(async (context, next) =>
            //{
            //    // Allow Swagger requests to pass through
            //    //if (context.Request.Path.StartsWithSegments("/swagger"))
            //    //{
            //    //    await next();
            //    //    return;
            //    //}
            //    SharedServiceContainer.UseSharedPolicies(app);

            //});
            SharedServiceContainer.UseSharedPolicies(app);
            // Register middleware such as:
            // Global Exception -> handle external errors
            // ListenTo Api Gatway only -> block all outsiders calls

            return app;
        }
    }
}
