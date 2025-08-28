using System.Threading.Tasks;
using CommonModels;
using ContentStorageService.CommonModels;
using ContentStorageService.Models;

namespace Service
{
    public interface IChangeStatusService
    {
    Task<ChangeStatusInfoBO> GetChangeStatusInformation(ChangeStatusRequestBO request);
    Task<List<BaseDropdownBO>> GetApplicableChangeStatus(GetChangeStatusListBO input);
    Task<ResponseBo> SaveChangeStatus(SaveStatusRequestBO inputBo);
    }
}
