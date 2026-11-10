using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CondoPackages.Web.Migrations
{
    /// <inheritdoc />
    public partial class RenamePackagesTableToDeliveries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_packages_asp_net_users_received_by_user_id",
                table: "packages");

            migrationBuilder.DropPrimaryKey(
                name: "pk_packages",
                table: "packages");

            migrationBuilder.RenameTable(
                name: "packages",
                newName: "deliveries");

            migrationBuilder.RenameIndex(
                name: "ix_packages_received_by_user_id",
                table: "deliveries",
                newName: "ix_deliveries_received_by_user_id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_deliveries",
                table: "deliveries",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_deliveries_asp_net_users_received_by_user_id",
                table: "deliveries",
                column: "received_by_user_id",
                principalTable: "AspNetUsers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_deliveries_asp_net_users_received_by_user_id",
                table: "deliveries");

            migrationBuilder.DropPrimaryKey(
                name: "pk_deliveries",
                table: "deliveries");

            migrationBuilder.RenameTable(
                name: "deliveries",
                newName: "packages");

            migrationBuilder.RenameIndex(
                name: "ix_deliveries_received_by_user_id",
                table: "packages",
                newName: "ix_packages_received_by_user_id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_packages",
                table: "packages",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_packages_asp_net_users_received_by_user_id",
                table: "packages",
                column: "received_by_user_id",
                principalTable: "AspNetUsers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
