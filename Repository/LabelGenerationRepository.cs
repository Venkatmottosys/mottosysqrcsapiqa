using ContentStorageService.CommonMethods;
using ContentStorageService.CommonModels;
using ContentStorageService.CommonModels.URLs;
using ContentStorageService.DbContext;
using ContentStorageService.DBModels;
using ContentStorageService.Models;
using ContentStorageService.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql.Replication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;
using HttpMethods = ContentStorageService.Service.HttpMethods;

namespace ContentStorageService.Repository
{
    public class LabelGenerationRepository : ILabelGenerationService
    {
        private readonly AppDBContext _dbContext;
        private readonly IPDFGeneratorService _pdfGeneratorService;
        private readonly IRequestBaseService _requestBaseService;
        private readonly ILogger<LabelGenerationRepository> _logger;
        private readonly ICommonMethodsService _commonMethodsService;
        private readonly IApprovalService _approverService;
        string token;
        TransResults tr;
        private readonly IDataSourceService _datasourceService;

        public LabelGenerationRepository(
            AppDBContext dbContext, 
            IPDFGeneratorService pdfGeneratorService, 
            IHttpContextAccessor httpContextAccessor,
            IRequestBaseService requestBaseService,
            ILogger<LabelGenerationRepository> logger,ICommonMethodsService commonMethodsService,
            IDataSourceService dataSourceService, IApprovalService approvalService)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _pdfGeneratorService = pdfGeneratorService ?? throw new ArgumentNullException(nameof(pdfGeneratorService));
            _requestBaseService = requestBaseService ?? throw new ArgumentNullException(nameof(requestBaseService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            token = httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString();
            tr = JWTTokenUtility.GetUserDetails(httpContextAccessor);
            _commonMethodsService = commonMethodsService;
            _datasourceService = dataSourceService;
            _approverService = approvalService;
        }
        
        /// <summary>
        /// Gets label codes by module ID
        /// </summary>
        public async Task<List<BaseDropdownBO>> GetLabelCodesByModuleId(string moduleId)
        {
            try
            {
                if (string.IsNullOrEmpty(moduleId))
                {
                    throw new ArgumentException("Module ID cannot be null or empty", nameof(moduleId));
                }
                
                // Query to join LabelAssignmentHistory with LabelDetails
                var labelCodes = await _dbContext.LabelAssignmentHistories
                    .Where(lah => lah.ModuleId == moduleId && lah.State == StateCodeConstants.Active)
                    .Join(
                        _dbContext.LabelDetails,
                        lah => lah.LabelTitleId,
                        ld => ld.Id,
                        (lah, ld) => new BaseDropdownBO
                        {
                            ItemID = ld.Id,
                            Item = ld.Title,
                            ItemCode = ld.LabelCode
                        })
                    .ToListAsync();
                    
                return labelCodes;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving label codes for module {moduleId}: {ex.Message}", ex);
            }
        }

        public async Task<List<OtherAppsBaseBO>> GetReferenceNumberListByModuleCode(string appCode,string ModuleCode)
        {
            List<OtherAppsBaseBO> response = new List<OtherAppsBaseBO>();

            try
            {
                if(appCode == "MMIC")
                {
                    response = await HttpMethods.GetApiConnectionData<List<OtherAppsBaseBO>>(string.Format(MmicApiUrls.GetModuleRequestCodesByModuleCode, ModuleCode), AppSettingKeys.MMICApiUrl,token);
                }
            }
            catch(Exception ex)
            {

            }
            return response;
        }


        public async Task<List<QRCSPacksInfo>> GetLabelGenerationDetailsInfo(QRCSPacksRequestBO request)
        {
            List<QRCSPacksInfo> response = new List<QRCSPacksInfo>();

            try
            {
                if(request.AppCode == ApplicationCodeConstants.MMIC)
                {
                    response = await HttpMethods.GetApiConnectionData<List<QRCSPacksInfo>>(string.Format(MmicApiUrls.GetQRCSPackesByModuleCode, request.ModuleCode, request.ReferenceID), AppSettingKeys.MMICApiUrl,token);
                }
            }
            catch(System.Exception ex)
            {

            }
            return response;
        }

        /// <summary>
        /// Manages the label generation request by creating a new LabelGenerationRequest entry and generating a request code
        /// </summary>
        /// <param name="input">Label generation request data</param>
        /// <param name="labelDetailsId">The ID of the label details</param>
        /// <param name="maxResultCount">The number of labels to generate</param>
        /// <returns>A response containing the result status and generated ID</returns>
        public async Task<ResponseBo> ManageLabelGenerationRequest(LabelGenerationRequestBO input)
        {
            try
            {
                _logger.LogInformation("Starting ManageLabelGenerationRequest for labelDetailsId: {LabelDetailsId}", input.LabelId);
                
                // Get label details to retrieve plant information
                var labelDetails = await _dbContext.LabelDetails.FindAsync(input.LabelId);
                
                if (labelDetails == null)
                {
                    _logger.LogWarning("Label details with ID {LabelDetailsId} not found", input.LabelId);
                    return new ResponseBo
                    {
                        ResultFlag = ReturnCodeConstants.Failed,
                    };
                }
                
                // Step 1: Create a RequestGenerationDTO to generate a request code
                var requestBaseBo = new RequestGenerationDTO
                {
                    IsToDoList = (bool)input.IsToDoList,
                    ModuleCode = input.ModuleCode,
                    FormID = input.FormID,
                };
                
                _logger.LogInformation("Generating request basic info with ModuleCode: {ModuleCode}", input.ModuleCode);


                var plantID = await _commonMethodsService.GetPlantIDAsync(input.PlantID);

                if (plantID == null)
                {
                    _logger.LogWarning("Plant not found for UnitID: {UnitID}", input.PlantID);
                    return new ResponseBo
                    {
                        ResultFlag = ReturnCodesConstants.PlantNotFound
                    };
                }

                // Step 2: Generate a request using the service
                var requestBasicInfo = await _requestBaseService.InsertRequestbasicInfo(requestBaseBo);
                
                if (requestBasicInfo == null)
                {
                    _logger.LogWarning("Failed to generate request information for ModuleCode: {ModuleCode}", input.ModuleCode);
                    return new ResponseBo
                    {
                        ResultFlag = ReturnCodeConstants.Failed,
                    };
                }
                
                _logger.LogInformation("Successfully generated request with RequestCode: {RequestCode}, BasicInfoId: {BasicInfoId}", 
                    requestBasicInfo.RequestCode, requestBasicInfo.BasicInfoId);
                
                // Step 3: Create new label generation request entry
                var labelGenerationRequest = new LabelGenerationRequest
                {
                    RequestReferenceId = input.RequestReferenceID,
                    AppCode = input.AppCode,
                    ModuleCode = input.TargetModuleCode,
                    TargetRequestCode = input.ModuleRequestCode,
                    RequestCode = requestBasicInfo.RequestCode, // Use the generated request code
                    BasicInfoId = requestBasicInfo.BasicInfoId, // Use the generated basic info ID
                    Status = requestBasicInfo.Status, // Use the status from the request generation
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = tr?.UserName ?? "System",
                    PlantId = plantID.PlantActualID,
                    LabelCode = input.LabelCode,
                    LabelId = input.LabelId
                };

                _logger.LogInformation("Creating new LabelGenerationRequest entry with RequestReferenceId: {RequestReferenceId}, AppCode: {AppCode}", 
                    labelGenerationRequest.RequestReferenceId, labelGenerationRequest.AppCode);

                // Step 4: Add to database
                _dbContext.LabelGenerationRequests.Add(labelGenerationRequest);
                await _dbContext.SaveChangesAsync();

                _logger.LogInformation("Successfully created LabelGenerationRequest with ID: {GenerationRequestId}", 
                    labelGenerationRequest.GenerationRequestId);

                // Step 5: Return response with the new record's ID and request information
                return new ResponseBo
                {
                    ResultFlag = ReturnCodeConstants.Success,
                    ReferenceID = labelGenerationRequest.GenerationRequestId.ToString(),
                    ID = labelGenerationRequest.GenerationRequestId,
                    RequestCode = requestBasicInfo.RequestCode,
                    BasicInfoID = requestBasicInfo.BasicInfoId
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while managing label generation request. Input: {Input}, LabelDetailsId: {LabelDetailsId}",
                    System.Text.Json.JsonSerializer.Serialize(input), input.LabelId);
                return new ResponseBo
                {
                    ResultFlag = ReturnCodeConstants.Failed,
                };
            }
        }

        /// <summary>
        /// Updates an existing label generation request
        /// </summary>
        /// <param name="input">Label generation request data with ID</param>
        /// <returns>A response containing the result status</returns>
        public async Task<ResponseBo> UpdateLabelGenerationRequest(LabelGenerationRequestBO input)
        {
            try
            {
                _logger.LogInformation("Starting UpdateLabelGenerationRequest for request ID: {Id}", input.Id);
                
                if (!input.Id.HasValue)
                {
                    _logger.LogWarning("Cannot update label generation request - ID is null");
                    return new ResponseBo
                    {
                        ResultFlag = ReturnCodeConstants.Failed,
                    };
                }
                
                // Find the existing request
                var existingRequest = await _dbContext.LabelGenerationRequests
                    .FirstOrDefaultAsync(r => r.GenerationRequestId == input.Id.Value);
                
                if (existingRequest == null)
                {
                    _logger.LogWarning("Label generation request with ID {Id} not found", input.Id);
                    return new ResponseBo
                    {
                        ResultFlag = $"Label generation request with ID {input.Id} not found",
                    };
                }
                
                _logger.LogInformation("Found existing request with ID: {Id}, current status: {Status}", 
                    existingRequest.GenerationRequestId, existingRequest.Status);
                
                // Check if key properties that affect request items have changed
                bool referenceIdChanged = !string.IsNullOrEmpty(input.RequestReferenceID) && 
                    existingRequest.RequestReferenceId != input.RequestReferenceID;
                
                bool moduleCodeChanged = !string.IsNullOrEmpty(input.ModuleCode) && 
                    existingRequest.ModuleCode != input.ModuleCode;
                
                // If RequestReferenceId or ModuleCode changes, delete all associated request items
                if (referenceIdChanged || moduleCodeChanged)
                {
                    _logger.LogInformation("Key properties changed for request ID: {Id}. ReferenceID changed: {ReferenceIdChanged}, ModuleCode changed: {ModuleCodeChanged}. Removing associated request items.",
                        input.Id, referenceIdChanged, moduleCodeChanged);
                    
                    // Get existing items for this request
                    var existingItems = await _dbContext.LabelGenerationRequestItems
                        .Where(i => i.GenerationRequestId == input.Id.Value)
                        .ToListAsync();
                    
                    if (existingItems.Any())
                    {
                        _dbContext.LabelGenerationRequestItems.RemoveRange(existingItems);
                        await _dbContext.SaveChangesAsync();
                        _logger.LogInformation("Removed {Count} existing request items for generationRequestId: {GenerationRequestId}", 
                            existingItems.Count, input.Id.Value);
                    }
                }
                
                // Get plant information if needed
                int? plantId = existingRequest.PlantId;
                if (!string.IsNullOrEmpty(input.PlantID) && input.PlantID != "DEFAULT")
                {
                    var plantInfo = await _commonMethodsService.GetPlantIDAsync(input.PlantID);
                    if (plantInfo != null)
                    {
                        plantId = plantInfo.PlantActualID;
                    }
                    else
                    {
                        _logger.LogWarning("Plant not found for UnitID: {UnitID}, keeping existing plant ID", input.PlantID);
                    }
                }
                
                // Update the properties that can be modified
                existingRequest.RequestReferenceId = input.RequestReferenceID ?? existingRequest.RequestReferenceId;
                existingRequest.AppCode = input.AppCode ?? existingRequest.AppCode;
                existingRequest.ModuleCode = input.ModuleCode ?? existingRequest.ModuleCode;
                existingRequest.TargetRequestCode = input.ModuleRequestCode ?? existingRequest.TargetRequestCode;
                existingRequest.PlantId = plantId;
                
                _logger.LogInformation("Updating request with new status: {Status}", existingRequest.Status);
                
                // Save the changes
                await _dbContext.SaveChangesAsync();
                
                _logger.LogInformation("Successfully updated LabelGenerationRequest with ID: {Id}", existingRequest.GenerationRequestId);
                
                // Return response with the updated record's ID
                return new ResponseBo
                {
                    ResultFlag = ReturnCodeConstants.Success,
                    ReferenceID = existingRequest.GenerationRequestId.ToString(),
                    ID = existingRequest.GenerationRequestId,
                    RequestCode = existingRequest.RequestCode,
                    BasicInfoID = existingRequest.BasicInfoId,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating label generation request. Input: {Input}",
                    System.Text.Json.JsonSerializer.Serialize(input));
                return new ResponseBo
                {
                    ResultFlag = ReturnCodeConstants.Failed,
                };
            }
        }
        
        /// <summary>
        /// Gets label generation request information by basicInfoId
        /// </summary>
        /// <param name="basicInfoId">The ID of the basic info record</param>
        /// <returns>Label generation request information</returns>
        public async Task<LabelGenerationRequestBO> GetLabelGenerationRequestInfo(int basicInfoId)
        {
            try
            {
                _logger.LogInformation("Getting label generation request info for basicInfoId: {BasicInfoId}", basicInfoId);
                
                // Find the request by basicInfoId
                var request = await _dbContext.LabelGenerationRequests
                    .FirstOrDefaultAsync(r => r.BasicInfoId == basicInfoId);
                
                if (request == null)
                {
                    _logger.LogWarning("No label generation request found for basicInfoId: {BasicInfoId}", basicInfoId);
                    return null;
                }
                
                _logger.LogInformation("Found label generation request with ID: {Id} for basicInfoId: {BasicInfoId}", 
                    request.GenerationRequestId, basicInfoId);
                
                // Find label details associated with this request (if any)
                string labelCode = string.Empty;
                string labelTitle = string.Empty;
                var labelDetails = await _dbContext.LabelDetails
                    .FirstOrDefaultAsync(ld => ld.BasicInfoID == basicInfoId);
                
                if (labelDetails != null)
                {
                    labelCode = labelDetails.LabelCode;
                    labelTitle = labelDetails.Title;
                    _logger.LogInformation("Found associated label details with code: {LabelCode}, title: {Title}", 
                        labelCode, labelTitle);
                }

                var requestedItems = await _dbContext.LabelGenerationRequestItems.Where(x => x.GenerationRequestId == request.GenerationRequestId).Select(x => x.RequestedLineItemId).ToListAsync();

                // Map the entity to the BO
                var result = new LabelGenerationRequestBO
                {
                    Id = request.GenerationRequestId,
                    LabelId = request.LabelId,
                    LabelCode = request.LabelCode,
                    AppCode = request.AppCode,
                    TargetModuleCode = request.ModuleCode,
                    ModuleRequestCode = request.TargetRequestCode,
                    RequestReferenceID = request.RequestReferenceId,
                    //PlantID = request.PlantId?.ToString(),
                    RequestedItems = requestedItems,
                };
                
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting label generation request info for basicInfoId: {BasicInfoId}", 
                    basicInfoId);
                return null;
            }
        }

        /// <summary>
        /// Manages the label generation request items by saving them to the database
        /// </summary>
        /// <param name="input">Contains GenerationRequestId and a list of RequestedLineItemIds</param>
        /// <returns>A response containing the result status</returns>
        public async Task<ResponseBo> ManageLabelGenerationRequestItems(LabelGenerationRequestItemBO input)
        {
            try
            {
                _logger.LogInformation("Starting ManageLabelGenerationRequestItems for generationRequestId: {GenerationRequestId}", 
                    input.GenerationRequestId);

                var responseBo = new ResponseBo();

                // Check if the generation request exists
                var generationRequest = await _dbContext.LabelGenerationRequests
                    .FirstOrDefaultAsync(r => r.GenerationRequestId == input.GenerationRequestId);

                if (generationRequest == null)
                {
                    _logger.LogWarning("Generation request not found for ID: {GenerationRequestId}", input.GenerationRequestId);
                    responseBo.ResultFlag = "Generation request not found";
                    responseBo.ResultType = "Generation request not found";
                    return responseBo;
                }

                // Clear any existing items for this request
                var existingItems = await _dbContext.LabelGenerationRequestItems
                    .Where(i => i.GenerationRequestId == input.GenerationRequestId)
                    .ToListAsync();

                if (existingItems.Any())
                {
                    _dbContext.LabelGenerationRequestItems.RemoveRange(existingItems);
                    await _dbContext.SaveChangesAsync();
                    _logger.LogInformation("Removed {Count} existing request items for generationRequestId: {GenerationRequestId}", 
                        existingItems.Count, input.GenerationRequestId);
                }

                // Add the new items
                var newItems = input.RequestedLineItemIds.Select(lineItemId => new LabelGenerationRequestItem
                {
                    GenerationRequestId = input.GenerationRequestId,
                    RequestedLineItemId = lineItemId,
                    CreatedOn = DateTime.UtcNow
                }).ToList();

                await _dbContext.LabelGenerationRequestItems.AddRangeAsync(newItems);
                await _dbContext.SaveChangesAsync();

                _logger.LogInformation("Successfully added {Count} request items for generationRequestId: {GenerationRequestId}", 
                    newItems.Count, input.GenerationRequestId);

                // Set the response
                responseBo.ResultFlag = ReturnCodesConstants.Success;
                responseBo.ID = input.GenerationRequestId;
                responseBo.ReferenceID = generationRequest.RequestReferenceId;

                return responseBo;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while managing label generation request items for generationRequestId: {GenerationRequestId}", 
                    input.GenerationRequestId);
                return new ResponseBo
                {
                    ResultFlag = $"An error occurred: {ex.Message}"
                    
                };
            }
        }

        public async Task<ResponseBo> ManageAutoLabelGeneration(LabelGenerateBO request)
        {
            ResponseBo response = new ResponseBo();

            try
            {

                var labelID = await _dbContext.LabelDetails.Where(x => x.LabelCode == request.LabelCode).Select(x => x.Id).FirstOrDefaultAsync();

                var labelGenerationRequestBO = new LabelGenerationRequestBO()
                {
                    AppCode = request.AppCode,
                    IsToDoList = false,
                    LabelCode = request.LabelCode,
                    ModuleCode = ModuleCodesConstants.LABEL_GENERATION,
                    TargetModuleCode = request.ModuleCode,
                    ModuleRequestCode = request.RequestCode,
                    PlantID = tr.UnitID,
                    FormID = 8,
                    LabelId = labelID,
                    RequestReferenceID = request.RequestID
                };

              var result =  await ManageLabelGenerationRequest(labelGenerationRequestBO);

                if(result.ID != null)
                {
                    var requestItems = new LabelGenerationRequestItemBO()
                    {
                        GenerationRequestId = (int)result.ID,
                        RequestedLineItemIds = request.ItemReferenceIDs
                    };

                    await ManageLabelGenerationRequestItems(requestItems);

                    var confirmApproval = new RequestApprovalBO()
                    {
                        Action = ActionCodeConstants.Approved,
                        BasicInfoId = (int)result.BasicInfoID,
                        ModuleCode = ModuleCodesConstants.LABEL_GENERATION,
                        RequestId = (int)result.ID,
                        Status = StatusNamesConstants.Active,
                        StatusCode = StatusCodeConstants.Active
                    };

                    await _approverService.ConfirmRequestAsync(confirmApproval);
                }
            }
            catch(Exception ex)
            {

            }

            return response;
        }

        public async Task<SearchResults<SearchLabelGenerationRequestResult>> SearchLabelGenerationRequest(SearchLabelGenerationRequestFilter filter)
        {
            var searchResults = new SearchResults<SearchLabelGenerationRequestResult>();

            try
            {
                _logger.LogInformation("Starting SearchLabelGenerationRequest with filter: {@Filter}", filter);

                // Start with base query from LabelGenerationRequest table with joins
                var query = from lgr in _dbContext.LabelGenerationRequests
                           join ld in _dbContext.LabelDetails 
                           on lgr.LabelId equals ld.Id into labelGroup
                           from label in labelGroup.DefaultIfEmpty()
                           select new { lgr, label };

                // Apply AppCode filter
                if (!string.IsNullOrEmpty(filter.AppCode))
                {
                    query = query.Where(x => x.lgr.AppCode != null && x.lgr.AppCode.Contains(filter.AppCode));
                }

                // Apply ModuleCode filter
                if (!string.IsNullOrEmpty(filter.ModuleCode))
                {
                    query = query.Where(x => x.lgr.ModuleCode != null && x.lgr.ModuleCode.Contains(filter.ModuleCode));
                }

                // Apply advance search across multiple fields
                if (!string.IsNullOrEmpty(filter.AdvanceSearch))
                {
                    query = query.Where(x => 
                        (x.lgr.RequestCode != null && x.lgr.RequestCode.Contains(filter.AdvanceSearch)) ||
                        (x.lgr.RequestReferenceId != null && x.lgr.RequestReferenceId.Contains(filter.AdvanceSearch)) ||
                        (x.lgr.AppCode != null && x.lgr.AppCode.Contains(filter.AdvanceSearch)) ||
                        (x.lgr.ModuleCode != null && x.lgr.ModuleCode.Contains(filter.AdvanceSearch)) ||
                        (x.lgr.LabelCode != null && x.lgr.LabelCode.Contains(filter.AdvanceSearch)) ||
                        (x.label.Title != null && x.label.Title.Contains(filter.AdvanceSearch)) ||
                        (x.lgr.CreatedBy != null && x.lgr.CreatedBy.Contains(filter.AdvanceSearch)));
                }

                // Get total count before pagination
                var totalCount = await query.CountAsync();

                // Apply ordering and pagination
                var searchResult = await query
                    .OrderByDescending(x => x.lgr.CreatedOn)
                    .Skip(filter.PageIndex * filter.PageSize)
                    .Take(filter.PageSize)
                    .Select(x => new SearchLabelGenerationRequestResult
                    {
                        ID = x.lgr.GenerationRequestId,
                        RequestCode = x.lgr.RequestCode ?? "",
                        GenerationRefNo = x.lgr.TargetRequestCode ?? "",
                        ApplicationFunction = $"{x.lgr.AppCode}/{x.lgr.ModuleCode}",
                        LabelNameCode = x.label != null ? $"{x.label.Title}/{x.lgr.LabelCode}" : x.lgr.LabelCode ?? "",
                        GeneratedBy = x.lgr.CreatedBy ?? "System",
                        GeneratedOn = x.lgr.CreatedOn,
                        Status = x.lgr.Status ?? "Unknown",
                        LabelCode = x.lgr.LabelCode
                    })
                    .ToListAsync();

                searchResults.SearchList = searchResult;
                searchResults.TotalNumberOfRows = totalCount;
                searchResults.PageIndex = filter.PageIndex;
                searchResults.PageSize = filter.PageSize;

                _logger.LogInformation("Search completed. Found {TotalCount} records, returning {ReturnedCount} records",
                    totalCount, searchResult.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while searching label generation requests with filter: {@Filter}", filter);
                searchResults.SearchList = new List<SearchLabelGenerationRequestResult>();
                searchResults.TotalNumberOfRows = 0;
            }

            return searchResults;
        }
    }
}
