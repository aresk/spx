
using System;

namespace SpreeXp.API.Utiliy
{
    public interface IConfigurationProvider
    {
        string GetSetting(string settingName, Func<System.Configuration.ConfigurationErrorsException> exceptionGenerator);
        string GetConnectionString(string connectionStringName, Func<System.Configuration.ConfigurationErrorsException> exceptionGenerator);
    }
}