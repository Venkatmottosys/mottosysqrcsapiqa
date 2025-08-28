using ContentStorageService.CommonModels;
using ContentStorageService.DbContext;
using ContentStorageService.DBModels;
using ContentStorageService.Service;
using Microsoft.EntityFrameworkCore;

namespace ContentStorageService.Repository
{
    /// <summary>
    /// Repository implementation for approval-related operations
    /// </summary>
    public class ApprovalRepository : IApprovalService
    {
        private readonly AppDBContext _context;
        private readonly ILogger<ApprovalRepository> _logger;
        private readonly string _token;
        private readonly IConfirmationService _labelGenerationService;
        private readonly ILabelDetailsService _labelDetailsService;

        public ApprovalRepository(AppDBContext context, ILogger<ApprovalRepository> logger,
            IHttpContextAccessor httpContextAccessor, IConfirmationService labelGenerationService, ILabelDetailsService labelDetailsService)
        {
            _context = context;
            _logger = logger;
            _token = httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString() ?? string.Empty;
            _labelGenerationService = labelGenerationService;
            _labelDetailsService = labelDetailsService;
        }

        public async Task<ResponseBo> ConfirmRequestAsync(RequestApprovalBO bo)
        {
            try
            {
                _logger.LogInformation("Confirming request for BasicInfoId: {BasicInfoId}", bo.BasicInfoId);

                var request = await _context.RequestBasicInfos.FindAsync(bo.BasicInfoId);
                if (request == null)
                {
                    _logger.LogWarning("Request not found with BasicInfoId: {BasicInfoId}", bo.BasicInfoId);
                    return new ResponseBo
                    {
                        ResultFlag = ReturnCodeConstants.RequestNotFound,
                    };
                }

                if(bo.Action == ActionCodeConstants.Approved)
                {
                    if (bo.ModuleCode == ModuleCodesConstants.LABEL_GENERATION)
                        await _labelGenerationService.ConfirmLabelGenerationModule(bo.BasicInfoId,bo.RequestId);
                }
                

                UpdateRequestAsClosed(request, bo);
                await RemoveToDoListEntriesAsync(bo.BasicInfoId);

                await _context.SaveChangesAsync();

                _logger.LogInformation("Successfully confirmed request for BasicInfoId: {BasicInfoId}", bo.BasicInfoId);
                return new ResponseBo
                {
                    ResultFlag = ReturnCodeConstants.Success,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error confirming request for BasicInfoId: {BasicInfoId}", bo.BasicInfoId);
                return new ResponseBo
                {
                    ResultFlag = "An error occurred while confirming the request",
                };
            }
        }

        private async void UpdateRequestAsClosed(RequestBasicInfo request, RequestApprovalBO bo)
        {
            _logger.LogInformation("Updating request {RequestId} as closed with status: {Status}", request.RequestId, bo.Status);
            request.IsRequestClosed = true;
            request.Status = bo.Status;
            request.UpdatedAt = DateTime.UtcNow;

            var updateStatusBO = new UpdateRequestStatusBO()
            {
                RequestId = request.RequestId,
                Status = bo.Status,
                StatusCode = bo.StatusCode,
            };

            if (bo.ModuleCode == ModuleCodesConstants.LABEL_DESIGN)
                await _labelDetailsService.UpdateRequestStatus(updateStatusBO);
            else if (bo.ModuleCode != ModuleCodesConstants.LABEL_GENERATION)
                await _labelGenerationService.UpdateLabelGenerationRequestStatus(updateStatusBO);
        }

        private async Task RemoveToDoListEntriesAsync(int basicInfoId)
        {
            try
            {
                _logger.LogInformation("Removing to-do list entries for BasicInfoId: {BasicInfoId}", basicInfoId);
                
                var todos = _context.ToDoLists.Where(t => t.RequestId == basicInfoId);
                var todoCount = await todos.CountAsync();
                
                _context.ToDoLists.RemoveRange(todos);
                
                _logger.LogInformation("Removed {Count} to-do list entries for BasicInfoId: {BasicInfoId}", todoCount, basicInfoId);
                // No SaveChanges here; handled in main method
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing to-do list entries for BasicInfoId: {BasicInfoId}", basicInfoId);
                throw;
            }
        }
    }
}
