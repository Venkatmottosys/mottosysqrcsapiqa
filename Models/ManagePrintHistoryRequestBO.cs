using System.ComponentModel.DataAnnotations;

namespace ContentStorageService.Models
{
    public class ManagePrintHistoryRequestBO
    {
        [Required]
        public int GenerationDetailId { get; set; }
    }
}
