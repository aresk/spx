    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Configuration;
    using System;

    namespace SpreeXp.API.Utiliy
{
        public static class ConfigHelper
        {
            public static void SetConfiguration(IConfiguration configuration)
            {
                _configuration = configuration;
            }

            private static IConfiguration _configuration;
            public static string GetAppSettings(string name)
            {
                if (string.IsNullOrEmpty(name))
                {
                    throw new ArgumentException($"name parameter cannot be empty");
                }

                return _configuration.GetValue<string>(name);
        
            }

            public static string GetDbConnectionString(string name)
            {
                if (string.IsNullOrEmpty(name))
                {
                    throw new ArgumentException($"name parameter cannot be empty");
                }

                var currentConfiguration = DI.Container?.GetService<IConfiguration>();
                if (currentConfiguration == null)
                {
                    return _configuration.GetConnectionString(name);
                }
                return currentConfiguration.GetConnectionString(name);

            }

            private static string newRelicAppName;

            public static string NewRelicAppName
            {
                get
                {
                    if (newRelicAppName == null)
                    {
                        newRelicAppName = GetAppSettings("NewRelic.AppName");
                    }

                    return newRelicAppName;
                }
            }

        }
    }
