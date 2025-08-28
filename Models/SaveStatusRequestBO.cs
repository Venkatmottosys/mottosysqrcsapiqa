using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ContentStorageService.Models
{
    public class SaveStatusRequestBO
    {
        public string ModuleCode { get; set; } = string.Empty;

        public int FormID { get; set; }

        public int ReferenceID { get; set; }

        public string FromStatus { get; set; } = string.Empty;

        public string ToStatus { get; set; } = string.Empty;

        public string ToStatusCode {  get; set; } = string.Empty;

        public string Remarks { get; set; } = string.Empty;

        
    }
}
