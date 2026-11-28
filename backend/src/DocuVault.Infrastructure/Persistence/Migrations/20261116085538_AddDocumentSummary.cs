using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocuVault.Infrastructure.Persistence.Migrations
{
    public partial class AddDocumentSummary : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Summary",
                table: "Documents",
                type: "TEXT",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Summary",
                table: "Documents");
        }
    }
}
