using System.ComponentModel.DataAnnotations;

namespace ContentStorageService.Models
{
    public class LabelUnAssignmentRequest
    {
        [Required]
        public List<int> ReferenceIdList { get; set; } 

        [StringLength(500)]
        public string Remarks { get; set; } = string.Empty;
    }
}
