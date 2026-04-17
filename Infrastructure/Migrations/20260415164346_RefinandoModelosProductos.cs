using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Datos.Migrations
{
    /// <inheritdoc />
    public partial class RefinandoModelosProductos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DynamicValues");

            migrationBuilder.DropTable(
                name: "Precios");

            migrationBuilder.DropTable(
                name: "DynamicFields");

            migrationBuilder.DropTable(
                name: "ListasPrecio");

            migrationBuilder.DropColumn(
                name: "Descripcion",
                table: "LineasTransaccion");

            migrationBuilder.AddColumn<decimal>(
                name: "DescuentoMonto",
                table: "LineasTransaccion",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DescuentoPorciento",
                table: "LineasTransaccion",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MotivoDescuento",
                table: "LineasTransaccion",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PrecioFinal",
                table: "LineasTransaccion",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Costo",
                table: "Items",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PrecioVenta",
                table: "Items",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DescuentoMonto",
                table: "LineasTransaccion");

            migrationBuilder.DropColumn(
                name: "DescuentoPorciento",
                table: "LineasTransaccion");

            migrationBuilder.DropColumn(
                name: "MotivoDescuento",
                table: "LineasTransaccion");

            migrationBuilder.DropColumn(
                name: "PrecioFinal",
                table: "LineasTransaccion");

            migrationBuilder.DropColumn(
                name: "Costo",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "PrecioVenta",
                table: "Items");

            migrationBuilder.AddColumn<string>(
                name: "Descripcion",
                table: "LineasTransaccion",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "DynamicFields",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DataType = table.Column<string>(type: "text", nullable: false),
                    EntityName = table.Column<string>(type: "text", nullable: false),
                    Nombre = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DynamicFields", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ListasPrecio",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MonedaId = table.Column<int>(type: "integer", nullable: false),
                    Nombre = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListasPrecio", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ListasPrecio_Monedas_MonedaId",
                        column: x => x.MonedaId,
                        principalTable: "Monedas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DynamicValues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FieldId = table.Column<int>(type: "integer", nullable: false),
                    EntityId = table.Column<int>(type: "integer", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DynamicValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DynamicValues_DynamicFields_FieldId",
                        column: x => x.FieldId,
                        principalTable: "DynamicFields",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Precios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ItemId = table.Column<int>(type: "integer", nullable: false),
                    ListaPrecioId = table.Column<int>(type: "integer", nullable: false),
                    FechaDesde = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FechaHasta = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Monto = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Precios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Precios_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Precios_ListasPrecio_ListaPrecioId",
                        column: x => x.ListaPrecioId,
                        principalTable: "ListasPrecio",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DynamicValues_FieldId",
                table: "DynamicValues",
                column: "FieldId");

            migrationBuilder.CreateIndex(
                name: "IX_ListasPrecio_MonedaId",
                table: "ListasPrecio",
                column: "MonedaId");

            migrationBuilder.CreateIndex(
                name: "IX_Precios_ItemId",
                table: "Precios",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Precios_ListaPrecioId",
                table: "Precios",
                column: "ListaPrecioId");
        }
    }
}
