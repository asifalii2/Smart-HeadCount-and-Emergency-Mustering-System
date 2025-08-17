using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FypProject.Migrations
{
    /// <inheritdoc />
    public partial class auditReport_notification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblauditreports",
                columns: table => new
                {
                    AuditID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    userID = table.Column<long>(type: "bigint", nullable: false),
                    Controller = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActionResult = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActionTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblauditreports", x => x.AuditID);
                    table.ForeignKey(
                        name: "FK_tblauditreports_tblusers_userID",
                        column: x => x.userID,
                        principalTable: "tblusers",
                        principalColumn: "userID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblnotifications",
                columns: table => new
                {
                    NotifyID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Body = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    from_userID = table.Column<long>(type: "bigint", nullable: false),
                    to_userID = table.Column<long>(type: "bigint", nullable: false),
                    isRead = table.Column<bool>(type: "bit", nullable: false),
                    NotifyTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblnotifications", x => x.NotifyID);
                    table.ForeignKey(
                        name: "FK_tblnotifications_tblusers_from_userID",
                        column: x => x.from_userID,
                        principalTable: "tblusers",
                        principalColumn: "userID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblnotifications_tblusers_to_userID",
                        column: x => x.to_userID,
                        principalTable: "tblusers",
                        principalColumn: "userID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblauditreports_userID",
                table: "tblauditreports",
                column: "userID");

            migrationBuilder.CreateIndex(
                name: "IX_tblnotifications_from_userID",
                table: "tblnotifications",
                column: "from_userID");

            migrationBuilder.CreateIndex(
                name: "IX_tblnotifications_to_userID",
                table: "tblnotifications",
                column: "to_userID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblauditreports");

            migrationBuilder.DropTable(
                name: "tblnotifications");
        }
    }
}
