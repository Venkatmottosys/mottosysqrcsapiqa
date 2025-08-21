using ContentStorageService.CommonMethods;
using ContentStorageService.CommonModels;
using ContentStorageService.DbContext;
using ContentStorageService.DBModels;
using ContentStorageService.Models;
using ContentStorageService.Service;
using Microsoft.EntityFrameworkCore;

namespace ContentStorageService.Repository
{
    public class LabelPrintHistoryRepository : ILabelPrintHistoryService
    {
        private readonly AppDBContext _context;
        readonly TransResults trans;

        public LabelPrintHistoryRepository(AppDBContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            trans = JWTTokenUtility.GetUserDetails(httpContextAccessor);
        }
        
        /// <summary>
        /// Converts a JSON string's property names to camelCase including nested arrays and objects
        /// </summary>

        public async Task<SearchResults<LabelPrintHistoryBO>> GetLabelPrintHistory(LabelPrintHistoryRequestBO request)
        {
            var searchResults = new SearchResults<LabelPrintHistoryBO>
            {
                PageIndex = request.PageIndex,
                PageSize = request.PageSize
            };

            try
            {
                var query = from activity in _context.LabelActivityHistories
                           join genDetails in _context.LabelGenerationDetails
                               on activity.GenerationDetailId equals genDetails.GenerationDetailId
                           join genRegister in _context.LabelGenerationRegisters
                               on genDetails.LabelGenerationId equals genRegister.LabelGenerationId
                           join labelDetails in _context.LabelDetails
                               on genRegister.LabelId equals labelDetails.Id
                            //where (request.ApplicationId == 0 || labelDetails.ApplicationID == request.ApplicationId) &&
                            //      (request.ModuleId == 0 || labelDetails.ModuleID == request.ModuleId) &&
                            //      (!request.DateFrom.HasValue || activity.ActivityOn >= request.DateFrom) &&
                            //      (!request.DateTo.HasValue || activity.ActivityOn <= request.DateTo)
                           where activity.ActivityType == "Print" && labelDetails.LabelCode == request.LabelCode &&
                                 (!request.DateFrom.HasValue || activity.ActivityOn >= request.DateFrom) &&
                                 (!request.DateTo.HasValue || activity.ActivityOn <= request.DateTo)
                           orderby activity.ActivityOn descending
                           select new LabelPrintHistoryBO
                           {
                               LabelNameCode = labelDetails.Title,
                               ApplicationFunction = genRegister.GeneratedApplication,
                               PrintRefNo = genRegister.ReferenceNumber,
                               PrintCopyNo = activity.ActivitySequenceNumber,
                               PrintedOn = activity.ActivityOn,
                               PrintedBy = activity.ActivityByLogin,
                               Id = activity.LabelActivityId,
                               LabelCode = labelDetails.LabelCode
                           };

                // Get total count for pagination
                searchResults.TotalNumberOfRows = await query.CountAsync();

                // Apply pagination
                searchResults.SearchList = await query
                    .Skip(request.PageIndex * request.PageSize)
                    .Take(request.PageSize)
                    .ToListAsync();

                return searchResults;
            }
            catch (Exception ex)
            {
                // Log the exception if you have logging configured
                return searchResults; // Returns empty list with pagination info in case of error
            }
        }

        public async Task<SearchResults<LabelGenerationHistoryBO>> GetLabelGenerationHistory(LabelPrintHistoryRequestBO request)
        {
            var searchResults = new SearchResults<LabelGenerationHistoryBO>
            {
                PageIndex = request.PageIndex,
                PageSize = request.PageSize
            };

            try
            {
                var query = from genDetails in _context.LabelGenerationDetails
                            join genRegister in _context.LabelGenerationRegisters
                                on genDetails.LabelGenerationId equals genRegister.LabelGenerationId
                            join labelDetails in _context.LabelDetails
                                on genRegister.LabelId equals labelDetails.Id
                            where labelDetails.LabelCode == request.LabelCode &&
                                  (!request.DateFrom.HasValue || genRegister.GeneratedOn >= request.DateFrom) &&
                                  (!request.DateTo.HasValue || genRegister.GeneratedOn <= request.DateTo)
                            orderby genRegister.GeneratedOn descending
                            select new LabelGenerationHistoryBO
                            {
                                LabelNameCode = labelDetails.Title,
                                ApplicationFunction = genRegister.GeneratedApplication,
                                GenerationRefNo = genDetails.LabelRequestCode,
                                GeneratedOn = genRegister.GeneratedOn,
                                GeneratedBy = genRegister.GeneratedByLogin,
                                Id = genDetails.GenerationDetailId,
                                LabelCode = labelDetails.LabelCode,
                                DMSID = (int)genDetails.DmsId,
                                // Store the original JSON string in the raw property
                                LabelJson = genDetails.LabelJson
                            };

                // Get total count for pagination
                searchResults.TotalNumberOfRows = await query.CountAsync();

                // Apply pagination and get the results
                var results = await query
                    .Skip(request.PageIndex * request.PageSize)
                    .Take(request.PageSize)
                    .ToListAsync();
                
                searchResults.SearchList = results;
                return searchResults;
            }
            catch (Exception ex)
            {
                // Log the exception if you have logging configured
                return searchResults; // Returns empty list with pagination info in case of error
            }
        }

        public async Task<SearchResults<LabelScanHistoryBO>> GetLabelScanHistory(LabelPrintHistoryRequestBO request)
        {
            var searchResults = new SearchResults<LabelScanHistoryBO>
            {
                PageIndex = request.PageIndex,
                PageSize = request.PageSize
            };

            try
            {
                var query = from activity in _context.LabelActivityHistories
                            join genDetails in _context.LabelGenerationDetails
                                on activity.GenerationDetailId equals genDetails.GenerationDetailId
                            join genRegister in _context.LabelGenerationRegisters
                                on genDetails.LabelGenerationId equals genRegister.LabelGenerationId
                            join labelDetails in _context.LabelDetails
                                on genRegister.LabelId equals labelDetails.Id
                            //where (request.ApplicationId == 0 || labelDetails.ApplicationID == request.ApplicationId) &&
                            //      (request.ModuleId == 0 || labelDetails.ModuleID == request.ModuleId) &&
                            //      (!request.DateFrom.HasValue || activity.ActivityOn >= request.DateFrom) &&
                            //      (!request.DateTo.HasValue || activity.ActivityOn <= request.DateTo)
                            where activity.ActivityType == "Scan" && labelDetails.LabelCode == request.LabelCode &&
                                  (!request.DateFrom.HasValue || activity.ActivityOn >= request.DateFrom) &&
                                  (!request.DateTo.HasValue || activity.ActivityOn <= request.DateTo)
                            orderby activity.ActivityOn descending
                            select new LabelScanHistoryBO
                            {
                                LabelNameCode = labelDetails.Title,
                                ApplicationFunction = genRegister.GeneratedApplication,
                                ScanRefNo = genRegister.ReferenceNumber,
                                ScanAuthType = activity.ScanType,
                                ScannedOn = activity.ActivityOn,
                                ScannedBy = activity.ActivityByLogin,
                                Id = activity.LabelActivityId,
                                LabelCode = labelDetails.LabelCode,
                                
                            };

                // Get total count for pagination
                searchResults.TotalNumberOfRows = await query.CountAsync();

                // Apply pagination
                searchResults.SearchList = await query
                    .Skip(request.PageIndex * request.PageSize)
                    .Take(request.PageSize)
                    .ToListAsync();

                return searchResults;
            }
            catch (Exception ex)
            {
                // Log the exception if you have logging configured
                return searchResults; // Returns empty list with pagination info in case of error
            }
        }

        public async Task<ResponseBo> ManageLabelActivityHistory(int generationDetailId, string actvityType, string? remarks)
        {
            ResponseBo response = new ResponseBo();

            try
            {
                // Find the generation detail to ensure it exists
                var generationDetail = await _context.LabelGenerationDetails
                    .FindAsync(generationDetailId);

                if (generationDetail == null)
                {
                    response.ResultFlag = "Generation Details not found";
                }

                // Get the last sequence number for this generation detail
                int nextSequenceNumber = 1; // Default to 1 if this is the first print

                var lastActivity = await _context.LabelActivityHistories
                    .Where(a => a.GenerationDetailId == generationDetailId && a.ActivityType == actvityType)
                    .OrderByDescending(a => a.ActivitySequenceNumber)
                    .FirstOrDefaultAsync();

                if (lastActivity != null && lastActivity.ActivitySequenceNumber.HasValue)
                {
                    nextSequenceNumber = lastActivity.ActivitySequenceNumber.Value + 1;
                }

                // Create a new activity history record
                var printActivity = new LabelActivityHistory
                {
                    GenerationDetailId = generationDetailId,
                    ActivityType = ActivityTypeConstants.Print,
                    ActivityByLogin = trans.UserName,
                    ActivitySequenceNumber = nextSequenceNumber,
                    ActivityOn = DateTime.UtcNow ,
                    Remarks = remarks
                };

                _context.LabelActivityHistories.Add(printActivity);
                await _context.SaveChangesAsync();
                
            }
            catch (Exception ex)
            {
             response.ResultFlag = ex.Message;
                
            }

            return response;
        }

    }
}
