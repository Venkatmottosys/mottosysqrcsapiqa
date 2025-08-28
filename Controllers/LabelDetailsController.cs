using ContentStorageService.CommonModels;
using ContentStorageService.DBModels;
using ContentStorageService.Models;
using ContentStorageService.Service;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ContentStorageService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[EnableCors("_myAllowSpecificOrigins")]
    public class LabelDetailsController : ControllerBase
    {
        private readonly ILabelDetailsService _labelDetailsService;
        private readonly ILogger<LabelDetailsController> _logger;

        public LabelDetailsController(ILabelDetailsService labelDetailsService, ILogger<LabelDetailsController> logger)
        {
            _labelDetailsService = labelDetailsService;
            _logger = logger;
        }

        [HttpPost("ManageLabelDetails")]
        public async Task<ActionResult<ResponseBo>> ManageLabelDetails([FromBody] LabelDetailsRequest request)
        {
            // Check if this is a create or update operation based on ID
            if (request.Id == null || request.Id == 0)
            {
                // Create new label details
                _logger.LogInformation("Creating new label details");
                var createResult = await _labelDetailsService.SaveLabelDetailsAsync(request);

                return Ok(createResult);
            }
            else
            {
                // Update existing label details
                _logger.LogInformation("Updating label details with ID: {Id}", request.Id);
                var updateResult = await _labelDetailsService.UpdateLabelDetailsAsync((int)request.Id, request);

                if (updateResult.ResultFlag == CommonConstants.Success)
                {
                    return Ok(updateResult);
                }

                return BadRequest(updateResult);
            }
        }

        /// <summary>
        /// Gets specific label details by ID
        /// </summary>
        /// <param name="id">Label details ID</param>
        /// <returns>Label details</returns>
        [HttpGet("GetLabelDetails")]
        public async Task<ActionResult<LabelDetails>> GetLabelDetails(int id)
        {
            _logger.LogInformation("Retrieving label details with ID: {Id}", id);
            var labelDetails = await _labelDetailsService.GetLabelDetailsByIdAsync(id);

            if (labelDetails == null)
            {
                return NotFound(new { message = "Label details not found" });
            }

            return Ok(labelDetails);
        }

        [HttpGet("GetLabelDetailsByTypeId")]
        public async Task<ActionResult<IEnumerable<object>>> GetLabelDetailsByTypeId([FromQuery] int labelTypeId)
        {

            _logger.LogInformation("Retrieving label details for label type ID: {LabelTypeId}", labelTypeId);
            var labelDetails = await _labelDetailsService.GetLabelDetailsByTypeIdAsync(labelTypeId);

            // Return only ID and Title as requested
            var result = labelDetails.Select(ld => new BaseDropdownBO()
            {
                ItemID = ld.Id,
                Item = ld.Title,
                ItemCode = ld.Id.ToString(),
            });

            return Ok(result);
        }

        [HttpPost("SearchLabelDetails")]
        public async Task<ActionResult<SearchResults<SearchLabelDetailsResult>>> SearchLabelDetails([FromBody] SearchLabelDetailsFilter filter)
        {
            try
            {

        
                _logger.LogInformation("Search label details request received with filter: {@Filter}", filter);

                var searchResults = await _labelDetailsService.SearchLabelDetailsAsync(filter);

                _logger.LogInformation("Search completed. Total records: {TotalRecords}, Returned: {ReturnedRecords}", 
                    searchResults.TotalNumberOfRows, searchResults.SearchList.Count);

                return Ok(searchResults);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while searching label details");
                return StatusCode(500, new SearchResults<SearchLabelDetailsResult>
                {
                    SearchList = new List<SearchLabelDetailsResult>(),
                    TotalNumberOfRows = 0,
                    PageIndex = filter?.PageIndex ?? 0,
                    PageSize = filter?.PageSize ?? 10
                });
            }
        }

        /// <summary>
        /// Stores label meta data. Do NOT send createdAt/updatedAt from client; these are set by the server.
        /// </summary>
        [HttpPost("StoreLabelMetaData")]
        public async Task<ActionResult<ResponseBo>> StoreLabelMetaDataAsync([FromBody] List<LabelMetaDataBO> labelMetaDataList)
        {
            if (labelMetaDataList == null)
            {
                return BadRequest(new ResponseBo { ResultFlag = "The labelMetaDataList field is required." });
            }
            try
            {
                _logger.LogInformation("Saving the label Meta data");
                var response = await _labelDetailsService.StoreLabelMetaDataAsync(labelMetaDataList);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while storing label meta data");
                return StatusCode(500, new ResponseBo()
                {
                    ResultFlag = "Error while storing the label controls meta data"
                });
            }
        }

        [HttpGet("GetLabelMetaDataByLabelId")]
        public async Task<ActionResult<List<LabelMetaDataResponseBO>>> GetLabelMetaDataByLabelIdAsync(int labelId)
        {
            try
            {
                _logger.LogInformation("saving the label Meta data");

                var response = await _labelDetailsService.GetLabelMetaDataByLabelIdAsync(labelId, false);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while searching label details");
                return (new List<LabelMetaDataResponseBO>());
                
            }
        }

        [HttpGet("GetLabelDetailsByLabelCode")]
        public async Task<ActionResult<LabelDetailsByCodeResponseBO>> GetLabelDetailsByLabelCode([FromQuery] string labelCode, int? generationRequestID)
        {
            try
            {
                _logger.LogInformation("Retrieving label details for LabelCode: {LabelCode}", labelCode);

                if (string.IsNullOrEmpty(labelCode))
                {
                    return BadRequest(new { message = "Label code is required" });
                }

                var response = await _labelDetailsService.GetLabelDetailsByLabelCode(labelCode, generationRequestID);

                if (response == null)
                {
                    return NotFound(new { message = "Label details not found for the given label code" });
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving label details for LabelCode: {LabelCode}", labelCode);
                return StatusCode(500, new { message = "Internal server error occurred" });
            }
        }

        [HttpGet("GetLabelMetaDataByLabelCode")]
        public async Task<ActionResult<List<LabelMetaDataResponseBO>>> GetLabelMetaDataByLabelCode([FromQuery] string labelCode)
        {
            try
            {
                _logger.LogInformation("Retrieving label metadata for LabelCode: {LabelCode}", labelCode);

                if (string.IsNullOrEmpty(labelCode))
                {
                    return BadRequest(new { message = "Label code is required" });
                }

                var response = await _labelDetailsService.GetLabelMetaDataByLabelCode(labelCode);

                _logger.LogInformation("Successfully retrieved {Count} metadata records for LabelCode: {LabelCode}", 
                    response.Count, labelCode);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving label metadata for LabelCode: {LabelCode}", labelCode);
                return StatusCode(500, new { message = "Internal server error occurred" });
            }
        }

        [HttpPost("ManageEffectiveDate")]
        public async Task<ActionResult<ResponseBo>> ManageEffectiveDate([FromBody] ManageEffectiveDateBO input)
        {
            var result = await _labelDetailsService.ManageEffectiveDate(input);
            return Ok(result);
        }

        [HttpGet("GetLabelBasicDetailsByLabelID")]
        public async Task<ActionResult<LabelBasicDetailsResponseBO>> GetLabelBasicDetailsByLabelID(int labelId)
        {
            try
            {
                _logger.LogInformation("Getting label basic details for LabelID: {LabelId}", labelId);
                
                var result = await _labelDetailsService.GetLabelBasicDetailsByLabelID(labelId);
                
                _logger.LogInformation("Successfully retrieved label basic details for LabelID: {LabelId}", labelId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving label basic details for LabelID: {LabelId}", labelId);
                return StatusCode(500, new { message = "Internal server error occurred" });
            }
        }
    }
}
