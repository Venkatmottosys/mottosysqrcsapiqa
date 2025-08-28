using ContentStorageService.CommonModels;
using System.ComponentModel.DataAnnotations;

namespace ContentStorageService.Models
{
    /// <summary>
    /// Request model for managing label generation
    /// </summary>
    public class LabelGenerationRequestBO : RequestBaseBO
    {
        public int? Id { get; set; }
        
        [Required]
        public string LabelCode { get; set; }

        [Required]
        public int LabelId { get; set; }

        public string RequestReferenceID { get; set; }

        [Required]
        public string AppCode { get; set; }

        [Required]
        public string TargetModuleCode { get; set; }

        public string ModuleRequestCode { get; set; }

        public List<int>? RequestedItems { get; set; }

        public bool? IsToDoList { get; set; } = true;
        
    }

    public class AutoLabelGenerationRequestBO 
    {
        public LabelGenerationRequestBO labelGenerationRequestBO { get; set; }
        public List<int>? RequestedItems { get; set; }
    }

    
}
