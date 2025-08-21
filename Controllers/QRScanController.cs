using ContentStorageService.CommonModels;
using ContentStorageService.Models;
using ContentStorageService.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace ContentStorageService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QRScanController : ControllerBase
    {
        private readonly IQRScanService _qrScanService;
        private readonly ILogger<QRScanController> _logger;

        /// <summary>
        /// Constructor with dependency injection
        /// </summary>
        public QRScanController(
            IQRScanService qrScanService,
            ILogger<QRScanController> logger)
        {
            _qrScanService = qrScanService ?? throw new ArgumentNullException(nameof(qrScanService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Captures a label scan event from QR code
        /// </summary>
        /// <param name="request">The scan event details</param>
        /// <returns>Response indicating success or failure</returns>
        [HttpPost("CaptureLabelScan")]
        public async Task<ActionResult<ResponseBo>> CaptureLabelScanAsync([FromBody] LabelScanRequestBO request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                _logger.LogInformation("Received label scan request for RequestReferenceID: {RequestReferenceID}, ItemReferenceID: {ItemReferenceID}",
                    request.RequestReferenceID, request.ItemReferenceID);

                var result = await _qrScanService.CaptureLabelScanAsync(request);

                if (result.ResultFlag != ReturnCodesConstants.Success)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing label scan for RequestReferenceID: {RequestReferenceID}",
                    request?.RequestReferenceID);

                return StatusCode(StatusCodes.Status500InternalServerError, new ResponseBo
                {
                    ResultFlag = ReturnCodesConstants.Error,
                });
            }
        }
    }
}
