using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SliceAndCo.Migrations
{
    /// <inheritdoc />
    public partial class MakeMenuPriceWholeRupees : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_MenuItems_Price",
                table: "MenuItems");

            migrationBuilder.AlterColumn<int>(
                name: "Price",
                table: "MenuItems",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "id",
                keyValue: 1,
                column: "Price",
                value: 15);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "id",
                keyValue: 2,
                column: "Price",
                value: 13);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "id",
                keyValue: 3,
                column: "Price",
                value: 16);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "id",
                keyValue: 4,
                column: "Price",
                value: 14);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "id",
                keyValue: 5,
                column: "Price",
                value: 6);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "id",
                keyValue: 6,
                column: "Price",
                value: 9);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "id",
                keyValue: 7,
                column: "Price",
                value: 6);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "id",
                keyValue: 8,
                column: "Price",
                value: 3);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "id",
                keyValue: 9,
                column: "Price",
                value: 5);

            migrationBuilder.AddCheckConstraint(
                name: "CK_MenuItems_Price",
                table: "MenuItems",
                sql: "[Price] >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_MenuItems_Price",
                table: "MenuItems");

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "MenuItems",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "id",
                keyValue: 1,
                column: "Price",
                value: 14.99m);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "id",
                keyValue: 2,
                column: "Price",
                value: 12.50m);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "id",
                keyValue: 3,
                column: "Price",
                value: 16.20m);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "id",
                keyValue: 4,
                column: "Price",
                value: 13.50m);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "id",
                keyValue: 5,
                column: "Price",
                value: 5.99m);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "id",
                keyValue: 6,
                column: "Price",
                value: 8.99m);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "id",
                keyValue: 7,
                column: "Price",
                value: 5.99m);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "id",
                keyValue: 8,
                column: "Price",
                value: 2.50m);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "id",
                keyValue: 9,
                column: "Price",
                value: 4.99m);

            migrationBuilder.AddCheckConstraint(
                name: "CK_MenuItems_Price",
                table: "MenuItems",
                sql: "[Price] >= 0");
        }
    }
}
