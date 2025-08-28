namespace ContentStorageService.CommonModels
{
    public class AddLabelInventoryRequestBO
    {
        public string Application { get; set; } = string.Empty;
        public string Module { get; set; } = string.Empty;
        public string LabelSize { get; set; } = string.Empty;
        public int NoOfLabels { get; set; }
        public string Remarks { get; set; } = string.Empty;
        public string? BatchNumber { get; set; }

        public string? ReferenceCode {  get; set; }

        public string? ReferenceID {  get; set; }

        public string Type {  get; set; }
    }
}
