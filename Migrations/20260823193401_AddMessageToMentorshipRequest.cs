using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlumniNetworking.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddMessageToMentorshipRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Message",
                table: "MentorshipRequests",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Message",
                table: "MentorshipRequests");
        }
    }
}
