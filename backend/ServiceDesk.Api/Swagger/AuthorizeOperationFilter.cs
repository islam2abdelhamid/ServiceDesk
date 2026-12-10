using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ServiceDesk.Api.Swagger;

/// <summary>
/// Marks endpoints that need a JWT ([Authorize] on the action or controller, and no [AllowAnonymous])
/// with the Bearer security requirement. Swagger UI then shows the lock only on those endpoints,
/// and the generated Postman collection uses bearer auth only for them.
/// </summary>
public class AuthorizeOperationFilter : IOperationFilter
{
    public const string SchemeName = "Bearer";

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var attributes = context.MethodInfo.GetCustomAttributes(true)
            .Concat(context.MethodInfo.DeclaringType?.GetCustomAttributes(true) ?? []);

        var requiresAuth = attributes.OfType<IAuthorizeData>().Any()
            && !attributes.OfType<IAllowAnonymous>().Any();

        if (!requiresAuth) return;

        operation.Responses.TryAdd("401", new OpenApiResponse { Description = "Unauthorized" });

        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = SchemeName }
            }] = []
        });
    }
}
