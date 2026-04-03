namespace Manager.DataModels
{
    public class ActivationByIdRequest
    {
        public string ActivationId { get; set; }
    }

    public class ActivationByIdResponse
    {
        public ActivationData Activation { get; set; }
    }

    public class ActivationData
    {
        public string Id { get; set; }
        public string SerialNumberId { get; set; }
        public string HardwareId { get; set; }
        public bool? Enabled { get; set; }
    }
}
