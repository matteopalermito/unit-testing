using Manager;
using Manager.DataModels;
using Manager.Services.Domain;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace UnitTesting.Controllers
{
    [ApiController]
    public class ActivationController : ControllerBase
    {
        private readonly IMessageMediator messageMediator;

        public ActivationController(IMessageMediator messageMediator)
        {
            this.messageMediator = messageMediator;
        }

        [HttpGet]
        [Route("api/v1/myroute")]
        [Produces(MediaTypeNames.Application.Json)]
        public async Task<IActionResult> Run(string prodName)
        {
            //...
            return this.Ok(await this.messageMediator.Send<GetActivationResponse>(nameof(GetActivationService),
                new GetActivationRequest { ProductName = prodName }));
        }
    }
}
