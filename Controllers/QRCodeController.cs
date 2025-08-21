using ContentStorageService.CommonModels;
using ContentStorageService.DbContext;
using ContentStorageService.DBModels;
using ContentStorageService.Models;
using ContentStorageService.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace ContentStorageService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QRCodeController : ControllerBase
    {
        private readonly IQRCodeGeneratorService _qrCodeService;
        private readonly ILogger<QRCodeController> _logger;
        private readonly IConfiguration _configuration;
        private readonly AppDBContext _dbContext;

        public QRCodeController(
            IQRCodeGeneratorService qrCodeService,
            ILogger<QRCodeController> logger,
            IConfiguration configuration
            )
        {
            _qrCodeService = qrCodeService ?? throw new ArgumentNullException(nameof(qrCodeService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        /// <summary>
        /// Generates a QR code for pack selection
        /// </summary>
        /// <param name="input">Pack selection data to encode in the QR code</param>
        /// <returns>QR code details including URL, alphanumeric code, and access URL</returns>
        [HttpPost("GeneratePackSelectionQRCode")]
        public async Task<IActionResult> GeneratePackSelectionQRCode([FromBody] PackSelectionQRCodeBO input)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Generate the QR code
                QRCodeResponseBO qrCodeResponse = await _qrCodeService.GeneratePackSelectionQRCode(input);
                
                // Convert the file path to a URL that can be accessed
                string fileName = Path.GetFileName(qrCodeResponse.FilePath);
                string qrCodeUrl = $"{AppSettingKeys.ImageVideoPath}{fileName}";
                
                // Return the QR code details
                return Ok(new { 
                    QrCodeUrl = qrCodeUrl, 
                    FilePath = qrCodeResponse.FilePath,
                    AlphanumericCode = qrCodeResponse.AlphanumericCode,
                    AccessUrl = qrCodeResponse.AccessUrl
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating pack selection QR code");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while generating the QR code.");
            }
        }
     
        [HttpGet("GetQRDataByQRCode")]
        public async Task<ActionResult<QRCodeDataResponseBO>> GetQRDataByQRCode(string code)
        {
            try
            {
                _logger.LogInformation("Getting QR data by code: {Code}", code);
                
                if (string.IsNullOrWhiteSpace(code))
                {
                    return BadRequest("Alphanumeric code cannot be empty");
                }
                
                // Use the service to get QR code data
                var result = await _qrCodeService.GetQRDataByQRCode(code);
                
                return Ok(result);
                
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving QR data for code: {Code}", code);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving QR code data.");
            }
        }
    }
}
