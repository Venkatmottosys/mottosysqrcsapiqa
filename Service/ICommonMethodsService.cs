using ContentStorageService.CommonModels;
using ContentStorageService.DBModels;
using ContentStorageService.Models;

namespace ContentStorageService.Service
{
    public interface ICommonMethodsService
    {
        // Existing methods
        Task<Status?> GetStatusByStatusCodeAsync(string statusCode);
        Task<Status?> GetStatusByIdAsync(int statusId);
        Task<List<BaseDropdownBO>> GetAllActiveStatusAsync();
        Task<List<BaseDropdownBO>> GetCategoryItemsByCatCodeAsync(string catCode);

        // New methods needed for UpdateInvRequests pattern
        Task<PlantIDBO?> GetPlantIDAsync(string unitID);
        Task<USMRecordActionDetailsBO> InsertRequestBasicInfoAsync(AddRequestBasicInfoBO details);
        Task<StatusInfo> GetOrCreateStatusAsync(string statusName);

        public Task<List<RequestBasicInfoStatusDto>> GetRequestBasicInfoByFormAsync(int formId);

        public Task<List<TodoListFormCountDto>> GetTodoListFormsCountAsync();

        public Task<RequestBasicInfoStatusDto> GetRequestBasicInfoAsync(int basicinfoId);
    Task<string> GetSysConfigurationValue(string code);
    }
}
