using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FinanceModule.Migrations
{
    /// <inheritdoc />
    public partial class AddTransactionSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TransactionCodes",
                columns: table => new
                {
                    TransactionCodeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TransactionType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    StockEffect = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionCodes", x => x.TransactionCodeId);
                });

            migrationBuilder.CreateTable(
                name: "MaterialTransactions",
                columns: table => new
                {
                    TransactionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransactionCodeId = table.Column<int>(type: "int", nullable: false),
                    MaterialId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    UnitOfMeasureId = table.Column<int>(type: "int", nullable: false),
                    WarehouseCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DocumentNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ReferenceId = table.Column<int>(type: "int", nullable: true),
                    UnitCost = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    TotalValue = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialTransactions", x => x.TransactionId);
                    table.ForeignKey(
                        name: "FK_MaterialTransactions_Materials_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materials",
                        principalColumn: "MaterialId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialTransactions_TransactionCodes_TransactionCodeId",
                        column: x => x.TransactionCodeId,
                        principalTable: "TransactionCodes",
                        principalColumn: "TransactionCodeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialTransactions_UnitOfMeasures_UnitOfMeasureId",
                        column: x => x.UnitOfMeasureId,
                        principalTable: "UnitOfMeasures",
                        principalColumn: "UnitId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "TransactionCodes",
                columns: new[] { "TransactionCodeId", "Code", "CreatedBy", "CreatedDate", "Description", "IsActive", "ModifiedBy", "ModifiedDate", "Notes", "StockEffect", "TransactionType" },
                values: new object[,]
                {
                    { 1, "10", null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "SATINALMA", true, null, null, null, 1, "Purchase" },
                    { 2, "11", null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "SATINALMA İADE", true, null, null, null, -1, "Purchase" },
                    { 3, "12", null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "SATINALMA DÜZELTME", true, null, null, null, 0, "Purchase" },
                    { 4, "20", null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "SATIŞ", true, null, null, null, -1, "Sales" },
                    { 5, "21", null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "SATIŞ İADE", true, null, null, null, 1, "Sales" },
                    { 6, "22", null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "SATIŞ DÜZELTME", true, null, null, null, 0, "Sales" },
                    { 7, "30", null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "SAYIM DÜZELTME +", true, null, null, null, 1, "Inventory" },
                    { 8, "31", null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "SAYIM DÜZELTME -", true, null, null, null, -1, "Inventory" },
                    { 9, "40", null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "FATURA DÜZELTME +", true, null, null, null, 1, "Adjustment" },
                    { 10, "41", null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "FATURA DÜZELTME -", true, null, null, null, -1, "Adjustment" },
                    { 11, "50", null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "MASRAF YERİNE TÜKETME", true, null, null, null, -1, "Cost Center" },
                    { 12, "51", null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "MASRAF YERİNE TÜKETME İPTAL", true, null, null, null, 1, "Cost Center" },
                    { 13, "52", null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "MASRAF YERİNE TÜKETME DÜZELTME", true, null, null, null, 0, "Cost Center" },
                    { 14, "60", null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "SİSTEME ALMAK", true, null, null, null, 1, "System" },
                    { 15, "99", null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Take Over", true, null, null, null, 1, "System" },
                    { 16, "70", null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Üretim", true, null, null, null, 1, "Production" },
                    { 17, "71", null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Üretim İptal", true, null, null, null, -1, "Production" },
                    { 18, "72", null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Üretim Düzeltme", true, null, null, null, 0, "Production" },
                    { 19, "80", null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Tüketim", true, null, null, null, -1, "Consumption" },
                    { 20, "81", null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Tüketim İptal", true, null, null, null, 1, "Consumption" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MaterialTransactions_MaterialId",
                table: "MaterialTransactions",
                column: "MaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialTransactions_TransactionCodeId",
                table: "MaterialTransactions",
                column: "TransactionCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialTransactions_UnitOfMeasureId",
                table: "MaterialTransactions",
                column: "UnitOfMeasureId");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionCodes_Code",
                table: "TransactionCodes",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MaterialTransactions");

            migrationBuilder.DropTable(
                name: "TransactionCodes");
        }
    }
}
