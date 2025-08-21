using ContentStorageService.CommonModels;
using ContentStorageService.DBModels;
using ContentStorageService.Models;
using ContentStorageService.Service;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ContentStorageService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LabelAssignmentController : ControllerBase
    {
        private readonly ILabelAssignmentService _labelAssignmentService;
        private readonly ILogger<LabelAssignmentController> _logger;

        public LabelAssignmentController(ILabelAssignmentService labelAssignmentService, ILogger<LabelAssignmentController> logger)
        {
            _labelAssignmentService = labelAssignmentService;
            _logger = logger;
        }

        [HttpPost("ManageLabelAssignment")]
        public async Task<ActionResult<ResponseBo>> ManageLabelAssignment([FromBody] LabelAssignmentRequest request)
        {
            // Check if this is a create or update operation based on ID
            if (request.Id == null || request.Id == 0)
            {
                // Create new label assignment
                _logger.LogInformation("Creating new label assignment");
                var createResult = await _labelAssignmentService.SaveLabelAssignmentAsync(request);

                return Ok(createResult);
            }
            else
            {
                // Update existing label assignment
                _logger.LogInformation("Updating label assignment with ID: {Id}", request.Id);
                var updateResult = await _labelAssignmentService.UpdateLabelAssignmentAsync((int)request.Id, request);

                if (updateResult.ResultFlag == CommonConstants.Success)
                {
                    return Ok(updateResult);
                }

                return BadRequest(updateResult);
            }
        }

        [HttpPost("ManageLabelUnAssignment")]
        public async Task<ActionResult<ResponseBo>> ManageLabelUnAssignment([FromBody] LabelUnAssignmentRequest request)
        {
            if (request.ReferenceIdList == null || request.ReferenceIdList.Count == 0)
            {
                return BadRequest(new ResponseBo
                {
                    ResultFlag = "ReferenceIdList is required and cannot be empty"
                });
            }

            _logger.LogInformation("Processing label unassignment for {Count} reference IDs", request.ReferenceIdList.Count);
            
            var result = await _labelAssignmentService.UnAssignLabelAsync(request);

            if (result.ResultFlag == CommonConstants.Success)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }


        [HttpGet("GetLabelAssignmentHistoryByLabelTypeID")]
        public async Task<ActionResult<IEnumerable<LabelAssignmentHistory>>> GetLabelAssignmentHistory(string labelTypeID)
        {
            _logger.LogInformation("Retrieving label assignment history");
            var history = await _labelAssignmentService.GetLabelAssignmentHistoryAsync(labelTypeID);
            return Ok(history);
        }

        [HttpGet("GetLabelAssignmentByID")]
        public async Task<ActionResult<LabelAssignmentHistory>> GetLabelAssignment(int id)
        {
            _logger.LogInformation("Retrieving label assignment with ID: {Id}", id);
            var assignment = await _labelAssignmentService.GetLabelAssignmentByIdAsync(id);

            if (assignment == null)
            {
                return NotFound(new { message = "Label assignment not found" });
            }

            return Ok(assignment);
        }

        [HttpGet("GetLabelTypes")]
        public async Task<ActionResult<List<BaseDropdownBO>>> GetLabelTypes()
        {
            _logger.LogInformation("Retrieving label types");
            var result = await _labelAssignmentService.GetLabelTypes();

            if (result == null)
            {
                return NotFound(new { message = "Label types not found" });
            }

            return Ok(result);
        }
    }
}
