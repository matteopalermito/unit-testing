using System.Data.Common;
using Microsoft.Data.SqlClient;
using System.Diagnostics.CodeAnalysis;

namespace Manager.Tests
{
    [ExcludeFromCodeCoverage]
    public abstract class MigratedDbTests : ConfiguredTests
    {
        protected DbConnection DbConnection { get; }

        protected MigratedDbTests()
        {
            this.DbConnection =
                new SqlConnection(this.Configuration.GetString(AppConfigurationKeys
                    .DatabaseConnectionString));

            this.ApplyMigrations();
        }

        private void ApplyMigrations()
        {
            var result = this.DbConnection.Apply(
                Path.Combine(
                    this.Configuration.GetStringArray(AppConfigurationKeys.DatabaseMigrationsFolder)),
                this.Configuration.GetString(AppConfigurationKeys.DatabaseMigrationsExtension)
            );

            if (result.Exception != null)
            {
                throw result.Exception;
            }
        }
    }
}
