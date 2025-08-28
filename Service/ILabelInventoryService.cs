using ContentStorageService.CommonModels;
using ContentStorageService.Models;

namespace ContentStorageService.Service
{
    public interface ILabelInventoryService
    {
        Task<ResponseBo> ManageInventoryLabels(AddLabelInventoryRequestBO request);
        Task<ResponseBo> PrintLabelInventory(PrintLabelInventoryRequestBO request);
        Task<List<LabelReconciliationListResponseBO>> GetLabelReconciliationHistory(LabelReconciliationHistoryRequestBO request);

        public Task<LabelReconciliationInfoResponseBO> GetLabelReconciliationInfo(LabelReconciliationInfoRequestBO request);
        
        Task<SearchResults<SearchLabelInventoryResult>> SearchLabelInventory(SearchLabelInventoryFilter filter);
    }
}
