using ContentStorageService.CommonModels;
using ContentStorageService.DBModels;
using ContentStorageService.Models;

namespace ContentStorageService.Service
{
    public interface IRequestBaseService
    {

        public Task<RequestGenerationResponse> InsertRequestbasicInfo(RequestGenerationDTO dto);

    }

}
