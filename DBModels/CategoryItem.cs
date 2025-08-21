using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ContentStorageService.DBModels
{
    [Table("CategoryItems", Schema = "root")]
    public class CategoryItem
    {
        [Key]
        public int CatItemID { get; set; }

        [Required]
        public int CategoryID { get; set; }

        [Required]
        [StringLength(200)]
        public string CatItem { get; set; } = string.Empty;

        [StringLength(200)]
        public string? CatItemCode { get; set; }

        [Required]
        public bool IsSystemCode { get; set; }

        [Required]
        public bool IsActive { get; set; }

        public int? ItemOrder { get; set; }

        [StringLength(200)]
        public string? UserCatItemCode { get; set; }

        // Navigation Property
        [ForeignKey("CategoryID")]
        public virtual Category? Category { get; set; }
    }
}
