using ContentStorageService.CommonModels;
using ContentStorageService.Models;

namespace ContentStorageService.Repository
{
    public interface ILabelPrintHistoryRepository
    {
        Task<SearchResults<LabelPrintHistoryBO>> GetLabelPrintHistory(LabelPrintHistoryRequestBO request, string scanType);
    }
}
