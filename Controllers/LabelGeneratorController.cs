using ContentStorageService.Models;
using ContentStorageService.Service;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace ContentStorageService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LabelGeneratorController : ControllerBase
    {
        private readonly IDataSourceService _dataSourceService;
        private readonly ILabelGeneratorService _labelGeneratorService;

        public LabelGeneratorController(
            IDataSourceService dataSourceService,
            ILabelGeneratorService labelGeneratorService)
        {
            _dataSourceService = dataSourceService;
            _labelGeneratorService = labelGeneratorService;
        }

        //[HttpPost("preview")]
        //public async Task<IActionResult> PreviewLabel([FromBody] LabelGenerateBO input)
        //{
        //    //var labelData = await _dataSourceService.GenerateLabel(input);
        //    //var htmlContent = _labelGeneratorService.GenerateLabelsHtml(labelData);
            
        //    return Content(htmlContent, "text/html");
        //}

        //[HttpPost("download")]
        //public async Task<IActionResult> DownloadLabel([FromBody] LabelGenerateBO input)
        //{
        //    var labelData = await _dataSourceService.GenerateLabel(input);
        //    var htmlContent = _labelGeneratorService.GenerateLabelsHtml(labelData);
            
        //    byte[] bytes = System.Text.Encoding.UTF8.GetBytes(htmlContent);
        //    return File(bytes, "text/html", $"label_{input.LabelCode}_{DateTime.Now:yyyyMMddHHmmss}.html");
        //}
    }
}
