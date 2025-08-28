using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContentStorageService.DBModels
{
    [Table("module_change_status", Schema = "root")]
    public class ModuleChangeStatus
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
        [StringLength(100)]
        [Column("status_code")]
        public string StatusCode { get; set; } = string.Empty;
    }
}
