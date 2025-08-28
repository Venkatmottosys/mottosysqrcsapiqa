namespace CommonModels
{
    public class ChangeStatusInfoBO
    {
        public string FromStatus { get; set; }
        public string? FromStatusCode { get; set; }
        public dynamic ChangeHistory { get; set; }

        public ChangeStatusInfoBO() { }
    }
}
