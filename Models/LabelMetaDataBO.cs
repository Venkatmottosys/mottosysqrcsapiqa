using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ContentStorageService.Models
{
    public class LabelMetaDataBO
    {
        
        public int RequestId { get; set; }

        
        public int Xcoordinate { get; set; }

        
        public int Ycoordinate { get; set; }

        
        public int Height { get; set; }

        
        public int Width { get; set; }

        
        public bool IsStatic { get; set; }

        
        public string? StaticValue { get; set; }

        
        public int? DataSourceInputId { get; set; }

        public bool IsQRCode {  get; set; }
    }
}
