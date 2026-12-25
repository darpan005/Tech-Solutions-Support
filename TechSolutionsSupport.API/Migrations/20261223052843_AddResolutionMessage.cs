using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechSolutionsSupport.API.Migrations
{
    /// <inheritdoc />
    public partial class AddResolutionMessage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ResolutionMessage",
                table: "Tickets",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResolutionMessage",
                table: "Tickets");
        }
    }
}
