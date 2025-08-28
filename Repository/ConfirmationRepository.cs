using ContentStorageService.CommonModels;
using ContentStorageService.DbContext;
using ContentStorageService.Models;
using ContentStorageService.Service;
using Microsoft.EntityFrameworkCore;

namespace ContentStorageService.Repository
{
    public class ConfirmationRepository : IConfirmationService
    {
        private readonly AppDBContext _dbContext;
        string token;
        private readonly IDataSourceService _datasourceService;

        public ConfirmationRepository(AppDBContext context, ILogger<CommonMethodsService> logger,
       IHttpContextAccessor httpContextAccessor, IDataSourceService datasourceService)
        {
            _dbContext = context;
            token = httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString();
            _datasourceService = datasourceService;
        }

        public async Task<ResponseBo> ConfirmLabelGenerationModule(int basicInfoId, int requestID)
        {
            ResponseBo response = new ResponseBo();

            try
            {
                var labelInfo = await _dbContext.LabelGenerationRequests.Where(x => x.BasicInfoId == basicInfoId).FirstOrDefaultAsync();

                if (labelInfo == null)
                {
                    return new ResponseBo()
                    {
                        ResultFlag = "Request not found"
                    };
                }

                var labelItems = await _dbContext.LabelGenerationRequestItems.Where(x => x.GenerationRequestId == labelInfo.GenerationRequestId).Select(x => x.RequestedLineItemId).ToListAsync();

                if (labelItems == null || labelItems.Count == 0)
                {
                    return new ResponseBo()
                    {
                        ResultFlag = "Request items not found"
                    };
                }

                LabelGenerateBO labelGenerateBO = new LabelGenerateBO()
                {
                    AppCode = labelInfo.AppCode,
                    LabelCode = labelInfo.LabelCode,
                    ModuleCode = labelInfo.ModuleCode,
                    RequestCode = labelInfo.TargetRequestCode,
                    RequestID = labelInfo.RequestReferenceId,
                    ItemReferenceIDs = labelItems,
                    LebelGenerationRequestID = requestID

                };

                response = await _datasourceService.GenerateLabel(labelGenerateBO);
            }
            catch (Exception ex)
            {
                response.ResultFlag = ex.Message;
            }

            return response;
        }

        public async Task<ResponseBo> UpdateLabelGenerationRequestStatus(UpdateRequestStatusBO obj)
        {
            var response = new ResponseBo();
            try
            {
                var labelgenartion = await _dbContext.LabelGenerationRequests.FirstOrDefaultAsync(x => x.GenerationRequestId == obj.RequestId);
                if (labelgenartion != null)
                {
                    labelgenartion.Status = obj.Status;
                    _dbContext.LabelGenerationRequests.Update(labelgenartion);
                    await _dbContext.SaveChangesAsync();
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
    }
}
