using DataACessing.UserModel;
using Microsoft.AspNetCore.Identity;
 

namespace UiProject.Services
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
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if (!await roleManager.RoleExistsAsync("User"))
            {
                await roleManager.CreateAsync(new IdentityRole("User"));
            }

            if (!await roleManager.RoleExistsAsync("Reviewer"))
            {
                await roleManager.CreateAsync(new IdentityRole("Reviewer"));
            }

            if (!await roleManager.RoleExistsAsync("Operation"))
            {
                await roleManager.CreateAsync(new IdentityRole("Operation"));
            }

            if (!await roleManager.RoleExistsAsync("Operation Manager"))
            {
                await roleManager.CreateAsync(new IdentityRole("Operation Manager"));
            }

            // 2. Seed Admin User
            var adminEmail = seedAdminEmail;
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                var id = Guid.NewGuid().ToString();
                adminUser = new ApplicationUser
                {
                    Id = id,
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FirstName = "admin",
                    LastName = "admin",
                    Phone = "65656566"
                };
                var result = await userManager.CreateAsync(adminUser, "admin123456");
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            var reviewerUser = await userManager.FindByEmailAsync("reviewer@gmail.com");
            if (reviewerUser == null)
            {
                var id = Guid.NewGuid().ToString();
                reviewerUser = new ApplicationUser
                {
                    Id = id,
                    UserName = "reviewer@gmail.com",
                    Email = "reviewer@gmail.com",
                    EmailConfirmed = true,
                    FirstName = "reviewer",
                    LastName = "reviewer",
                    Phone = "123456"
                };
                var result = await userManager.CreateAsync(reviewerUser, "admin123456");
                await userManager.AddToRoleAsync(reviewerUser, "Reviewer");
            }

            var operationUser = await userManager.FindByEmailAsync("operation@gmail.com");
            if (operationUser == null)
            {
                var id = Guid.NewGuid().ToString();
                operationUser = new ApplicationUser
                {
                    Id = id,
                    UserName = "operation@gmail.com",
                    Email = "operation@gmail.com",
                    EmailConfirmed = true,
                    FirstName = "operation",
                    LastName = "operation",
                    Phone = "123456"
                };
                var result = await userManager.CreateAsync(operationUser, "admin123456");
                await userManager.AddToRoleAsync(operationUser, "Operation");
            }

            var operationManagerUser = await userManager.FindByEmailAsync("operationman@gmail.com");
            if (operationManagerUser == null)
            {
                var id = Guid.NewGuid().ToString();
                operationManagerUser = new ApplicationUser
                {
                    Id = id,
                    UserName = "operationman@gmail.com",
                    Email = "operationman@gmail.com",
                    EmailConfirmed = true,
                    FirstName = "operation manager",
                    LastName = "operation manager",
                    Phone = "123456"
                };
                var result = await userManager.CreateAsync(operationManagerUser, "admin123456");
                await userManager.AddToRoleAsync(operationManagerUser, "Operation Manager");
            }
        }
    }
}