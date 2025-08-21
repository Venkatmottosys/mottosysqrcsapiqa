using ContentStorageService.CommonModels;
using Microsoft.AspNetCore.Components.Web;

namespace ContentStorageService.Models
{
    public class LabelMetaDataResponseBO
    {
        public int? Id { get; set; }
        public int RequestId { get; set; }
        public int Xcoordinate { get; set; }
        public int Ycoordinate { get; set; }
        public int Height { get; set; }
        public int Width { get; set; }
        public bool IsStatic { get; set; }

        public string StaticValue {  get; set; }
        public BaseDropdownBO DataItem { get; set; } = new BaseDropdownBO();

        public string? LabelSize {  get; set; }

        public bool? IsQRCode {  get; set; }
    }
}
