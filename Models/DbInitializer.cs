using Microsoft.AspNetCore.Identity;

namespace OurEventSystem.Models
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleMgr = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userMgr = services.GetRequiredService<UserManager<ApplicationUser>>();

            // إنشاء الرولز المطلوبة
            string[] roles = { "Admin", "Guest", "Reception" };

            foreach (var role in roles)
            {
                if (!await roleMgr.RoleExistsAsync(role))
                    await roleMgr.CreateAsync(new IdentityRole(role));
            }

            // Admin user placeholder (credentials should be provided in appsettings or environment vars)
            string adminEmail = Environment.GetEnvironmentVariable("ADMIN_EMAIL") ?? "admin@example.com";
            string adminPassword = Environment.GetEnvironmentVariable("ADMIN_PASSWORD") ?? "Admin#12345";

            if (await userMgr.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Administrator"
                };
                await userMgr.CreateAsync(admin, adminPassword);
                await userMgr.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}
