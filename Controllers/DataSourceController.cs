using ContentStorageService.CommonModels;
using ContentStorageService.Models;
using ContentStorageService.Service;
using Microsoft.AspNetCore.Mvc;

namespace ContentStorageService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DataSourceController : ControllerBase
    {
        private readonly IDataSourceService _dataSourceService;

        public DataSourceController(IDataSourceService dataSourceService)
        {
            _dataSourceService = dataSourceService;
        }

        [HttpGet("GetDataSourceApplications")]
        public async Task<ActionResult<IEnumerable<BaseDropdownBO>>> GetDataSourceApplications()
        {
            try
            {
                var applications = await _dataSourceService.GetDataSourceApplications();
                return Ok(applications);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("GetDataSourceModulesByAppCode")]
        public async Task<ActionResult<IEnumerable<BaseDropdownBO>>> GetDataSourceModulesByAppCode(string appCode)
        {
            try
            {
                var modules = await _dataSourceService.GetDataSourceModulesByAppCode(appCode);
                return Ok(modules);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("GetDataSourceInputs")]
        public async Task<ActionResult<IEnumerable<BaseDropdownBO>>> GetDataSourceInputs([FromQuery] string appCode, [FromQuery] string moduleCode)
        {
            try
            {
                var inputs = await _dataSourceService.GetDataSourceInputs(appCode, moduleCode);
                return Ok(inputs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("GenerateLabel")]
        public async Task<ActionResult<ResponseBo>> GenerateLabel(LabelGenerateBO input)
        {
            try
            {
                var response = await _dataSourceService.GenerateLabel(input);
                if (response.ResultFlag == ReturnCodesConstants.Success)
                    return Ok(response);
                else
                    return StatusCode(500, response.ResultFlag);


            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("GetLabelInfoByLabelQRCode")]
        public async Task<ActionResult<LabelQRResponseBO>> GetLabelInfoByLabelQRCode(string labelQRCode)
        {
            try
            {

                var response = await _dataSourceService.GetLabelInfoByLabelQRCode(labelQRCode);
                if (response.Success == ReturnCodeConstants.Success)
                    return Ok(response);
                else
                    return StatusCode(500, response.Success);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
