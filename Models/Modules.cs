using System.ComponentModel.DataAnnotations;

namespace ContentStorageService.Models
{
    /// <summary>
    /// Module model for API requests and responses
    /// </summary>
    public class ModulesInfo
    {
        public int ModuleID { get; set; } 
        public string ModuleName { get; set; } = string.Empty;

        public string ModuleCode { get; set; } = string.Empty;

        public string UserModuleCode { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

    }
}
