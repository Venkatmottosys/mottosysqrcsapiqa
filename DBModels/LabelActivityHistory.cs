using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContentStorageService.DBModels
{
    [Table("label_activity_history", Schema = "label")]
    public class LabelActivityHistory
    {
        [Key]
        [Column("label_activity_id")]
        public int LabelActivityId { get; set; }

        [Column("generation_detail_id")]
        public int? GenerationDetailId { get; set; }

        [Column("label_qr_code_id")]
        public int? LabelQRCodeId { get; set; }

        [Column("activity_type")]
        [StringLength(100)]
        public string? ActivityType { get; set; }

        [Column("activity_by_login")]
        [StringLength(100)]
        public string? ActivityByLogin { get; set; }

        [Column("activity_sequence_number")]
        public int? ActivitySequenceNumber { get; set; }

        [Column("activity_on")]
        public DateTime? ActivityOn { get; set; }

        [Column("scan_type")]
        [StringLength(50)]
        public string? ScanType { get; set; }

        [Column("scan_purpose")]
        [StringLength(100)]
        public string? ScanPurpose { get; set; }

        [Column("scan_device_code")]
        [StringLength(100)]
        public string? ScanDeviceCode { get; set; }

        [Column("scan_ip")]
        [StringLength(50)]
        public string? ScanIP { get; set; }

        [Column("remarks")]
        public string? Remarks {  get; set; }

        // Navigation properties
        [ForeignKey("GenerationDetailId")]
        public virtual LabelGenerationDetails? LabelGenerationDetail { get; set; }
    }
}
