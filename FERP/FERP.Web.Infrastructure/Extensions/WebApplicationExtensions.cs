using FERP.Data.Seeding;
using FERP.Data.Seeding.Contracts;
using Microsoft.AspNetCore.Builder;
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

        public static async Task<WebApplication> UseDemoDataSeederAsync(this WebApplication application)
        {
            using IServiceScope scope = application.Services.CreateScope();

            IDemoDataSeeder demoDataSeeder = scope.ServiceProvider
                .GetRequiredService<IDemoDataSeeder>();

            await demoDataSeeder.SeedCategoriesAsync();
            await demoDataSeeder.SeedTransactionsAsync();

            return application;
        }
    }
}