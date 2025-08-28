using ContentStorageService.CommonModels;
using ContentStorageService.CommonModels.URLs;
using ContentStorageService.DbContext;
using ContentStorageService.DBModels;
using ContentStorageService.Models;
using ContentStorageService.Service;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ContentStorageService.Repository
{
    public class RequestBaseRepository : IRequestBaseService
    {
        private readonly AppDBContext _context;
        private readonly ILogger<RequestBaseRepository> _logger;
        private readonly string _token;
        private ICommonMethodsService _commonMethodsService;

        public RequestBaseRepository(AppDBContext context, ILogger<RequestBaseRepository> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _logger = logger;
            _token = httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString() ?? string.Empty;
        }


        public async Task<RequestGenerationResponse> InsertRequestbasicInfo(RequestGenerationDTO dto)
        {
            // Business logic: get module and status using common repository
            var module = await ContentStorageService.Service.HttpMethods.GetApiConnectionData<WorkFlowBaseBO>(string.Format(WorkflowServiceUrls.GetModuleInfoByModuleCode, dto.ModuleCode), AppSettingKeys.WorflowServiceUrl);
            if (module == null)
                return new RequestGenerationResponse();

            var status = await ContentStorageService.Service.HttpMethods.GetApiConnectionData<FormStatusInfo>(string.Format(WorkflowServiceUrls.GetFormInfoById, dto.FormID), AppSettingKeys.WorflowServiceUrl);
            if (status == null)
                return new RequestGenerationResponse();

            // Pass resolved module and status to repository for DB insert
            return await GenerateRequestCodeAsync(dto, module, status);
        }

        public async Task<RequestGenerationResponse> GenerateRequestCodeAsync(RequestGenerationDTO dto, WorkFlowBaseBO module, FormStatusInfo status)
        {
            var count = await _context.RequestBasicInfos.CountAsync(r => r.ModuleId == module.ItemID);
            var nextNumber = count + 1;
            var requestCode = $"{module.ItemCode}{nextNumber:D2}";

            var newRequest = CreateRequestBasicInfo(dto, module, status, nextNumber, requestCode);
            _context.RequestBasicInfos.Add(newRequest);
            await _context.SaveChangesAsync();

            if (dto.IsToDoList)
            {
                await AddToDoListEntryAsync(newRequest.RequestId);
            }

            return new RequestGenerationResponse
            {
                BasicInfoId = newRequest.RequestId,
                Status = status.Status,
                RequestCode = requestCode,
                StutusCode = status.StutusCode
            };
        }

        private RequestBasicInfo CreateRequestBasicInfo(RequestGenerationDTO dto, WorkFlowBaseBO module, FormStatusInfo status, int nextNumber, string requestCode)
        {
            return new RequestBasicInfo
            {
                ModuleId = module.ItemID,
                Status = status.Status,
                IsRequestClosed = dto.IsToDoList ? false : true,
                SrNum = nextNumber,
                RequestCode = requestCode,
                FinalApprovalUser = null,
                ActionHistoryId = null,
                Form = status.FormTitle,
                FormId = (int)dto.FormID,
                ModuleCode = module.ItemCode
            };
        }

        private async Task AddToDoListEntryAsync(int requestId)
        {
            var todo = new ToDoList
            {
                RequestId = requestId,
                IsActive = true
            };
            _context.ToDoLists.Add(todo);
            await _context.SaveChangesAsync();
        }
    }

}

