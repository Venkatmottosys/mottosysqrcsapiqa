using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContentStorageService.DBModels
{
    [Table("label_metadata", Schema = "label")]
    public class LabelMetaData
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? Id { get; set; } // Nullable auto-increment primary key

        [Required]
        [Column("request_id")]
        public int RequestId { get; set; }

        [Required]
        [Column("x_coordinate")]
        public int Xcoordinate { get; set; }

        [Required]
        [Column("y_coordinate")]
        public int Ycoordinate { get; set; }

        [Required]
        [Column("height")]
        public int Height { get; set; }

        [Required]
        [Column("width")]
        public int Width { get; set; }

        [Required]
        
        [Column("is_static")]
        public bool IsStatic { get; set; } 

        [StringLength(500)]
        [Column("static_value")]
        public string? StaticValue { get; set; }

        [Column("data_source_input")]
        public int? DataSourceInputId { get; set; }

        [Column("is_qr_code")]
        public bool? IsQRCode {  get; set; }
    }
}