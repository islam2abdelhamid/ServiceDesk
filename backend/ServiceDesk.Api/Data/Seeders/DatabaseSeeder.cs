using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ServiceDesk.Api.Configurations;
using ServiceDesk.Api.Entities;

namespace ServiceDesk.Api.Data.Seeders;

public class DatabaseSeeder(ServiceDeskDbContext dbContext, IOptions<AdminSettings> adminSettings, IPasswordHasher<User> passwordHasher)
{

    readonly string[] departments = ["IT", "Human Resources", "Finance", "Operations"];
    readonly string[] roles = ["Admin", "Manager", "Agent", "Employee"];

    public async Task SeedAsync()
    {
        await SeedDepartments();
        await SeedRoles();
        await SeedSuperAdmin();
    }

    async Task SeedDepartments()
    {
        foreach (var name in departments)
        {
            var exists = await dbContext.Departments.AnyAsync(d => d.Name == name);

            if (!exists)
            {
                dbContext.Departments.Add(new Department { Name = name, IsActive = true });
            }
        }

        await dbContext.SaveChangesAsync();
    }

    async Task SeedRoles()
    {
        foreach (var name in roles)
        {
            var exists = await dbContext.Roles.AnyAsync(r => r.Name == name);

            if (!exists)
            {
                dbContext.Roles.Add(new Role { Name = name });
            }
        }

        await dbContext.SaveChangesAsync();
    }

    async Task SeedSuperAdmin()
    {

        var exists = await dbContext.Users.AnyAsync(u => u.Email == adminSettings.Value.Email);

        if (!exists)
        {
            var user = new User
            {
                Email = adminSettings.Value.Email,
                FirstName = adminSettings.Value.FirstName,
                LastName = adminSettings.Value.LastName,
                PasswordHash = "",
                RoleId = 1,
                DepartmentId = 1,
            };

            user.PasswordHash = passwordHasher.HashPassword(user, adminSettings.Value.Password);

            dbContext.Users.Add(user);

            await dbContext.SaveChangesAsync();
        }
    }
}