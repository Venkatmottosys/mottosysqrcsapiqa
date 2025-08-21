using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContentStorageService.DBModels
{
    /// <summary>
    /// Represents an item associated with a label generation request
    /// </summary>
    [Table("label_generation_request_items", Schema = "label")]
    public class LabelGenerationRequestItem
    {
        /// <summary>
        /// Primary key for the request item
        /// </summary>
        [Key]
        [Column("request_item_id")]
        public int RequestItemId { get; set; }

        /// <summary>
        /// Foreign key to the label generation request
        /// </summary>
        [Required]
        [Column("generation_request_id")]
        public int GenerationRequestId { get; set; }

        /// <summary>
        /// ID of the requested line item
        /// </summary>
        [Required]
        [Column("requested_line_item_id")]
        public int RequestedLineItemId { get; set; }

        /// <summary>
        /// Created date for the request item
        /// </summary>
        [Column("created_on")]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Navigation property to the parent label generation request
        /// </summary>
        [ForeignKey("GenerationRequestId")]
        public virtual LabelGenerationRequest LabelGenerationRequest { get; set; }
    }
}
