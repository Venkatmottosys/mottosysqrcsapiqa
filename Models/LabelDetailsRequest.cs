using ContentStorageService.CommonModels;
using System.ComponentModel.DataAnnotations;

namespace ContentStorageService.Models
{
    public class LabelDetailsRequest : RequestBaseBO
    {
        public int? Id { get; set; }

        [Required]
        public int LabelTypeId { get; set; } // Changed from string to int

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LabelCode { get; set; } = string.Empty;

        [Required]
        public int Size { get; set; } 

        [StringLength(500)]
        public string? Remarks { get; set; }

        public int? specimenFileID{ get; set; }

        public string? specimenFileRemarks {  get; set; }

        public DateTime EffectiveDate { get; set; }

        public string FormatNumber { get; set; }

        public string VersionNumber { get; set; }

        //[StringLength(100)]
        //public string? UnitID { get; set; }
    }
}
