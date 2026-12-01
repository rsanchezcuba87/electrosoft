using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TallerLaptops.Web.Data.Migrations;

/// <inheritdoc />
public partial class _20261201232836_Inicial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AspNetRoles",
            columns: table => new
            {
                Id = table.Column<string>(type: "text", nullable: false),
                Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUsers",
            columns: table => new
            {
                Id = table.Column<string>(type: "text", nullable: false),
                NombreCompleto = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                FechaAlta = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                PasswordHash = table.Column<string>(type: "text", nullable: true),
                SecurityStamp = table.Column<string>(type: "text", nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                PhoneNumber = table.Column<string>(type: "text", nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUsers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Clientes",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Telefono = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                Direccion = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                Notas = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                FechaAlta = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Clientes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Laptops",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Marca = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Modelo = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                NumeroSerie = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                Procesador = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                RamGb = table.Column<int>(type: "integer", nullable: true),
                Almacenamiento = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                FechaCompra = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                PrecioCompra = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                PrecioVentaSugerido = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                Proveedor = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                Notas = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Laptops", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetRoleClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                RoleId = table.Column<string>(type: "text", nullable: false),
                ClaimType = table.Column<string>(type: "text", nullable: true),
                ClaimValue = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                UserId = table.Column<string>(type: "text", nullable: false),
                ClaimType = table.Column<string>(type: "text", nullable: true),
                ClaimValue = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserLogins",
            columns: table => new
            {
                LoginProvider = table.Column<string>(type: "text", nullable: false),
                ProviderKey = table.Column<string>(type: "text", nullable: false),
                ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                UserId = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                table.ForeignKey(
                    name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserRoles",
            columns: table => new
            {
                UserId = table.Column<string>(type: "text", nullable: false),
                RoleId = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserTokens",
            columns: table => new
            {
                UserId = table.Column<string>(type: "text", nullable: false),
                LoginProvider = table.Column<string>(type: "text", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                Value = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                table.ForeignKey(
                    name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Servicios",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                FechaIngreso = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                ClienteId = table.Column<int>(type: "integer", nullable: true),
                ClienteNombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                ClienteTelefono = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                Equipo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Problema = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                Diagnostico = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                CostoRepuestos = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                PrecioCobrado = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                FechaEntrega = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                GarantiaDias = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Servicios", x => x.Id);
                table.ForeignKey(
                    name: "FK_Servicios_Clientes_ClienteId",
                    column: x => x.ClienteId,
                    principalTable: "Clientes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Reparaciones",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                LaptopId = table.Column<int>(type: "integer", nullable: false),
                Fecha = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                Descripcion = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Costo = table.Column<decimal>(type: "numeric(10,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Reparaciones", x => x.Id);
                table.ForeignKey(
                    name: "FK_Reparaciones_Laptops_LaptopId",
                    column: x => x.LaptopId,
                    principalTable: "Laptops",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Ventas",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                LaptopId = table.Column<int>(type: "integer", nullable: false),
                Fecha = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                ClienteId = table.Column<int>(type: "integer", nullable: true),
                ClienteNombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                ClienteTelefono = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                PrecioVenta = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                GarantiaDias = table.Column<int>(type: "integer", nullable: false),
                MetodoPago = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                Notas = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Ventas", x => x.Id);
                table.ForeignKey(
                    name: "FK_Ventas_Clientes_ClienteId",
                    column: x => x.ClienteId,
                    principalTable: "Clientes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Ventas_Laptops_LaptopId",
                    column: x => x.LaptopId,
                    principalTable: "Laptops",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ReclamosGarantia",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                VentaId = table.Column<int>(type: "integer", nullable: false),
                Fecha = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                Descripcion = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                CostoAtencion = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                Resuelto = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ReclamosGarantia", x => x.Id);
                table.ForeignKey(
                    name: "FK_ReclamosGarantia_Ventas_VentaId",
                    column: x => x.VentaId,
                    principalTable: "Ventas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AspNetRoleClaims_RoleId",
            table: "AspNetRoleClaims",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            table: "AspNetRoles",
            column: "NormalizedName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserClaims_UserId",
            table: "AspNetUserClaims",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserLogins_UserId",
            table: "AspNetUserLogins",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserRoles_RoleId",
            table: "AspNetUserRoles",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            table: "AspNetUsers",
            column: "NormalizedEmail");

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            table: "AspNetUsers",
            column: "NormalizedUserName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Clientes_Nombre",
            table: "Clientes",
            column: "Nombre");

        migrationBuilder.CreateIndex(
            name: "IX_Clientes_Telefono",
            table: "Clientes",
            column: "Telefono");

        migrationBuilder.CreateIndex(
            name: "IX_Laptops_Estado",
            table: "Laptops",
            column: "Estado");

        migrationBuilder.CreateIndex(
            name: "IX_Laptops_NumeroSerie",
            table: "Laptops",
            column: "NumeroSerie");

        migrationBuilder.CreateIndex(
            name: "IX_ReclamosGarantia_VentaId",
            table: "ReclamosGarantia",
            column: "VentaId");

        migrationBuilder.CreateIndex(
            name: "IX_Reparaciones_LaptopId",
            table: "Reparaciones",
            column: "LaptopId");

        migrationBuilder.CreateIndex(
            name: "IX_Servicios_ClienteId",
            table: "Servicios",
            column: "ClienteId");

        migrationBuilder.CreateIndex(
            name: "IX_Servicios_Estado",
            table: "Servicios",
            column: "Estado");

        migrationBuilder.CreateIndex(
            name: "IX_Ventas_ClienteId",
            table: "Ventas",
            column: "ClienteId");

        migrationBuilder.CreateIndex(
            name: "IX_Ventas_LaptopId",
            table: "Ventas",
            column: "LaptopId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AspNetRoleClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserLogins");

        migrationBuilder.DropTable(
            name: "AspNetUserRoles");

        migrationBuilder.DropTable(
            name: "AspNetUserTokens");

        migrationBuilder.DropTable(
            name: "ReclamosGarantia");

        migrationBuilder.DropTable(
            name: "Reparaciones");

        migrationBuilder.DropTable(
            name: "Servicios");

        migrationBuilder.DropTable(
            name: "AspNetRoles");

        migrationBuilder.DropTable(
            name: "AspNetUsers");

        migrationBuilder.DropTable(
            name: "Ventas");

        migrationBuilder.DropTable(
            name: "Clientes");

        migrationBuilder.DropTable(
            name: "Laptops");
    }
}
