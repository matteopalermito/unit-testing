namespace Manager.DataModels
{
    public class GetActivationRequest
    {
        public string ProductName;
    }

    public class GetActivationResponse
    {
        public ActivationData Activation { get; set; }
        public string Description { get; set; }
        public string Notes {  get; set; }
    }
}
