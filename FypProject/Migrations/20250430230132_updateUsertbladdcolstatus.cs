using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FypProject.Migrations
{
    /// <inheritdoc />
    public partial class updateUsertbladdcolstatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "status",
                table: "tblusers",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "status",
                table: "tblusers");
        }
    }
}
