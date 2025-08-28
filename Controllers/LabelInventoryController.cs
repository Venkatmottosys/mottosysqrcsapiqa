using ContentStorageService.CommonModels;
using ContentStorageService.Models;
using ContentStorageService.Service;
using Microsoft.AspNetCore.Mvc;

namespace ContentStorageService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LabelInventoryController : ControllerBase
    {
        private readonly ILabelInventoryService _labelInventoryService;

        public LabelInventoryController(ILabelInventoryService labelInventoryService)
        {
            _labelInventoryService = labelInventoryService;
        }

        [HttpPost("ManageInventoryLabels")]
        public async Task<ActionResult<ResponseBo>> ManageInventoryLabels([FromBody] AddLabelInventoryRequestBO request)
        {
            var result = await _labelInventoryService.ManageInventoryLabels(request);
            return Ok(result);
        }

        [HttpPost("PrintLabelInventory")]
        public async Task<ActionResult<ResponseBo>> PrintLabelInventory([FromBody] PrintLabelInventoryRequestBO request)
        {
            var result = await _labelInventoryService.PrintLabelInventory(request);
            return Ok(result);
        }

        [HttpPost("GetLabelReconciliationHistory")]
        public async Task<ActionResult<List<LabelReconciliationListResponseBO>>> GetLabelReconciliationHistory([FromBody] LabelReconciliationHistoryRequestBO request)
        {
            var result = await _labelInventoryService.GetLabelReconciliationHistory(request);
            return Ok(result);
        }

        [HttpPost("GetLabelReconciliationInfo")]
        public async Task<ActionResult<LabelReconciliationInfoResponseBO>> GetLabelReconciliationInfo(LabelReconciliationInfoRequestBO request)
        {
            var result = await _labelInventoryService.GetLabelReconciliationInfo(request);
            return Ok(result);
        }

        [HttpPost("SearchLabelInventory")]
        public async Task<ActionResult<SearchResults<SearchLabelInventoryResult>>> SearchLabelInventory([FromBody] SearchLabelInventoryFilter filter)
        {
            var result = await _labelInventoryService.SearchLabelInventory(filter);
            return Ok(result);
        }
    }
}
