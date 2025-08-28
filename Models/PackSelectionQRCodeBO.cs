using System.ComponentModel.DataAnnotations;

namespace ContentStorageService.Models
{
    /// <summary>
    /// Data model for Pack Selection QR Code generation
    /// </summary>
    public class PackSelectionQRCodeBO
    {
        /// <summary>
        /// Application Code
        /// </summary>
        public string AppCode { get; set; }

        /// <summary>
        /// Module Code
        /// </summary>
        public string ModuleCode { get; set; }

        /// <summary>
        /// Request Code
        /// </summary>
        public string RequestCode { get; set; }

        /// <summary>
        /// Request ID
        /// </summary>
        public string RequestID { get; set; }

        /// <summary>
        /// Event related to the pack selection
        /// </summary>
        public string Event { get; set; }

        /// <summary>
        /// Activity related to the pack selection
        /// </summary>
        public string? Activity { get; set; }

        public List<int>? ItemReferenceIDs {  get; set; }

        
    }
}
