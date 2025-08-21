using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ContentStorageService.DBModels
{
    [Table("label_assignment_histories", Schema ="label")]
    public class LabelAssignmentHistory
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; } // Changed from string to auto-increment int

        [Required]
        [StringLength(200)]
        [Column("label_name_code")]
        public string LabelNameCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("label_type")]
        public string LabelType { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("application")]
        public string Application { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("functional_option")]
        public string FuntionalOption { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("module_name")]
        public string ModuleName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("component_name")]
        public string ComponentName {  get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("label_generation_event_name")]
        public string LabelGenerationEvenName {  get; set; } = string.Empty;

        [Required]
        [Column("effective_from")]
        public DateTime EffectiveFrom { get; set; } = DateTime.UtcNow;

        [Column("effective_to")]
        public DateTime? EffectiveTo { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Foreign Keys
        [Column("label_type_id")]
        public int LabelTypeId { get; set; } // Changed from string to int

        [Column("label_title_id")]
        public int LabelTitleId { get; set; } 

        [Column("application_id")]
        public string ApplicationId { get; set; } = string.Empty;

        [Column("module_id")]
        public string ModuleId { get; set; } = string.Empty;

        [Column("component_id")]
        public string ComponentId { get; set; } = string.Empty;

        [Required]
        [Column("functional_option_id")]
        public string FuntionalOptionID { get; set; } = string.Empty;

        [Column("label_generation_event_id")]
        public string LabelGenerationEventId { get; set; } = string.Empty;

        // Foreign Key for Status
        [Required]
        [Column("status_id")]
        public int StatusID { get; set; } // Changed from short to int

        // Remarks for unassignment or other operations
        [StringLength(500)]
        [Column("remarks")]
        public string? Remarks { get; set; }

        [Column("state")]
        public string? State {  get; set; } = string.Empty;
        //// Navigation properties
        //public virtual LabelType LabelTypeEntity { get; set; } = null!;
        //public virtual LabelTitle LabelTitleEntity { get; set; } = null!;
        //public virtual Application ApplicationEntity { get; set; } = null!;
        //public virtual Module ModuleEntity { get; set; } = null!;
        //public virtual Component ComponentEntity { get; set; } = null!;
        //public virtual LabelGenerationEvent LabelGenerationEventEntity { get; set; } = null!;
    }
}
