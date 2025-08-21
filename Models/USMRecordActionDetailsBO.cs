namespace ContentStorageService.Models
{
    public class USMRecordActionDetailsBO : USMResponseBO
    {
        public string RequestCode { get; set; }

        public string ReferenceNumber { get; set; }

        public string BasicInfoID { get; set; }

        public string Status { get; set; }

        public string? WorkflowID { get; set; }

        public string? LevelID { get; set; }

        public string? WorkflowMappingID { get; set; }

        public string? FormID { get; set; }
    }
}
