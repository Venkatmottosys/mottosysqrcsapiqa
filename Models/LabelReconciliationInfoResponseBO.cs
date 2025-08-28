namespace ContentStorageService.Models
{
    public class LabelReconciliationInfoResponseBO
    {

        public LabelreconInfo labelDetails{ get; set; }

        public List<LabelReconciliationListResponseBO> LabelReconciliationList { get; set; }
    }

    public class LabelreconInfo
    {
        public string LabelRefNumberVersionNo { get; set; }

        public int NoOfLabelsPrinted { get; set; }

        public int NoOfLabelsAvailable { get; set; }

        public int NoOfLabelsAdded {  get; set; }
    }

    public class LabelReconciliationInfoRequestBO
    {
        public int LabelId {  get; set; }

        public string LabelSize {  get; set; }
    }
}
