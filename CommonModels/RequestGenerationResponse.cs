namespace ContentStorageService.CommonModels
{
    public class RequestGenerationResponse
    {
        public int BasicInfoId { get; set; }
        public string Status{ get; set; }
        public string RequestCode { get; set; } = string.Empty;

        public string StutusCode {  get; set; }
    }
}
