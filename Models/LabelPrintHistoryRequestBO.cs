namespace ContentStorageService.Models
{
    public class LabelPrintHistoryRequestBO
    {
        public int ApplicationId { get; set; } = 0;
        public int ModuleId { get; set; } = 0;
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int PageIndex { get; set; } = 0;
        public int PageSize { get; set; } = 10;

        public string LabelCode {  get; set; }

        public int? LabelGenerationRequestID { get; set; }
    }
}
