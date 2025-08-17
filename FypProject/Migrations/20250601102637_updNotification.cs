using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FypProject.Migrations
{
    /// <inheritdoc />
    public partial class updNotification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblnotifications_tblusers_to_userID",
                table: "tblnotifications");

            migrationBuilder.AlterColumn<long>(
                name: "to_userID",
                table: "tblnotifications",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddForeignKey(
                name: "FK_tblnotifications_tblusers_to_userID",
                table: "tblnotifications",
                column: "to_userID",
                principalTable: "tblusers",
                principalColumn: "userID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblnotifications_tblusers_to_userID",
                table: "tblnotifications");

            migrationBuilder.AlterColumn<long>(
                name: "to_userID",
                table: "tblnotifications",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_tblnotifications_tblusers_to_userID",
                table: "tblnotifications",
                column: "to_userID",
                principalTable: "tblusers",
                principalColumn: "userID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
