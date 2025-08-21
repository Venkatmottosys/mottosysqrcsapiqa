using ContentStorageService.CommonModels;
using ContentStorageService.DBModels;
using ContentStorageService.Models;

namespace ContentStorageService.Service
{
    public interface ILabelDetailsService
    {
        Task<ResponseBo> SaveLabelDetailsAsync(LabelDetailsRequest request);

        Task<ResponseBo> UpdateLabelDetailsAsync(int id, LabelDetailsRequest request);

        Task<LabelDetails?> GetLabelDetailsByIdAsync(int id);

        Task<IEnumerable<LabelDetails>> GetLabelDetailsByTypeIdAsync(int labelTypeId);

        Task<SearchResults<SearchLabelDetailsResult>> SearchLabelDetailsAsync(SearchLabelDetailsFilter filter);

        public Task<ResponseBo> StoreLabelMetaDataAsync(List<LabelMetaDataBO> labelMetaDataList);

        public Task<List<LabelMetaDataResponseBO>> GetLabelMetaDataByLabelIdAsync(int labelId , bool isFromView);

        public Task<LabelDetailsByCodeResponseBO?> GetLabelDetailsByLabelCode(string labelCode);

        public Task<List<LabelMetaDataResponseBO>> GetLabelMetaDataByLabelCode(string labelCode);
    }
}
