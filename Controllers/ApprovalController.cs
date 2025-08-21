using Azure;
using ContentStorageService.CommonModels;
using ContentStorageService.Service;
using Microsoft.AspNetCore.Mvc;

namespace ContentStorageService.Controllers
{
    /// <summary>
    /// Controller for handling approval-related operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ApprovalController : ControllerBase
    {
        private readonly IApprovalService _approvalService;
        private readonly ILogger<ApprovalController> _logger;

        public ApprovalController(IApprovalService approvalService, ILogger<ApprovalController> logger)
        {
            _approvalService = approvalService;
            _logger = logger;
        }

        /// <summary>
        /// Confirm request and close it, removing associated to-do list entries
        /// </summary>
        /// <param name="approvalData">Request approval data containing BasicInfoId and Status</param>
        /// <returns>API response indicating success or failure</returns>
        [HttpPost("ConfirmRequest")]
        public async Task<ResponseBo> ConfirmRequest([FromBody] RequestApprovalBO approvalData)
        {
            ResponseBo response = new ResponseBo();

            try
            {
                if (approvalData == null)
                {
                    _logger.LogWarning("ConfirmRequest called with null approval data");
                    return (new ResponseBo
                    {
                        ResultFlag = ReturnCodeConstants.RequestApprovalFailed,
                    });
                }

                if (approvalData.BasicInfoId <= 0)
                {
                    _logger.LogWarning("ConfirmRequest called with invalid BasicInfoId: {BasicInfoId}", approvalData.BasicInfoId);
                    return (new ResponseBo
                    {
                        ResultFlag = ReturnCodeConstants.InvalidBasicInfoId,
                    });
                }

                if (string.IsNullOrWhiteSpace(approvalData.Status))
                {
                    _logger.LogWarning("ConfirmRequest called with null or empty Status for BasicInfoId: {BasicInfoId}", approvalData.BasicInfoId);
                    return (new ResponseBo
                    {
                        ResultFlag = ReturnCodeConstants.StatusUnknown,
                    });
                }

                _logger.LogInformation("Confirming request for BasicInfoId: {BasicInfoId} with Status: {Status}", 
                    approvalData.BasicInfoId, approvalData.Status);

                response = await _approvalService.ConfirmRequestAsync(approvalData);

                
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ConfirmRequest for BasicInfoId: {BasicInfoId}", approvalData?.BasicInfoId);
            }

            return response;
        }
    }
}
