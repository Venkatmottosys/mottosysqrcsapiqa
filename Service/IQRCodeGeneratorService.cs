using ContentStorageService.Models;
using System.Drawing;

namespace ContentStorageService.Service
{
    public interface IQRCodeGeneratorService
    {
        Task<byte[]> GenerateQRCodeAsPng(string content, int width, int height);
        Task<string> GenerateQRCodeAsBase64(string content, int width, int height);
        
        /// <summary>
        /// Generates a QR code for pack selection and saves it to a file
        /// </summary>
        /// <param name="input">Pack selection data to encode in the QR code</param>
        /// <returns>QR code response containing file path and alphanumeric code</returns>
        Task<QRCodeResponseBO> GeneratePackSelectionQRCode(PackSelectionQRCodeBO input);
        
        /// <summary>
        /// Gets QR code data by alphanumeric code from the database
        /// </summary>
        /// <param name="code">The alphanumeric code to look up</param>
        /// <returns>QR code data response</returns>
        Task<QRCodeDataResponseBO> GetQRDataByQRCode(string code);
    }
}
