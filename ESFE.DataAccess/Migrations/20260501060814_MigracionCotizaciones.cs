using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ESFE.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class MigracionCotizaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "brands",
                columns: table => new
                {
                    brand_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    brand_name = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__brands__5E5A8E27E3C9C9F4", x => x.brand_id);
                });

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    rol_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    rol_name = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: true),
                    rol_status = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__roles__CF32E443F95003F6", x => x.rol_id);
                });

            migrationBuilder.CreateTable(
                name: "products",
                columns: table => new
                {
                    product_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    brand_id = table.Column<int>(type: "int", nullable: true),
                    supplier_name = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    product_code = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    product_name = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    product_description = table.Column<string>(type: "varchar(500)", unicode: false, maxLength: 500, nullable: true),
                    product_image = table.Column<string>(type: "varchar(500)", unicode: false, maxLength: 500, nullable: true),
                    price_unit_purchase = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    price_unit_sale = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    stock = table.Column<int>(type: "int", nullable: true),
                    product_status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__products__47027DF5C52CEFF8", x => x.product_id);
                    table.ForeignKey(
                        name: "FK__products__brand___3D5E1FD2",
                        column: x => x.brand_id,
                        principalTable: "brands",
                        principalColumn: "brand_id");
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    user_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    rol_id = table.Column<int>(type: "int", nullable: false),
                    user_name = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: true),
                    user_nickname = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: true),
                    user_password = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    user_status = table.Column<bool>(type: "bit", nullable: true),
                    registration_date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__users__B9BE370FE538130E", x => x.user_id);
                    table.ForeignKey(
                        name: "FK__users__rol_id__38996AB5",
                        column: x => x.rol_id,
                        principalTable: "roles",
                        principalColumn: "rol_id");
                });

            migrationBuilder.CreateTable(
                name: "quotations",
                columns: table => new
                {
                    quotation_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    client_name = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    client_phone = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    seller_name = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    user_id = table.Column<int>(type: "int", nullable: true),
                    payment_method_name = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    quotation_number = table.Column<long>(type: "bigint", nullable: false),
                    validity_days = table.Column<int>(type: "int", nullable: true),
                    quotation_registration = table.Column<DateTime>(type: "datetime", nullable: true),
                    total = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    quotation_status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__quotatio__7841D7DB1A5605A0", x => x.quotation_id);
                    table.ForeignKey(
                        name: "FK__quotation__user___403A8C7D",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "user_id");
                });

            migrationBuilder.CreateTable(
                name: "quotation_details",
                columns: table => new
                {
                    quotation_detail_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    quotation_id = table.Column<long>(type: "bigint", nullable: true),
                    product_id = table.Column<long>(type: "bigint", nullable: true),
                    quantity = table.Column<int>(type: "int", nullable: true),
                    discount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__quotatio__131ABC6067A1F529", x => x.quotation_detail_id);
                    table.ForeignKey(
                        name: "FK__quotation__produ__440B1D61",
                        column: x => x.product_id,
                        principalTable: "products",
                        principalColumn: "product_id");
                    table.ForeignKey(
                        name: "FK__quotation__quota__4316F928",
                        column: x => x.quotation_id,
                        principalTable: "quotations",
                        principalColumn: "quotation_id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_products_brand_id",
                table: "products",
                column: "brand_id");

            migrationBuilder.CreateIndex(
                name: "IX_quotation_details_product_id",
                table: "quotation_details",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "IX_quotation_details_quotation_id",
                table: "quotation_details",
                column: "quotation_id");

            migrationBuilder.CreateIndex(
                name: "IX_quotations_user_id",
                table: "quotations",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_users_rol_id",
                table: "users",
                column: "rol_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "quotation_details");

            migrationBuilder.DropTable(
                name: "products");

            migrationBuilder.DropTable(
                name: "quotations");

            migrationBuilder.DropTable(
                name: "brands");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "roles");
        }
    }
}
