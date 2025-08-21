using ContentStorageService.CommonModels;
using ContentStorageService.Models;
using ContentStorageService.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace ContentStorageService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LabelPrintController : ControllerBase
    {
        private readonly ILabelPrintHistoryService _labelPrintHistoryService;
        private readonly ILogger<LabelPrintController> _logger;

        public LabelPrintController(ILabelPrintHistoryService labelPrintHistoryService, ILogger<LabelPrintController> logger)
        {
            _labelPrintHistoryService = labelPrintHistoryService;
            _logger = logger;
        }

        [HttpPost("GetLabelPrintHistory")]
        public async Task<ActionResult<SearchResults<LabelPrintHistoryBO>>> GetLabelPrintHistory([FromBody] LabelPrintHistoryRequestBO obj)            
        {
            try
            {
                var result = await _labelPrintHistoryService.GetLabelPrintHistory(obj);
                   
                    return Ok(result);
                

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseBo
                {
                    ResultFlag = $"Internal server error: {ex.Message}",
                });
            }
        }

        [HttpPost("GetLabelScanHistory")]
        public async Task<ActionResult<SearchResults<LabelScanHistoryBO>>> GetLabelScanHistory([FromBody] LabelPrintHistoryRequestBO obj)
        {
            try
            {
                var result = await _labelPrintHistoryService.GetLabelScanHistory(obj);

                return Ok(result);

            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseBo
                {
                    ResultFlag = $"Internal server error: {ex.Message}",
                });
            }
        }

        [HttpPost("GetLabelGenerationHistory")]
        public async Task<ActionResult<SearchResults<LabelGenerationHistoryBO>>> GetLabelGenerationHistory([FromBody] LabelPrintHistoryRequestBO obj)
        {
            try
            {
                var result = await _labelPrintHistoryService.GetLabelGenerationHistory(obj);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseBo
                {
                    ResultFlag = $"Internal server error: {ex.Message}",
                });
            }
        }

        [HttpPost("ManagePrintHistory")]
        public async Task<ActionResult<ResponseBo>> ManagePrintHistory([FromBody] ManagePrintHistoryRequestBO request)
        {
            try
            {
                _logger.LogInformation($"Recording print history for generation detail ID: {request.GenerationDetailId}");
                
                var result = await _labelPrintHistoryService.ManageLabelActivityHistory(request.GenerationDetailId, ActivityTypeConstants.Print, null);

                
                    return Ok(new ResponseBo
                    {
                        ResultFlag = ReturnCodeConstants.Success,
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in ManagePrintHistory: {ex.Message}");
                return StatusCode(500, new ResponseBo
                {
                    ResultFlag = $"Internal server error: {ex.Message}",
                });
            }
        }
    }
}
