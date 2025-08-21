using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContentStorageService.DBModels
{
    [Table("to_do_list", Schema = "usr")]
    public class ToDoList
    {
        [Key]
        [Column("to_do_list_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ToDoListId { get; set; }

        [Required]
        [Column("request_id")]
        public int RequestId { get; set; }

        [Required]
        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        // Audit fields
        [Required]
        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("RequestId")]
        public virtual RequestBasicInfo? RequestBasicInfo { get; set; }
    }
}
