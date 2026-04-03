namespace Manager.DataModels
{
    public record ProductIdRequest
    {
        public string ProductName { get; set; }
    }

    public record ProductIdResponse
    {
        public ProductIdData ProductIdEntry { get; set; }
    }

    public record ProductIdData
    {
        public string Product { get; set; }
        public string Id { get; set; }
    }
}
