using System.ComponentModel.DataAnnotations;

namespace ContentStorageService.Models
{
    public class LabelReconciliationHistoryRequestBO
    {
        public int? LabelId { get; set; }
        
        [Required]
        public string LabelSize { get; set; }
    }

    public class LabelReconciliationListResponseBO
    {
        public DateTime DateTime { get; set; }
        public int OpeningBalance { get; set; }
        public int NoOfLabelsAdded { get; set; }
        public int NoOfLabelsPrinted { get; set; }
        public int ClosingBalance { get; set; }
        public string PerformedBy { get; set; }
        public string Size { get; set; }
        public string? LabelCode { get; set; }

        public int? NoOfLabelsDeducted {  get; set; }
    }

    public class LabelReconciliationHistoryListResponseBO
    {
        public List<LabelReconciliationListResponseBO> LabelReconciliationList { get; set; }
        public int TotalRecords { get; set; }
        public string? LabelSize { get; set; }
        public int? LabelId { get; set; }
    }
}
