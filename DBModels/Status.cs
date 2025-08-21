using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ContentStorageService.DBModels
{
    [Table("status_master", Schema = "root")]
    public class Status
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; } // Changed from short StatusID to auto-increment int Id

        [Required]
        [StringLength(100)]
        [Column("status_name")]
        public string StatusName { get; set; } = string.Empty;

        [Required]
        [StringLength(25)]
        [Column("status_code")]
        public string StatusCode { get; set; } = string.Empty;

        [Required]
        [Column("is_system_status")]
        public bool IsSystemStatus { get; set; }

        // Audit fields
        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Keep the old property for backward compatibility (will be removed later)
        [NotMapped]
        public short StatusID 
        { 
            get => (short)Id; 
            set => Id = value; 
        }
    }
}
