namespace ContentStorageService.CommonModels
{
    public class PrintLabelInventoryRequestBO
    {
        public string LabelSize { get; set; } = string.Empty;
        public int LabelId { get; set; }
        public int LabelsToPrint { get; set; }
        public string Remarks { get; set; } = string.Empty;
    }
}
