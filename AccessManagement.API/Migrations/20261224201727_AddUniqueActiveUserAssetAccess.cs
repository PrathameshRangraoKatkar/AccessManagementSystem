using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AccessManagement.API.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueActiveUserAssetAccess : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserAssetAccesses_UserId_AssetId_IsActive",
                table: "UserAssetAccesses");

            migrationBuilder.AddColumn<string>(
                name: "UserRole",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_UserAssetAccesses_UserId_AssetId",
                table: "UserAssetAccesses",
                columns: new[] { "UserId", "AssetId" },
                unique: true,
                filter: "[IsActive] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserAssetAccesses_UserId_AssetId",
                table: "UserAssetAccesses");

            migrationBuilder.DropColumn(
                name: "UserRole",
                table: "Users");

            migrationBuilder.CreateIndex(
                name: "IX_UserAssetAccesses_UserId_AssetId_IsActive",
                table: "UserAssetAccesses",
                columns: new[] { "UserId", "AssetId", "IsActive" });
        }
    }
}
