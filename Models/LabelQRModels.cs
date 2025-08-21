using ContentStorageService.CommonModels;
using System.Collections.Generic;

namespace ContentStorageService.Models
{
    /// <summary>
    /// Response model for label information retrieved via QR code
    /// </summary>
    public class LabelQRResponseBO
    {
        /// <summary>
        /// Constructor with default values
        /// </summary>
        public LabelQRResponseBO()
        {
            Success = ReturnCodeConstants.Success;
            Message = string.Empty;
            LabelCode = string.Empty;
            TargetReferenceId = string.Empty;
            ItemReferenceId = string.Empty;
            LabelValues = new Dictionary<string, string>();
        }
        
        /// <summary>
        /// Success flag indicating if data was found
        /// </summary>
        public string Success { get; set; }

        /// <summary>
        /// Error or success message
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Label code that was looked up
        /// </summary>
        public string LabelCode { get; set; }

        /// <summary>
        /// Target reference ID
        /// </summary>
        public string TargetReferenceId { get; set; }

        /// <summary>
        /// Item reference ID
        /// </summary>
        public string ItemReferenceId { get; set; }

        public int LabelGenerationDetailId { get; set; }

        /// <summary>
        /// Dynamic values retrieved from the database
        /// Key: PropertyName/PlaceHolder, Value: The actual data value
        /// </summary>
        public Dictionary<string, string> LabelValues { get; set; }
        
        /// <summary>
        /// Check if this response has any dynamic values
        /// </summary>
        public bool HasDynamicValues => LabelValues != null && LabelValues.Count > 0;
        
        /// <summary>
        /// Check if this is a successful response
        /// </summary>
        public bool IsSuccessful => Success == ReturnCodeConstants.Success;
    }
}
