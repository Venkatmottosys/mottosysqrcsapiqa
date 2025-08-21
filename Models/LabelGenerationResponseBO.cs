using System.Collections.Generic;

namespace ContentStorageService.Models
{
    public class LabelGenerationResponseBO
    {
        public List<List<LabelMetaDataResponseBO>> Labels { get; set; } = new List<List<LabelMetaDataResponseBO>>();
        public int TotalLabels => Labels?.Count ?? 0;
        public string LabelSize { get; set; }
        public string LabelCode { get; set; }

        // Registration tracking properties
        public string? RegistrationReferenceId { get; set; }
        public bool RegistrationSuccess { get; set; }
        public string? RegistrationMessage { get; set; }

        // Details registration tracking properties
        public bool DetailsRegistrationSuccess { get; set; }
        public string? DetailsRegistrationMessage { get; set; }
    }
} 
