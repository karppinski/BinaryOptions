using Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Routing;

namespace Infrastructure.DI
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                     options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            services.AddIdentityApiEndpoints<IdentityUser>()
                    .AddEntityFrameworkStores<ApplicationDbContext>();


            return services;
        }

        public static IEndpointRouteBuilder AddIdentityEndpoints(this IEndpointRouteBuilder builder)
        {
            builder.MapIdentityApi<IdentityUser>();

            return builder;
        }


    }
}
