using Azure;
using ContentStorageService.CommonModels;
using ContentStorageService.DbContext;
using ContentStorageService.DBModels;
using ContentStorageService.Models;
using ContentStorageService.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContentStorageService.Repository
{
    public class LabelAssignmentService : ILabelAssignmentService
    {
        private readonly AppDBContext _context;
        private readonly ILogger<LabelAssignmentService> _logger;
        private readonly ICommonMethodsService _commonMethodsService;

        public LabelAssignmentService(AppDBContext context, ILogger<LabelAssignmentService> logger, ICommonMethodsService commonMethodsService)
        {
            _context = context;
            _logger = logger;
            _commonMethodsService = commonMethodsService;
        }

        public async Task<ResponseBo> SaveLabelAssignmentAsync(LabelAssignmentRequest request)
        {
            try
            {
                // Validate that all referenced entities exist
                //var validationResult = await ValidateReferencesAsync(request);
                //if (!validationResult.IsValid)
                //{
                //    return new ResponseBo
                //    {
                //        ResultFlag = validationResult.ErrorMessage
                //    };
                //}

                if (request.Id == null || request.Id == 0) 
                    request.Id = null;

                // Validate unique active assignment
                var uniqueValidation = await ValidateUniqueActiveAssignmentAsync(request);
                if (!uniqueValidation.IsValid)
                {
                    return new ResponseBo
                    {
                        ResultFlag = uniqueValidation.ErrorMessage
                    };
                }

                // Get the status ID for ACTIVE status
                var activeStatus = await _commonMethodsService.GetStatusByStatusCodeAsync(StatusCode.ACTIVE);
                if (activeStatus == null)
                {
                    return new ResponseBo
                    {
                        ResultFlag = "Active status not found in the system"
                    };
                }

                // Get lookup data for history record
                var labelType = await _context.LabelTypes.FindAsync(Convert.ToInt32( request.LabelTypeId));
                //var labelTitle = await _context.LabelTitles.FindAsync(request.LabelTitleId);
                //var application = await _context.Applications.FindAsync(request.ApplicationId);
                //var module = await _context.Modules.FindAsync(request.ModuleId);

                var history = new LabelAssignmentHistory
                {
                    // Don't set Id explicitly - let EF Core auto-generate it
                    LabelNameCode = request.LableTitle ?? "Unknown",
                    LabelType = labelType?.Name ?? "Unknown",
                    Application = request.AppCode ?? "Unknown",
                    ModuleName = request.ModuleName ?? "Unknown",
                    EffectiveFrom = DateTime.UtcNow,
                    LabelTypeId = request.LabelTypeId,
                    LabelTitleId = request.LabelId,
                    ApplicationId = request.ApplicationId,
                    ModuleId = request.ModuleId,
                    ComponentId = request.ComponentId,
                    FuntionalOption = request.FunctionalOptionName,
                    FuntionalOptionID = request.FunctionalOptionID,
                    LabelGenerationEventId = request.LabelGenerationEventId,
                    ComponentName = request.ComponentName,
                    StatusID = activeStatus.StatusID, // Set the status ID to ACTIVE
                    State = StateCodeConstants.Active
                };

                _context.LabelAssignmentHistories.Add(history);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Label assignment created successfully with ID: {Id}", history.Id);

                return new ResponseBo
                {
                    ID = history.Id,
                    ResultFlag = CommonConstants.Success,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving label assignment");
                return new ResponseBo
                {
                    ResultFlag = "An error occurred while saving the label assignment"
                };
            }
        }

        public async Task<ResponseBo> UpdateLabelAssignmentAsync(int id, LabelAssignmentRequest request)
        {
            try
            {
                var existingAssignment = await _context.LabelAssignmentHistories.FindAsync(id);
                if (existingAssignment == null)
                {
                    return new ResponseBo
                    {
                        ResultFlag = "Label assignment not found"
                    };
                }

                // Validate that all referenced entities exist
                //var validationResult = await ValidateReferencesAsync(request);
                //if (!validationResult.IsValid)
                //{
                //    return new ResponseBo
                //    {
                //        ResultFlag= validationResult.ErrorMessage
                //    };
                //}

                // Get the status ID for ACTIVE status
                var activeStatus = await _commonMethodsService.GetStatusByStatusCodeAsync(StatusCode.ACTIVE);
                if (activeStatus == null)
                {
                    return new ResponseBo
                    {
                        ResultFlag = "Active status not found in the system"
                    };
                }

                // Get lookup data for updated record
                var labelType = await _context.LabelTypes.FindAsync(request.LabelTypeId);
                //var labelTitle = await _context.LabelTitles.FindAsync(request.LabelTitleId);
                //var application = await _context.Applications.FindAsync(request.ApplicationId);
                //var module = await _context.Modules.FindAsync(request.ModuleId);

                // Update the existing record
                existingAssignment.LabelNameCode = request.LableTitle ?? "Unknown";
                existingAssignment.LabelType = labelType?.Name ?? "Unknown";
                existingAssignment.Application = request.AppCode ?? "Unknown";
                existingAssignment.ModuleName = request.ModuleName?? "Unknown";
                existingAssignment.LabelTypeId = Convert.ToInt32(request.LabelTypeId);
                existingAssignment.LabelTitleId = request.LabelId;
                existingAssignment.ApplicationId = request.ApplicationId;
                existingAssignment.ModuleId = request.ModuleId;
                existingAssignment.ComponentId = request.ComponentId;
                existingAssignment.LabelGenerationEventId = request.LabelGenerationEventId;
                existingAssignment.UpdatedAt = DateTime.UtcNow;
                existingAssignment.ComponentName = request.ComponentName;
                existingAssignment.FuntionalOption= request.FunctionalOptionName;
                existingAssignment.FuntionalOptionID = request.FunctionalOptionID;
                existingAssignment.LabelGenerationEvenName = request.LabelGenerationEventName;
                existingAssignment.StatusID = activeStatus.StatusID; // Update the status ID to ACTIVE

                await _context.SaveChangesAsync();

                _logger.LogInformation("Label assignment updated successfully with ID: {Id}", id);

                return new ResponseBo
                {
                    ID = id,
                    ResultFlag= CommonConstants.Success
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating label assignment with ID: {Id}", id);
                return new ResponseBo
                {
                    ResultFlag = "An error occurred while updating the label assignment"
                };
            }
        }


        public async Task<IEnumerable<LabelAssignmentHistory>> GetLabelAssignmentHistoryAsync(string labelTypeID)
        {
            try
            {
                if (int.TryParse(labelTypeID, out int labelTypeIdInt))
                {
                    return await _context.LabelAssignmentHistories.Where(x => x.LabelTypeId == labelTypeIdInt)
                        .OrderByDescending(h => h.CreatedAt)
                        .ToListAsync();
                }
                else
                {
                    _logger.LogWarning("Invalid labelTypeID format: {labelTypeID}", labelTypeID);
                    return new List<LabelAssignmentHistory>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving label assignment history");
                return new List<LabelAssignmentHistory>();
            }
        }

        public async Task<LabelAssignmentHistory?> GetLabelAssignmentByIdAsync(int id)
        {
            try
            {
                return await _context.LabelAssignmentHistories.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving label assignment with ID: {Id}", id);
                return null;
            }
        }

        public async Task<ResponseBo> UnAssignLabelAsync(LabelUnAssignmentRequest request)
        {
            try
            {
                _logger.LogInformation("Starting UnAssignLabelAsync for {Count} reference IDs", request.ReferenceIdList.Count);

                // Get the status ID for DISCARD status first and await it completely
                var discardStatus = await _commonMethodsService.GetStatusByStatusCodeAsync(StatusCode.DISCARD);
                if (discardStatus == null)
                {
                    return new ResponseBo
                    {
                        ResultFlag = "Discard status not found in the system"
                    };
                }

                // Now that the status query is complete, proceed with the main query
                // Find all label assignment histories with the given reference IDs
                var labelAssignments = await _context.LabelAssignmentHistories
                    .Where(lah => request.ReferenceIdList.Contains(lah.Id))
                    .ToListAsync();

                if (!labelAssignments.Any())
                {
                    return new ResponseBo
                    {
                        ResultFlag = "No label assignments found with the provided reference IDs"
                    };
                }

                // Update each label assignment
                foreach (var assignment in labelAssignments)
                {
                    assignment.StatusID = discardStatus.StatusID;
                    assignment.UpdatedAt = DateTime.UtcNow;
                    assignment.EffectiveTo = DateTime.UtcNow;
                    assignment.Remarks = request.Remarks;
                    assignment.State = StateCodeConstants.Obsolete;
                }

                // Save changes
                await _context.SaveChangesAsync();

                _logger.LogInformation("Successfully unassigned {Count} label assignments", labelAssignments.Count);

                return new ResponseBo
                {
                    ResultFlag = CommonConstants.Success,
                    ResultType = $"Successfully unassigned {labelAssignments.Count} label assignments"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while unassigning labels");
                return new ResponseBo
                {
                    ResultFlag = $"An error occurred while unassigning labels: {ex.Message}"
                };
            }
        }

        private async Task<(bool IsValid, string ErrorMessage)> ValidateReferencesAsync(LabelAssignmentRequest request)
        {
            var labelType = await _context.LabelTypes.FindAsync(request.LabelTypeId);
            if (labelType == null)
                return (false, "Invalid label type ID");

            //var labelTitle = await _context.LabelTitles.FindAsync(request.LabelTitleId);
            //if (labelTitle == null)
            //    return (false, "Invalid label title ID");

            var application = await _context.Applications.FindAsync(request.ApplicationId);
            if (application == null)
                return (false, "Invalid application ID");

            var module = await _context.Modules.FindAsync(request.ModuleId);
            if (module == null)
                return (false, "Invalid module ID");

            var component = await _context.Components.FindAsync(request.ComponentId);
            if (component == null)
                return (false, "Invalid component ID");

            var labelGenerationEvent = await _context.LabelGenerationEvents.FindAsync(request.LabelGenerationEventId);
            if (labelGenerationEvent == null)
                return (false, "Invalid label generation event ID");

            return (true, string.Empty);
        }

        private async Task<(bool IsValid, string ErrorMessage)> ValidateUniqueActiveAssignmentAsync(LabelAssignmentRequest request)
        {
            try
            {
                // Get the status ID for ACTIVE status
                var activeStatus = await _commonMethodsService.GetStatusByStatusCodeAsync(StatusCode.ACTIVE);
                if (activeStatus == null)
                {
                    return (false, "Active status not found in the system");
                }

                // Check if there's already an active record with the same combination
                var existingActiveAssignment = await _context.LabelAssignmentHistories
                    .FirstOrDefaultAsync(lah => 
                        lah.LabelTypeId == Convert.ToInt32(request.LabelTypeId) &&
                        lah.LabelTitleId == request.LabelId &&
                        lah.ApplicationId == request.ApplicationId &&
                        lah.ModuleId == request.ModuleId &&
                        //lah.ComponentId == request.ComponentId &&
                        //lah.FuntionalOptionID == request.FunctionalOptionID &&
                        //lah.LabelGenerationEventId == request.LabelGenerationEventId &&
                        //lah.StatusID == activeStatus.StatusID &&
                        lah.State == StateCodeConstants.Active);

                if (existingActiveAssignment != null)
                {
                    _logger.LogWarning("Active label assignment already exists with the same combination. Existing ID: {ExistingId}", existingActiveAssignment.Id);
                    return (false, "An active label assignment with the same combination already exists");
                }

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while validating unique active assignment");
                return (false, "Error occurred while validating assignment uniqueness");
            }
        }

        public async Task<List<BaseDropdownBO>> GetLabelTypes()
        {
            _logger.LogInformation("Retrieving all label types");
            var labelTypes = await _context.LabelTypes.OrderBy(lt => lt.Name).ToListAsync();

            return labelTypes.Select(lt => new BaseDropdownBO()
            {
                ItemID = lt.Id, // Convert int to string
                ItemCode = lt.Id.ToString(), // Convert int to string
                Item = lt.Name
            }).ToList();
        }
    }
}
