using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniProjectEF.Migrations
{
    /// <inheritdoc />
    public partial class AddLikesSubscription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Bio",
                table: "UserProfiles",
                newName: "OmMig");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "OmMig",
                table: "UserProfiles",
                newName: "Bio");
        }
    }
}
