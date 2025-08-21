using ContentStorageService.Models;

namespace ContentStorageService.Service
{
    public interface IPDFGeneratorService
    {
        Task<List<byte[]>> GeneratePDFsFromHtml(List<string> htmlContents, string labelSize);
    }
}
