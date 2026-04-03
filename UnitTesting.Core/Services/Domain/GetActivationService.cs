using Manager.DataModels;
using Manager.Services.Crud;
using Microsoft.Extensions.Logging;

namespace Manager.Services.Domain
{
    public class GetActivationService : Service<GetActivationRequest, GetActivationResponse>
    {
        private readonly IMessageMediator messageMediator;
        private readonly ILogger<GetActivationService> logger;

        public GetActivationService(IMessageMediator messageMediator, ILogger<GetActivationService> logger)
        {
            this.messageMediator = messageMediator;
            this.logger = logger;
        }

        public async override Task<ServiceResponse<GetActivationResponse>> Run(GetActivationRequest request)
        {
            if (request.ProductName.IsNullOrEmpty())
            {
                return this.UnsuccessfulResponse(666);
            }

            //Service #1
            var productIdResponse =
                await this.messageMediator.Send<ProductIdResponse>(nameof(ProductIdService),
                    new ProductIdRequest { ProductName = request.ProductName });

            if (productIdResponse.Error.HasValue)
            {
                return this.UnsuccessfulResponse(productIdResponse.Error.Value);
            }

            if (productIdResponse.Payload?.ProductIdEntry == null)
            {
                return this.UnsuccessfulResponse(666);
            }

            //Service #2
            var activationByIdResponse =
                await this.messageMediator.Send<ActivationByIdResponse>(nameof(ActivationByIdService),
                    new ActivationByIdRequest { ActivationId = productIdResponse.Payload.ProductIdEntry.Id });

            if (activationByIdResponse.Error.HasValue)
            {
                return this.UnsuccessfulResponse(activationByIdResponse.Error.Value);
            }

            if (activationByIdResponse.Payload?.Activation == null)
            {
                return this.UnsuccessfulResponse(666);
            }

            //Other logic
            //...
            var description = "DescriptionAddedInGetActivationDomainService";
            var notes = "OtherStuff";

            //Response
            return this.SuccessfulResponse(new GetActivationResponse
            {
                Activation = activationByIdResponse.Payload.Activation,
                Description = description,
                Notes = notes
            });
        }
    }
}
