using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kanban.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTaskAddignee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssignedUserId",
                table: "KanbanTasks",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_KanbanTasks_AssignedUserId",
                table: "KanbanTasks",
                column: "AssignedUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_KanbanTasks_AspNetUsers_AssignedUserId",
                table: "KanbanTasks",
                column: "AssignedUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KanbanTasks_AspNetUsers_AssignedUserId",
                table: "KanbanTasks");

            migrationBuilder.DropIndex(
                name: "IX_KanbanTasks_AssignedUserId",
                table: "KanbanTasks");

            migrationBuilder.DropColumn(
                name: "AssignedUserId",
                table: "KanbanTasks");
        }
    }
}
