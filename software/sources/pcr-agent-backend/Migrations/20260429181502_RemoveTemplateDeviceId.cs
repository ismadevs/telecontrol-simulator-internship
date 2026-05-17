using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace pcr_agent_backend.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTemplateDeviceId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TemplateDeviceId",
                table: "Infrastruttura");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TemplateDeviceId",
                table: "Infrastruttura",
                type: "integer",
                nullable: true);
        }
    }
}
