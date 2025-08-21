using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ContentStorageService.DBModels
{

    [Table("table_data_sources", Schema = "root")]
    public class TableDataSources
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
        [StringLength(50)]
        [Column("module_code")]
        public string ModuleCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("property_name")]
        public string PropertyName { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        [Column("path")]
        public string Path { get; set; } = string.Empty;

        [StringLength(100)]
        [Column("place_holder")]
        public string PlaceHolder { get; set; } = string.Empty;

        [Column("dynamic_query")]
        public string DynamicQuery { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("data_source_type")]
        public string DataSourceType { get; set; } = string.Empty;

        [StringLength(10)]
        [Column("target_appcode")]
        public string TargetAppCode {  get; set; } = string.Empty;

        //// Navigation properties
        //[ForeignKey("AppCode")]
        //public virtual DataSourceApplications Application { get; set; }

        //[ForeignKey("ModuleCode")]
        //public virtual DataSourceModules Module { get; set; }
    }
}
