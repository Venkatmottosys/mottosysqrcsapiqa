using System;
using System.IO;
using System.Threading.Tasks;
using QRCoder;

namespace ContentStorageService.Service
{
    //public class QRCodeGeneratorService : IQRCodeGeneratorService
    //{
    //    public Task<byte[]> GenerateQRCodeAsPng(string content, int width, int height)
    //    {
    //        using var qrGenerator = new QRCodeGenerator();
    //        using var qrCodeData = qrGenerator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);

    //        // Use PngByteQRCode instead of QRCode to avoid System.Drawing dependency
    //        var pngQrCode = new PngByteQRCode(qrCodeData);
            
    //        // Generate the QR code as PNG byte array
    //        // The pixelsPerModule parameter affects the size of the image
    //        int pixelsPerModule = CalculatePixelsPerModule(width, height);
    //        var qrCodeBytes = pngQrCode.GetGraphic(pixelsPerModule);
            
    //        return Task.FromResult(qrCodeBytes);
    //    }
        
    //    private int CalculatePixelsPerModule(int targetWidth, int targetHeight)
    //    {
    //        // QR codes are square with 25 modules (for standard QR)
    //        // This is a simple calculation to determine pixels per module based on target size
    //        int modules = 25; // This is approximate, might need adjustment based on QR version
    //        return Math.Max(1, Math.Min(targetWidth, targetHeight) / modules);
    //    }

    //    public async Task<string> GenerateQRCodeAsBase64(string content, int width, int height)
    //    {
    //        var imageBytes = await GenerateQRCodeAsPng(content, width, height);
    //        return $"data:image/png;base64,{Convert.ToBase64String(imageBytes)}";
    //    }
    //}
}
