namespace ContentStorageService.CommonModels
{
    public class RequestApprovalBO
    {
        public string Action { get; set; }
        public string Status { get; set; }
        public int BasicInfoId { get; set; }

        public string ModuleCode {  get; set; }
    }
}
