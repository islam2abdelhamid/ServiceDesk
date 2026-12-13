using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ServiceDesk.Api.Swagger;

/// <summary>
/// Marks every non-nullable property as required, so generated clients type
/// `string Name` as `name: string` and `string? Name` as `name?: string | null`.
/// Works together with <c>SupportNonNullableReferenceTypes()</c>, which sets the nullability.
/// (Swashbuckle 6.x has no built-in "non-nullable means required" option.)
/// </summary>
public class RequireNonNullablePropertiesSchemaFilter : ISchemaFilter
{
    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        if (schema.Properties is null) return;

        foreach (var (name, property) in schema.Properties)
        {
            if (!property.Nullable)
            {
                schema.Required.Add(name);
            }
        }
    }
}
