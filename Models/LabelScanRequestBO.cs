using System.ComponentModel.DataAnnotations;

namespace ContentStorageService.Models
{
    /// <summary>
    /// Data model for capturing QR code label scan events
    /// </summary>
    public class LabelScanRequestBO
    {
        /// <summary>
        /// Application Code
        /// </summary>
        [Required]
        public string AppCode { get; set; }

        /// <summary>
        /// Module Code
        /// </summary>
        [Required]
        public string ModuleCode { get; set; }

        /// <summary>
        /// Request Reference ID
        /// </summary>
        [Required]
        public string RequestReferenceID { get; set; }

        /// <summary>
        /// Item Reference ID
        /// </summary>
        [Required]
        public string ItemReferenceID { get; set; }

        public int GenerationDetailId {  get; set; }

        public string Event { get; set; }

        public string? Remarks {  get; set; }
        
        public string? AlphanumericCode { get; set; }

        public string? ScanType { get; set; } = "QR";
    }
}
