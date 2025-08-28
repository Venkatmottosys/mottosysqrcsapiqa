namespace ContentStorageService.CommonModels
{
    public class RequestApprovalBO
    {
        public string Action { get; set; }
        public string Status { get; set; }
        public int BasicInfoId { get; set; }
        public string StatusCode {  get; set; }
        public string ModuleCode {  get; set; }

        public int RequestId {  get; set; }
    }
}
