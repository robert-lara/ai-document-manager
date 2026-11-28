using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AiDocumentManager.Infrastructure.Persistence.Migrations
{
    public partial class AddDocumentProcessing : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "FileWithAssistant",
                table: "Documents",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ProcessingState",
                table: "Documents",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Ready");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_Processing",
                table: "Documents",
                column: "UploadedAtUtc",
                filter: "[ProcessingState] = 'Processing'");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Documents_Processing",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "FileWithAssistant",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "ProcessingState",
                table: "Documents");
        }
    }
}
