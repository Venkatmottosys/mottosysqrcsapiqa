using ContentStorageService.CommonModels;
using ContentStorageService.DbContext;
using ContentStorageService.DBModels;
using ContentStorageService.Models;
using ContentStorageService.Service;
using Microsoft.EntityFrameworkCore;
using HttpMethods = ContentStorageService.Service.HttpMethods;

namespace ContentStorageService.Repository
{
    public class CommonMethodsService : ICommonMethodsService
    {
        private readonly AppDBContext _context;
        private readonly ILogger<CommonMethodsService> _logger;
        string token;

        public CommonMethodsService(AppDBContext context, ILogger<CommonMethodsService> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _logger = logger;
            token = httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString();
        }

            public async Task<string> GetSysConfigurationValue(string code)
            {
                string keyValue = string.Empty;
                try
                {
                    // Read JSON file from SystemMasters/TablesByModuleCode.json
                    string jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "SystemMasters", "TablesByModuleCode.json");
                    if (File.Exists(jsonPath))
                    {
                        var json = await File.ReadAllTextAsync(jsonPath);
                        var items = System.Text.Json.JsonSerializer.Deserialize<List<TableByModuleCodeItem>>(json);
                        var config = items?.FirstOrDefault(x => x.Code == code && x.IsActive == "1");
                        if (config != null)
                        {
                            keyValue = config.Title;
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error reading system configuration value for code: {Code}", code);
                }
                return keyValue;
            }

            public class TableByModuleCodeItem
            {
                public string Title { get; set; }
                public string Code { get; set; }
                public string IsActive { get; set; }
            }

        public async Task<Status?> GetStatusByStatusCodeAsync(string statusCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(statusCode))
                {
                    _logger.LogWarning("StatusCode parameter is null or empty");
                    return null;
                }

                _logger.LogInformation("Retrieving status with StatusCode: {StatusCode}", statusCode);

                // Use AsNoTracking to avoid entity tracking conflicts and ensure the query completes fully
                var status = await _context.Status
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.StatusCode == statusCode);

                if (status == null)
                {
                    _logger.LogWarning("No status found with StatusCode: {StatusCode}", statusCode);
                }
                else
                {
                    _logger.LogInformation("Found status: {StatusName} with ID: {Id}", status.StatusName, status.Id);
                }

                return status;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving status with StatusCode: {StatusCode}", statusCode);
                throw;
            }
        }

        public async Task<Status?> GetStatusByIdAsync(int statusId)
        {
            try
            {
                _logger.LogInformation("Retrieving status with ID: {Id}", statusId);

                var status = await _context.Status
                    .FirstOrDefaultAsync(s => s.Id == statusId);

                if (status == null)
                {
                    _logger.LogWarning("No status found with ID: {Id}", statusId);
                }
                else
                {
                    _logger.LogInformation("Found status: {StatusName} with code: {StatusCode}", status.StatusName, status.StatusCode);
                }

                return status;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving status with ID: {Id}", statusId);
                throw;
            }
        }

        public async Task<List<BaseDropdownBO>> GetAllActiveStatusAsync()
        {
            try
            {
                _logger.LogInformation("Retrieving all active status records");

                var statusList = await _context.Status
                    .Select(s => new BaseDropdownBO
                    {
                        ItemID = s.Id,
                        ItemCode = s.StatusCode,
                        Item = s.StatusName
                    })
                    .ToListAsync();

                _logger.LogInformation("Retrieved {Count} status records", statusList.Count);

                return statusList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving all active status records");
                throw;
            }
        }

        public async Task<List<BaseDropdownBO>> GetCategoryItemsByCatCodeAsync(string catCode)
        {
            try
            {
                _logger.LogInformation("Retrieving category items for category code: {CatCode}", catCode);

                var categoryItems = await (from ci in _context.CategoryItems
                                         join c in _context.Categories on ci.CategoryID equals c.CategoryID
                                         where c.CategoryCode == catCode && ci.IsActive && c.IsActive
                                         orderby ci.ItemOrder ?? int.MaxValue, ci.CatItem
                                         select new BaseDropdownBO
                                         {
                                             ItemID = ci.CatItemID,
                                             ItemCode = ci.CatItemCode ?? string.Empty,
                                             Item = ci.CatItem
                                         }).ToListAsync();

                _logger.LogInformation("Retrieved {Count} category items for category code: {CatCode}", categoryItems.Count, catCode);

                return categoryItems;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving category items for category code: {CatCode}", catCode);
                throw;
            }
        }

        // Methods needed for UpdateInvRequests pattern
        public async Task<PlantIDBO?> GetPlantIDAsync(string unitID)
        {
            try
            {
                _logger.LogInformation("Getting plant ID for UnitID: {UnitID}", unitID);

                var plant = await _context.Plants
                    .FirstOrDefaultAsync(p => p.PlantReferenceID == unitID);

                if (plant == null)
                {
                    _logger.LogWarning("Plant not found for UnitID: {UnitID}", unitID);
                    return null;
                }

                return new PlantIDBO
                {
                    PlantActualID = (short)plant.PlantActualID,
                    PlantReferenceID = plant.PlantReferenceID,
                    PlantName = plant.PlantName ?? string.Empty
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting plant ID for UnitID: {UnitID}", unitID);
                throw;
            }
        }

        public async Task<USMRecordActionDetailsBO> InsertRequestBasicInfoAsync(AddRequestBasicInfoBO details)
        {
            try
            {
                InsertRequestBasicInfoRequest insertRequestBasicInfoRequest = new InsertRequestBasicInfoRequest();

                insertRequestBasicInfoRequest.IsFromSync = false;
                insertRequestBasicInfoRequest.AppCode = ApplicationCodeConstants.QRCS;
                insertRequestBasicInfoRequest.Data = details;

                return await HttpMethods.PostApiConnectionData<USMRecordActionDetailsBO>
                               (USMAPIUrls.InsertRequestBasicInfo, insertRequestBasicInfoRequest, AppSettingKeys.USMApiUrl, token, ApplicationCodeConstants.QRCS);

                _logger.LogInformation("Inserting request basic info for ModuleCode: {ModuleCode}", details.ModuleCode);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inserting request basic info for ModuleCode: {ModuleCode}", details.ModuleCode);
                throw;
            }
        }

        public async Task<StatusInfo> GetOrCreateStatusAsync(string statusName)
        {
            try
            {
                _logger.LogInformation("Getting or creating status: {StatusName}", statusName);

                var status = await _context.Status
                    .FirstOrDefaultAsync(s => s.StatusName == statusName);

                if (status == null)
                {
                    _logger.LogInformation("Status not found, would create new status: {StatusName}", statusName);
                    // For now, return a default status
                    return new StatusInfo
                    {
                        StatusID = "1",
                        StatusName = statusName,
                        StatusCode = statusName.ToUpper()
                    };
                }

                return new StatusInfo
                {
                    StatusID = status.Id.ToString(),
                    StatusName = status.StatusName,
                    StatusCode = status.StatusCode
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting or creating status: {StatusName}", statusName);
                throw;
            }
        }

        public async Task<List<TodoListFormCountDto>> GetTodoListFormsCountAsync()
        {
            try
            {
                _logger.LogInformation("Getting todo list forms count");

                // Join RequestBasicInfo and ToDoList on RequestId, group by FormId
                var query = from r in _context.RequestBasicInfos
                            join t in _context.ToDoLists on r.RequestId equals t.RequestId
                            group r by new { r.Form, r.FormId } into g
                            select new TodoListFormCountDto
                            {
                                FormTitle = g.Key.Form,
                                FormId = g.Key.FormId,
                                FormCount = g.Count(),
                                ModuleCode = string.Empty
                            };

                var result = await query.ToListAsync();
                _logger.LogInformation("Retrieved {Count} todo list form counts", result.Count);
                
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting todo list forms count");
                throw;
            }
        }

        public async Task<List<RequestBasicInfoStatusDto>> GetRequestBasicInfoByFormAsync(int formId)
        {
            try
            {
                _logger.LogInformation("Getting request basic info for FormId: {FormId}", formId);

                var query = from r in _context.RequestBasicInfos
                            where r.FormId == formId && r.IsRequestClosed == false 
                            orderby r.RequestId descending
                            select new RequestBasicInfoStatusDto
                            {
                                ModuleCode = r.ModuleCode,
                                BasicInfoId = r.RequestId,
                                FormId = r.FormId,
                                ReferenceNumber = string.Empty,
                                RequestCode = r.RequestCode,
                                Status = r.Status,
                                
                            };

                var result = await query.ToListAsync();
                _logger.LogInformation("Retrieved {Count} request basic info records for FormId: {FormId}", result.Count, formId);
                
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting request basic info for FormId: {FormId}", formId);
                throw;
            }
        }

        public async Task<RequestBasicInfoStatusDto> GetRequestBasicInfoAsync(int basicinfoId)
        {
            try
            {
                _logger.LogInformation("Getting request basic info for basicinfoId: {FormId}", basicinfoId);

                var query = from r in _context.RequestBasicInfos
                            where r.RequestId == basicinfoId
                            select new RequestBasicInfoStatusDto
                            {
                                ModuleCode = r.ModuleCode,
                                BasicInfoId = r.RequestId,
                                FormId = r.FormId,
                                ReferenceNumber = string.Empty,
                                RequestCode = r.RequestCode,
                                Status = r.Status
                            };

                var result = await query.FirstOrDefaultAsync();
                _logger.LogInformation("Retrieved {Count} request basic info record for basicinfoId", basicinfoId);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting request basic info for basicinfoId", basicinfoId);
                throw;
            }
        }
    }
}
