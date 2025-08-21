using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContentStorageService.DBModels
{
    /// <summary>
    /// Represents a label generation request in the system
    /// </summary>
    [Table("label_generation_requests", Schema = "label")]
    public class LabelGenerationRequest
    {
        /// <summary>
        /// Primary key for the label generation request
        /// </summary>
        [Key]
        [Column("generation_request_id")]
        public int GenerationRequestId { get; set; }

        /// <summary>
        /// Reference ID for the request
        /// </summary>
        [Required]
        [Column("request_reference_id")]
        [StringLength(100)]
        public string RequestReferenceId { get; set; }

        /// <summary>
        /// Application code
        /// </summary>
        [Required]
        [Column("app_code")]
        [StringLength(50)]
        public string AppCode { get; set; }

        /// <summary>
        /// Module code
        /// </summary>
        [Required]
        [Column("module_code")]
        [StringLength(50)]
        public string ModuleCode { get; set; }

        /// <summary>
        /// Target request code
        /// </summary>
        [Required]
        [Column("target_request_code")]
        [StringLength(100)]
        public string TargetRequestCode { get; set; }

        /// <summary>
        /// Request code (can be null)
        /// </summary>
        [Column("request_code")]
        [StringLength(100)]
        public string RequestCode { get; set; }

        /// <summary>
        /// Basic info ID (can be null)
        /// </summary>
        [Column("basic_info_id")]
        public int? BasicInfoId { get; set; }

        /// <summary>
        /// Status of the request
        /// </summary>
        [Required]
        [Column("status")]
        [StringLength(50)]
        public string Status { get; set; }

        /// <summary>
        /// Created date for the request
        /// </summary>
        [Column("created_on")]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// User who created the request
        /// </summary>
        [Column("created_by")]
        [StringLength(100)]
        public string CreatedBy { get; set; }

        // Navigation properties
        [ForeignKey("BasicInfoId")]
        public virtual RequestBasicInfo RequestBasicInfo { get; set; }

        [Column("plant_id")]
        public int? PlantId { get; set; }

        [Required]
        [Column("label_code")]
        public string LabelCode { get; set; }

        [Required]
        [Column("label_id")]
        public int LabelId { get; set; }

        /// <summary>
        /// Collection of line items associated with this generation request
        /// </summary>
        public virtual ICollection<LabelGenerationRequestItem> RequestItems { get; set; } = new List<LabelGenerationRequestItem>();
    }
}
