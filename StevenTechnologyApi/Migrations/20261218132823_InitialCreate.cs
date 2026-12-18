using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StevenTechnologyApi.Migrations;

/// <inheritdoc />
public partial class _20261218132823_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Technologies",
            columns: table => new
            {
                ShortName = table.Column<string>(type: "nvarchar(450)", nullable: false),
                FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Technologies", x => x.ShortName);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Technologies");
    }
}
