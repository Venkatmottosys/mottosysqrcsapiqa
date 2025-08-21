using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ContentStorageService.DBModels
{
    [Table("label_types", Schema = "label")]
    public class LabelType
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; } // Changed from string to int

        [Required]
        [StringLength(100)]
        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
    }

        public class LabelTitle
        {
            [Key]
            public string Id { get; set; } = Guid.NewGuid().ToString();

            [Required]
            [StringLength(200)]
            public string Title { get; set; } = string.Empty;

            [StringLength(500)]
            public string Description { get; set; } = string.Empty;

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
            public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        }

        public class Application
        {
            [Key]
            public string Id { get; set; } = Guid.NewGuid().ToString();

            [Required]
            [StringLength(100)]
            public string Name { get; set; } = string.Empty;

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
            public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

            // Navigation property
            public virtual ICollection<Module> Modules { get; set; } = new List<Module>();
        }

        public class Module
        {
            [Key]
            public string Id { get; set; } = Guid.NewGuid().ToString();

            [Required]
            [StringLength(100)]
            public string Name { get; set; } = string.Empty;

            [Required]
            [ForeignKey("Application")]
            public string ApplicationId { get; set; } = string.Empty;

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
            public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

            // Navigation properties
            public virtual Application Application { get; set; } = null!;
            public virtual ICollection<Component> Components { get; set; } = new List<Component>();
        }

        public class Component
        {
            [Key]
            public string Id { get; set; } = Guid.NewGuid().ToString();

            [Required]
            [StringLength(100)]
            public string Name { get; set; } = string.Empty;

            [Required]
            [ForeignKey("Module")]
            public string ModuleId { get; set; } = string.Empty;

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
            public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

            // Navigation property
            public virtual Module Module { get; set; } = null!;
        }

        public class LabelGenerationEvent
        {
            [Key]
            public string Id { get; set; } = Guid.NewGuid().ToString();

            [Required]
            [StringLength(100)]
            public string Name { get; set; } = string.Empty;

            [StringLength(500)]
            public string Description { get; set; } = string.Empty;

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
            public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        }
    
}
