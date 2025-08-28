using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContentStorageService.DBModels
{
    /// <summary>
    /// Maps alphanumeric codes to their corresponding QR code data
    /// </summary>
    [Table("qr_code_mappings")]
    public class QRCodeMapping
    {
        /// <summary>
        /// Primary key
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        /// <summary>
        /// Unique alphanumeric code
        /// </summary>
        [Required]
        [StringLength(50)]
        [Column("code")]
        public string Code { get; set; }

        /// <summary>
        /// JSON data containing all QR code parameters
        /// </summary>
        [Required]
        [Column("json_data")]
        public string JsonData { get; set; }


        [Column("item_reference_ids")]
        public List<int>? ItemReferenceIDs { get; set; }


    }
}
