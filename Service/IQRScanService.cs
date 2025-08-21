using ContentStorageService.CommonModels;
using ContentStorageService.Models;
using System.Threading.Tasks;

namespace ContentStorageService.Service
{
    /// <summary>
    /// Service interface for QR code scanning operations
    /// </summary>
    public interface IQRScanService
    {
        /// <summary>
        /// Captures a QR code scan event and records it in the system
        /// </summary>
        /// <param name="request">Details about the scan event</param>
        /// <returns>Response indicating success or failure</returns>
        Task<ResponseBo> CaptureLabelScanAsync(LabelScanRequestBO request);
    }
}
