using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CaptureCore.DATA.Migrations
{
    /// <inheritdoc />
    public partial class add_isactive_photos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_active",
                table: "photos",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_active",
                table: "photos");
        }
    }
}
