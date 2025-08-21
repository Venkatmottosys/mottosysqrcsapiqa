namespace ContentStorageService.CommonModels
{
    public class RequestBasicInfoStatusDto
    {
        public string ModuleCode { get; set; } = string.Empty;
        public int BasicInfoId { get; set; }
        public int FormId { get; set; }
        public string ReferenceNumber { get; set; } = string.Empty;
        public string RequestCode { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
