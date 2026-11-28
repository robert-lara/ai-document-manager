using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AiDocumentManager.Infrastructure.Persistence.Migrations
{
    public partial class AddKeysetPagingIndexes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Documents_OwnerId",
                table: "Documents");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_Name_Id",
                table: "Documents",
                columns: new[] { "Name", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Documents_OwnerId_FolderId_Name_Id",
                table: "Documents",
                columns: new[] { "OwnerId", "FolderId", "Name", "Id" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Documents_Name_Id",
                table: "Documents");

            migrationBuilder.DropIndex(
                name: "IX_Documents_OwnerId_FolderId_Name_Id",
                table: "Documents");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_OwnerId",
                table: "Documents",
                column: "OwnerId");
        }
    }
}
