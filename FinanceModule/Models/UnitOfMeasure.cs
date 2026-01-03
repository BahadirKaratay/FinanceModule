using System.ComponentModel.DataAnnotations;

namespace FinanceModule.Models
{
    public class UnitOfMeasure
    {
        [Key]
        public int UnitId { get; set; }

        [Required]
        [StringLength(10)]
        public string UnitCode { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string UnitName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? ModifiedDate { get; set; }

        // Navigation property
        public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
        public virtual ICollection<BOM> BOMs { get; set; } = new List<BOM>();
    }
}
