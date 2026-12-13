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

    // Use C# nullability in the schema: `string` → required and non-null, `string?` → nullable.
    // Keeps the generated frontend types (frontend/src/lib/api/schema.d.ts) accurate.
    options.SupportNonNullableReferenceTypes();
    options.SchemaFilter<RequireNonNullablePropertiesSchemaFilter>();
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

    foreach (var item in PermissionCodes.GetAll())
    {
        options.AddPolicy(item, policy =>
        {
            policy.RequireAuthenticatedUser();
            policy.RequireClaim("permission", item);
        });
    }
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

// Not in Development: the frontend server calls this API over plain HTTP (http://localhost:5036,
// or http://api:8080 in Docker). Redirecting it to https://localhost:7023 makes Node reject the
// self-signed dev certificate, so every frontend call fails.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
