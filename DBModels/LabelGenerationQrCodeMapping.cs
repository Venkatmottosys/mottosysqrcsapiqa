using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContentStorageService.DBModels
{
    /// <summary>
    /// Entity for storing QR code scan data
    /// </summary>
    [Table("label_generation_qr_code_mapping", Schema ="label")]
    public class LabelGenerationQrCodeMapping
    {
        /// <summary>
        /// Primary key
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }
        
        /// <summary>
        /// QR code unique identifier
        /// </summary>
        [Required]
        [StringLength(100)]
        [Column("label_qr_code")]
        public string LabelQrCode { get; set; }
        
        /// <summary>
        /// Label code associated with this QR code
        /// </summary>
        [Required]
        [StringLength(50)]
        [Column("label_code")]
        public string LabelCode { get; set; }
        
        /// <summary>
        /// Target reference ID (e.g. request ID)
        /// </summary>
        [Required]
        [StringLength(100)]
        [Column("target_reference_id")]
        public string TargetReferenceId { get; set; }
        
        /// <summary>
        /// Item reference ID
        /// </summary>
        [Required]
        [StringLength(100)]
        [Column("item_reference_id")]
        public string ItemReferenceId { get; set; }
        
    }
}
