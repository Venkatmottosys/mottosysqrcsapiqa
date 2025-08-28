using ContentStorageService.Models;

namespace ContentStorageService.Service
{
    public interface ILabelGeneratorService
    {
        List<string> GenerateLabelsHtml(LabelGenerationResponseBO labelData, string code);
    }
}
