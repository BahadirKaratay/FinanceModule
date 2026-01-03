using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanceModule.Models
{
    public class Material
    {
        [Key]
        public int MaterialId { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Material Code")]
        public string MaterialCode { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Display(Name = "Material Name")]
        public string MaterialName { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Unit of Measure")]
        public int UnitOfMeasureId { get; set; }

        [Required]
        [Display(Name = "Material Type")]
        public int MaterialTypeId { get; set; }

        [StringLength(20)]
        [Display(Name = "Group Code")]
        public string? GroupCode { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        [Display(Name = "Unit Cost")]
        public decimal? UnitCost { get; set; }

        [StringLength(50)]
        [Display(Name = "Warehouse Code")]
        public string? WarehouseCode { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [StringLength(100)]
        public string? CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        [StringLength(100)]
        public string? ModifiedBy { get; set; }

        // Navigation properties
        [ForeignKey("UnitOfMeasureId")]
        public virtual UnitOfMeasure UnitOfMeasure { get; set; } = null!;

        [ForeignKey("MaterialTypeId")]
        public virtual MaterialType MaterialType { get; set; } = null!;

        // BOM relationships
        [InverseProperty("ParentMaterial")]
        public virtual ICollection<BOM> BOMParents { get; set; } = new List<BOM>();

        [InverseProperty("ChildMaterial")]
        public virtual ICollection<BOM> BOMChildren { get; set; } = new List<BOM>();
    }
}
