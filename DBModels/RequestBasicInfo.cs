using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContentStorageService.DBModels
{
    [Table("requestBasicInfo", Schema = "usr")]
    public class RequestBasicInfo
    {
        [Key]
        [Column("request_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RequestId { get; set; }

        [Required]
        [Column("module_id")]
        public int ModuleId { get; set; }

        [Required]
        [Column("status")]
        public string Status { get; set; } = string.Empty;  // Or change to int if it's a foreign key

        [Required]
        [Column("is_request_closed")]
        public bool IsRequestClosed { get; set; } = false;

        [Required]
        [Column("sr_num")]
        public int SrNum { get; set; }

        [Required]
        [StringLength(50)]
        [Column("request_code")]
        public string RequestCode { get; set; } = string.Empty;

        [StringLength(100)]
        [Column("final_approval_user")]
        public string? FinalApprovalUser { get; set; } = string.Empty;

        [Column("action_history_id")]
        public int? ActionHistoryId { get; set; }

        [Required]
        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        [Column("form")]
        public string Form { get; set; } = string.Empty;  // Made non-nullable to match [Required]

        [Required]
        [Column("form_id")]
        public int FormId { get; set; }

        [Required]
        [Column("module_code")]
        public string ModuleCode { get; set; } = string.Empty;  // Made non-nullable to match [Required]
    }

}
