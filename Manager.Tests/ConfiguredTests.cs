using Microsoft.Extensions.Configuration;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Manager.Tests
{
    [ExcludeFromCodeCoverage]
    public abstract class ConfiguredTests
    {
        protected readonly IConfiguration Configuration;

        protected ConfiguredTests()
        {
            var execDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly()?.Location);
            this.Configuration = new ConfigurationBuilder()
                .AddJsonFile(Path.Combine(execDir, "appsettings-test.json"), false, true)
                .Build();
        }
    }
}
