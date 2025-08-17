using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FypProject.Migrations
{
    /// <inheritdoc />
    public partial class creatingDatabasePart1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Rfid",
                table: "tblusers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "tbldevicesSetup",
                columns: table => new
                {
                    DeviceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeviceName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbldevicesSetup", x => x.DeviceId);
                });

            migrationBuilder.CreateTable(
                name: "tblprotocols",
                columns: table => new
                {
                    ProtocolID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProtocolName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    startingTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    endingTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblprotocols", x => x.ProtocolID);
                });

            migrationBuilder.CreateTable(
                name: "tblverfications",
                columns: table => new
                {
                    VerficationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VerficationType = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblverfications", x => x.VerficationID);
                });

            migrationBuilder.CreateTable(
                name: "tblbuildingAreasSetup",
                columns: table => new
                {
                    BuildingAreaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BuildingAreaPoint = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DeviceId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblbuildingAreasSetup", x => x.BuildingAreaId);
                    table.ForeignKey(
                        name: "FK_tblbuildingAreasSetup_tbldevicesSetup_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "tbldevicesSetup",
                        principalColumn: "DeviceId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblemployeeLogging",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    dateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    userID = table.Column<long>(type: "bigint", nullable: false),
                    BuildingAreaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblemployeeLogging", x => x.ID);
                    table.ForeignKey(
                        name: "FK_tblemployeeLogging_tblbuildingAreasSetup_BuildingAreaId",
                        column: x => x.BuildingAreaId,
                        principalTable: "tblbuildingAreasSetup",
                        principalColumn: "BuildingAreaId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblemployeeLogging_tblusers_userID",
                        column: x => x.userID,
                        principalTable: "tblusers",
                        principalColumn: "userID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblemployeeTracking",
                columns: table => new
                {
                    employeeTrackID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    enteringTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    exitTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProtocolID = table.Column<long>(type: "bigint", nullable: false),
                    Entry_VerficationID = table.Column<int>(type: "int", nullable: false),
                    Exit_VerficationID = table.Column<int>(type: "int", nullable: false),
                    userID = table.Column<long>(type: "bigint", nullable: false),
                    BuildingAreaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblemployeeTracking", x => x.employeeTrackID);
                    table.ForeignKey(
                        name: "FK_tblemployeeTracking_tblbuildingAreasSetup_BuildingAreaId",
                        column: x => x.BuildingAreaId,
                        principalTable: "tblbuildingAreasSetup",
                        principalColumn: "BuildingAreaId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblemployeeTracking_tblprotocols_ProtocolID",
                        column: x => x.ProtocolID,
                        principalTable: "tblprotocols",
                        principalColumn: "ProtocolID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblemployeeTracking_tblusers_userID",
                        column: x => x.userID,
                        principalTable: "tblusers",
                        principalColumn: "userID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblemployeeTracking_tblverfications_Entry_VerficationID",
                        column: x => x.Entry_VerficationID,
                        principalTable: "tblverfications",
                        principalColumn: "VerficationID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblemployeeTracking_tblverfications_Exit_VerficationID",
                        column: x => x.Exit_VerficationID,
                        principalTable: "tblverfications",
                        principalColumn: "VerficationID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblbuildingAreasSetup_DeviceId",
                table: "tblbuildingAreasSetup",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_tblemployeeLogging_BuildingAreaId",
                table: "tblemployeeLogging",
                column: "BuildingAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_tblemployeeLogging_userID",
                table: "tblemployeeLogging",
                column: "userID");

            migrationBuilder.CreateIndex(
                name: "IX_tblemployeeTracking_BuildingAreaId",
                table: "tblemployeeTracking",
                column: "BuildingAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_tblemployeeTracking_Entry_VerficationID",
                table: "tblemployeeTracking",
                column: "Entry_VerficationID");

            migrationBuilder.CreateIndex(
                name: "IX_tblemployeeTracking_Exit_VerficationID",
                table: "tblemployeeTracking",
                column: "Exit_VerficationID");

            migrationBuilder.CreateIndex(
                name: "IX_tblemployeeTracking_ProtocolID",
                table: "tblemployeeTracking",
                column: "ProtocolID");

            migrationBuilder.CreateIndex(
                name: "IX_tblemployeeTracking_userID",
                table: "tblemployeeTracking",
                column: "userID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblemployeeLogging");

            migrationBuilder.DropTable(
                name: "tblemployeeTracking");

            migrationBuilder.DropTable(
                name: "tblbuildingAreasSetup");

            migrationBuilder.DropTable(
                name: "tblprotocols");

            migrationBuilder.DropTable(
                name: "tblverfications");

            migrationBuilder.DropTable(
                name: "tbldevicesSetup");

            migrationBuilder.DropColumn(
                name: "Rfid",
                table: "tblusers");
        }
    }
}
