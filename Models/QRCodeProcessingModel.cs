using System.ComponentModel.DataAnnotations;

namespace ContentStorageService.Models
{
    /// <summary>
    /// Model for QR code data processing
    /// </summary>
    public class QRCodeProcessingModel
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
        /// Request Code
        /// </summary>
        [Required]
        public string RequestCode { get; set; }

        /// <summary>
        /// Request ID
        /// </summary>
        [Required]
        public string RequestID { get; set; }

        /// <summary>
        /// Alphanumeric code for manual entry
        /// </summary>
        public string AlphanumericCode { get; set; }

        /// <summary>
        /// Event related to the pack selection
        /// </summary>
        public string Event { get; set; }

        /// <summary>
        /// Activity related to the pack selection
        /// </summary>
        public string Activity { get; set; }
    }
}
