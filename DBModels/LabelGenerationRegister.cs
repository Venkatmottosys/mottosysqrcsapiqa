using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ContentStorageService.DBModels
{
    [Table("label_generation_register", Schema = "label")]
    public class LabelGenerationRegister
    {
        [Key]
        [Column("label_generation_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LabelGenerationId { get; set; }

        [Required]
        [Column("label_id")]
        public int LabelId { get; set; }

        [Column("plant_id")]
        public short? PlantId { get; set; }

        [Column("department_id")]
        public int? DepartmentId { get; set; }

        [Column("block_id")]
        public int? BlockId { get; set; }

        [StringLength(100)]
        [Column("generated_application")]
        public string? GeneratedApplication { get; set; }

        [StringLength(100)]
        [Column("source_application")]
        public string? SourceApplication { get; set; }

        [StringLength(100)]
        [Column("module")]
        public string? Module { get; set; }

        [Column("module_reference_id")]
        public string? ModuleReferenceId { get; set; }

        [StringLength(100)]
        [Column("reference_number")]
        public string? ReferenceNumber { get; set; }

        [Column("generated_on")]
        public DateTime? GeneratedOn { get; set; }

        [Column("generation_sequence_number")]
        public int? GenerationSequenceNumber { get; set; }

        [StringLength(100)]
        [Column("generated_by_login")]
        public string? GeneratedByLogin { get; set; }

        [Column("no_of_labels")]
        public int? NoOfLabels { get; set; }


    }
}
