using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ContentStorageService.DBModels
{



    [Table("data_source_applications", Schema = "root")]
    public class DataSourceApplications
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        [Column("application_name")]
        public string ApplicationName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("app_code")]
        public string AppCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("application_id")]
        public string ApplicationId { get; set; } = string.Empty;
    }
}
