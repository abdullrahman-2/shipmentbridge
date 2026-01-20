using DataACessing.UserModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection; // Needed for getting services from scope
using System;
using System.Threading.Tasks;

namespace WebAPI.Services
{
    public class ContextConfig
    {
        protected static readonly string seedAdminEmail = "admin@gmail.com";
        protected static readonly string seedAdminPassword = "admin123";
        // This method will be called during startup
        public static async Task SeedDataAsync(
            IServiceProvider serviceProvider) // Pass IServiceProvider to get services
        {
            // Create a scope to get services, as SeedDataAsync might be called outside of a request scope
            using (var scope = serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ShippingContext>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

                // Call the actual seeding logic
                await SeedUserAsync(userManager, roleManager); // Await the seeding
            }
        }

        private static async Task SeedUserAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // 1. Seed Roles
            // Await the CreateAsync calls for roles
            if (!await roleManager.RoleExistsAsync("admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("admin"));
            }

            if (!await roleManager.RoleExistsAsync("User"))
            {
                await roleManager.CreateAsync(new IdentityRole("User"));
            }

            // 2. Seed Admin User
            var adminUser = await userManager.FindByEmailAsync(seedAdminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    Id = Guid.NewGuid().ToString(),
                    Email = seedAdminEmail,
                    UserName = seedAdminEmail,
                    EmailConfirmed = true,
                };

                // Only create the user if they don't exist
                var createResult = await userManager.CreateAsync(adminUser, seedAdminPassword); // Use the defined password
                if (createResult.Succeeded)
                {
                    // Only add to role if user creation was successful
                    await userManager.AddToRoleAsync(adminUser, "admin");
                }
                else
                {
                    // Log errors if user creation fails (e.g., password policy not met)
                    Console.WriteLine($"Error creating admin user: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
                }
            }
            else
            {
                // If user already exists, ensure they are in the 'admin' role
                if (!await userManager.IsInRoleAsync(adminUser, "admin"))
                {
                    await userManager.AddToRoleAsync(adminUser, "admin");
                }
            }
        }
    }
}