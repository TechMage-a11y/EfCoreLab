using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EfCoreLab.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCourseTitleUpper : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TitleUpper",
                table: "Courses",
                type: "character varying(120)",
                maxLength: 120,
                nullable: false,
                computedColumnSql: "upper(\"Title\")",
                stored: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TitleUpper",
                table: "Courses");
        }
    }
}
