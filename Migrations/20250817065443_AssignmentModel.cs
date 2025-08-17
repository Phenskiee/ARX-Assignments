using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssignmentOne.Migrations
{
    /// <inheritdoc />
    public partial class AssignmentModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Categories",
                table: "Categories");

            migrationBuilder.RenameTable(
                name: "Categories",
                newName: "Assignment_Category");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Assignment_Category",
                table: "Assignment_Category",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Assignment_Category",
                table: "Assignment_Category");

            migrationBuilder.RenameTable(
                name: "Assignment_Category",
                newName: "Categories");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Categories",
                table: "Categories",
                column: "Id");
        }
    }
}
