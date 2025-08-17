using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FypProject.Migrations
{
    /// <inheritdoc />
    public partial class updEmployeeTracking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblemployeeTracking_tblbuildingAreasSetup_BuildingAreaId",
                table: "tblemployeeTracking");

            migrationBuilder.DropForeignKey(
                name: "FK_tblemployeeTracking_tblprotocols_ProtocolID",
                table: "tblemployeeTracking");

            migrationBuilder.DropForeignKey(
                name: "FK_tblemployeeTracking_tblverfications_Exit_VerficationID",
                table: "tblemployeeTracking");

            migrationBuilder.AlterColumn<DateTime>(
                name: "exitTime",
                table: "tblemployeeTracking",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<long>(
                name: "ProtocolID",
                table: "tblemployeeTracking",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<int>(
                name: "Exit_VerficationID",
                table: "tblemployeeTracking",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "BuildingAreaId",
                table: "tblemployeeTracking",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_tblemployeeTracking_tblbuildingAreasSetup_BuildingAreaId",
                table: "tblemployeeTracking",
                column: "BuildingAreaId",
                principalTable: "tblbuildingAreasSetup",
                principalColumn: "BuildingAreaId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblemployeeTracking_tblprotocols_ProtocolID",
                table: "tblemployeeTracking",
                column: "ProtocolID",
                principalTable: "tblprotocols",
                principalColumn: "ProtocolID");

            migrationBuilder.AddForeignKey(
                name: "FK_tblemployeeTracking_tblverfications_Exit_VerficationID",
                table: "tblemployeeTracking",
                column: "Exit_VerficationID",
                principalTable: "tblverfications",
                principalColumn: "VerficationID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblemployeeTracking_tblbuildingAreasSetup_BuildingAreaId",
                table: "tblemployeeTracking");

            migrationBuilder.DropForeignKey(
                name: "FK_tblemployeeTracking_tblprotocols_ProtocolID",
                table: "tblemployeeTracking");

            migrationBuilder.DropForeignKey(
                name: "FK_tblemployeeTracking_tblverfications_Exit_VerficationID",
                table: "tblemployeeTracking");

            migrationBuilder.AlterColumn<DateTime>(
                name: "exitTime",
                table: "tblemployeeTracking",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "ProtocolID",
                table: "tblemployeeTracking",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Exit_VerficationID",
                table: "tblemployeeTracking",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "BuildingAreaId",
                table: "tblemployeeTracking",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_tblemployeeTracking_tblbuildingAreasSetup_BuildingAreaId",
                table: "tblemployeeTracking",
                column: "BuildingAreaId",
                principalTable: "tblbuildingAreasSetup",
                principalColumn: "BuildingAreaId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tblemployeeTracking_tblprotocols_ProtocolID",
                table: "tblemployeeTracking",
                column: "ProtocolID",
                principalTable: "tblprotocols",
                principalColumn: "ProtocolID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tblemployeeTracking_tblverfications_Exit_VerficationID",
                table: "tblemployeeTracking",
                column: "Exit_VerficationID",
                principalTable: "tblverfications",
                principalColumn: "VerficationID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
