using Microsoft.EntityFrameworkCore;
using FinanceModule.Models;

namespace FinanceModule.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Material> Materials { get; set; }
        public DbSet<BOM> BOMs { get; set; }
        public DbSet<UnitOfMeasure> UnitOfMeasures { get; set; }
        public DbSet<MaterialType> MaterialTypes { get; set; }
        public DbSet<TransactionCode> TransactionCodes { get; set; }
        public DbSet<MaterialTransaction> MaterialTransactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure BOM relationships
            modelBuilder.Entity<BOM>()
                .HasOne(b => b.ParentMaterial)
                .WithMany(m => m.BOMParents)
                .HasForeignKey(b => b.ParentMaterialId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BOM>()
                .HasOne(b => b.ChildMaterial)
                .WithMany(m => m.BOMChildren)
                .HasForeignKey(b => b.ChildMaterialId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure unique indexes
            modelBuilder.Entity<Material>()
                .HasIndex(m => m.MaterialCode)
                .IsUnique();

            modelBuilder.Entity<UnitOfMeasure>()
                .HasIndex(u => u.UnitCode)
                .IsUnique();

            modelBuilder.Entity<MaterialType>()
                .HasIndex(mt => mt.TypeCode)
                .IsUnique();

            // Configure TransactionCode unique index
            modelBuilder.Entity<TransactionCode>()
                .HasIndex(tc => tc.Code)
                .IsUnique();

            // Configure MaterialTransaction relationships
            modelBuilder.Entity<MaterialTransaction>()
                .HasOne(mt => mt.TransactionCode)
                .WithMany(tc => tc.MaterialTransactions)
                .HasForeignKey(mt => mt.TransactionCodeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MaterialTransaction>()
                .HasOne(mt => mt.Material)
                .WithMany()
                .HasForeignKey(mt => mt.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed initial data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            // Seed Units of Measure
            modelBuilder.Entity<UnitOfMeasure>().HasData(
                new UnitOfMeasure { UnitId = 1, UnitCode = "KG", UnitName = "Kilogram", CreatedDate = seedDate },
                new UnitOfMeasure { UnitId = 2, UnitCode = "LT", UnitName = "Liter", CreatedDate = seedDate },
                new UnitOfMeasure { UnitId = 3, UnitCode = "ADET", UnitName = "Piece", CreatedDate = seedDate },
                new UnitOfMeasure { UnitId = 4, UnitCode = "M", UnitName = "Meter", CreatedDate = seedDate },
                new UnitOfMeasure { UnitId = 5, UnitCode = "M2", UnitName = "Square Meter", CreatedDate = seedDate },
                new UnitOfMeasure { UnitId = 6, UnitCode = "M3", UnitName = "Cubic Meter", CreatedDate = seedDate },
                new UnitOfMeasure { UnitId = 7, UnitCode = "TON", UnitName = "Ton", CreatedDate = seedDate },
                new UnitOfMeasure { UnitId = 8, UnitCode = "GR", UnitName = "Gram", CreatedDate = seedDate }
            );

            // Seed Material Types
            modelBuilder.Entity<MaterialType>().HasData(
                new MaterialType { TypeId = 1, TypeCode = "RAW", TypeName = "Raw Material", CreatedDate = seedDate },
                new MaterialType { TypeId = 2, TypeCode = "SEMI", TypeName = "Semi-Finished Product", CreatedDate = seedDate },
                new MaterialType { TypeId = 3, TypeCode = "FINISHED", TypeName = "Finished Product", CreatedDate = seedDate },
                new MaterialType { TypeId = 4, TypeCode = "PACKAGING", TypeName = "Packaging Material", CreatedDate = seedDate },
                new MaterialType { TypeId = 5, TypeCode = "CONSUMABLE", TypeName = "Consumable", CreatedDate = seedDate }
            );

            // Seed Transaction Codes
            modelBuilder.Entity<TransactionCode>().HasData(
                // Purchasing
                new TransactionCode { TransactionCodeId = 1, Code = "10", Description = "SATINALMA", TransactionType = "Purchase", StockEffect = StockEffect.Increase, CreatedDate = seedDate },
                new TransactionCode { TransactionCodeId = 2, Code = "11", Description = "SATINALMA İADE", TransactionType = "Purchase", StockEffect = StockEffect.Decrease, CreatedDate = seedDate },
                new TransactionCode { TransactionCodeId = 3, Code = "12", Description = "SATINALMA DÜZELTME", TransactionType = "Purchase", StockEffect = StockEffect.None, CreatedDate = seedDate },

                // Sales
                new TransactionCode { TransactionCodeId = 4, Code = "20", Description = "SATIŞ", TransactionType = "Sales", StockEffect = StockEffect.Decrease, CreatedDate = seedDate },
                new TransactionCode { TransactionCodeId = 5, Code = "21", Description = "SATIŞ İADE", TransactionType = "Sales", StockEffect = StockEffect.Increase, CreatedDate = seedDate },
                new TransactionCode { TransactionCodeId = 6, Code = "22", Description = "SATIŞ DÜZELTME", TransactionType = "Sales", StockEffect = StockEffect.None, CreatedDate = seedDate },

                // Inventory Count
                new TransactionCode { TransactionCodeId = 7, Code = "30", Description = "SAYIM DÜZELTME +", TransactionType = "Inventory", StockEffect = StockEffect.Increase, CreatedDate = seedDate },
                new TransactionCode { TransactionCodeId = 8, Code = "31", Description = "SAYIM DÜZELTME -", TransactionType = "Inventory", StockEffect = StockEffect.Decrease, CreatedDate = seedDate },

                // Invoice Adjustments
                new TransactionCode { TransactionCodeId = 9, Code = "40", Description = "FATURA DÜZELTME +", TransactionType = "Adjustment", StockEffect = StockEffect.Increase, CreatedDate = seedDate },
                new TransactionCode { TransactionCodeId = 10, Code = "41", Description = "FATURA DÜZELTME -", TransactionType = "Adjustment", StockEffect = StockEffect.Decrease, CreatedDate = seedDate },

                // Cost Center
                new TransactionCode { TransactionCodeId = 11, Code = "50", Description = "MASRAF YERİNE TÜKETME", TransactionType = "Cost Center", StockEffect = StockEffect.Decrease, CreatedDate = seedDate },
                new TransactionCode { TransactionCodeId = 12, Code = "51", Description = "MASRAF YERİNE TÜKETME İPTAL", TransactionType = "Cost Center", StockEffect = StockEffect.Increase, CreatedDate = seedDate },
                new TransactionCode { TransactionCodeId = 13, Code = "52", Description = "MASRAF YERİNE TÜKETME DÜZELTME", TransactionType = "Cost Center", StockEffect = StockEffect.None, CreatedDate = seedDate },

                // System
                new TransactionCode { TransactionCodeId = 14, Code = "60", Description = "SİSTEME ALMAK", TransactionType = "System", StockEffect = StockEffect.Increase, CreatedDate = seedDate },
                new TransactionCode { TransactionCodeId = 15, Code = "99", Description = "Take Over", TransactionType = "System", StockEffect = StockEffect.Increase, CreatedDate = seedDate },

                // Production
                new TransactionCode { TransactionCodeId = 16, Code = "70", Description = "Üretim", TransactionType = "Production", StockEffect = StockEffect.Increase, CreatedDate = seedDate },
                new TransactionCode { TransactionCodeId = 17, Code = "71", Description = "Üretim İptal", TransactionType = "Production", StockEffect = StockEffect.Decrease, CreatedDate = seedDate },
                new TransactionCode { TransactionCodeId = 18, Code = "72", Description = "Üretim Düzeltme", TransactionType = "Production", StockEffect = StockEffect.None, CreatedDate = seedDate },

                // Consumption
                new TransactionCode { TransactionCodeId = 19, Code = "80", Description = "Tüketim", TransactionType = "Consumption", StockEffect = StockEffect.Decrease, CreatedDate = seedDate },
                new TransactionCode { TransactionCodeId = 20, Code = "81", Description = "Tüketim İptal", TransactionType = "Consumption", StockEffect = StockEffect.Increase, CreatedDate = seedDate }
            );
        }
    }
}
