using ContentStorageService.CommonModels;
using ContentStorageService.DBModels;
using ContentStorageService.Models;

namespace ContentStorageService.Service
{
    public interface ILabelAssignmentService
    {
        Task<ResponseBo> SaveLabelAssignmentAsync(LabelAssignmentRequest request);
        Task<ResponseBo> UpdateLabelAssignmentAsync(int id, LabelAssignmentRequest request);
        Task<ResponseBo> UnAssignLabelAsync(LabelUnAssignmentRequest request);
        Task<IEnumerable<LabelAssignmentHistory>> GetLabelAssignmentHistoryAsync(string labelTypeID);
        Task<LabelAssignmentHistory?> GetLabelAssignmentByIdAsync(int id);
        Task<List<BaseDropdownBO>> GetLabelTypes();
    }
}
