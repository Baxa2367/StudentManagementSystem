using Microsoft.AspNetCore.Identity;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Data
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(
            IServiceProvider serviceProvider,
            IConfiguration configuration)
        {
            using var scope = serviceProvider.CreateScope();

            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            // 1. Создаём необходимые роли.
            string[] roles = { "Admin", "Student" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var roleResult = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    if (!roleResult.Succeeded)
                    {
                        throw new Exception(
                            $"Не удалось создать роль {role}: " +
                            string.Join(", ",
                                roleResult.Errors.Select(x => x.Description))
                        );
                    }
                }
            }

            // 2. Получаем данные администратора из конфигурации.
            string? email = configuration["AdminAccount:Email"];
            string? password = configuration["AdminAccount:Password"];

            // Если секреты не настроены, роли всё равно будут созданы.
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            // 3. Проверяем, существует ли администратор.
            var admin = await userManager.FindByEmailAsync(email);

            // 4. Если пользователя нет — создаём его.
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FirstName = "System",
                    LastName = "Administrator",
                    EmailConfirmed = true
                };

                var createResult = await userManager.CreateAsync(
                    admin,
                    password);

                if (!createResult.Succeeded)
                {
                    throw new Exception(
                        "Не удалось создать администратора: " +
                        string.Join(", ",
                            createResult.Errors.Select(x => x.Description))
                    );
                }
            }

            // 5. Проверяем наличие роли Admin.
            if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                var roleResult = await userManager.AddToRoleAsync(
                    admin,
                    "Admin");

                if (!roleResult.Succeeded)
                {
                    throw new Exception(
                        "Не удалось назначить роль Admin: " +
                        string.Join(", ",
                            roleResult.Errors.Select(x => x.Description))
                    );
                }
            }
        }
    }
}