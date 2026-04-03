using Manager.DataModels;
using System.Data.Common;

namespace Manager.Services.Crud
{
    public class ActivationByIdService : Service<ActivationByIdRequest, ActivationByIdResponse>
    {
        private readonly DbConnection connectionManager;

        public ActivationByIdService(DbConnection connectionManager)
        {
            this.connectionManager = connectionManager;
        }

        public override async Task<ServiceResponse<ActivationByIdResponse>> Run(ActivationByIdRequest request)
        {
            if (string.IsNullOrEmpty(request.ActivationId))
            {
                return UnsuccessfulResponse(666);
            }

            var select = new List<string>();
            var parameters = new Dictionary<string, object>(){
                {"@activationId", request.ActivationId}
            };

            select.AddRange(new List<string>()
            {
                "t_activation.id",
                "t_activation.serialNumberId",
                "t_activation.hardwareId",
                "t_activation.enabled",
            });


            var query = @$"
                SELECT 
                    {string.Join(",\n", select)}
                FROM t_activation 
                WHERE t_activation.id = @activationId;
            ";

            ActivationData activation = null;

            return await connectionManager.ExecuteAsync(async cmd =>
            {
                cmd.CommandText = query;
                foreach (var parameter in parameters)
                {
                    cmd.Parameters.Add(cmd.ToDbParameter(parameter.Key, parameter.Value));
                }

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        activation = new ActivationData()
                        {
                            Id = reader.GetString(0),
                            SerialNumberId = reader.GetString(1),
                            HardwareId = reader.GetString(2),
                            Enabled = reader.GetBoolean(3),
                        };
                    }
                }

                return this.SuccessfulResponse(new ActivationByIdResponse()
                {
                    Activation = activation
                });
            });
        }
    }
}
