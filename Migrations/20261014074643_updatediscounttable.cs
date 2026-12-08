using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CommerceShop.Migrations
{
    /// <inheritdoc />
    public partial class updatediscounttable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DiscountImage",
                table: "discountType");

            migrationBuilder.AddColumn<string>(
                name: "DiscountImage",
                table: "discounts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DiscountImage",
                table: "discounts");

            migrationBuilder.AddColumn<string>(
                name: "DiscountImage",
                table: "discountType",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
