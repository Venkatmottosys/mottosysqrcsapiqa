namespace ContentStorageService.Models
{
    public class LabelGenerationHistoryBO
    {
        public string? LabelNameCode { get; set; }
        public string? ApplicationFunction { get; set; }
        public string? GenerationRefNo { get; set; }
        public DateTime? GeneratedOn { get; set; }
        public string? GeneratedBy { get; set; }
        public int Id { get; set; }
        public string? LabelCode { get; set; }

        public int DMSID {  get; set; }

        public string? LabelJson { get; set; }
    }
}
