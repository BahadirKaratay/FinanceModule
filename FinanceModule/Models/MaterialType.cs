using System.ComponentModel.DataAnnotations;

namespace FinanceModule.Models
{
    public class MaterialType
    {
        [Key]
        public int TypeId { get; set; }

        [Required]
        [StringLength(20)]
        public string TypeCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string TypeName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? ModifiedDate { get; set; }

        // Navigation property
        public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
    }
}
