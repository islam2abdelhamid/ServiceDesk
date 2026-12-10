using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ServiceDesk.Api.Data;
using ServiceDesk.Api.DTOs.Requests;
using ServiceDesk.Api.DTOs.Responses;
using ServiceDesk.Api.Entities;
using ServiceDesk.Api.Interfaces;

namespace ServiceDesk.Api.Services;
public class UserService(ServiceDeskDbContext dbContext, IPasswordHasher<User> passwordHasher, ITokenService tokenService) : IUserService
{
    public async Task<LoginResponse> ValidateUserLogin(LoginRequestDto loginRequest)
    {
        var user = await dbContext.Users.Include(u => u.Role)
        .ThenInclude(r => r.Permissions)
        .FirstOrDefaultAsync(u => u.Email == loginRequest.Email.Trim());

        if (user is null) return null!;

        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginRequest.Password);

        if (result == PasswordVerificationResult.Failed) return null!;

        return tokenService.GenerateToken(user);

    }

    public async Task<RegisterResponse> CreateUser(RegisterUserRequestDto registerUser)
    {
        var emailExist = await dbContext.Users.AnyAsync(u => u.Email == registerUser.Email);

        if (emailExist) return null!;

        var departmentExists = await dbContext.Departments.FindAsync(registerUser.DepartmentId);

        if (departmentExists is null)
        {

        }

        var employeeRole = await dbContext.Roles
            .SingleAsync(r => r.Name == "Employee");


        var user = new User
        {
            Email = registerUser.Email,
            FirstName = registerUser.FirstName,
            LastName = registerUser.LastName,
            DepartmentId = registerUser.DepartmentId,
            RoleId = employeeRole.Id,
        };

        var hashedPassword = passwordHasher.HashPassword(user, registerUser.Password);

        user.PasswordHash = hashedPassword;

        await dbContext.Users.AddAsync(user);
        await dbContext.SaveChangesAsync();

        return new RegisterResponse
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            CreatedAt = user.CreatedAt
        };
    }

}