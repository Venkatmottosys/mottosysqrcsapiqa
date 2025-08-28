namespace ContentStorageService.Models
{
    public class LabelGenerateBO
    {
        public string LabelCode { get; set; } = string.Empty;
        public string RequestID { get; set; }

        public string AppCode {  get; set; }

        public string ModuleCode {  get; set; }

        public string RequestCode {  get; set; }

        public int? LebelGenerationRequestID {  get; set; }
        public List<int> ItemReferenceIDs {  get; set; }
    }
}
