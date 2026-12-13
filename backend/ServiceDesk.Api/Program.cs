using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ServiceDesk.Api.Common;
using ServiceDesk.Api.Configurations;
using ServiceDesk.Api.Data;
using ServiceDesk.Api.Data.Seeders;
using ServiceDesk.Api.Entities;
using ServiceDesk.Api.Interfaces;
using ServiceDesk.Api.Services;
using ServiceDesk.Api.Swagger;

var builder = WebApplication.CreateBuilder(args);

// Machine-specific overrides (e.g. the local connection string). Gitignored and never copied into Docker images.
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);
}

// Add services to the container.

builder.Services.AddDbContext<ServiceDeskDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers()
    // Enums travel as names ("Open"), not numbers, in requests, responses and Swagger.
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));

// Errors: every error response (unhandled exceptions, Problem(...), 4xx from the framework) is
// problem+json and carries a traceId that matches the server logs.
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
        context.ProblemDetails.Extensions["traceId"] =
            System.Diagnostics.Activity.Current?.Id ?? context.HttpContext.TraceIdentifier;
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition(AuthorizeOperationFilter.SchemeName, new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "JWT from POST /api/Auth/login"
    });
    options.OperationFilter<AuthorizeOperationFilter>();
});
builder.Services.AddHttpContextAccessor();

// Add scoped services
builder.Services.AddScoped<DatabaseSeeder>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.AddScoped<ITicketService, TicketService>();

// Add configs
builder.Services.AddOptions<AdminSettings>()
    .Bind(builder.Configuration.GetSection("AdminSettings"))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<JwtSettings>()
    .Bind(builder.Configuration.GetSection("JwtSettings"))
    .ValidateDataAnnotations()
    .ValidateOnStart();


var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();

builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme
).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = jwtSettings!.Issuer,
        ValidAudience = jwtSettings.Audience,

        IssuerSigningKey = new SymmetricSecurityKey(
            Convert.FromBase64String(jwtSettings.Key)
        )
    };
});


builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(PermissionCodes.CreateTicket, policy =>
    {
        policy.RequireAuthenticatedUser();

        policy.RequireClaim("permission", PermissionCodes.CreateTicket);
    });

    options.AddPolicy(PermissionCodes.ViewTicket, policy =>
    {
        policy.RequireAuthenticatedUser();

        policy.RequireClaim(
            "permission",
            PermissionCodes.ViewTicket
        );
    });

    options.AddPolicy(PermissionCodes.ListTickets, policy =>
   {
       policy.RequireAuthenticatedUser();

       policy.RequireClaim(
           "permission",
           PermissionCodes.ListTickets
       );
   });
});


var app = builder.Build();

// Configure the HTTP request pipeline.

// First, so it catches exceptions from everything registered after it.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    using var scope = app.Services.CreateScope();

    var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();

    await seeder.SeedAsync();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
