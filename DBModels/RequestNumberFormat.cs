using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContentStorageService.DBModels
{
    [Table("request_number_format" , Schema = "label")]
    public class RequestNumberFormat
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column("sno")]
        public int SrNo { get; set; }


        [Required]
        [StringLength(100)]
        [Column("request_number")]
        public string RequestNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("module_code")]
        public string ModuleCode { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("plant_code")]
        public string PlantCode { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("app_code")]
        public string AppCode { get; set; } = string.Empty;

        [Required]
        [Column("year")]
        public int Year { get; set; }
    }
}
