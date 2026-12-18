using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LogisticaIA.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddPedidoFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "HorarioLimite",
                table: "Pedidos",
                newName: "RemitenteTelefono");

            migrationBuilder.AlterColumn<decimal>(
                name: "MontoCobro",
                table: "Pedidos",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AddColumn<string>(
                name: "DescripcionPaquete",
                table: "Pedidos",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DestinatarioNombre",
                table: "Pedidos",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DestinatarioTelefono",
                table: "Pedidos",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HorarioEntrega",
                table: "Pedidos",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HorarioRetiro",
                table: "Pedidos",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QuienPaga",
                table: "Pedidos",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "RemitenteNombre",
                table: "Pedidos",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DescripcionPaquete",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "DestinatarioNombre",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "DestinatarioTelefono",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "HorarioEntrega",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "HorarioRetiro",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "QuienPaga",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "RemitenteNombre",
                table: "Pedidos");

            migrationBuilder.RenameColumn(
                name: "RemitenteTelefono",
                table: "Pedidos",
                newName: "HorarioLimite");

            migrationBuilder.AlterColumn<decimal>(
                name: "MontoCobro",
                table: "Pedidos",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2,
                oldNullable: true);
        }
    }
}
