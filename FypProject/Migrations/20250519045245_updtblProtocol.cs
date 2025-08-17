using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FypProject.Migrations
{
    /// <inheritdoc />
    public partial class updtblProtocol : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "location",
                table: "tblprotocols");

            migrationBuilder.AlterColumn<DateTime>(
                name: "endingTime",
                table: "tblprotocols",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "endingTime",
                table: "tblprotocols",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "location",
                table: "tblprotocols",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
