namespace ContentStorageService.CommonModels
{
    public class BaseDropdownBO
    {
        public int? ItemID {  get; set; }

        public string? ItemCode {  get; set; }

        public string? Item {  get; set; }
    }

    public class OtherAppsBaseBO
    {
        public string ItemID { get; set; }

        public string? ItemCode { get; set; }

        public string? Item { get; set; }
    }


    public class WorkFlowBaseBO
    {
        public int ItemID { get; set; }

        public string? ItemCode { get; set; }

        public string? Item { get; set; }
    }
}
