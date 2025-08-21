using ContentStorageService.CommonModels;
using ContentStorageService.CommonModels.URLs;
using ContentStorageService.DbContext;
using ContentStorageService.DBModels;
using ContentStorageService.Models;
using ContentStorageService.Service;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Identity.Client;
using QRCoder;
using System;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ContentStorageService.Repository
{
    public class QRCodeGeneratorRepository : IQRCodeGeneratorService
    {
        private readonly ILogger<QRCodeGeneratorRepository> _logger;
        private readonly IConfiguration _configuration;
        private readonly string _qrCodeStoragePath;
        private readonly AppDBContext _dbContext;

        public QRCodeGeneratorRepository(
            ILogger<QRCodeGeneratorRepository> logger,
            IConfiguration configuration,
            AppDBContext dbContext)
        {
            _logger = logger;
            _configuration = configuration;
            _dbContext = dbContext;

            // Get QR code storage path from configuration or use default
            _qrCodeStoragePath = _configuration["QRCode:StoragePath"] ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "QRCodes");

            // Ensure the storage directory exists
            if (!Directory.Exists(_qrCodeStoragePath))
            {
                Directory.CreateDirectory(_qrCodeStoragePath);
            }
        }
        public Task<byte[]> GenerateQRCodeAsPng(string content, int width, int height)
        {
            //using var qrGenerator = new QRCodeGenerator();
            //using var qrCodeData = qrGenerator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);

            ////Use PngByteQRCode instead of QRCode to avoid System.Drawing dependency
            //var pngQrCode = new PngByteQRCode(qrCodeData);

            //string uniqueCode = GenerateUniqueCode(10);

            //var mapping = new QRCodeMapping
            //{
            //    Code = uniqueCode,
            //    JsonData = content
            //};

            //_dbContext.QRCodeMappings.Add(mapping);
            //_dbContext.SaveChangesAsync();

            //int pixelsPerModule = Math.Max(10, Math.Min(width, height) / qrCodeData.ModuleMatrix.Count);

            //// Generate with dark color = black, light color = white
            //var qrCodeBytes = pngQrCode.GetGraphic(
            //    pixelsPerModule,
            //    new byte[] { 0, 0, 0 }, // black
            //    new byte[] { 255, 255, 255 } // white
            //);

            //return Task.FromResult(qrCodeBytes);

            //Build the URL with query parameter
            var url = string.Format("{0}{1}",AppSettingKeys.BaseUrl, "DataSource/GetLabelInfoByLabelQRCode");
            var finalUrl = $"{url}?labelQRCode={Uri.EscapeDataString(content)}";

            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(finalUrl, QRCodeGenerator.ECCLevel.Q);

            var pngQrCode = new PngByteQRCode(qrCodeData);

            // ✅ Use fixed high pixels per module for sharpness
            // 20 is a good balance; you can tune between 10–30
            int pixelsPerModule = 20;

            // Generate QR code with black foreground & white background
            var qrCodeBytes = pngQrCode.GetGraphic(
                pixelsPerModule,
                new byte[] { 0, 0, 0 },       // Black
                new byte[] { 255, 255, 255 }  // White
            );

            return Task.FromResult(qrCodeBytes);
        }

        private int CalculatePixelsPerModule(int targetWidth, int targetHeight)
        {
            // QR codes are square with 25 modules (for standard QR)
            // This is a simple calculation to determine pixels per module based on target size
            int modules = 25; // This is approximate, might need adjustment based on QR version
            return Math.Max(1, Math.Min(targetWidth, targetHeight) / modules);
        }

        public async Task<string> GenerateQRCodeAsBase64(string content, int width, int height)
        {
            var imageBytes = await GenerateQRCodeAsPng(content, width, height);
            return $"data:image/png;base64,{Convert.ToBase64String(imageBytes)}";
        }

        /// <summary>
        /// Generates a QR code for pack selection and saves it to a network path
        /// </summary>
        /// <param name="input">Pack selection data to encode in the QR code</param>
        /// <returns>QR code response containing file path and alphanumeric code</returns>
        public async Task<QRCodeResponseBO> GeneratePackSelectionQRCode(PackSelectionQRCodeBO input)
        {
            try
            {
                _logger.LogInformation("Generating pack selection QR code for Request ID: {RequestID}", input.RequestID);

                // Generate alphanumeric code for manual entry as fallback
                string alphanumericCode = await GenerateAlphanumericCode(input);
                _logger.LogInformation("Generated alphanumeric code: {AlphanumericCode} for Request ID: {RequestID}", alphanumericCode, input.RequestID);

                // Create a URL-friendly data string instead of using full JSON for better QR code readability
                // Format: app={AppCode}&mod={ModuleCode}&req={RequestCode}&id={RequestID}&evt={Event}&act={Activity}
                var urlBuilder = new StringBuilder();
                //urlBuilder.Append($"appCode={input.AppCode}&moduleCode={input.ModuleCode}&requestCode={input.RequestCode}&requestID={input.RequestID}&qrCode={alphanumericCode}");

                var dataDict = new Dictionary<string, string>
                {
                    { "appCode", input.AppCode },
                    { "moduleCode", input.ModuleCode },
                    { "requestCode", input.RequestCode },
                    { "requestID", input.RequestID },
                    { "qrCode", alphanumericCode }
                };

                // Add optional fields if present
                if (!string.IsNullOrEmpty(input.Event))
                {
                    dataDict.Add("event", input.Event);
                }

                if (!string.IsNullOrEmpty(input.Activity))
                {
                    dataDict.Add("activity", input.Activity);
                }

                // Use provided JSON data if available, otherwise use the default serialized dictionary
                string qrContent = System.Text.Json.JsonSerializer.Serialize(dataDict);

                urlBuilder.Append(qrContent);

                var url = string.Format("{0}{1}", AppSettingKeys.BaseUrl, "QRCode/GetQRDataByQRCode");
                var finalUrl = $"{url}?code={Uri.EscapeDataString(alphanumericCode)}";

                // For better readability, use a higher-quality QR code with error correction level Q (25%)
                int qrWidth = 400; // Large size for better clarity
                int qrHeight = 400;

                using var qrGenerator = new QRCodeGenerator();
                using var qrCodeData = qrGenerator.CreateQrCode(finalUrl, QRCodeGenerator.ECCLevel.Q);
                var pngQrCode = new PngByteQRCode(qrCodeData);

                // Use higher pixels per module for better clarity
                byte[] qrCodeBytes = pngQrCode.GetGraphic(20); // 20 pixels per module for high quality

                // Create a unique filename based on the request info with sanitized values
                string sanitizedAppCode = SanitizeFileNamePart(input.AppCode);
                string sanitizedModuleCode = SanitizeFileNamePart(input.ModuleCode);
                string sanitizedRequestID = SanitizeFileNamePart(input.RequestID.ToString());
                string fileName = $"PackQR_{sanitizedAppCode}_{sanitizedModuleCode}_{sanitizedRequestID}_{DateTime.UtcNow:yyyyMMddHHmmss}.png";

                // Define network path for storing QR codes
                string networkPath = @"\\192.168.1.8\slslUserFiles\Documents\QRCS";
                string filePath = string.Empty;

                try
                {
                    // Ensure the directory exists on the network location
                    if (!Directory.Exists(networkPath))
                    {
                        _logger.LogInformation("Network directory does not exist. Attempting to create: {NetworkPath}", networkPath);
                        Directory.CreateDirectory(networkPath);
                    }

                    filePath = Path.Combine(networkPath, fileName);
                    _logger.LogInformation("Saving QR code to network path: {FilePath}", filePath);

                    // Save the QR code to the network path
                    await File.WriteAllBytesAsync(filePath, qrCodeBytes);

                    _logger.LogInformation("Successfully generated and saved pack selection QR code to network location: {FilePath}", filePath);
                }
                catch (UnauthorizedAccessException uaEx)
                {
                    _logger.LogError(uaEx, "Access denied to network path: {NetworkPath}. Using local storage instead.", networkPath);

                    // Fall back to local storage path
                    filePath = Path.Combine(_qrCodeStoragePath, fileName);
                    await File.WriteAllBytesAsync(filePath, qrCodeBytes);

                    _logger.LogInformation("Successfully saved pack selection QR code to local storage: {FilePath}", filePath);
                }
                catch (IOException ioEx)
                {
                    _logger.LogError(ioEx, "Network path access error: {NetworkPath}. Using local storage instead.", networkPath);

                    // Fall back to local storage path
                    filePath = Path.Combine(_qrCodeStoragePath, fileName);
                    await File.WriteAllBytesAsync(filePath, qrCodeBytes);

                    filePath = string.Format(AppSettingKeys.ImageVideoPath, fileName);

                    _logger.LogInformation("Successfully saved pack selection QR code to local storage: {FilePath}", filePath);
                }

                // Convert QR code to base64 for direct embedding in HTML/CSS
                string base64QrCode = Convert.ToBase64String(qrCodeBytes);

                // Store QR code data in database for later retrieval
                var qrCodeMapping = new QRCodeMapping
                {
                    Code = alphanumericCode,
                    JsonData = qrContent,
                };

                _dbContext.QRCodeMappings.Add(qrCodeMapping);
                await _dbContext.SaveChangesAsync();

                // Return both file path, alphanumeric code, and base64 data
                return new QRCodeResponseBO
                {
                    FilePath = filePath,
                    AlphanumericCode = alphanumericCode,
                    AccessUrl = finalUrl,
                    QrCodeBase64 = "data:image/png;base64," + base64QrCode
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating pack selection QR code for RequestID: {RequestID}", input.RequestID);
                throw;
            }
        }

        /// <summary>
        /// Generates a unique alphanumeric code based on input parameters and stores mapping in database
        /// </summary>
        private async Task<string> GenerateAlphanumericCode(PackSelectionQRCodeBO input)
        {
            try
            {
                // Create a unique alphanumeric code that's easy to type but hard to guess
                // Format: APPX-MODY-REQZ-1234
                // Where X, Y, Z are first chars of codes and 1234 is a timestamp-based unique number

                string appPrefix = !string.IsNullOrEmpty(input.AppCode) ? input.AppCode.Substring(0, Math.Min(2, input.AppCode.Length)).ToUpper() : "AP";
                string modPrefix = !string.IsNullOrEmpty(input.ModuleCode) ? input.ModuleCode.Substring(0, Math.Min(2, input.ModuleCode.Length)).ToUpper() : "MO";
                string reqPrefix = !string.IsNullOrEmpty(input.RequestCode) ? input.RequestCode.Substring(0, Math.Min(2, input.RequestCode.Length)).ToUpper() : "RE";

                int uniqueNumber = await _dbContext.QRCodeMappings.CountAsync();

                // Combine all parts with separators for readability
                string alphanumericCode = $"{appPrefix}{modPrefix}{reqPrefix}{uniqueNumber.ToString("D4")}";

                // Create a dictionary of data to store
                var dataDict = new Dictionary<string, string>
                {
                    { "appCode", input.AppCode },
                    { "moduleCode", input.ModuleCode },
                    { "requestCode", input.RequestCode },
                    { "requestID", input.RequestID },
                    { "qrCode", alphanumericCode }
                };

                // Add optional fields if present
                if (!string.IsNullOrEmpty(input.Event))
                {
                    dataDict.Add("event", input.Event);
                }

                if (!string.IsNullOrEmpty(input.Activity))
                {
                    dataDict.Add("activity", input.Activity);
                }

                // Serialize the dictionary to JSON
                string jsonData = System.Text.Json.JsonSerializer.Serialize(dataDict);

                // Create mapping entity
                var qrCodeMapping = new QRCodeMapping
                {
                    Code = alphanumericCode,
                    JsonData = jsonData,
                };

                // Save to database
                _dbContext.QRCodeMappings.Add(qrCodeMapping);
                _dbContext.SaveChanges();

                _logger.LogInformation("Successfully stored QR code mapping for code: {Code}", alphanumericCode);

                return alphanumericCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error storing QR code mapping for RequestID: {RequestID}", input.RequestID);

                // Fall back to just generating the code without storing if there's a database error
                string appPrefix = !string.IsNullOrEmpty(input.AppCode) ? input.AppCode.Substring(0, Math.Min(3, input.AppCode.Length)).ToUpper() : "APP";
                string modPrefix = !string.IsNullOrEmpty(input.ModuleCode) ? input.ModuleCode.Substring(0, Math.Min(3, input.ModuleCode.Length)).ToUpper() : "MOD";
                string reqPrefix = !string.IsNullOrEmpty(input.RequestCode) ? input.RequestCode.Substring(0, Math.Min(3, input.RequestCode.Length)).ToUpper() : "REQ";
                string uniqueNumber = DateTime.UtcNow.Ticks.ToString("X").Substring(0, 4);

                return $"{appPrefix}{modPrefix}{reqPrefix}{uniqueNumber}";
            }
        }

        /// <summary>
        /// Sanitizes file name parts to ensure valid file names
        /// </summary>
        private string SanitizeFileNamePart(string input)
        {
            if (string.IsNullOrEmpty(input))
                return "unknown";

            // Replace invalid filename characters with underscores
            char[] invalidChars = Path.GetInvalidFileNameChars();
            return string.Join("_", input.Split(invalidChars, StringSplitOptions.RemoveEmptyEntries))
                .Replace(" ", "_");
        }

        /// <summary>
        /// Gets QR code data by alphanumeric code from the database
        /// </summary>
        /// <param name="code">The alphanumeric code to look up</param>
        /// <returns>QR code data response</returns>
        public async Task<QRCodeDataResponseBO> GetQRDataByQRCode(string code)
        {

            try
            {
                // Look up the code in the database
                var mapping = await _dbContext.QRCodeMappings
                    .FirstOrDefaultAsync(m => m.Code == code);

                if (mapping == null)
                {
                    _logger.LogWarning("Alphanumeric code not found in database: {Code}", code);
                    return new QRCodeDataResponseBO
                    {
                        ResultFlag = "Error while retreiving the data",

                    };
                }

                // Return the data
                return new QRCodeDataResponseBO
                {
                    ResultFlag = ReturnCodeConstants.Success,
                    Code = mapping.Code,
                    JsonData = mapping.JsonData,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving QR data for code: {Code}", code);
                return new QRCodeDataResponseBO
                {
                    ResultFlag = $"An error occurred while retrieving QR code data: {ex.Message}",
                };
            }
        }

        private static string GenerateUniqueCode(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
