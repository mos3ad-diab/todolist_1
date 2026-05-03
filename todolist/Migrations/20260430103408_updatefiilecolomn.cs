using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace todolist.Migrations
{
    /// <inheritdoc />
    public partial class updatefiilecolomn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "file",
                table: "ListItems");

            migrationBuilder.AddColumn<string>(
                name: "fileName",
                table: "ListItems",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "fileName",
                table: "ListItems");

            migrationBuilder.AddColumn<string>(
                name: "file",
                table: "ListItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
