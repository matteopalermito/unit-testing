using Microsoft.Extensions.Logging;
using System.Diagnostics.CodeAnalysis;

namespace Manager
{
    public class LocalMessageMediator : IMessageMediator
    {
        private readonly ServiceFactory serviceFactory;
        private readonly ILogger<IMessageMediator> logger;

        public LocalMessageMediator(ServiceFactory serviceFactory, ILogger<LocalMessageMediator> logger)
        {
            this.serviceFactory = serviceFactory;
            this.logger = logger;
        }

        public async Task<ServiceResponse<TPayload>> Send<TPayload>(string pattern, object message)
        {
            try
            {
                var service = this.serviceFactory(pattern);
                if (service == null)
                {
                    throw new ServiceNotFoundException(pattern);
                }

                var response = await service.Run(message);
                return new ServiceResponse<TPayload> { Error = response.Error, Payload = (TPayload?)response.Payload };
            }
            catch (ServiceNotFoundException ex)
            {
                this.logger.LogError(ex, "{Code} - {Message}", 666, ex.Message);
                return new ServiceResponse<TPayload> { Error = 666 };
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "{Code} - {Message}", 666, ex.Message);
                return new ServiceResponse<TPayload> { Error = 666 };
            }
        }
    }

    [ExcludeFromCodeCoverage]
    public class ServiceNotFoundException : Exception
    {
        private readonly string? pattern;

        public ServiceNotFoundException(string pattern)
        {
            this.pattern = pattern;
        }

        public ServiceNotFoundException()
        {
        }

        public ServiceNotFoundException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        public override string Message => $"Service \"{this.pattern}\" not found";
    }
}
