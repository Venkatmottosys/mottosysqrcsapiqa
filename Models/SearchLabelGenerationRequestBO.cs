namespace ContentStorageService.Models
{
    public class SearchLabelGenerationRequestFilter
    {
        public string AppCode { get; set; } = "";
        public string ModuleCode { get; set; } = "";
        public int PageIndex { get; set; } = 0;
        public int PageSize { get; set; } = 10;
        public string AdvanceSearch { get; set; } = "";
    }

    public class SearchLabelGenerationRequestResult
    {
        public int ID {  get; set; }
        public string RequestCode { get; set; }
        public string GenerationRefNo { get; set; }
        public string ApplicationFunction { get; set; }
        public string LabelNameCode { get; set; }
        public string GeneratedBy { get; set; }
        public DateTime GeneratedOn { get; set; }
        public string Status { get; set; }

        public string LabelCode {  get; set; }
    }
}
