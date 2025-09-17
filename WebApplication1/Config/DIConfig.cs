using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace SpreeXp.API.Config
{
    public class DIConfig
    {
        public static void RegisterComponents(IServiceCollection services)
        {
               services.AddServices();
        }
    }
}
