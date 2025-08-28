using System.Threading.Tasks;
using CommonModels;
using System.Linq;
using Service;
using ContentStorageService.DbContext;
using ContentStorageService.CommonModels;
using ContentStorageService.DBModels;
using ContentStorageService.Models;
using ContentStorageService.CommonMethods;
using Microsoft.IdentityModel.Tokens;

namespace Repository
{
    public class ChangeStatusRepository : IChangeStatusService
    {
        private readonly AppDBContext _context;
        private readonly TransResults tr;

        public ChangeStatusRepository(AppDBContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            tr = JWTTokenUtility.GetUserDetails(httpContextAccessor);
        }

        public async Task<ResponseBo> SaveChangeStatus(SaveStatusRequestBO inputBo)
        {
            var response = new ResponseBo();
            try
            {
                switch (inputBo.ModuleCode)
                {
                    case ContentStorageService.CommonModels.ModuleCodesConstants.LABEL_DESIGN:
                        var labelDetail = _context.LabelDetails.FirstOrDefault(x => x.Id == inputBo.ReferenceID);
                        if (labelDetail != null)
                        {
                            labelDetail.Status = inputBo.ToStatus;
                            labelDetail.StatusCode = inputBo.ToStatusCode;
                            //labelDetail.UpdatedAt = DateTime.UtcNow; // Ensure UpdatedAt is UTC
                            _context.LabelDetails.Update(labelDetail);
                        }
                        break;
                    // Add more cases for other modules as needed
                    default:
                        response.ResultFlag = ContentStorageService.CommonModels.ReturnCodesConstants.Error;
                        response.ResultType = "ModuleCode not supported";
                        return response;
                }

                // Save change status history
                var history = new ContentStorageService.DBModels.ChangeStatusHistory
                {
                    ModuleCode = inputBo.ModuleCode,
                    FormID = inputBo.FormID,
                    ReferenceID = inputBo.ReferenceID,
                    FromStatus = inputBo.FromStatus,
                    ToStatus = inputBo.ToStatus,
                    Remarks = inputBo.Remarks,
                    PerformedBy = tr?.UserName ?? "System",
                    PerformedOn = DateTime.UtcNow
                };
                _context.ChangeStatusHistories.Add(history);
                await _context.SaveChangesAsync();  
                response.ResultFlag = ContentStorageService.CommonModels.ReturnCodesConstants.Success;
                response.ResultType = "Success";
            }
            catch (Exception ex)
            {
                response.ResultFlag = ContentStorageService.CommonModels.ReturnCodesConstants.Error;
                response.ResultType = ex.Message;
            }
            return response;
        }

        public async Task<List<BaseDropdownBO>> GetApplicableChangeStatus(GetChangeStatusListBO input)
        {
            // Get all status codes for the module except the current one
            var applicableCodes = _context.ModuleChangeStatuses
                .Where(x => x.ModuleCode == input.ModuleCode && x.StatusCode != input.FromStatusCode)
                .Select(x => x.StatusCode)
                .ToList();

            // Get status details from Status table for those codes
            var statusList = _context.Status
                .Where(s => applicableCodes.Contains(s.StatusCode))
                .Select(s => new BaseDropdownBO
                {
                    ItemID = s.Id,
                    ItemCode = s.StatusCode,
                    Item = s.StatusName
                })
                .ToList();

            return statusList;
        }

        public async Task<ChangeStatusInfoBO> GetChangeStatusInformation(ChangeStatusRequestBO request)
        {
            ChangeStatusInfoBO response = new ChangeStatusInfoBO();

            // Get table name from JSON using CommonMethodsService
            string fromStatus = string.Empty;

            switch (request.ModuleCode)
            {
                case ModuleCodesConstants.LABEL_DESIGN:
                    response = _context.LabelDetails
                        .Where(x => x.Id == request.RequestID)
                        .Select(x => new ChangeStatusInfoBO()
                        {
                             FromStatusCode = x.StatusCode,
                              FromStatus = x.Status
                        })
                        .FirstOrDefault();
                    break;
                
                default:
                    fromStatus = string.Empty;
                    break;
            }

            response.ChangeHistory = _context.ChangeStatusHistories
                .Where(x => x.ModuleCode == request.ModuleCode && x.ReferenceID == request.RequestID)
                .ToList();

            return response;
        }
    }
}
