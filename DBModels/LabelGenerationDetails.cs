using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContentStorageService.DBModels
{
    [Table("label_generation_details", Schema = "label")]
    public class LabelGenerationDetails
    {
        [Key]
        [Column("generation_detail_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GenerationDetailId { get; set; }

        [StringLength(100)]
        [Column("label_request_code")]
        public string? LabelRequestCode { get; set; }

        [Required]
        [Column("label_generation_id")]
        public int LabelGenerationId { get; set; }

        [Column("label_reference_item_id")]
        public int? LabelReferenceItemId { get; set; }

        [Column("dms_id")]
        public int? DmsId { get; set; }

        [Column("label_json")]
        public string? LabelJson { get; set; }

        [Column("label_generation_request_id")]
        public int? LabelGenerationRequestID { get; set; }
        // Navigation property
        [ForeignKey("LabelGenerationId")]
        public virtual LabelGenerationRegister? LabelGenerationRegister { get; set; }
    }
}
