using ContentStorageService.CommonModels;
using ContentStorageService.DBModels;
using ContentStorageService.Models;

namespace ContentStorageService.Service
{
    public interface IDataSourceService
    {
        Task<IEnumerable<BaseDropdownBO>> GetDataSourceModulesByAppCode(string appCode);
        Task<IEnumerable<BaseDropdownBO>> GetDataSourceInputs(string appCode, string moduleCode);
        Task<IEnumerable<BaseDropdownBO>> GetDataSourceApplications();
        Task<ResponseBo> GenerateLabel(LabelGenerateBO input);
        Task<LabelQRResponseBO> GetLabelInfoByLabelQRCode(string labelQRCode);
    }
}
