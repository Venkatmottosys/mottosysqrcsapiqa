using System;

namespace ContentStorageService.Models
{
    public class LabelDetailsByCodeResponseBO
    {
        public string LabelType { get; set; } = string.Empty;
        public string LabelNameCode { get; set; } = string.Empty;
        public string ApplicationFunction { get; set; } = string.Empty;
        public string LabelReferenceNo { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; }
        public int LabelID { get; set; }

        public string GenerationRequestCode {  get; set; }
    }
}
