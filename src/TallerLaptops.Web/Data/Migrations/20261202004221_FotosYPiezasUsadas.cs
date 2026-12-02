using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TallerLaptops.Web.Data.Migrations;

/// <inheritdoc />
public partial class _20261202004221_FotosYPiezasUsadas : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "CantidadPieza",
            table: "Reparaciones",
            type: "integer",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "PiezaId",
            table: "Reparaciones",
            type: "integer",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "FotosLaptop",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                LaptopId = table.Column<int>(type: "integer", nullable: false),
                Datos = table.Column<byte[]>(type: "bytea", nullable: false),
                TipoContenido = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                EsPrincipal = table.Column<bool>(type: "boolean", nullable: false),
                FechaSubida = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                Credito = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                FuenteUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FotosLaptop", x => x.Id);
                table.ForeignKey(
                    name: "FK_FotosLaptop_Laptops_LaptopId",
                    column: x => x.LaptopId,
                    principalTable: "Laptops",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PiezasServicio",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ServicioId = table.Column<int>(type: "integer", nullable: false),
                PiezaId = table.Column<int>(type: "integer", nullable: true),
                Descripcion = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Cantidad = table.Column<int>(type: "integer", nullable: false),
                CostoUnitario = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                PrecioUnitario = table.Column<decimal>(type: "numeric(10,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PiezasServicio", x => x.Id);
                table.ForeignKey(
                    name: "FK_PiezasServicio_Piezas_PiezaId",
                    column: x => x.PiezaId,
                    principalTable: "Piezas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_PiezasServicio_Servicios_ServicioId",
                    column: x => x.ServicioId,
                    principalTable: "Servicios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Reparaciones_PiezaId",
            table: "Reparaciones",
            column: "PiezaId");

        migrationBuilder.CreateIndex(
            name: "IX_FotosLaptop_LaptopId_EsPrincipal",
            table: "FotosLaptop",
            columns: new[] { "LaptopId", "EsPrincipal" });

        migrationBuilder.CreateIndex(
            name: "IX_PiezasServicio_PiezaId",
            table: "PiezasServicio",
            column: "PiezaId");

        migrationBuilder.CreateIndex(
            name: "IX_PiezasServicio_ServicioId",
            table: "PiezasServicio",
            column: "ServicioId");

        migrationBuilder.AddForeignKey(
            name: "FK_Reparaciones_Piezas_PiezaId",
            table: "Reparaciones",
            column: "PiezaId",
            principalTable: "Piezas",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Reparaciones_Piezas_PiezaId",
            table: "Reparaciones");

        migrationBuilder.DropTable(
            name: "FotosLaptop");

        migrationBuilder.DropTable(
            name: "PiezasServicio");

        migrationBuilder.DropIndex(
            name: "IX_Reparaciones_PiezaId",
            table: "Reparaciones");

        migrationBuilder.DropColumn(
            name: "CantidadPieza",
            table: "Reparaciones");

        migrationBuilder.DropColumn(
            name: "PiezaId",
            table: "Reparaciones");
    }
}
