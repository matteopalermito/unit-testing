using Manager.DataModels;
using Manager.Services.Crud;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Manager.Tests.Services.Crud
{
    [ExcludeFromCodeCoverage]
    public class ProductIdServiceConsistencyTests : MigratedDbTests
    {
        #region Fields
        private ProductIdService productId;
        #endregion

        #region SetUp & TearDown
        [SetUp]
        public void Setup()
        {
            this.productId = new ProductIdService(this.DbConnection);
        }

        [TearDown]
        public void TearDown()
        {
            this.productId = null;
        }
        #endregion

        #region Tests
        [Test]
        public async Task Run_ReturnOnlyId()
        {
            var response = await this.productId.Run(new ProductIdRequest
            {
                ProductName = "CapProj1"
            });

            Assert.That(response, Is.Not.Null);
            Assert.That(response.Error, Is.Null);
            Assert.That(response.Payload.ProductIdEntry, Is.Not.Null);
            Assert.That(response.Payload.ProductIdEntry.Id, Is.EqualTo("activation_id_01"));
        }
        #endregion
    }
}
