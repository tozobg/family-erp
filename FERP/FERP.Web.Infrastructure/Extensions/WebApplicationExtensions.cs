using Microsoft.AspNetCore.Builder;
using FERP.Data.Seeding.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace FERP.Web.Infrastructure.Extensions
{
    public static class WebApplicationExtensions
    {
        public static async Task<WebApplication> UseRolesSeederAsync(this WebApplication application)
        {
            using IServiceScope scope = application.Services.CreateScope();

            IIdentitySeeder identitySeeder = scope.ServiceProvider
                .GetRequiredService<IIdentitySeeder>();

            await identitySeeder.SeedRolesAsync();

            return application;
        }

        public static async Task<WebApplication> UseAdminUserSeederAsync(this WebApplication application)
        {
            using IServiceScope scope = application.Services.CreateScope();

            IIdentitySeeder identitySeeder = scope.ServiceProvider
                .GetRequiredService<IIdentitySeeder>();

            await identitySeeder.SeedAdminUserAsync();

            return application;
        }
    }
}