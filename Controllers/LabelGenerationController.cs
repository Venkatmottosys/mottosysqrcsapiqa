using ContentStorageService.CommonModels;
using ContentStorageService.Models;
using ContentStorageService.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ContentStorageService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LabelGenerationController : ControllerBase
    {
        private readonly ILabelGenerationService _labelGenerationService;
        private readonly ILogger<LabelGenerationController> _logger;

        public LabelGenerationController(ILabelGenerationService labelGenerationService, ILogger<LabelGenerationController> logger)
        {
            _labelGenerationService = labelGenerationService;
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }


        [HttpGet("GetLabelCodesByModuleId")]
        public async Task<IActionResult> GetLabelCodesByModuleId(string moduleId)
        {
            try
            {
                if (string.IsNullOrEmpty(moduleId))
                {
                    return BadRequest("Module ID cannot be null or empty.");
                }
                
                var labelCodes = await _labelGenerationService.GetLabelCodesByModuleId(moduleId);
                if (labelCodes == null || !labelCodes.Any())
                {
                    return NotFound($"No label codes found for module ID {moduleId}.");
                }
                
                return Ok(labelCodes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving label codes for module ID {moduleId}");
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving label codes: {ex.Message}");
            }
        }

        [HttpGet("GetReferenceNumberListByModuleCode")]
        public async Task<ActionResult<List<OtherAppsBaseBO>>> GetReferenceNumberListByModuleCode(string appCode, string moduleCode)
        {
            try
            {
                var referenceNumbers = await _labelGenerationService.GetReferenceNumberListByModuleCode(appCode, moduleCode);
                
                return Ok(referenceNumbers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error while retrieving the data");
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving label codes: {ex.Message}");
            }
        }

        [HttpPost("GetLabelGenerationDetailsInfo")]
        public async Task<ActionResult<List<QRCSPacksInfo>>> GetLabelGenerationDetailsInfo(QRCSPacksRequestBO request)
        {
            try
            {
                var packs = await _labelGenerationService.GetLabelGenerationDetailsInfo(request);

                return Ok(packs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error while retrieving the data");
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving label codes: {ex.Message}");
            }
        }

        /// <summary>
        /// Manages label generation requests by creating a new LabelGenerationRegister entry
        /// </summary>
        /// <param name="request">The label generation request with label details ID and count</param>
        /// <returns>Response with the result status and generated ID</returns>
        
        [HttpPost("ManageLabelGenerationRequest")]
        public async Task<ActionResult<ResponseBo>> ManageLabelGenerationRequest([FromBody] LabelGenerationRequestBO request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(new ResponseBo
                    {
                        ResultFlag = ReturnCodeConstants.Failed,
                    });
                }

                if (string.IsNullOrWhiteSpace(request.LabelCode) || request.LabelId <= 0)
                {
                    return BadRequest(new ResponseBo
                    {
                        ResultFlag = ReturnCodeConstants.Failed,
                    });
                }

                ResponseBo result;

                // If ID is provided, update existing record; otherwise create new
                if (request.Id.HasValue && request.Id > 0)
                {
                    _logger.LogInformation("Updating existing label generation request with ID: {Id}", request.Id);
                    result = await _labelGenerationService.UpdateLabelGenerationRequest(request);
                }
                else
                {
                    _logger.LogInformation("Creating new label generation request");
                    result = await _labelGenerationService.ManageLabelGenerationRequest(request);


                    if (result.ResultFlag == ReturnCodeConstants.Success)
                    {
                        return Ok(result);
                    }
                }

                return BadRequest();
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "Error managing label generation");
                return StatusCode(StatusCodes.Status500InternalServerError, new ResponseBo
                {
                    ResultFlag = ReturnCodeConstants.Failed,

                });
            }
        }

        [HttpPost("ManageLabelGenerationRequestItems")]
        [ProducesResponseType(typeof(ResponseBo), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ManageLabelGenerationRequestItems([FromBody] LabelGenerationRequestItemBO request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for ManageLabelGenerationRequestItems");
                    return BadRequest(ModelState);
                }

                var result = await _labelGenerationService.ManageLabelGenerationRequestItems(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in ManageLabelGenerationRequestItems");
                return StatusCode(StatusCodes.Status500InternalServerError, new ResponseBo
                {
                    ResultFlag = ReturnCodesConstants.Error,
                    ResultType = "An error occurred while processing the request"
                });
            }
        }

        [HttpGet("GetLabelGenerationRequestInfo")]
        public async Task<ActionResult<LabelGenerationRequestBO>> GetLabelGenerationRequestInfo(int basicInfoId)
        {
            try
            {
                var requestInfo = await _labelGenerationService.GetLabelGenerationRequestInfo(basicInfoId);

                return Ok(requestInfo);
            }
            catch(Exception ex)
            {
                return BadRequest(ex);
            }
        }


        [HttpPost("ManageAutoLabelGeneration")]
        public async Task<ActionResult<ResponseBo>> ManageAutoLabelGeneration(LabelGenerateBO request)
        {
            try
            {
                var requestInfo = await _labelGenerationService.ManageAutoLabelGeneration(request);

                return Ok(requestInfo);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpPost("SearchLabelGenerationRequest")]
        public async Task<ActionResult<SearchResults<SearchLabelGenerationRequestResult>>> SearchLabelGenerationRequest([FromBody] SearchLabelGenerationRequestFilter filter)
        {
            try
            {
                _logger.LogInformation("Searching label generation requests with filter: {@Filter}", filter);
                
                var result = await _labelGenerationService.SearchLabelGenerationRequest(filter);
                
                _logger.LogInformation("Search completed successfully. Found {TotalCount} records", result.TotalNumberOfRows);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while searching label generation requests");
                return StatusCode(500, new { message = "Internal server error occurred" });
            }
        }
    }
}
