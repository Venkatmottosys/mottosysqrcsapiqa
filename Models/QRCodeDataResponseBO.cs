using System;

namespace ContentStorageService.Models
{
    /// <summary>
    /// Response model for QR code data retrieved from database
    /// </summary>
    public class QRCodeDataResponseBO
    {
        /// <summary>
        /// Success flag indicating if the data was found
        /// </summary>
        public string ResultFlag { get; set; }

        /// <summary>
        /// The alphanumeric code that was looked up
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// The JSON data associated with the QR code
        /// </summary>
        public string JsonData { get; set; }

        public List<int>? ItemReferenceIDs { get; set; }

        /// <summary>
        /// When the QR code was created
        /// </summary>
        public DateTime CreatedDate { get; set; }
    }
}
