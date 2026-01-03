using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanceModule.Models
{
    public class MaterialTransaction
    {
        [Key]
        public int TransactionId { get; set; }

        [Required]
        [Display(Name = "Transaction Date")]
        public DateTime TransactionDate { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Transaction Code")]
        public int TransactionCodeId { get; set; }

        [Required]
        [Display(Name = "Material")]
        public int MaterialId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,4)")]
        [Display(Name = "Quantity")]
        public decimal Quantity { get; set; }

        [Required]
        [Display(Name = "Unit of Measure")]
        public int UnitOfMeasureId { get; set; }

        [StringLength(50)]
        [Display(Name = "Warehouse Code")]
        public string? WarehouseCode { get; set; }

        [StringLength(50)]
        [Display(Name = "Document Number")]
        public string? DocumentNumber { get; set; }

        [Display(Name = "Reference ID")]
        public int? ReferenceId { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        [Display(Name = "Unit Cost")]
        public decimal? UnitCost { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        [Display(Name = "Total Value")]
        public decimal? TotalValue { get; set; }

        [StringLength(500)]
        [Display(Name = "Notes")]
        public string? Notes { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Created By")]
        public string CreatedBy { get; set; } = "System";

        [Required]
        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Soft delete - only if absolutely necessary (normally transactions are never deleted)
        public bool IsActive { get; set; } = true;

        // Navigation properties
        [ForeignKey("TransactionCodeId")]
        public virtual TransactionCode TransactionCode { get; set; } = null!;

        [ForeignKey("MaterialId")]
        public virtual Material Material { get; set; } = null!;

        [ForeignKey("UnitOfMeasureId")]
        public virtual UnitOfMeasure UnitOfMeasure { get; set; } = null!;
    }
}
