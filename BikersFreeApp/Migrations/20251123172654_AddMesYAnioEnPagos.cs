using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BikersFreeApp.Migrations
{
    /// <inheritdoc />
    public partial class AddMesYAnioEnPagos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AnioCorrespondiente",
                table: "PagosDeCuotas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MesCorrespondiente",
                table: "PagosDeCuotas",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AnioCorrespondiente",
                table: "PagosDeCuotas");

            migrationBuilder.DropColumn(
                name: "MesCorrespondiente",
                table: "PagosDeCuotas");
        }
    }
}
