using System.ComponentModel.DataAnnotations;

namespace FinanceModule.Models
{
    public class TransactionCode
    {
        [Key]
        public int TransactionCodeId { get; set; }

        [Required]
        [Display(Name = "Transaction Code")]
        [StringLength(10)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Description")]
        [StringLength(200)]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Transaction Type")]
        [StringLength(50)]
        public string? TransactionType { get; set; } // Purchase, Sales, Production, etc.

        [Display(Name = "Effect on Stock")]
        public StockEffect StockEffect { get; set; } = StockEffect.None;

        [Display(Name = "Notes")]
        [StringLength(500)]
        public string? Notes { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [StringLength(100)]
        public string? CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        [StringLength(100)]
        public string? ModifiedBy { get; set; }

        // Navigation property
        public virtual ICollection<MaterialTransaction> MaterialTransactions { get; set; } = new List<MaterialTransaction>();
    }

    public enum StockEffect
    {
        None = 0,           // No stock effect
        Increase = 1,       // Stock IN (+)
        Decrease = -1       // Stock OUT (-)
    }
}
