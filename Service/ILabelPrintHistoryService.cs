using ContentStorageService.CommonModels;
using ContentStorageService.Models;

namespace ContentStorageService.Service
{
    public interface ILabelPrintHistoryService
    {
        Task<SearchResults<LabelPrintHistoryBO>> GetLabelPrintHistory(LabelPrintHistoryRequestBO request);

        Task<SearchResults<LabelScanHistoryBO>> GetLabelScanHistory(LabelPrintHistoryRequestBO request);
        
        Task<SearchResults<LabelGenerationHistoryBO>> GetLabelGenerationHistory(LabelPrintHistoryRequestBO request);
        
        /// <summary>
        /// Records a print history event for a label generation
        /// </summary>
        /// <param name="generationDetailId">The ID of the label generation detail</param>
        /// <param name="userName">Username of the person who initiated the print</param>
        /// <returns>True if the print history was successfully recorded</returns>
        Task<ResponseBo> ManageLabelActivityHistory(int generationDetailId, string actvityType, string remarks);
    }
}
