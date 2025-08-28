using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContentStorageService.DBModels
{
    [Table("label_inventory", Schema = "label")]
    public class LabelInventory
    {
        [Key]
        [Column("label_inventory_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LabelInventoryId { get; set; }

        [Required]
        [StringLength(255)]
        [Column("label_size")]
        public string LabelSize { get; set; } = string.Empty;

        [StringLength(100)]
        [Column("application_module")]
        public string? ApplicationModule { get; set; }

        [StringLength(100)]
        [Column("reference_code")]
        public string? ReferenceCode { get; set; }

        [Column("reference_id")]
        public string? ReferenceId { get; set; }

        [Column("no_of_labels")]
        public int? NoOfLabels { get; set; }

        [Column("comments")]
        public string? Comments { get; set; }

        [StringLength(100)]
        [Column("action_user_login")]
        public string? ActionUserLogin { get; set; }

        [Column("action_date")]
        public DateTime? ActionDate { get; set; }

        [Column("closing_balance")]
        public int? ClosingBalance { get; set; }

        [StringLength(100)]
        [Column("label_batch_number")]
        public string? LabelBatchNumber { get; set; }
    }
}
