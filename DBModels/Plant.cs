using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContentStorageService.DBModels
{
    [Table("plants",Schema ="root")]
    public class Plant
    {
        [Key]
        public short PlantID { get; set; }

        [Required]
        [MaxLength(10)]
        public string PlantCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string PlantName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string PlantUserCode { get; set; } = string.Empty;

        public short StatusID { get; set; }

        public short? PlantActualID { get; set; }

        public short? TimeZoneID { get; set; }

        [MaxLength(36)]
        public string? PlantReferenceID { get; set; }
    }
}
