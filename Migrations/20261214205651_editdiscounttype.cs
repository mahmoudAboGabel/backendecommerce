using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CommerceShop.Migrations
{
    /// <inheritdoc />
    public partial class editdiscounttype : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "discountType",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "test");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Code",
                table: "discountType");
        }
    }
}
