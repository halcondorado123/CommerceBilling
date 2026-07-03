using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CommerceBilling.Repository.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "COBL");

            migrationBuilder.CreateTable(
                name: "Clientes",
                schema: "COBL",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NombreRazonSocial = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Nit = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CorreoElectronico = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Direccion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Productos",
                schema: "COBL",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    StockDisponible = table.Column<int>(type: "int", nullable: false),
                    Iva = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Productos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Facturas",
                schema: "COBL",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaEmision = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ClienteId = table.Column<int>(type: "int", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalImpuestos = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalGeneral = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Facturas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Facturas_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalSchema: "COBL",
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LineasFactura",
                schema: "COBL",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FacturaId = table.Column<int>(type: "int", nullable: false),
                    ProductoId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Iva = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorIva = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalLinea = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DescripcionProducto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LineasFactura", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LineasFactura_Facturas_FacturaId",
                        column: x => x.FacturaId,
                        principalSchema: "COBL",
                        principalTable: "Facturas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LineasFactura_Productos_ProductoId",
                        column: x => x.ProductoId,
                        principalSchema: "COBL",
                        principalTable: "Productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                schema: "COBL",
                table: "Clientes",
                columns: new[] { "Id", "CorreoElectronico", "CreatedAt", "Direccion", "Estado", "FechaRegistro", "Nit", "NombreRazonSocial", "Telefono", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "cliente1@mail.com", new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(4644), "Calle 1", 1, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(4640), "900000001", "Cliente 1 SAS", "300000001", null },
                    { 2, "cliente2@mail.com", new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(4649), "Calle 2", 1, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(4648), "900000002", "Cliente 2 SAS", "300000002", null },
                    { 3, "cliente3@mail.com", new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(4651), "Calle 3", 1, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(4650), "900000003", "Cliente 3 SAS", "300000003", null },
                    { 4, "cliente4@mail.com", new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(4652), "Calle 4", 1, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(4652), "900000004", "Cliente 4 SAS", "300000004", null },
                    { 5, "cliente5@mail.com", new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(4654), "Calle 5", 1, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(4654), "900000005", "Cliente 5 SAS", "300000005", null },
                    { 6, "cliente6@mail.com", new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(4657), "Calle 6", 1, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(4657), "900000006", "Cliente 6 SAS", "300000006", null },
                    { 7, "cliente7@mail.com", new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(4659), "Calle 7", 1, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(4658), "900000007", "Cliente 7 SAS", "300000007", null },
                    { 8, "cliente8@mail.com", new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(4660), "Calle 8", 1, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(4660), "900000008", "Cliente 8 SAS", "300000008", null },
                    { 9, "cliente9@mail.com", new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(4662), "Calle 9", 1, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(4661), "900000009", "Cliente 9 SAS", "300000009", null },
                    { 10, "cliente10@mail.com", new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(4664), "Calle 10", 1, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(4664), "900000010", "Cliente 10 SAS", "300000010", null }
                });

            migrationBuilder.InsertData(
                schema: "COBL",
                table: "Productos",
                columns: new[] { "Id", "Codigo", "CreatedAt", "Descripcion", "Iva", "PrecioUnitario", "StockDisponible", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "PRD001", new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(6483), "Producto 1", 19000m, 100000m, 20, null },
                    { 2, "PRD002", new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(6488), "Producto 2", 38000m, 200000m, 15, null },
                    { 3, "PRD003", new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(6489), "Producto 3", 57000m, 300000m, 30, null },
                    { 4, "PRD004", new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(6491), "Producto 4", 76000m, 400000m, 10, null },
                    { 5, "PRD005", new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(6492), "Producto 5", 95000m, 500000m, 8, null },
                    { 6, "PRD006", new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(6495), "Producto 6", 114000m, 600000m, 12, null },
                    { 7, "PRD007", new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(6497), "Producto 7", 133000m, 700000m, 25, null },
                    { 8, "PRD008", new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(6498), "Producto 8", 152000m, 800000m, 18, null },
                    { 9, "PRD009", new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(6499), "Producto 9", 171000m, 900000m, 5, null },
                    { 10, "PRD010", new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(6608), "Producto 10", 190000m, 1000000m, 50, null }
                });

            migrationBuilder.InsertData(
                schema: "COBL",
                table: "Facturas",
                columns: new[] { "Id", "ClienteId", "CreatedAt", "Estado", "FechaEmision", "Subtotal", "TotalGeneral", "TotalImpuestos", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(9062), 1, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(9063), 300000m, 357000m, 57000m, null },
                    { 2, 2, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(9067), 1, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(9068), 500000m, 595000m, 95000m, null },
                    { 3, 3, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(9069), 1, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(9070), 700000m, 833000m, 133000m, null },
                    { 4, 4, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(9072), 1, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(9072), 200000m, 238000m, 38000m, null },
                    { 5, 5, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(9074), 1, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(9074), 800000m, 952000m, 152000m, null },
                    { 6, 6, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(9077), 1, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(9078), 1000000m, 1190000m, 190000m, null },
                    { 7, 7, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(9079), 1, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(9080), 400000m, 476000m, 76000m, null },
                    { 8, 8, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(9081), 1, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(9082), 600000m, 714000m, 114000m, null },
                    { 9, 9, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(9084), 1, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(9084), 900000m, 1071000m, 171000m, null },
                    { 10, 10, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(9087), 1, new DateTime(2026, 6, 30, 18, 6, 29, 389, DateTimeKind.Utc).AddTicks(9087), 1200000m, 1428000m, 228000m, null }
                });

            migrationBuilder.InsertData(
                schema: "COBL",
                table: "LineasFactura",
                columns: new[] { "Id", "Cantidad", "CreatedAt", "DescripcionProducto", "FacturaId", "Iva", "PrecioUnitario", "ProductoId", "Subtotal", "TotalLinea", "UpdatedAt", "ValorIva" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(3173), "", 1, 0m, 100000m, 1, 100000m, 119000m, null, 19000m },
                    { 2, 1, new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(3178), "", 1, 0m, 200000m, 2, 200000m, 238000m, null, 38000m },
                    { 3, 1, new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(3180), "", 2, 0m, 300000m, 3, 300000m, 357000m, null, 57000m },
                    { 4, 1, new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(3182), "", 2, 0m, 200000m, 4, 200000m, 238000m, null, 38000m },
                    { 5, 1, new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(3183), "", 3, 0m, 500000m, 5, 500000m, 595000m, null, 95000m },
                    { 6, 1, new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(3189), "", 3, 0m, 200000m, 2, 200000m, 238000m, null, 38000m },
                    { 7, 2, new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(3190), "", 4, 0m, 100000m, 1, 200000m, 238000m, null, 38000m },
                    { 8, 1, new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(3192), "", 5, 0m, 800000m, 8, 800000m, 952000m, null, 152000m },
                    { 9, 1, new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(3194), "", 6, 0m, 1000000m, 10, 1000000m, 1190000m, null, 190000m },
                    { 10, 1, new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(3196), "", 7, 0m, 400000m, 4, 400000m, 476000m, null, 76000m },
                    { 11, 1, new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(3198), "", 8, 0m, 600000m, 6, 600000m, 714000m, null, 114000m },
                    { 12, 1, new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(3199), "", 9, 0m, 900000m, 9, 900000m, 1071000m, null, 171000m },
                    { 13, 1, new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(3201), "", 10, 0m, 1000000m, 10, 1000000m, 1190000m, null, 190000m },
                    { 14, 1, new DateTime(2026, 6, 30, 18, 6, 29, 390, DateTimeKind.Utc).AddTicks(3203), "", 10, 0m, 200000m, 2, 200000m, 238000m, null, 38000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_Nit",
                schema: "COBL",
                table: "Clientes",
                column: "Nit",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Facturas_ClienteId",
                schema: "COBL",
                table: "Facturas",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_LineasFactura_FacturaId",
                schema: "COBL",
                table: "LineasFactura",
                column: "FacturaId");

            migrationBuilder.CreateIndex(
                name: "IX_LineasFactura_ProductoId",
                schema: "COBL",
                table: "LineasFactura",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_Productos_Codigo",
                schema: "COBL",
                table: "Productos",
                column: "Codigo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LineasFactura",
                schema: "COBL");

            migrationBuilder.DropTable(
                name: "Facturas",
                schema: "COBL");

            migrationBuilder.DropTable(
                name: "Productos",
                schema: "COBL");

            migrationBuilder.DropTable(
                name: "Clientes",
                schema: "COBL");
        }
    }
}
