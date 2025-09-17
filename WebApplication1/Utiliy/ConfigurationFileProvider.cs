using System;
using System.Configuration;

namespace SpreeXp.API.Utiliy

{
    public class ConfigurationFileProvider : IConfigurationProvider
    {
        public string GetSetting(string settingName, Func<ConfigurationErrorsException> exceptionGenerator)
        {
            var setting = ConfigHelper.GetAppSettings(settingName);

            if (String.IsNullOrEmpty(setting))
            {
                throw exceptionGenerator();
            }

            return setting;
        }

        public string GetConnectionString(string connectionStringName, Func<ConfigurationErrorsException> exceptionGenerator)
        {
            var connectionString = ConfigHelper.GetDbConnectionString(connectionStringName);

            if (String.IsNullOrEmpty(connectionString))
            {
                throw exceptionGenerator();
            }

            return connectionString;
        }

        public string GetConnectionStringReplica(string connectionStringName, out bool isReplicaAvailable)
        {
            string connectionString = ConfigHelper.GetDbConnectionString(connectionStringName);
            if (string.IsNullOrEmpty(connectionString))
                isReplicaAvailable = false;
            else isReplicaAvailable = true;

            return connectionString;
        }
    }
}