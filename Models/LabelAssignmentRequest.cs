using System.ComponentModel.DataAnnotations;

namespace ContentStorageService.Models
{
    public class LabelAssignmentRequest
    {
        public int? Id { get; set; }

        [Required]
        public int LabelTypeId { get; set; }

        [Required]
        public int LabelId { get; set; } 

        [Required]
        public string LableTitle {  get; set; } = string.Empty;

        [Required]
        public string ApplicationId { get; set; } = string.Empty;

        [Required]
        public string AppCode { get; set; } = string.Empty;

        [Required]
        public string ModuleId { get; set; } = string.Empty;

        [Required]
        public string ModuleName { get; set; } = string.Empty;

        
        public string? FunctionalOptionID { get; set; } = string.Empty;

        
        public string? FunctionalOptionName { get; set; } = string.Empty;

        
        public string? ComponentId { get; set; } = string.Empty;

        
        public string? ComponentName { get; set; } = string.Empty;

        
        public string? LabelGenerationEventId { get; set; } = string.Empty;

        
        public string? LabelGenerationEventName { get; set; } = string.Empty;


    }
}

