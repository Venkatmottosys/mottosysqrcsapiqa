namespace ContentStorageService.Models
{
    public class LabelPrintHistoryBO
    {
        public string? LabelNameCode { get; set; }
        public string? ApplicationFunction { get; set; }
        public string? PrintRefNo { get; set; }
        public int? PrintCopyNo { get; set; }
        public DateTime? PrintedOn { get; set; }
        public string? PrintedBy { get; set; }
        public int Id { get; set; }
        public string? LabelCode { get; set; }
    }


    public class LabelScanHistoryBO
    {
        public string? LabelNameCode { get; set; }
        public string? ApplicationFunction { get; set; }
        public string? ScanRefNo { get; set; }
        public string? ScanAuthType { get; set; }
        public DateTime? ScannedOn { get; set; }
        public string? ScannedBy { get; set; }
        public int Id { get; set; }
        public string? LabelCode { get; set; }

    }
}
