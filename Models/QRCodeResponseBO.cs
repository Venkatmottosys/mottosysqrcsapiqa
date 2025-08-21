namespace ContentStorageService.Models
{
    /// <summary>
    /// Response model for QR Code generation
    /// </summary>
    public class QRCodeResponseBO
    {
        /// <summary>
        /// Path to the generated QR code image file
        /// </summary>
        public string FilePath { get; set; }
        
        /// <summary>
        /// Alphanumeric code that can be manually entered as an alternative to scanning the QR code
        /// </summary>
        public string AlphanumericCode { get; set; }
        
        /// <summary>
        /// URL that can be used to access the content
        /// </summary>
        public string AccessUrl { get; set; }
        
        /// <summary>
        /// Base64 encoded string representation of the QR code image
        /// </summary>
        public string QrCodeBase64 { get; set; }
    }
}
