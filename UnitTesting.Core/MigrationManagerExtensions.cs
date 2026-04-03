using EvolveDb;
using System.Data.Common;

namespace Manager
{
    public static class MigrationManagerExtensions
    {
        public static ApplyResult Apply(this DbConnection connection, string migrationsFolder,
            string migrationExtension)
        {
            try
            {
                if (Directory.GetFiles(migrationsFolder, $"*{migrationExtension}").Length == 0)
                {
                    throw new Exception("Migration files not found");
                }

                var evolve = new Evolve(connection, Console.WriteLine)
                {
                    Locations = new[] { migrationsFolder },
                    IsEraseDisabled = true,
                    SqlMigrationSuffix = migrationExtension
                };

                evolve.Migrate();
            }
            catch (Exception ex)
            {
                return new ApplyResult { Exception = ex };
            }

            return new ApplyResult() { Success = true };
        }
    }

    public class ApplyResult
    {
        public Exception Exception { get; set; }
        public bool Success { get; set; }
    }
}
