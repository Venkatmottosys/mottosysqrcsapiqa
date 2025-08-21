using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ContentStorageService.DBModels
{
    [Table("data_source_modules", Schema = "root")]
    public class DataSourceModules
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Column("app_code")]
        public string AppCode { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        [Column("module_name")]
        public string ModuleName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("module_code")]
        public string ModuleCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("module_id")]
        public string ModuleId { get; set; } = string.Empty;

        //// Navigation property
        //[ForeignKey("AppCode")]
        //public virtual DataSourceApplications Application { get; set; }
    }
}
