using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DailyWarehouseHandling.Infrastructure.Migrations
{
	/// <inheritdoc />
	public partial class changeSomething : Migration
	{
		/// <inheritdoc />
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.CreateTable(
				name: "DailyWarehouseHandlingProces",
				columns: table => new
				{
					Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
					ProductId = table.Column<string>(type: "nvarchar(max)", nullable: false),
					PersianDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
					AmountOfDifference = table.Column<float>(type: "real", nullable: false),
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
					table.PrimaryKey("PK_DailyWarehouseHandlingProces", x => x.Id);
				});

			migrationBuilder.CreateTable(
				name: "Foods",
				columns: table => new
				{
					Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
					FoodName = table.Column<string>(type: "nvarchar(max)", nullable: false),
					SepidzId = table.Column<int>(type: "int", nullable: false),
					IsActive = table.Column<bool>(type: "bit", nullable: false),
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
					table.PrimaryKey("PK_Foods", x => x.Id);
				});

			migrationBuilder.CreateTable(
				name: "Products",
				columns: table => new
				{
					Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
					ProductName = table.Column<string>(type: "nvarchar(max)", nullable: true),
					UnitOfMeasurement = table.Column<string>(type: "nvarchar(max)", nullable: true),
					IsActive = table.Column<bool>(type: "bit", nullable: true),
					Description = table.Column<string>(type: "nvarchar(max)", nullable: true, defaultValue: ""),
					ImageName = table.Column<string>(type: "nvarchar(max)", nullable: true, defaultValue: ""),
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
					table.PrimaryKey("PK_Products", x => x.Id);
				});

			migrationBuilder.CreateTable(
				name: "RoleClaims",
				columns: table => new
				{
					Id = table.Column<int>(type: "int", nullable: false)
						.Annotation("SqlServer:Identity", "1, 1"),
					RoleId = table.Column<string>(type: "nvarchar(max)", nullable: true),
					ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
					ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_RoleClaims", x => x.Id);
				});

			migrationBuilder.CreateTable(
				name: "Roles",
				columns: table => new
				{
					Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
					Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
					NormalizedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
					ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_Roles", x => x.Id);
				});

			migrationBuilder.CreateTable(
				name: "UserClaims",
				columns: table => new
				{
					Id = table.Column<int>(type: "int", nullable: false)
						.Annotation("SqlServer:Identity", "1, 1"),
					UserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
					ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
					ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_UserClaims", x => x.Id);
				});

			migrationBuilder.CreateTable(
				name: "UserLogins",
				columns: table => new
				{
					LoginProvider = table.Column<string>(type: "nvarchar(max)", nullable: false),
					ProviderKey = table.Column<string>(type: "nvarchar(max)", nullable: false),
					ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
					UserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
				},
				constraints: table =>
				{
				});

			migrationBuilder.CreateTable(
				name: "UserRoles",
				columns: table => new
				{
					UserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
					RoleId = table.Column<string>(type: "nvarchar(max)", nullable: true)
				},
				constraints: table =>
				{
				});

			migrationBuilder.CreateTable(
				name: "Users",
				columns: table => new
				{
					Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
					UserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
					NormalizedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
					Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
					NormalizedEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
					EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
					PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
					SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
					ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
					PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
					PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
					TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
					LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
					LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
					AccessFailedCount = table.Column<int>(type: "int", nullable: false)
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_Users", x => x.Id);
				});

			migrationBuilder.CreateTable(
				name: "UserTokens",
				columns: table => new
				{
					UserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
					LoginProvider = table.Column<string>(type: "nvarchar(max)", nullable: false),
					Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
					Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
				},
				constraints: table =>
				{
				});

			migrationBuilder.CreateTable(
				name: "DailyWarehouseHandlingProcesDetails",
				columns: table => new
				{
					Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
					DailyWarehouseHandlingProcesId = table.Column<string>(type: "nvarchar(450)", nullable: false),
					FirstPeriod = table.Column<float>(type: "real", nullable: false),
					EndPeroid = table.Column<float>(type: "real", nullable: false),
					TotalSepidzSale = table.Column<float>(type: "real", nullable: false),
					InputAmount = table.Column<float>(type: "real", nullable: false),
					TotalZoodPazSale = table.Column<float>(type: "real", nullable: false),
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
					table.PrimaryKey("PK_DailyWarehouseHandlingProcesDetails", x => x.Id);
					table.ForeignKey(
						name: "FK_DailyWarehouseHandlingProcesDetails_DailyWarehouseHandlingProces_DailyWarehouseHandlingProcesId",
						column: x => x.DailyWarehouseHandlingProcesId,
						principalTable: "DailyWarehouseHandlingProces",
						principalColumn: "Id",
						onDelete: ReferentialAction.Cascade);
				});

			migrationBuilder.CreateTable(
				name: "Consumtions",
				columns: table => new
				{
					Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
					FoodId = table.Column<string>(type: "nvarchar(450)", nullable: false),
					ProductId = table.Column<string>(type: "nvarchar(450)", nullable: false),
					Amount = table.Column<float>(type: "real", nullable: false),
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
					table.PrimaryKey("PK_Consumtions", x => x.Id);
					table.ForeignKey(
						name: "FK_Consumtions_Foods_FoodId",
						column: x => x.FoodId,
						principalTable: "Foods",
						principalColumn: "Id",
						onDelete: ReferentialAction.Cascade);
					table.ForeignKey(
						name: "FK_Consumtions_Products_ProductId",
						column: x => x.ProductId,
						principalTable: "Products",
						principalColumn: "Id",
						onDelete: ReferentialAction.Cascade);
				});

			migrationBuilder.CreateIndex(
				name: "IX_Consumtions_FoodId",
				table: "Consumtions",
				column: "FoodId");

			migrationBuilder.CreateIndex(
				name: "IX_Consumtions_ProductId",
				table: "Consumtions",
				column: "ProductId");

			migrationBuilder.CreateIndex(
				name: "IX_DailyWarehouseHandlingProcesDetails_DailyWarehouseHandlingProcesId",
				table: "DailyWarehouseHandlingProcesDetails",
				column: "DailyWarehouseHandlingProcesId");
		}

		/// <inheritdoc />
		protected override void Down(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.DropTable(
				name: "Consumtions");

			migrationBuilder.DropTable(
				name: "DailyWarehouseHandlingProcesDetails");

			migrationBuilder.DropTable(
				name: "RoleClaims");

			migrationBuilder.DropTable(
				name: "Roles");

			migrationBuilder.DropTable(
				name: "UserClaims");

			migrationBuilder.DropTable(
				name: "UserLogins");

			migrationBuilder.DropTable(
				name: "UserRoles");

			migrationBuilder.DropTable(
				name: "Users");

			migrationBuilder.DropTable(
				name: "UserTokens");

			migrationBuilder.DropTable(
				name: "Foods");

			migrationBuilder.DropTable(
				name: "Products");

			migrationBuilder.DropTable(
				name: "DailyWarehouseHandlingProces");
		}
	}
}
