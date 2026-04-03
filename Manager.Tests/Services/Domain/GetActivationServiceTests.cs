using Manager.DataModels;
using Manager.Services.Crud;
using Manager.Services.Domain;
using Microsoft.Extensions.Logging.Abstractions;
using System.Reflection;

namespace Manager.Tests.Services.Domain
{
    public class GetActivationServiceTests : MigratedDbTests
    {
        #region Fields
        private GetActivationService getActivation;
        private IMessageMediator messageMediator;
        #endregion

        #region SetUp & TearDown
        [SetUp]
        public void SetUp()
        {
            var sqlFilePath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Data", $"{GetType().Name}.sql");
            var sql = File.ReadAllText(sqlFilePath);

            this.DbConnection.ExecuteNonQuery(sql);

            this.messageMediator = new LocalMessageMediator(pattern => pattern switch
            {
                nameof(ProductIdService) => new ProductIdService(DbConnection),
                nameof(ActivationByIdService) => new ActivationByIdService(DbConnection),
                _ => throw new Exception($"{pattern} not found"),
            }, new NullLogger<LocalMessageMediator>());

            this.getActivation = new GetActivationService(this.messageMediator, new NullLogger<GetActivationService>());
        }

        [TearDown]
        public async Task TearDown()
        {
            await this.DbConnection.ExecuteNonQueryAsync("DELETE FROM t_activation WHERE id = 'activation_id_01';");
            await this.DbConnection.ExecuteNonQueryAsync("DELETE FROM t_productId WHERE product = 'CapProjTest';");
            this.messageMediator = null;
            this.getActivation = null;
        }
        #endregion

        #region Tests
        [Test]
        public async Task Run()
        {
            var response = await getActivation.Run(new GetActivationRequest
            {
                ProductName = "CapProj1"
            });

            Assert.That(response, Is.Not.Null);
            Assert.That(response.Error, Is.Null);
            Assert.That(response.Payload.Activation, Is.Not.Null);
            Assert.That(response.Payload.Activation.Id, Is.EqualTo("activation_id_01"));
            Assert.That(response.Payload.Activation.SerialNumberId, Is.EqualTo("serial_number_id_01"));
            Assert.That(response.Payload.Activation.HardwareId, Is.EqualTo("hardware_id_01"));
            Assert.True(response.Payload.Activation.Enabled);

            Assert.That(response.Payload.Description, Is.EqualTo("DescriptionAddedInGetActivationDomainService"));
            Assert.That(response.Payload.Notes, Is.EqualTo("OtherStuff"));
        }
        #endregion
    }
}