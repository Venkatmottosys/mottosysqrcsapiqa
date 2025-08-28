using Microsoft.AspNetCore.Mvc;
using CommonModels;
using Service;
using System.Threading.Tasks;
using ContentStorageService.Models;
using ContentStorageService.CommonModels;

namespace Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChangeStatusController : ControllerBase
    {
        private readonly IChangeStatusService _changeStatusService;

        public ChangeStatusController(IChangeStatusService changeStatusService)
        {
            _changeStatusService = changeStatusService;
        }

        [HttpPost("GetChangeStatusInformation")]
        public async Task<ActionResult<ChangeStatusInfoBO>> GetChangeStatusInformation([FromBody] ChangeStatusRequestBO request)
        {
            var result = await _changeStatusService.GetChangeStatusInformation(request);
            return Ok(result);
        }

        [HttpPost("GetApplicableChangeStatus")]
        public async Task<ActionResult<List<BaseDropdownBO>>> GetApplicableChangeStatus([FromBody] GetChangeStatusListBO input)
        {
            var result = await _changeStatusService.GetApplicableChangeStatus(input);
            return Ok(result);
        }

        [HttpPost("SaveChangeStatus")]
        public async Task<ActionResult<ResponseBo>> SaveChangeStatus([FromBody] SaveStatusRequestBO inputBo)
        {
            var result = await _changeStatusService.SaveChangeStatus(inputBo);
            return Ok(result);

        }
    }
}
