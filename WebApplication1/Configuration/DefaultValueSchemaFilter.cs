// File: YourProject/Configuration/Swagger/DefaultValueSchemaFilter.cs
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.ComponentModel;
using System.Linq;

namespace SpreeXp.API.Configuration
{
    public class DefaultValueSchemaFilter : ISchemaFilter
    {
        public void Apply(OpenApiSchema schema, SchemaFilterContext context)
        {
            // Apply default values to properties
            foreach (var property in schema.Properties)
            {
                var defaultValue = context.Type.GetProperty(property.Key)?
                    .GetCustomAttributes(typeof(DefaultValueAttribute), false)
                    .Cast<DefaultValueAttribute>()
                    .FirstOrDefault()?.Value;

                if (defaultValue != null)
                {
                    property.Value.Default = new OpenApiString(defaultValue.ToString());
                }
            }
        }
    }

}





