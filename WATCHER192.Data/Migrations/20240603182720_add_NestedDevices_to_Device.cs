using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WATCHER192.Data.Migrations
{
    /// <inheritdoc />
    public partial class add_NestedDevices_to_Device : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ParentDeviceId",
                table: "Devices",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Devices_ParentDeviceId",
                table: "Devices",
                column: "ParentDeviceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Devices_Devices_ParentDeviceId",
                table: "Devices",
                column: "ParentDeviceId",
                principalTable: "Devices",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Devices_Devices_ParentDeviceId",
                table: "Devices");

            migrationBuilder.DropIndex(
                name: "IX_Devices_ParentDeviceId",
                table: "Devices");

            migrationBuilder.DropColumn(
                name: "ParentDeviceId",
                table: "Devices");
        }
    }
}
