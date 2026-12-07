using FERP.Core.DTOs.Input;
using FERP.Core.DTOs.Output;
using FERP.Core.Interfaces;
using FERP.Data.Seeding.Contracts;
using FERP.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace FERP.Data.Seeding
{
    public class IdentitySeeder : IIdentitySeeder
    {
        private readonly RoleManager<IdentityRole<Guid>> roleManager;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IConfiguration configuration;

        private readonly IFamilyService familyService;

        public IdentitySeeder(
            RoleManager<IdentityRole<Guid>> roleManager,
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration,
            IFamilyService familyService)
        {
            this.roleManager = roleManager;
            this.userManager = userManager;
            this.configuration = configuration;
            this.familyService = familyService;
        }

        public async Task SeedRolesAsync()
        {
            string[] roles = { "User", "Administrator" };

            foreach (string role in roles)
            {
                bool roleExists = await roleManager.RoleExistsAsync(role);

                if (!roleExists)
                {
                    IdentityRole<Guid> newRole = new IdentityRole<Guid>(role);

                    IdentityResult result = await roleManager.CreateAsync(newRole);

                    if (!result.Succeeded)
                    {
                        string errors = string.Join(", ", result.Errors.Select(e => e.Description));
                        throw new InvalidOperationException(
                            $"Failed to create role '{role}'. Errors: {errors}");
                    }
                }
            }
        }

        public async Task SeedAdminUserAsync()
        {
            string adminEmail = configuration["UserSeed:AdminAccount:Email"]
                ?? throw new InvalidOperationException("Admin email is not configured.");

            string adminPassword = configuration["UserSeed:AdminAccount:Password"]
                ?? throw new InvalidOperationException("Admin password is not configured.");

            ApplicationUser? adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                IdentityResult result = await userManager.CreateAsync(adminUser, adminPassword);

                if (!result.Succeeded)
                {
                    string errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to create admin user. Errors: {errors}");
                }
            }

            bool isUser = await userManager.IsInRoleAsync(adminUser, "User");

            if (!isUser)
            {
                IdentityResult result = await userManager.AddToRoleAsync(adminUser, "User");

                if (!result.Succeeded)
                {
                    string errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to assign User role. Errors: {errors}");
                }
            }

            bool isInRole = await userManager.IsInRoleAsync(adminUser, "Administrator");

            if (!isInRole)
            {
                IdentityResult result = await userManager.AddToRoleAsync(adminUser, "Administrator");

                if (!result.Succeeded)
                {
                    string errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to assign Administrator role. Errors: {errors}");
                }
            }

            IEnumerable<FamilyListItemDto> families = await familyService.GetUserFamiliesAsync(adminUser.Id);

            if (!families.Any())
            {
                CreateFamilyDto familyDto = new()
                {
                    Name = "FERP Family",
                    Description = "Initial family created during application setup."
                };

                await familyService.CreateFamilyAsync(adminUser.Id, familyDto);
            }
        }
    }
}