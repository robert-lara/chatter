using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chatter.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddChatHistoryAndFlowRevision : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Revision",
                table: "Flows",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<bool>(
                name: "UseHistory",
                table: "Chats",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Revision",
                table: "Flows");

            migrationBuilder.DropColumn(
                name: "UseHistory",
                table: "Chats");
        }
    }
}
