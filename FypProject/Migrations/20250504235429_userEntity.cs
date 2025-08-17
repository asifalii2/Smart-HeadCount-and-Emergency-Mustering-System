using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FypProject.Migrations
{
    /// <inheritdoc />
    public partial class userEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "userName",
                table: "tblusers",
                newName: "UserImage");

            migrationBuilder.AddColumn<string>(
                name: "E_IdCard",
                table: "tblusers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "E_Name",
                table: "tblusers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Mode",
                table: "tblusers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PersonType",
                table: "tblusers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "E_IdCard",
                table: "tblusers");

            migrationBuilder.DropColumn(
                name: "E_Name",
                table: "tblusers");

            migrationBuilder.DropColumn(
                name: "Mode",
                table: "tblusers");

            migrationBuilder.DropColumn(
                name: "PersonType",
                table: "tblusers");

            migrationBuilder.RenameColumn(
                name: "UserImage",
                table: "tblusers",
                newName: "userName");
        }
    }
}
