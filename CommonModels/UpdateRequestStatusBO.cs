namespace ContentStorageService.CommonModels
{
    public class UpdateRequestStatusBO
    {
        public int RequestId { get; set; }

        public string Status { get; set; }

        public string StatusCode { get; set; }
    }
}
