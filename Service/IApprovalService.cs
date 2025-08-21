using ContentStorageService.CommonModels;

namespace ContentStorageService.Service
{
    /// <summary>
    /// Interface for approval-related operations
    /// </summary>
    public interface IApprovalService
    {
        public Task<ResponseBo> ConfirmRequestAsync(RequestApprovalBO bo);
    }
}
