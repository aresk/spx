using System;
using Microsoft.Extensions.DependencyInjection;

namespace SpreeXp.API.Utiliy
{
    public static class DI
    {
        private static IServiceProvider _provider;

        public static IServiceProvider Container
        {
            get
            {
                try
                {
                    return HttpContextProvider.Current?.RequestServices?.CreateScope().ServiceProvider ?? _provider.CreateScope().ServiceProvider;
                }
                catch
                {
                    return _provider;
                }
            }
        }

        public static void SetContainer(IServiceProvider provider)
        {
            _provider = provider;
        }

        public static IServiceScope CreateScope()
        {
            return _provider.CreateScope();
        }

    }

    public class CustomDIFactory : IServiceScopeFactory
    {
        public CustomDIFactory()
        {
        }
        public IServiceScope CreateScope()
        {
            return DI.CreateScope();
        }

    }


}
