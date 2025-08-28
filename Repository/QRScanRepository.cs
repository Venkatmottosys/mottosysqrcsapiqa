using ContentStorageService.CommonMethods;
using ContentStorageService.CommonModels;
using ContentStorageService.CommonModels.URLs;
using ContentStorageService.DbContext;
using ContentStorageService.DBModels;
using ContentStorageService.Models;
using ContentStorageService.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using HttpMethods = ContentStorageService.Service.HttpMethods;

namespace ContentStorageService.Repository
{
    /// <summary>
    /// Repository for handling QR code scan operations
    /// </summary>
    public class QRScanRepository : IQRScanService
    {
        private readonly AppDBContext _dbContext;
        private readonly ILogger<QRScanRepository> _logger;
        private readonly TransResults _trans;
        string token;
        private readonly ILabelPrintHistoryService _labelPrintHistoryService;
        /// <summary>
        /// Constructor with dependency injection
        /// </summary>
        public QRScanRepository(
            AppDBContext dbContext,
            ILogger<QRScanRepository> logger,
            IHttpContextAccessor httpContextAccessor,
            ILabelPrintHistoryService labelPrintHistoryService)
        {
            _dbContext = dbContext;
            _logger = logger;
            _trans = JWTTokenUtility.GetUserDetails(httpContextAccessor);
            token = httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString();
            _labelPrintHistoryService = labelPrintHistoryService;
        }

        /// <summary>
        /// Captures a QR code scan event and records it in the system
        /// </summary>
        /// <param name="request">Details about the scan event</param>
        /// <returns>Response indicating success or failure</returns>
        public async Task<ResponseBo> CaptureLabelScanAsync(LabelScanRequestBO request)
        {
            var response = new ResponseBo
            {
                ResultFlag = ReturnCodesConstants.Success,
            };

            try
            {
                _logger.LogInformation("Processing label scan for RequestReferenceID: {RequestReferenceID}, ItemReferenceID: {ItemReferenceID}",
                    request.RequestReferenceID, request.ItemReferenceID);

                if(request.AppCode == ApplicationCodeConstants.MMIC || request.AppCode == "PPCS")
                {
                    var result = await HttpMethods.PostApiConnectionData<MMICResponseBo>(MmicApiUrls.QRCodeScanHandler, request, AppSettingKeys.MMICApiUrl, token);

                    if(result.ResponseCode != null && result.ResponseCode != ReturnCodeConstants.Success)
                    {
                        response.ResultFlag = result.ResponseCode;
                        return response;
                    }
                }

                 await _labelPrintHistoryService.ManageLabelActivityHistory(request.GenerationDetailId, ActivityTypeConstants.Scan, request.Remarks);

                _logger.LogInformation("Label scan successfully processed");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error capturing label scan for RequestReferenceID: {RequestReferenceID}",
                    request.RequestReferenceID);
                
                response.ResultFlag = ReturnCodesConstants.Error;
            }

            return response;
        }

        //private async Task<ResponseBo> ManageScanHistory()
    }
}
