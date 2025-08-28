namespace ContentStorageService.Models
{
    public class SearchLabelInventoryFilter
    {
        public string BatchNumber { get; set; } = "";
        public string LabelMaterial { get; set; } = "";
        public int PageIndex { get; set; } = 0;
        public int PageSize { get; set; } = 10;
        public string AdvanceSearch { get; set; } = "";
    }

    public class SearchLabelInventoryResult
    {
        public string BatchNumber { get; set; }
        public string LabelMaterial { get; set; }
        public int TotalQuantity { get; set; }
        public int AvailableQuantity { get; set; }
        public DateTime InvDate { get; set; }
        public string ReferenceNumber { get; set; }
    }
}
