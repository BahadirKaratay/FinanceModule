using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanceModule.Models
{
    public class BOM
    {
        [Key]
        public int BOMId { get; set; }

        [Required]
        [Display(Name = "Parent Material")]
        public int ParentMaterialId { get; set; }

        [Required]
        [Display(Name = "Child Material")]
        public int ChildMaterialId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,4)")]
        [Display(Name = "Quantity")]
        public decimal Quantity { get; set; }

        [Required]
        [Display(Name = "Unit of Measure")]
        public int UnitOfMeasureId { get; set; }

        [Display(Name = "Sequence")]
        public int SequenceNumber { get; set; }

        [StringLength(500)]
        [Display(Name = "Notes")]
        public string? Notes { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [StringLength(100)]
        public string? CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        [StringLength(100)]
        public string? ModifiedBy { get; set; }

        // Navigation properties
        [ForeignKey("ParentMaterialId")]
        public virtual Material ParentMaterial { get; set; } = null!;

        [ForeignKey("ChildMaterialId")]
        public virtual Material ChildMaterial { get; set; } = null!;

        [ForeignKey("UnitOfMeasureId")]
        public virtual UnitOfMeasure UnitOfMeasure { get; set; } = null!;
    }
}
