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

        if (user is null) return Result<LoginResponse>.Failure(ErrorCodes.InvalidCredentials); ;

        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginRequest.Password);

        if (result == PasswordVerificationResult.Failed) return Result<LoginResponse>.Failure(ErrorCodes.InvalidCredentials);

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = passwordHasher.HashPassword(
                user,
                loginRequest.Password
            );

            await dbContext.SaveChangesAsync();
        }

        return Result<LoginResponse>.Success(tokenService.GenerateToken(user));

    }

    public async Task<Result<RegisterResponse>> CreateUser(RegisterUserRequestDto registerUser)
    {
        var emailExist = await dbContext.Users.AnyAsync(u => u.Email == registerUser.Email.Trim());

        if (emailExist) return Result<RegisterResponse>.Failure(ErrorCodes.EmailAlreadyExists);

        var department = await dbContext.Departments.FindAsync(registerUser.DepartmentId);

        if (department is null) return Result<RegisterResponse>.Failure(ErrorCodes.DepartmentNotFound);

        if (!department.IsActive) return Result<RegisterResponse>.Failure(ErrorCodes.DepartmentInactive);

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

        if (userProfile == null) return Result<ProfileResponse>.Failure(ErrorCodes.UserNotFound);

        return Result<ProfileResponse>.Success(userProfile);
    }
}