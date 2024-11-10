using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DailyWarehouseHandling.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedMonthWarehosueHandling : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MonthlyWarehouseHandlingPorces",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsFinally = table.Column<bool>(type: "bit", nullable: false),
                    StartDate = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EndDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateModified = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsHide = table.Column<bool>(type: "bit", nullable: false),
                    DateOfHiding = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FirstExtraProperty = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecondExtraProperty = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThirdExtraProperty = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FourthExtraProperty = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FifthExtraProperty = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonthlyWarehouseHandlingPorces", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MonthlyWarehouseHandlingDetails",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MonthlyWarehouseHandlingId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProductId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FirstOfTheMonth = table.Column<float>(type: "real", nullable: false),
                    EndOfTheMonth = table.Column<float>(type: "real", nullable: false),
                    Entrance = table.Column<float>(type: "real", nullable: false),
                    AmountSales = table.Column<float>(type: "real", nullable: false),
                    AnnonymousSales = table.Column<float>(type: "real", nullable: false),
                    Result = table.Column<float>(type: "real", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateModified = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsHide = table.Column<bool>(type: "bit", nullable: false),
                    DateOfHiding = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FirstExtraProperty = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecondExtraProperty = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThirdExtraProperty = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FourthExtraProperty = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FifthExtraProperty = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonthlyWarehouseHandlingDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MonthlyWarehouseHandlingDetails_MonthlyWarehouseHandlingPorces_MonthlyWarehouseHandlingId",
                        column: x => x.MonthlyWarehouseHandlingId,
                        principalTable: "MonthlyWarehouseHandlingPorces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MonthlyWarehouseHandlingDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MonthlyWarehouseHandlingDetails_MonthlyWarehouseHandlingId",
                table: "MonthlyWarehouseHandlingDetails",
                column: "MonthlyWarehouseHandlingId");

            migrationBuilder.CreateIndex(
                name: "IX_MonthlyWarehouseHandlingDetails_ProductId",
                table: "MonthlyWarehouseHandlingDetails",
                column: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MonthlyWarehouseHandlingDetails");

            migrationBuilder.DropTable(
                name: "MonthlyWarehouseHandlingPorces");
        }
    }
}
