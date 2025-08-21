using ContentStorageService.CommonModels;
using ContentStorageService.DBModels;
using ContentStorageService.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.SqlServer.Server;

namespace ContentStorageService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommonMethodsController : ControllerBase
    {
        private readonly ICommonMethodsService _commonMethodsService;
        private readonly ILogger<CommonMethodsController> _logger;

        public CommonMethodsController(ICommonMethodsService commonMethodsService, ILogger<CommonMethodsController> logger)
        {
            _commonMethodsService = commonMethodsService;
            _logger = logger;
        }

        /// <summary>
        /// Gets status information by status code
        /// </summary>
        /// <param name="statusCode">The status code to search for</param>
        /// <returns>Status information</returns>
        [HttpGet("GetStatusByStatusCode")]
        public async Task<ActionResult<Status>> GetStatusByStatusCode([FromQuery] string statusCode)
        {
            if (string.IsNullOrWhiteSpace(statusCode))
            {
                return BadRequest(new { message = "StatusCode is required" });
            }

            _logger.LogInformation("Retrieving status for StatusCode: {StatusCode}", statusCode);

            var status = await _commonMethodsService.GetStatusByStatusCodeAsync(statusCode);

            if (status == null)
            {
                return NotFound(new { message = $"No status found with StatusCode: {statusCode}" });
            }

            return Ok(status);
        }

        /// <summary>
        /// Gets status information by status ID
        /// </summary>
        /// <param name="statusId">The status ID to search for</param>
        /// <returns>Status information</returns>
        [HttpGet("GetStatusById")]
        public async Task<ActionResult<Status>> GetStatusById([FromQuery] short statusId)
        {
            _logger.LogInformation("Retrieving status for StatusID: {StatusID}", statusId);

            var status = await _commonMethodsService.GetStatusByIdAsync(statusId);

            if (status == null)
            {
                return NotFound(new { message = $"No status found with StatusID: {statusId}" });
            }

            return Ok(status);
        }

        /// <summary>
        /// Gets all active status records as dropdown options
        /// </summary>
        /// <returns>List of status dropdown options</returns>
        [HttpGet("GetAllActiveStatus")]
        public async Task<ActionResult<List<BaseDropdownBO>>> GetAllActiveStatus()
        {
            _logger.LogInformation("Retrieving all active status records");

            var statusList = await _commonMethodsService.GetAllActiveStatusAsync();

            return Ok(statusList);
        }

        /// <summary>
        /// Gets category items by category code
        /// </summary>
        /// <param name="catCode">Category code to filter by</param>
        /// <returns>List of category items as dropdown</returns>
        [HttpGet("GetCategoryItemsByCatCode")]
        public async Task<ActionResult<List<BaseDropdownBO>>> GetCategoryItemsByCatCode([FromQuery] string catCode)
        {
            if (string.IsNullOrEmpty(catCode))
            {
                return BadRequest(new { message = "Category code is required" });
            }

            _logger.LogInformation("Retrieving category items for category code: {CatCode}", catCode);

            try
            {
                var categoryItems = await _commonMethodsService.GetCategoryItemsByCatCodeAsync(catCode);

                if (!categoryItems.Any())
                {
                    return NotFound(new { message = $"No category items found for category code: {catCode}" });
                }

                return Ok(categoryItems);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving category items for category code: {CatCode}", catCode);
                return StatusCode(500, new { message = "An error occurred while retrieving category items" });
            }
        }

        [HttpGet("GetRequestBasicInfoByForm")]
        public async Task<ActionResult<List<RequestBasicInfoStatusDto>>> GetRequestBasicInfoByFormAsync([FromQuery] int formId)
        {
            try
            {
                _logger.LogInformation("Retrieving todo list requests");

                var todoRequests = await _commonMethodsService.GetRequestBasicInfoByFormAsync(formId);

                if (!todoRequests.Any())
                {
                    return NotFound(new { message = $"No requests found" });
                }

                return Ok(todoRequests);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error retrieving requests");
                return StatusCode(500, new { message = "An error occurred while retrieving data" });
            }

        }

        [HttpGet("GetTodoListFormsCount")]
        public async Task<ActionResult<List<TodoListFormCountDto>>> GetTodoListFormsCountAsync()
        {
            try
            {
                _logger.LogInformation("Retrieving todo list requests");

                var todoCount = await _commonMethodsService.GetTodoListFormsCountAsync();

                if (!todoCount.Any())
                {
                    return NotFound(new { message = $"No requests found" });
                }

                return Ok(todoCount);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error retrieving requests");
                return StatusCode(500, new { message = "An error occurred while retrieving data" });
            }
        }

        [HttpGet("GetRequestBasicInfo")]
        public async Task<ActionResult<RequestBasicInfoStatusDto>> GetRequestBasicInfoAsync(int basicinfoId)
        {
            try
            {
                _logger.LogInformation("Retrieving todo list requests");

                var todoCount = await _commonMethodsService.GetRequestBasicInfoAsync(basicinfoId);

                return Ok(todoCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving request");
                return StatusCode(500, new { message = "An error occurred while retrieving data" });
            }
        }
    }
}
