using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContentStorageService.DBModels
{
    [Table("change_status_history", Schema = "usr")]
    public class ChangeStatusHistory
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Column("module_code")]
        public string ModuleCode { get; set; } = string.Empty;

        [Required]
        [Column("form_id")]
        public int FormID { get; set; } 

        [Required]
        [Column("reference_id")]
        public int ReferenceID { get; set; } 

        [Required]
        [StringLength(100)]
        [Column("from_status")]
        public string FromStatus { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("to_status")]
        public string ToStatus { get; set; } = string.Empty;

        [StringLength(500)]
        [Column("remarks")]
        public string Remarks { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("performed_by")]
        public string PerformedBy { get; set; } = string.Empty;

        [Column("performed_on")]
        public DateTime? PerformedOn { get; set; }
    }
}
