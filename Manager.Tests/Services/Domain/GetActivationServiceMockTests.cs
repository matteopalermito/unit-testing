using Manager.DataModels;
using Manager.Services.Crud;
using Manager.Services.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Manager.Tests.Services.Domain
{
    public class GetActivationServiceMockTests : MigratedDbTests
    {
        #region Fields
        private LocalMessageMediator messageMediator;
        #endregion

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
            this.messageMediator = null;
        }
        #endregion

        #region Tests
        [Test]
        public async Task GetActivationServiceMock()
        {
            // Arrange
            //Mock ProductId
            var productIdMock = new Mock<ProductIdService>(MockBehavior.Strict, null)
            {
                CallBase = true
            };
            var expectedResponseProductId = new ServiceResponse<ProductIdResponse>
            {
                Payload = new ProductIdResponse
                {
                    ProductIdEntry = new ProductIdData() { Id = "activation_id_01"}
                }
            };
            productIdMock.Setup(x => x.Run(It.IsAny<ProductIdRequest>())).Returns(Task.FromResult(expectedResponseProductId));
            var productIdservice = productIdMock.Object;

            //Mock ActivationById
            var activationByIdMock = new Mock<ActivationByIdService>(MockBehavior.Strict, null)
            {
                CallBase = true
            };
            var expectedResponseActivationById = new ServiceResponse<ActivationByIdResponse>
            {
                Payload = new ActivationByIdResponse
                {
                    Activation = new ActivationData() { Id = "activation_id_01" }
                }
            };
            activationByIdMock.Setup(x => x.Run(It.IsAny<ActivationByIdRequest>())).Returns(Task.FromResult(expectedResponseActivationById));
            var activationByIdservice = activationByIdMock.Object;

            //Mediator
            this.messageMediator = new LocalMessageMediator(pattern => pattern switch
            {
                nameof(ProductIdService) => productIdservice,
                nameof(ActivationByIdService) => activationByIdservice,
                _ => throw new Exception($"{pattern} not found"),
            }, new NullLogger<LocalMessageMediator>());

            // Act
            var getActivation = new GetActivationService(this.messageMediator, new NullLogger<GetActivationService>());
            var response = await getActivation.Run(new GetActivationRequest
            {
                ProductName = "CapProj1"
            });

            // Assert
            Assert.That(response, Is.Not.Null);
            Assert.That(response.Error, Is.Null);

            Assert.That(response.Payload.Description, Is.EqualTo("DescriptionAddedInGetActivationDomainService"));
            Assert.That(response.Payload.Notes, Is.EqualTo("OtherStuff"));
        }
        #endregion
    }
}

