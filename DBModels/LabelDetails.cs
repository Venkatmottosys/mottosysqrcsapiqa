using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ContentStorageService.DBModels
{
    [Table("label_details", Schema = "label")]
    public class LabelDetails
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Column("label_type")]
        public string LabelType { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Column("title")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("label_code")]
        public string LabelCode { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("size")]
        public int Size { get; set; } 

        [StringLength(500)]
        [Column("remarks")]
        public string? Remarks { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // File upload related properties
        [Column("specimen_file_path")]
        public string? SpecimenFilePath { get; set; }

        [Column("specimen_file_id")]
        public int? SpecimenFileID { get; set; }

        [Column("specimen_file_remarks")]
        public string? SpecimenFileRemarks { get; set; }

        // Request processing related properties (from MottosysInvAPI pattern)
        [StringLength(100)]
        [Column("request_code")]
        public string? RequestCode { get; set; }
        
        [Column("basic_info_id")]
        public int? BasicInfoID { get; set; }
        
        [Column("plant_id")]
        public short? PlantID { get; set; }
        
        [Column("status")]
        public string? Status { get; set; }

        [Column("status_code")]
        public string StatusCode {  get; set; }

        [Column("version_number")]
        public string VersionNumber {  get; set; }

        [Column("format_number")]
        public string FormatNumber {  get; set; }

        [Column("effective_date")]
        public DateTime EffectiveDate {  get; set; }

        // Foreign Keys
        [ForeignKey("LabelTypeEntity")]
        [Column("label_type_id")]
        public int LabelTypeId { get; set; }

        // Navigation properties
        public virtual LabelType LabelTypeEntity { get; set; } = null!;
    }
}
