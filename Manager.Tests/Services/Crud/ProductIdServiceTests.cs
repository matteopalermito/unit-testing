using Manager.DataModels;
using Manager.Services.Crud;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Manager.Tests.Services.Crud
{
    [ExcludeFromCodeCoverage]
    public class ProductIdServiceTests : MigratedDbTests
    {
        #region Fields
        private ProductIdService productId;
        #endregion

        #region SetUp & TearDown
        [SetUp]
        public void Setup()
        {
            var sqlFilePath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Data", $"{this.GetType().Name}.sql");
            var sql = File.ReadAllText(sqlFilePath);

            this.DbConnection.Execute(cmd =>
            {
                cmd.CommandText = sql;
                return cmd.ExecuteNonQuery();
            });

            this.productId = new ProductIdService(this.DbConnection);
        }

        [TearDown]
        public async Task TearDown()
        {
            await this.DbConnection.ExecuteNonQueryAsync("DELETE FROM t_productId WHERE product = 'CapProjTest';");
            this.productId = null;
        }
        #endregion

        #region Tests
        [Test]
        public async Task Run_ReturnOnlyId()
        {
            var response = await this.productId.Run(new ProductIdRequest
            {
                ProductName = "CapProjTest"
            });

            Assert.That(response, Is.Not.Null);
            Assert.That(response.Error, Is.Null);
            Assert.That(response.Payload.ProductIdEntry, Is.Not.Null);
            Assert.That(response.Payload.ProductIdEntry.Id, Is.EqualTo("activation_id_test"));
        }
        #endregion
    }
}
