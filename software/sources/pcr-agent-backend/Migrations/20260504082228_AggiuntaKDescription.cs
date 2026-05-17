using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace pcr_agent_backend.Migrations
{
    /// <inheritdoc />
    public partial class AggiuntaKDescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "KDescription",
                table: "Variabili",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KDescription",
                table: "Variabili");
        }
    }
}
