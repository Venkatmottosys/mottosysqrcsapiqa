using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContentStorageService.DBModels
{
    [Table("label_print_reconciliation_register", Schema = "label")]
    public class LabelPrintReconciliationRegister
    {
        [Key]
        [Column("recon_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ReconId { get; set; }

        [Required]
        [Column("label_id")]
        public int LabelId { get; set; }

        [Column("label_inventory_id")]
        public int? LabelInventoryId { get; set; }

        [StringLength(100)]
        [Column("label_size")]
        public string? LabelSize { get; set; }

        [StringLength(100)]
        [Column("label_batch_number")]
        public string? LabelBatchNumber { get; set; }

        [StringLength(100)]
        [Column("label_code")]
        public string? LabelCode { get; set; }

        [Column("action_date")]
        public DateTime? ActionDate { get; set; }

        [StringLength(100)]
        [Column("reference_number")]
        public string? ReferenceNumber { get; set; }

        [Column("opening_balance")]
        public int? OpeningBalance { get; set; }

        [Column("no_of_labels_added")]
        public int? NoOfLabelsAdded { get; set; }

        [Column("no_of_labels_printed")]
        public int? NoOfLabelsPrinted { get; set; }

        [Column("no_of_deducted")]
        public int? NoOflabelsDeducted {  get; set; }

        [Column("closing_balance")]
        public int? ClosingBalance { get; set; }

        [StringLength(100)]
        [Column("requested_by_login")]
        public string? RequestedByLogin { get; set; }

        [Column("requested_on")]
        public DateTime? RequestedOn { get; set; }

        [StringLength(100)]
        [Column("user_designation")]
        public string? UserDesignation { get; set; }

        [StringLength(100)]
        [Column("plant")]
        public string? Plant { get; set; }

        [StringLength(100)]
        [Column("department")]
        public string? Department { get; set; }

        [StringLength(100)]
        [Column("block")]
        public string? Block { get; set; }

        [Column("label_ativity_id")]
        public int? LabelActivityId { get; set; }

        [Column("remarks")]
        public string? Remarks {  get; set; }

        // Navigation Properties
        public virtual LabelInventory? LabelInventory { get; set; }
    }
}
