using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace todolist.Migrations
{
    /// <inheritdoc />
    public partial class adddatatotable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("INSERT INTO ListItems(title, description, deadline, fileName) VALUES  ('Finish UI Design', 'Complete the Tasks page layout and styling', '2026-05-10', 'file1.pdf'), ('Setup Database', 'Create migrations and update the database schema', '2026-05-12', 'file2.pdf'), ('API Integration', 'Connect the front-end with the back-end controllers', '2026-05-15', 'file3.pdf'), ('Testing Phase', 'Run unit tests and fix reported bugs', '2026-05-20', 'file4.pdf'), ('Deployment', 'Publish the application to the server', '2026-05-25', 'file5.pdf');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM ListItems");
        }
    }
}
