using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sim3.Migrations
{
    /// <inheritdoc />
    public partial class Updated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JobTitle",
                table: "Architects");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "JobTitle",
                table: "Architects",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
