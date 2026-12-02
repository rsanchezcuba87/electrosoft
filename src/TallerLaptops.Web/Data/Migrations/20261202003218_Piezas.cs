using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TallerLaptops.Web.Data.Migrations;

/// <inheritdoc />
public partial class _20261202003218_Piezas : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Piezas",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Categoria = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                Marca = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                Descripcion = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                CapacidadGb = table.Column<int>(type: "integer", nullable: true),
                TipoRam = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                VelocidadMhz = table.Column<int>(type: "integer", nullable: true),
                TipoDisco = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                TamanoPulgadas = table.Column<decimal>(type: "numeric(4,1)", nullable: true),
                TipoPantalla = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true),
                Resolucion = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                Conector = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                PotenciaW = table.Column<int>(type: "integer", nullable: true),
                CompatibleCon = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                Cantidad = table.Column<int>(type: "integer", nullable: false),
                StockMinimo = table.Column<int>(type: "integer", nullable: false),
                PrecioCompra = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                PrecioVenta = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                Proveedor = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                FechaCompra = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                Notas = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Piezas", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Piezas_Categoria",
            table: "Piezas",
            column: "Categoria");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Piezas");
    }
}
