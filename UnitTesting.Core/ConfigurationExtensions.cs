using Microsoft.Extensions.Configuration;
using System.Diagnostics;

namespace Manager
{
    public static class ConfigurationExtension
    {
        public static string GetString(this IConfiguration configuration, string key, string defaultValue = "")
        {
            try
            {
                return configuration[key] ?? defaultValue;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                return defaultValue;
            }
        }

        public static string[] GetStringArray(this IConfiguration configuration, string key, string[] defaultValue = default)
        {
            try
            {
                var section = configuration.GetSection(key);
                return section.Get<string[]>() ?? defaultValue;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                return defaultValue;
            }
        }
    }
}
