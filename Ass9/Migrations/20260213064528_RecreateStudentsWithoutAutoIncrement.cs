using Microsoft.EntityFrameworkCore.Migrations;


#nullable disable

namespace Ass9.Migrations
{
    public partial class RecreateStudentsWithoutAutoIncrement : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop old Students table
            migrationBuilder.DropTable(
                name: "Students");

            // Recreate Students table WITHOUT auto-increment
            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false), // Manual Id
                    Name = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop Students table if rolling back
            migrationBuilder.DropTable(
                name: "Students");
        }
    }
}
