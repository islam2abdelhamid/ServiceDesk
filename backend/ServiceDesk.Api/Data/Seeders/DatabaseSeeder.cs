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
    readonly string[] adminPermissions = ["CreateTicket", "ViewTicket", "UpdateTicket", "DeleteTicket"];


    public async Task SeedAsync()
    {
        await SeedDepartments();
        await SeedRoles();
        await SeedPermissions();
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

    async Task SeedPermissions()
    {
        var adminRole = await dbContext.Roles
      .SingleAsync(r => r.Name == "Admin");

        foreach (var code in adminPermissions)
        {
            var exists = await dbContext.Permissions
                .AnyAsync(p =>
                    p.Code == code &&
                    p.RoleId == adminRole.Id
                );

            if (!exists)
            {
                dbContext.Permissions.Add(new Permission
                {
                    Code = code,
                    RoleId = adminRole.Id
                });
            }
        }

        await dbContext.SaveChangesAsync();
    }

    async Task SeedSuperAdmin()
    {

        var exists = await dbContext.Users.AnyAsync(u => u.Email == adminSettings.Value.Email);

        if (!exists)
        {
            var adminRole = await dbContext.Roles.SingleAsync(r => r.Name == "Admin");

            var department = await dbContext.Departments
                .SingleAsync(d => d.Name == "IT");

            var user = new User
            {
                Email = adminSettings.Value.Email,
                FirstName = adminSettings.Value.FirstName,
                LastName = adminSettings.Value.LastName,
                PasswordHash = "",
                Role = adminRole,
                Department = department,
            };

            user.PasswordHash = passwordHasher.HashPassword(user, adminSettings.Value.Password);

            dbContext.Users.Add(user);

            await dbContext.SaveChangesAsync();
        }
    }
}