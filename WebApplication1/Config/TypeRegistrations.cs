
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using SpreeXp.API.Repositories;
using SpreeXp.API.Repositories.Interfaces;

namespace SpreeXp.API.Config
{
    public static class TypeRegistrations
    {
        public static IServiceCollection AddServices(this IServiceCollection services, bool isUnitTest = false)
        {
            services.AddScoped<IPersonRepository,PersonRepository>();   

            return services;
        }

    }
}
