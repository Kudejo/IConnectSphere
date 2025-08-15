using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConnectSphere.Migrations
{
    /// <inheritdoc />
    public partial class Orders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerProduct_Customers_OrdersId",
                table: "CustomerProduct");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerProduct_listings_OrdersId1",
                table: "CustomerProduct");

            migrationBuilder.RenameColumn(
                name: "OrdersId1",
                table: "CustomerProduct",
                newName: "OrderedProductsId");

            migrationBuilder.RenameColumn(
                name: "OrdersId",
                table: "CustomerProduct",
                newName: "OrderedById");

            migrationBuilder.RenameIndex(
                name: "IX_CustomerProduct_OrdersId1",
                table: "CustomerProduct",
                newName: "IX_CustomerProduct_OrderedProductsId");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerProduct_Customers_OrderedById",
                table: "CustomerProduct",
                column: "OrderedById",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerProduct_listings_OrderedProductsId",
                table: "CustomerProduct",
                column: "OrderedProductsId",
                principalTable: "listings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerProduct_Customers_OrderedById",
                table: "CustomerProduct");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerProduct_listings_OrderedProductsId",
                table: "CustomerProduct");

            migrationBuilder.RenameColumn(
                name: "OrderedProductsId",
                table: "CustomerProduct",
                newName: "OrdersId1");

            migrationBuilder.RenameColumn(
                name: "OrderedById",
                table: "CustomerProduct",
                newName: "OrdersId");

            migrationBuilder.RenameIndex(
                name: "IX_CustomerProduct_OrderedProductsId",
                table: "CustomerProduct",
                newName: "IX_CustomerProduct_OrdersId1");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerProduct_Customers_OrdersId",
                table: "CustomerProduct",
                column: "OrdersId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerProduct_listings_OrdersId1",
                table: "CustomerProduct",
                column: "OrdersId1",
                principalTable: "listings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
