using ContentStorageService.CommonModels;
using ContentStorageService.DbContext;
using ContentStorageService.DBModels;
using ContentStorageService.Models;
using ContentStorageService.Service;
using Microsoft.EntityFrameworkCore;
using HttpMethods = ContentStorageService.Service.HttpMethods;

namespace ContentStorageService.Repository
{
    public class LabelDetailsService : ILabelDetailsService
    {
        private readonly AppDBContext _context;
        private readonly ILogger<LabelDetailsService> _logger;
        private readonly IWebHostEnvironment _environment;
        private readonly ICommonMethodsService _commonMethodsService;
        private readonly IRequestBaseService _requestBaseService;

        public LabelDetailsService(AppDBContext context, ILogger<LabelDetailsService> logger,
            IWebHostEnvironment environment, ICommonMethodsService commonMethodsService, IRequestBaseService requestBaseService
            )
        {
            _context = context;
            _logger = logger;
            _environment = environment;
            _commonMethodsService = commonMethodsService;
            _requestBaseService = requestBaseService;

        }

        public async Task<ResponseBo> ManageEffectiveDate(ManageEffectiveDateBO input)
        {
            var response = new ResponseBo();
            try
            {
                var labelDetail = await _context.LabelDetails.FirstOrDefaultAsync(x => x.Id == input.RequestID);
                if (labelDetail != null)
                {
                    labelDetail.EffectiveDate = input.EffectiveDate;
                    _context.LabelDetails.Update(labelDetail);
                    await _context.SaveChangesAsync();
                    response.ResultFlag = ReturnCodesConstants.Success;
                    response.ResultType = "Success";
                }
                else
                {
                    response.ResultFlag = ReturnCodesConstants.Error;
                    response.ResultType = "LabelDetails not found";
                }
            }
            catch (Exception ex)
            {
                response.ResultFlag = ReturnCodesConstants.Error;
                response.ResultType = ex.Message;
            }
            return response;
        }

        public async Task<ResponseBo> SaveLabelDetailsAsync(LabelDetailsRequest request)
        {
            try
            {


                var existingRecord = await _context.LabelDetails
                    .FirstOrDefaultAsync(ld => (ld.LabelCode == request.LabelCode || ld.Title == request.Title) && ld.IsActive);

                if (existingRecord != null)
                {
                    if (existingRecord.LabelCode == request.LabelCode)
                    {
                        _logger.LogWarning("Label code {LabelCode} already exists", request.LabelCode);
                        return new ResponseBo
                        {
                            ResultFlag = "Label code already exists"
                        };
                    }
                    else
                    {
                        _logger.LogWarning("Title {Title} already exists", request.Title);
                        return new ResponseBo
                        {
                            ResultFlag = "Title already exists"
                        };
                    }
                }

                _logger.LogInformation("Starting SaveLabelDetailsAsync with LabelTypeId: {LabelTypeId}", request.LabelTypeId);

                // Step 1: Get Plant ID similar to MottosysInvAPI
                var plantID = await _commonMethodsService.GetPlantIDAsync(request.PlantID ?? "DEFAULT_UNIT");

                if (plantID == null)
                {
                    _logger.LogWarning("Plant not found for UnitID: {UnitID}", request.PlantID);
                    return new ResponseBo
                    {
                        ResultFlag = ReturnCodesConstants.PlantNotFound
                    };
                }

                RequestGenerationDTO requestBaseBo = new RequestGenerationDTO()
                {
                    IsToDoList = true,
                    ModuleCode = request.ModuleCode,
                    FormID = request.FormID,
                };

                var requestBasicInfo = await _requestBaseService.InsertRequestbasicInfo(requestBaseBo);

                // Validate that the label type exists
                var labelType = await _context.LabelTypes.FindAsync(request.LabelTypeId);
                _logger.LogInformation("LabelType lookup result: {LabelType}", labelType != null ? "Found" : "Not Found");

                if (labelType == null)
                {
                    _logger.LogWarning("LabelType with ID {LabelTypeId} not found", request.LabelTypeId);
                    return new ResponseBo
                    {
                        ResultFlag = ReturnCodesConstants.InvalidLabelType
                    };
                }

                _logger.LogInformation("Found LabelType: {LabelTypeName}", labelType.Name);

                // Check if label code or title already exists


                // Step 5: Create Label Details with Request Info
                var labelDetails = new LabelDetails
                {
                    LabelTypeId = request.LabelTypeId,
                    LabelType = labelType.Name,
                    Title = request.Title,
                    LabelCode = request.LabelCode,
                    Size = request.Size,
                    Remarks = request.Remarks,
                    SpecimenFilePath = null,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    RequestCode = requestBasicInfo.RequestCode,
                    BasicInfoID = requestBasicInfo.BasicInfoId,
                    PlantID = plantID.PlantActualID,
                    Status = requestBasicInfo.Status,
                    VersionNumber = request.VersionNumber,
                    FormatNumber = request.FormatNumber,
                    EffectiveDate = request.EffectiveDate,
                    StatusCode = requestBasicInfo.StutusCode
                };

                _context.LabelDetails.Add(labelDetails);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Label details created successfully with ID: {Id}", labelDetails.Id);

                return new ResponseBo
                {
                    ID = labelDetails.Id, // Convert int to string for compatibility
                    ResultFlag = ReturnCodesConstants.Success,
                    RequestCode = requestBasicInfo.RequestCode,
                    BasicInfoID = requestBasicInfo.BasicInfoId
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while saving label details. Request: {Request}",
                    System.Text.Json.JsonSerializer.Serialize(request));
                return new ResponseBo
                {
                    ResultFlag = $"An error occurred while saving label details: {ex.Message}"
                };
            }
        }

        public async Task<ResponseBo> UpdateLabelDetailsAsync(int id, LabelDetailsRequest request)
        {
            try
            {
                // Convert string id to int

                var existingLabelDetails = await _context.LabelDetails
                    .FirstOrDefaultAsync(ld => ld.Id == id && ld.IsActive);

                if (existingLabelDetails == null)
                {
                    return new ResponseBo
                    {
                        ResultFlag = "Label details not found"
                    };
                }

                // Validate that the label type exists
                var labelType = await _context.LabelTypes.FindAsync(request.LabelTypeId);
                if (labelType == null)
                {
                    return new ResponseBo
                    {
                        ResultFlag = "Invalid label type specified"
                    };
                }

                // Check if label code or title already exists for other records
                var duplicateRecord = await _context.LabelDetails
                    .FirstOrDefaultAsync(ld => (ld.LabelCode == request.LabelCode || ld.Title == request.Title) && ld.Id != id && ld.IsActive);

                if (duplicateRecord != null)
                {
                    if (duplicateRecord.LabelCode == request.LabelCode)
                    {
                        return new ResponseBo
                        {
                            ResultFlag = "Label code already exists"
                        };
                    }
                    else
                    {
                        return new ResponseBo
                        {
                            ResultFlag = "Title already exists"
                        };
                    }
                }

                // Update the existing record
                existingLabelDetails.LabelTypeId = request.LabelTypeId;
                existingLabelDetails.LabelType = labelType.Name;
                existingLabelDetails.Title = request.Title;
                existingLabelDetails.LabelCode = request.LabelCode;
                existingLabelDetails.Size = request.Size;
                existingLabelDetails.Remarks = request.Remarks;
                existingLabelDetails.UpdatedAt = DateTime.UtcNow;
                existingLabelDetails.SpecimenFileID = request.specimenFileID;
                existingLabelDetails.SpecimenFileRemarks = request.specimenFileRemarks;
                existingLabelDetails.VersionNumber = request.VersionNumber;
                existingLabelDetails.FormatNumber = request.FormatNumber;
                existingLabelDetails.EffectiveDate = request.EffectiveDate;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Label details updated successfully with ID: {Id}", id);

                return new ResponseBo
                {
                    ID = existingLabelDetails.Id, // Convert int to string for compatibility
                    ResultFlag = CommonConstants.Success,

                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating label details with ID: {Id}", id);
                return new ResponseBo
                {
                    ResultFlag = "An error occurred while updating label details"
                };
            }
        }

        public async Task<LabelDetails?> GetLabelDetailsByIdAsync(int id)
        {
            try
            {
                // This method searches by BasicInfoID (string), so no conversion needed
                return await _context.LabelDetails
                    .Include(ld => ld.LabelTypeEntity)
                    .FirstOrDefaultAsync(ld => ld.BasicInfoID == Convert.ToInt16(id) && ld.IsActive);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving label details with ID: {Id}", id);
                return null;
            }
        }

        public async Task<IEnumerable<LabelDetails>> GetLabelDetailsByTypeIdAsync(int labelTypeId)
        {
            try
            {
                _logger.LogInformation("Retrieving label details for LabelTypeId: {LabelTypeId}", labelTypeId);

                return await _context.LabelDetails
                    .Include(ld => ld.LabelTypeEntity)
                    .Where(ld => ld.LabelTypeId == labelTypeId && ld.IsActive && ld.StatusCode == "ACT")
                    .OrderBy(ld => ld.Title)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving label details for LabelTypeId: {LabelTypeId}", labelTypeId);
                return new List<LabelDetails>();
            }
        }

        public async Task<SearchResults<SearchLabelDetailsResult>> SearchLabelDetailsAsync(SearchLabelDetailsFilter filter)
        {
            SearchResults<SearchLabelDetailsResult> searchResults = new SearchResults<SearchLabelDetailsResult>();

            try
            {
                _logger.LogInformation("Starting search for label details with filter: {@Filter}", filter);

                var query = _context.LabelDetails
                    .Include(ld => ld.LabelTypeEntity)
                    .Where(ld => ld.IsActive);

                // Apply filters
                if (!string.IsNullOrEmpty(filter.ReferenceNumber))
                {
                    query = query.Where(ld => ld.RequestCode != null && ld.RequestCode.Contains(filter.ReferenceNumber));
                }

                if (filter.LabelTypeId != null && filter.LabelTypeId != 0)
                {
                    query = query.Where(ld => ld.LabelTypeId == filter.LabelTypeId);
                }

                if (!string.IsNullOrEmpty(filter.LabelName))
                {
                    query = query.Where(ld => ld.Title.Contains(filter.LabelName));
                }

                if (!string.IsNullOrEmpty(filter.LabelCode))
                {
                    query = query.Where(ld => ld.LabelCode.Contains(filter.LabelCode));
                }

                if (!string.IsNullOrEmpty(filter.Status))
                {
                    query = query.Where(ld => ld.Status == filter.Status);
                }

                if (!string.IsNullOrEmpty(filter.UnitId))
                {
                    query = query.Where(ld => ld.PlantID != null);
                }

                if (filter.SizeId != null && filter.SizeId > 0)
                {
                    query = query.Where(ld => ld.Size != null);
                }

                if (filter.CreatedOnFrom.HasValue)
                {
                    query = query.Where(ld => ld.CreatedAt >= filter.CreatedOnFrom.Value);
                }

                if (filter.CreatedOnTo.HasValue)
                {
                    var toDate = filter.CreatedOnTo.Value.AddDays(1);
                    query = query.Where(ld => ld.CreatedAt <= toDate);
                }

                // Note: ApplicationId and ModuleId are not directly stored in LabelDetails table
                // These might need to be joined with other tables or stored differently
                if (!string.IsNullOrEmpty(filter.ApplicationId))
                {
                    // TODO: Implement ApplicationId filtering when the relationship is clarified
                    _logger.LogWarning("ApplicationId filtering not yet implemented");
                }

                if (!string.IsNullOrEmpty(filter.ModuleId))
                {
                    // TODO: Implement ModuleId filtering when the relationship is clarified
                    _logger.LogWarning("ModuleId filtering not yet implemented");
                }

                if (!string.IsNullOrEmpty(filter.AdvanceSearch))
                {
                    query = query.Where(ld => ld.RequestCode != null && ld.RequestCode.Contains(filter.AdvanceSearch));
                }

                // Advanced search - search across multiple fields
                //if (!string.IsNullOrEmpty(filter.AdvanceSearch))
                //{
                //    query = query.Where(ld => 
                //        ld.Title.Contains(filter.AdvanceSearch) ||
                //        ld.LabelCode.Contains(filter.AdvanceSearch) ||
                //        (ld.LabelType != null && ld.LabelType.Contains(filter.AdvanceSearch)) ||
                //        (ld.Remarks != null && ld.Remarks.Contains(filter.AdvanceSearch)));
                //}

                // Get total count before pagination
                var totalCount = await query.CountAsync();

                // Apply ordering and pagination
                var searchResult = await query
                    .OrderByDescending(ld => ld.CreatedAt)
                    .Skip(filter.PageIndex * filter.PageSize)
                    .Take(filter.PageSize)
                    .Select(ld => new SearchLabelDetailsResult
                    {
                        Id = ld.Id,
                        LabelTypeId = ld.LabelTypeId,
                        LabelType = ld.LabelType ?? string.Empty,
                        Title = ld.Title,
                        LabelCode = ld.LabelCode,
                        Size = ld.Size,
                        Remarks = ld.Remarks,
                        CreatedAt = ld.CreatedAt,
                        UpdatedAt = ld.UpdatedAt,
                        RequestCode = ld.RequestCode,
                        BasicInfoID = ld.BasicInfoID,
                        PlantID = ld.PlantID,
                        IsActive = ld.IsActive,
                        SpecimenFilePath = ld.SpecimenFilePath,
                        SpecimenFileID = ld.SpecimenFileID,
                        SpecimenFileRemarks = ld.SpecimenFileRemarks,
                        Status = ld.Status,
                        StatusCode = ld.StatusCode,
                        EffectiveDate = ld.EffectiveDate,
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
                _logger.LogError(ex, "Error occurred while searching label details with filter: {@Filter}", filter);
                searchResults.SearchList = new List<SearchLabelDetailsResult>();
                searchResults.TotalNumberOfRows = 0;
            }

            return searchResults;
        }

        public async Task<ResponseBo> StoreLabelMetaDataAsync(List<LabelMetaDataBO> labelMetaDataList)
        {
            try
            {
                _logger.LogInformation("Starting to store {Count} label metadata records", labelMetaDataList?.Count ?? 0);

                // Validate input
                if (labelMetaDataList == null || !labelMetaDataList.Any())
                {
                    _logger.LogWarning("Label metadata list is null or empty");
                    return new ResponseBo
                    {
                        ResultFlag = "No label metadata provided to store"
                    };
                }

                var labelIds = labelMetaDataList.Select(m => m.RequestId).Distinct().ToList();
                var existingLabels = await _context.LabelDetails
                    .Where(ld => labelIds.Contains(ld.Id))
                    .Select(ld => ld.Id)
                    .ToListAsync();

                var missingLabelIds = labelIds.Except(existingLabels).ToList();
                if (missingLabelIds.Any())
                {
                    _logger.LogWarning("Some label IDs do not exist: {MissingIds}", string.Join(", ", missingLabelIds));
                    return new ResponseBo
                    {
                        ResultFlag = $"Label IDs not found: {string.Join(", ", missingLabelIds)}"
                    };
                }

                // Remove existing metadata for these labels (if updating)
                if (labelIds.Count == 1)
                {
                    var existingMetadata = _context.LabelMetaData
                        .Where(lm => lm.RequestId == labelIds.First());

                    if (await existingMetadata.AnyAsync())
                    {
                        _context.LabelMetaData.RemoveRange(existingMetadata);
                        _logger.LogInformation("Removed existing metadata for label ID: {LabelId}", labelIds.First());
                    }
                }

                var labellist = labelMetaDataList.Select(x => new LabelMetaData()
                {
                    Height = x.Height,
                    StaticValue = x.StaticValue,
                    DataSourceInputId = x.DataSourceInputId,
                    IsStatic = x.IsStatic,
                    RequestId = x.RequestId,
                    Width = x.Width,
                    Xcoordinate = x.Xcoordinate,
                    Ycoordinate = x.Ycoordinate,
                    IsQRCode = x.IsQRCode,
                }).ToList();

                // Add all metadata records
                await _context.LabelMetaData.AddRangeAsync(labellist);

                // Save changes
                var savedCount = await _context.SaveChangesAsync();

                _logger.LogInformation("Successfully stored {SavedCount} label metadata records", savedCount);

                return new ResponseBo
                {
                    ResultFlag = ReturnCodesConstants.Success,
                    //ID = savedCount.ToString()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error storing label metadata");
                return new ResponseBo
                {
                    ResultFlag = "An error occurred while storing label metadata"
                };
            }
        }


        public async Task<List<LabelMetaDataResponseBO>> GetLabelMetaDataByLabelIdAsync(int labelId, bool isFromView)
        {
            var result = new List<LabelMetaDataResponseBO>();

            _logger.LogInformation("Retrieving label metadata for LabelId: {LabelId}", labelId);

            if (labelId <= 0)
            {
                _logger.LogWarning("Invalid LabelId provided: {LabelId}", labelId);
                return result;
            }

            var labelExists = await _context.LabelDetails.AnyAsync(ld => ld.Id == labelId);
            if (!labelExists)
            {
                _logger.LogWarning("Label with ID {LabelId} does not exist", labelId);
                return result;
            }

            var labelDetails = await _context.LabelDetails.Where(x => x.Id == labelId).FirstOrDefaultAsync();

            var metaDataList = await _context.LabelMetaData
                .Where(lm => lm.RequestId == labelId)
                .OrderBy(lm => lm.Ycoordinate)
                .ThenBy(lm => lm.Xcoordinate)
                .ToListAsync();

            string labelSize = await _context.CategoryItems.Where(x => x.CatItemID == labelDetails.LabelTypeId).Select(x => x.CatItem).FirstOrDefaultAsync();

            foreach (var meta in metaDataList)
            {
                var response = new LabelMetaDataResponseBO
                {
                    Id = meta.Id,
                    RequestId = meta.RequestId,
                    Xcoordinate = meta.Xcoordinate,
                    Ycoordinate = meta.Ycoordinate,
                    Height = meta.Height,
                    Width = meta.Width,
                    IsStatic = meta.IsStatic,
                    StaticValue = meta.StaticValue ?? null,
                    LabelSize = labelSize,
                    IsQRCode = meta.IsQRCode
                };

                if (meta.IsStatic || (bool)meta.IsQRCode)
                {
                    // Example: use StaticValue as category code

                    var tds = await _context.CategoryItems.Where(x => x.CatItemID == meta.DataSourceInputId).FirstOrDefaultAsync();

                    if (tds != null)
                    {
                        if (isFromView)
                        {
                            response.DataItem = new BaseDropdownBO
                            {
                                ItemID = tds.CatItemID,
                                ItemCode = meta.StaticValue,
                                Item = meta.StaticValue
                            };
                        }
                        else
                        {
                            response.DataItem = new BaseDropdownBO
                            {
                                ItemID = tds.CatItemID,
                                ItemCode = tds.CatItemCode,
                                Item = tds.CatItem
                            };
                        }
                    }
                }
                else
                {
                    // Use DataSourceInputId to get TableDataSources
                    if (meta.DataSourceInputId != null)
                    {
                        var tds = await _context.TableDataSources.FirstOrDefaultAsync(t => t.Id == meta.DataSourceInputId);
                        if (tds != null)
                        {
                            response.DataItem = new BaseDropdownBO
                            {
                                ItemID = tds.Id,
                                ItemCode = tds.PlaceHolder,
                                Item = tds.PropertyName
                            };
                        }
                    }
                }

                result.Add(response);
            }

            _logger.LogInformation("Returning {Count} label metadata response objects for LabelId: {LabelId}", result.Count, labelId);
            return result;
        }

        public async Task<LabelDetailsByCodeResponseBO?> GetLabelDetailsByLabelCode(string labelCode, int? generationRequestID)
        {
            try
            {
                _logger.LogInformation("Retrieving label details for LabelCode: {LabelCode}", labelCode);

                if (string.IsNullOrEmpty(labelCode))
                {
                    _logger.LogWarning("LabelCode is null or empty");
                    return new LabelDetailsByCodeResponseBO();
                }

                var labelDetails = await _context.LabelDetails
                    .Include(ld => ld.LabelTypeEntity)
                    .FirstOrDefaultAsync(ld => ld.LabelCode == labelCode && ld.IsActive);

                if (labelDetails == null)
                {
                    _logger.LogWarning("Label with code {LabelCode} not found", labelCode);
                    return new LabelDetailsByCodeResponseBO();
                }

                var assignment = await _context.LabelAssignmentHistories.Where(x => x.LabelTitleId == labelDetails.Id && x.State == "ACTIVE").FirstOrDefaultAsync();

                if(assignment == null)
                {
                    return new LabelDetailsByCodeResponseBO();
                }

                var response = new LabelDetailsByCodeResponseBO
                {
                    LabelType = labelDetails.LabelType ?? string.Empty,
                    LabelNameCode = $"{labelDetails.Title}/{labelDetails.LabelCode}",
                    ApplicationFunction = $"{assignment.Application}/{assignment.ModuleName}", // Using RequestCode as ApplicationFunction
                    LabelReferenceNo = labelDetails.RequestCode ?? string.Empty,
                    CreatedBy = "System", // You can enhance this to get actual user from audit fields
                    CreatedOn = labelDetails.CreatedAt,
                    LabelID = labelDetails.Id
                };

                if(generationRequestID != null)
                {
                    response.GenerationRequestCode = await _context.LabelGenerationRequests.Where(x => x.GenerationRequestId == generationRequestID).Select(x => x.RequestCode).FirstOrDefaultAsync();
                }

                _logger.LogInformation("Successfully retrieved label details for LabelCode: {LabelCode}", labelCode);
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving label details for LabelCode: {LabelCode}", labelCode);
                return null;
            }
        }

        public async Task<List<LabelMetaDataResponseBO>> GetLabelMetaDataByLabelCode(string labelCode)
        {
            try
            {
                _logger.LogInformation("Retrieving label metadata for LabelCode: {LabelCode}", labelCode);

                if (string.IsNullOrEmpty(labelCode))
                {
                    _logger.LogWarning("LabelCode is null or empty");
                    return new List<LabelMetaDataResponseBO>();
                }

                // Get the primary key (Id) from LabelDetails table using the labelCode
                var labelDetails = await _context.LabelDetails
                    .FirstOrDefaultAsync(ld => ld.LabelCode == labelCode && ld.IsActive);

                if (labelDetails == null)
                {
                    _logger.LogWarning("Label with code {LabelCode} not found", labelCode);
                    return new List<LabelMetaDataResponseBO>();
                }

                // Call the existing GetLabelMetaDataByLabelIdAsync method with the found primary key
                var metaDataResponse = await GetLabelMetaDataByLabelIdAsync(labelDetails.Id, true);

                _logger.LogInformation("Successfully retrieved {Count} metadata records for LabelCode: {LabelCode}",
                    metaDataResponse.Count, labelCode);

                return metaDataResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving label metadata for LabelCode: {LabelCode}", labelCode);
                return new List<LabelMetaDataResponseBO>();
            }
        }

        public async Task<ResponseBo> UpdateRequestStatus(UpdateRequestStatusBO obj)
        {
            var response = new ResponseBo();
            try
            {
                var labelDetail = await _context.LabelDetails.FirstOrDefaultAsync(x => x.Id == obj.RequestId);
                if (labelDetail != null)
                {
                    labelDetail.Status = obj.Status;
                    labelDetail.StatusCode = obj.StatusCode;
                    _context.LabelDetails.Update(labelDetail);
                    await _context.SaveChangesAsync();
                    response.ResultFlag = ReturnCodesConstants.Success;
                    response.ResultType = "Success";
                }
                else
                {
                    response.ResultFlag = ReturnCodesConstants.Error;
                    response.ResultType = "LabelDetails not found";
                }
            }
            catch (Exception ex)
            {
                response.ResultFlag = ReturnCodesConstants.Error;
                response.ResultType = ex.Message;
            }
            return response;

        }

        public async Task<LabelBasicDetailsResponseBO> GetLabelBasicDetailsByLabelID(int labelId)
        {
            var response = new LabelBasicDetailsResponseBO();

            try
            {
                // Get label details from LabelDetails table
                var labelDetail = await _context.LabelDetails
                    .FirstOrDefaultAsync(x => x.Id == labelId);

                if (labelDetail == null)
                {
                    response.Size = new BaseDropdownBO();
                    response.LabelCode = "Label not found";
                    return response;
                }

                // Get size information from CategoryItems using LabelSizeId as CatItemID
                var sizeInfo = await _context.CategoryItems
                    .FirstOrDefaultAsync(x => x.CatItemID == labelDetail.Size);

                // Create BaseDropdownBO for Size
                response.Size = new BaseDropdownBO
                {
                    Item = sizeInfo.CatItem,
                    ItemCode = sizeInfo.CatItemCode,
                    ItemID = labelDetail.Size,
                };

                response.LabelCode = labelDetail.LabelCode ?? "";
            }
            catch (Exception ex)
            {
                response.Size = new BaseDropdownBO();
                
                response.LabelCode = "Error retrieving label code";
                // You might want to log the exception here
                _logger.LogError(ex, "Error in GetLabelBasicDetailsByLabelID for labelId: {LabelId}", labelId);
            }

            return response;
        }

    }
}
