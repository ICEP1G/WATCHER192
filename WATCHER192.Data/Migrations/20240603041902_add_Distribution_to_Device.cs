using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WATCHER192.Data.Migrations
{
    /// <inheritdoc />
    public partial class add_Distribution_to_Device : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Distribution",
                table: "Devices",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Distribution",
                table: "Devices");
        }
    }
}
