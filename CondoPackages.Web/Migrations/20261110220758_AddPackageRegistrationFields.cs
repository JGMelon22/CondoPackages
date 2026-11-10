using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CondoPackages.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddPackageRegistrationFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "carrier",
                table: "packages",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "description",
                table: "packages",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "received_by_user_id",
                table: "packages",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "tracking_code",
                table: "packages",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_packages_received_by_user_id",
                table: "packages",
                column: "received_by_user_id");

            migrationBuilder.AddForeignKey(
                name: "fk_packages_asp_net_users_received_by_user_id",
                table: "packages",
                column: "received_by_user_id",
                principalTable: "AspNetUsers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_packages_asp_net_users_received_by_user_id",
                table: "packages");

            migrationBuilder.DropIndex(
                name: "ix_packages_received_by_user_id",
                table: "packages");

            migrationBuilder.DropColumn(
                name: "carrier",
                table: "packages");

            migrationBuilder.DropColumn(
                name: "description",
                table: "packages");

            migrationBuilder.DropColumn(
                name: "received_by_user_id",
                table: "packages");

            migrationBuilder.DropColumn(
                name: "tracking_code",
                table: "packages");
        }
    }
}
