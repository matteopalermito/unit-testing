using Manager.DataModels;
using System.Data.Common;

namespace Manager.Services.Crud
{
    public class ProductIdService : Service<ProductIdRequest, ProductIdResponse>
    {
        private readonly DbConnection connectionManager;

        public ProductIdService(DbConnection connectionManager)
        {
            this.connectionManager = connectionManager;
        }

        public override async Task<ServiceResponse<ProductIdResponse>> Run(ProductIdRequest request)
        {
            if (string.IsNullOrEmpty(request.ProductName))
            {
                return UnsuccessfulResponse(666);
            }

            var select = new List<string>();
            var parameters = new Dictionary<string, object>(){
                {"@productName", request.ProductName}
            };

            select.AddRange(new List<string>()
            {
                "t_productId.product",
                "t_productId.id",
            });


            var query = @$"
                SELECT 
                    {string.Join(",\n", select)}
                FROM t_productId 
                WHERE t_productId.product = @productName;
            ";

            ProductIdData prodId = null;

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
                        prodId = new ProductIdData()
                        {
                            Product = reader.GetString(0),
                            Id = reader.GetString(1),
                        };
                    }
                }

                return this.SuccessfulResponse(new ProductIdResponse()
                {
                    ProductIdEntry = prodId
                });
            });
        }
    }
}
