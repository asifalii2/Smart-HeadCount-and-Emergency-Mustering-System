using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FypProject.Migrations
{
    /// <inheritdoc />
    public partial class createFireLoctbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "life",
                table: "tblbuildingAreasSetup",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "tblfirelocation",
                columns: table => new
                {
                    fireLocID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    recordTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProtocolID = table.Column<long>(type: "bigint", nullable: false),
                    BuildingAreaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblfirelocation", x => x.fireLocID);
                    table.ForeignKey(
                        name: "FK_tblfirelocation_tblbuildingAreasSetup_BuildingAreaId",
                        column: x => x.BuildingAreaId,
                        principalTable: "tblbuildingAreasSetup",
                        principalColumn: "BuildingAreaId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblfirelocation_tblprotocols_ProtocolID",
                        column: x => x.ProtocolID,
                        principalTable: "tblprotocols",
                        principalColumn: "ProtocolID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblfirelocation_BuildingAreaId",
                table: "tblfirelocation",
                column: "BuildingAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_tblfirelocation_ProtocolID",
                table: "tblfirelocation",
                column: "ProtocolID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblfirelocation");

            migrationBuilder.DropColumn(
                name: "life",
                table: "tblbuildingAreasSetup");
        }
    }
}
