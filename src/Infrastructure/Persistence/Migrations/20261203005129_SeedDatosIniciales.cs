using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedDatosIniciales : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categorias",
                columns: new[] { "Id", "CreatedAt", "Descripcion", "IsDeleted", "Nombre" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Pescados congelados para consumo", false, "Pescados" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Mariscos congelados para consumo", false, "Mariscos" }
                });

            migrationBuilder.InsertData(
                table: "Productos",
                columns: new[] { "Id", "Costo", "CreatedAt", "IdCategoria", "IsDeleted", "Nombre", "PrecioVenta", "SKU" },
                values: new object[,]
                {
                    { new Guid("33333333-3333-3333-3333-333333333333"), 20000m, new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("11111111-1111-1111-1111-111111111111"), false, "Filete de merluza", 28000m, "PES-001" },
                    { new Guid("44444444-4444-4444-4444-444444444444"), 35000m, new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("11111111-1111-1111-1111-111111111111"), false, "Salmón", 45000m, "PES-002" },
                    { new Guid("55555555-5555-5555-5555-555555555555"), 28000m, new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), false, "Camarón", 38000m, "MAR-001" },
                    { new Guid("66666666-6666-6666-6666-666666666666"), 24000m, new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), false, "Calamar", 32000m, "MAR-002" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"));

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"));

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"));

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"));

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));
        }
    }
}
