using Manager;
using Manager.DataModels;
using Manager.Services.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using UnitTesting.Controllers;

namespace UnitTesting.Tests.Controllers
{
    public class ActivationControllerTests
    {
        #region SetUp & TearDown
        [SetUp]
        public void Setup()
        {
            // ...
        }

        [TearDown]
        public void TearDown()
        {
            // ...
        }
        #endregion

        #region Tests
        [Test]
        public async Task ActivationController()
        {
            // Arrange
            var serviceMock = new Mock<GetActivationService>(MockBehavior.Strict, null, new NullLogger<GetActivationService>())
            {
                CallBase = true
            };
            serviceMock.Setup(x => x.Run(It.IsAny<GetActivationRequest>())).Returns(Task.FromResult(new ServiceResponse<GetActivationResponse>
            {
                Payload = new GetActivationResponse() { }
            }));
            var service = serviceMock.Object;

            var messageMediator = new LocalMessageMediator(pattern => pattern switch
            {
                nameof(GetActivationService) => service,
                _ => throw new Exception($"{pattern} not found"),
            }, new NullLogger<LocalMessageMediator>());

            // Act
            var controller = new ActivationController(messageMediator);
            var result = await controller.Run("CapProj1") as OkObjectResult;

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusCode, Is.EqualTo(StatusCodes.Status200OK));

            var response = result.Value as ServiceResponse<GetActivationResponse>;

            Assert.That(response.Error, Is.Null);
            Assert.That(response.Payload, Is.Not.Null);
        }
        #endregion
    }
}