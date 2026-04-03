using Manager.DataModels;
using Manager.Services.Crud;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Manager.Tests.Services.Crud
{
    [ExcludeFromCodeCoverage]
    public class ActivationByIdServiceTests : MigratedDbTests
    {
        #region Fields
        private ActivationByIdService activationById;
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

            this.activationById = new ActivationByIdService(this.DbConnection);
        }

        [TearDown]
        public async Task TearDown()
        {
            await this.DbConnection.ExecuteNonQueryAsync("DELETE FROM t_activation WHERE id = 'activation_id_01';");
            this.activationById = null;
        }
        #endregion

        #region Tests
        [Test]
        public async Task Run_ReturnOnlyId()
        {
            var response = await activationById.Run(new ActivationByIdRequest
            {
                ActivationId = "activation_id_01"
            });

            Assert.That(response, Is.Not.Null);
            Assert.That(response.Error, Is.Null);
            Assert.That(response.Payload.Activation, Is.Not.Null);
            Assert.That(response.Payload.Activation.Id, Is.EqualTo("activation_id_01"));
            Assert.That(response.Payload.Activation.SerialNumberId, Is.EqualTo("serial_number_id_01"));
            Assert.That(response.Payload.Activation.HardwareId, Is.EqualTo("hardware_id_01"));
            Assert.True(response.Payload.Activation.Enabled);
        }
        #endregion
    }
}
