using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ServiceDesk.Api.Common;
using ServiceDesk.Api.Data;
using ServiceDesk.Api.DTOs.Requests;
using ServiceDesk.Api.DTOs.Responses;
using ServiceDesk.Api.Entities;
using ServiceDesk.Api.Interfaces;

namespace ServiceDesk.Api.Services;
public class UserService(ServiceDeskDbContext dbContext, IPasswordHasher<User> passwordHasher, ITokenService tokenService) : IUserService
{
    public async Task<Result<LoginResponse>> ValidateUserLogin(LoginRequestDto loginRequest)
    {
        var user = await dbContext.Users.Include(u => u.Role)
        .ThenInclude(r => r.Permissions)
        .FirstOrDefaultAsync(u => u.Email == loginRequest.Email.Trim());

        if (user is null) return Result<LoginResponse>.Failure("INVALID_CREDENTIALS"); ;

        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginRequest.Password);

        if (result == PasswordVerificationResult.Failed) return Result<LoginResponse>.Failure("INVALID_CREDENTIALS");

        var tokenResult = tokenService.GenerateToken(user);
        return Result<LoginResponse>.Success(new LoginResponse
        {
            AccessToken = tokenResult.AccessToken,
            ExpiresAt = tokenResult.ExpiresAt
        });

    }

    public async Task<Result<RegisterResponse>> CreateUser(RegisterUserRequestDto registerUser)
    {
        var emailExist = await dbContext.Users.AnyAsync(u => u.Email == registerUser.Email);

        if (emailExist) return Result<RegisterResponse>.Failure("EMAIL_ALREADY_EXISTS");

        var departmentExists = await dbContext.Departments.FindAsync(registerUser.DepartmentId);

        if (departmentExists is null) return Result<RegisterResponse>.Failure("DEPARTMENT_NOT_FOUND");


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

        return Result<RegisterResponse>.Success(new RegisterResponse
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            CreatedAt = user.CreatedAt
        });
    }

}