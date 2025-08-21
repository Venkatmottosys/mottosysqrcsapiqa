using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ContentStorageService.DBModels
{
    [Table("Categories", Schema = "root")]
    public class Category
    {
        [Key]
        public int CategoryID { get; set; }

        [Required]
        [StringLength(200)]
        public string CategoryCode { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string CategoryName { get; set; } = string.Empty;

        [Required]
        public bool IsSystemCategory { get; set; }

        [Required]
        public bool IsActive { get; set; }
    }
}
