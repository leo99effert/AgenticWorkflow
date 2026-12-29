using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GregPhotoGallery.Migrations;

/// <inheritdoc />
public partial class _20261229135113_AddFoldersAndPhotos : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Folders",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Folders", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Photos",
            columns: table => new
            {
                BlobName = table.Column<string>(type: "nvarchar(450)", nullable: false, collation: "Latin1_General_100_BIN2"),
                FolderId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Photos", x => x.BlobName);
                table.ForeignKey(
                    name: "FK_Photos_Folders_FolderId",
                    column: x => x.FolderId,
                    principalTable: "Folders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Folders_Name",
            table: "Folders",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Photos_FolderId",
            table: "Photos",
            column: "FolderId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Photos");

        migrationBuilder.DropTable(
            name: "Folders");
    }
}
