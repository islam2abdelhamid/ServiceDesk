using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ServiceDesk.Api.Common;
using ServiceDesk.Api.Data;
using ServiceDesk.Api.DTOs.Requests;
using ServiceDesk.Api.DTOs.Responses;
using ServiceDesk.Api.Entities;
using ServiceDesk.Api.Interfaces;

namespace ServiceDesk.Api.Services;
public class UserService(ServiceDeskDbContext dbContext, IPasswordHasher<User> passwordHasher, ITokenService tokenService, ILogger<UserService> logger) : IUserService
{
    public async Task<Result<LoginResponse>> ValidateUserLogin(LoginRequestDto loginRequest)
    {
        var user = await dbContext.Users.Include(u => u.Role)
        .ThenInclude(r => r.Permissions)
        .FirstOrDefaultAsync(u => u.Email == loginRequest.Email.Trim());

        if (user is null)
        {
            logger.LogWarning("Login failed: no user with email {Email}", LogMasking.Email(loginRequest.Email));
            return Result<LoginResponse>.Failure(ErrorCodes.InvalidCredentials);
        }

        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginRequest.Password);

        if (result == PasswordVerificationResult.Failed)
        {
            logger.LogWarning("Login failed: wrong password for user {UserId}", user.Id);
            return Result<LoginResponse>.Failure(ErrorCodes.InvalidCredentials);
        }

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = passwordHasher.HashPassword(
                user,
                loginRequest.Password
            );

            await dbContext.SaveChangesAsync();
            logger.LogInformation("Password hash upgraded for user {UserId}", user.Id);
        }

        var token = tokenService.GenerateToken(user);
        logger.LogInformation("User {UserId} logged in; token expires at {ExpiresAt}", user.Id, token.ExpiresAt);
        return Result<LoginResponse>.Success(token);

    }

    public async Task<Result<RegisterResponse>> CreateUser(RegisterUserRequestDto registerUser)
    {
        var emailExist = await dbContext.Users.AnyAsync(u => u.Email == registerUser.Email.Trim());

        if (emailExist)
        {
            logger.LogInformation("Registration rejected: email {Email} is already registered", LogMasking.Email(registerUser.Email));
            return Result<RegisterResponse>.Failure(ErrorCodes.EmailAlreadyExists);
        }

        var department = await dbContext.Departments.FindAsync(registerUser.DepartmentId);

        if (department is null)
        {
            logger.LogInformation("Registration rejected: department {DepartmentId} does not exist", registerUser.DepartmentId);
            return Result<RegisterResponse>.Failure(ErrorCodes.DepartmentNotFound);
        }

        if (!department.IsActive)
        {
            logger.LogInformation("Registration rejected: department {DepartmentId} ({DepartmentName}) is inactive", department.Id, department.Name);
            return Result<RegisterResponse>.Failure(ErrorCodes.DepartmentInactive);
        }

        var employeeRole = await dbContext.Roles
            .SingleAsync(r => r.Name == "Employee");

        var user = new User
        {
            Email = registerUser.Email.Trim(),
            FirstName = registerUser.FirstName,
            LastName = registerUser.LastName,
            DepartmentId = registerUser.DepartmentId,
            RoleId = employeeRole.Id,
        };

        user.PasswordHash = passwordHasher.HashPassword(user, registerUser.Password);

        await dbContext.Users.AddAsync(user);
        await dbContext.SaveChangesAsync();

        logger.LogInformation(
            "User {UserId} registered with role {RoleName} in department {DepartmentId}",
            user.Id, employeeRole.Name, user.DepartmentId);
        return Result<RegisterResponse>.Success(new RegisterResponse
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            CreatedAt = user.CreatedAt
        });
    }

    public async Task<Result<ProfileResponse>> GetUserProfileById(int id)
    {
        var userProfile = await dbContext.Users.AsNoTracking().Where(u => u.Id == id).Select(u => new ProfileResponse
        {
            Id = u.Id,
            Department = u.Department.Name,
            Email = u.Email,
            FirstName = u.FirstName,
            LastName = u.LastName,
            Role = u.Role.Name,
            Permissions = u.Role.Permissions.Select(p => p.Code).ToList()
        }).FirstOrDefaultAsync();

        if (userProfile == null)
        {
            // The caller had a valid token, so the user existed when it was issued (deleted since?).
            logger.LogWarning("Profile requested for user {UserId}, but no such user exists", id);
            return Result<ProfileResponse>.Failure(ErrorCodes.UserNotFound);
        }

        return Result<ProfileResponse>.Success(userProfile);
    }
}