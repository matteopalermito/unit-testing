using Manager;
using Manager.Services.Domain;
using System.Data.Common;
using Microsoft.Data.SqlClient;
using System.Reflection;

namespace UnitTesting
{
    public static class ServiceCollectionExtensions
    {
        private const string DatabaseTypeMsSqlServer = "ms_sql_server";

        public static IServiceCollection InitIoC(this IServiceCollection services)
        {
            // Managers
            services.AddSingleton<IMessageMediator, LocalMessageMediator>();

            services.AddSingleton<DbConnection>(serviceProvider =>
            {
                var configurationManager = serviceProvider.GetService<IConfiguration>();
                var databaseType = configurationManager?.GetString(AppConfigurationKeys.DatabaseType);
                return databaseType switch
                {
                    DatabaseTypeMsSqlServer => new SqlConnection(
                        configurationManager?.GetString(AppConfigurationKeys.DatabaseConnectionString)),
                    _ => throw new InvalidOperationException("Unsupported database type")
                };
            });

            // Registers all microservices using assembly scanner
            var microservices = Assembly.GetAssembly(typeof(GetActivationService))?
                .GetExportedTypes()
                .Where(y => y.IsClass && !y.IsAbstract && !y.IsGenericType && !y.IsNested)
                .Where(c => Array.Exists(c.GetInterfaces(), i => i == typeof(IService)))
                .ToDictionary(s => s.Name, s => s);

            if (microservices != null)
            {
                foreach (var microservice in microservices)
                {
                    services.AddTransient(microservice.Value);
                }

                // ServiceFactory
                services.AddSingleton(serviceProvider =>
                    new ServiceFactory(pattern =>
                        serviceProvider.GetService(microservices[pattern]) as IService
                        ?? throw new InvalidOperationException("Service not found")
                    )
                );
            }

            return services;
        }
    }
}
