using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFCoreProject.Migrations
{
    /// <inheritdoc />
    public partial class Added_FuelClass : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CarModels_CarBrands_BrandId",
                table: "CarModels");

            migrationBuilder.DropForeignKey(
                name: "FK_Cars_BanTypes_BanId",
                table: "Cars");

            migrationBuilder.DropForeignKey(
                name: "FK_Cars_CarBrands_BrandId",
                table: "Cars");

            migrationBuilder.DropForeignKey(
                name: "FK_Cars_Colors_ColorId",
                table: "Cars");

            migrationBuilder.DropTable(
                name: "Colors");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CarBrands",
                table: "CarBrands");

            migrationBuilder.RenameTable(
                name: "CarBrands",
                newName: "CarBrand");

            migrationBuilder.RenameColumn(
                name: "BanId",
                table: "Cars",
                newName: "FuelId");

            migrationBuilder.RenameIndex(
                name: "IX_Cars_BanId",
                table: "Cars",
                newName: "IX_Cars_FuelId");

            migrationBuilder.AddColumn<int>(
                name: "BanTypeId",
                table: "Cars",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CarBrand",
                table: "CarBrand",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Fuels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fuels", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cars_BanTypeId",
                table: "Cars",
                column: "BanTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_CarModels_CarBrand_BrandId",
                table: "CarModels",
                column: "BrandId",
                principalTable: "CarBrand",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Cars_BanTypes_BanTypeId",
                table: "Cars",
                column: "BanTypeId",
                principalTable: "BanTypes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Cars_CarBrand_BrandId",
                table: "Cars",
                column: "BrandId",
                principalTable: "CarBrand",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Cars_CarBrand_ColorId",
                table: "Cars",
                column: "ColorId",
                principalTable: "CarBrand",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Cars_Fuels_FuelId",
                table: "Cars",
                column: "FuelId",
                principalTable: "Fuels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CarModels_CarBrand_BrandId",
                table: "CarModels");

            migrationBuilder.DropForeignKey(
                name: "FK_Cars_BanTypes_BanTypeId",
                table: "Cars");

            migrationBuilder.DropForeignKey(
                name: "FK_Cars_CarBrand_BrandId",
                table: "Cars");

            migrationBuilder.DropForeignKey(
                name: "FK_Cars_CarBrand_ColorId",
                table: "Cars");

            migrationBuilder.DropForeignKey(
                name: "FK_Cars_Fuels_FuelId",
                table: "Cars");

            migrationBuilder.DropTable(
                name: "Fuels");

            migrationBuilder.DropIndex(
                name: "IX_Cars_BanTypeId",
                table: "Cars");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CarBrand",
                table: "CarBrand");

            migrationBuilder.DropColumn(
                name: "BanTypeId",
                table: "Cars");

            migrationBuilder.RenameTable(
                name: "CarBrand",
                newName: "CarBrands");

            migrationBuilder.RenameColumn(
                name: "FuelId",
                table: "Cars",
                newName: "BanId");

            migrationBuilder.RenameIndex(
                name: "IX_Cars_FuelId",
                table: "Cars",
                newName: "IX_Cars_BanId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CarBrands",
                table: "CarBrands",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Colors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Colors", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_CarModels_CarBrands_BrandId",
                table: "CarModels",
                column: "BrandId",
                principalTable: "CarBrands",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Cars_BanTypes_BanId",
                table: "Cars",
                column: "BanId",
                principalTable: "BanTypes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Cars_CarBrands_BrandId",
                table: "Cars",
                column: "BrandId",
                principalTable: "CarBrands",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Cars_Colors_ColorId",
                table: "Cars",
                column: "ColorId",
                principalTable: "Colors",
                principalColumn: "Id");
        }
    }
}
