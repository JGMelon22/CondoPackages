using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CondoPackages.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddDeliveryAndCancellationFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "cancellation_reason",
                table: "deliveries",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "cancelled_at_utc",
                table: "deliveries",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "cancelled_by_user_id",
                table: "deliveries",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "collected_by_name",
                table: "deliveries",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "delivered_at_utc",
                table: "deliveries",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "delivered_by_user_id",
                table: "deliveries",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "deliveries",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);

            migrationBuilder.CreateIndex(
                name: "ix_deliveries_cancelled_by_user_id",
                table: "deliveries",
                column: "cancelled_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_deliveries_delivered_by_user_id",
                table: "deliveries",
                column: "delivered_by_user_id");

            migrationBuilder.AddForeignKey(
                name: "fk_deliveries_asp_net_users_cancelled_by_user_id",
                table: "deliveries",
                column: "cancelled_by_user_id",
                principalTable: "AspNetUsers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_deliveries_asp_net_users_delivered_by_user_id",
                table: "deliveries",
                column: "delivered_by_user_id",
                principalTable: "AspNetUsers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_deliveries_asp_net_users_cancelled_by_user_id",
                table: "deliveries");

            migrationBuilder.DropForeignKey(
                name: "fk_deliveries_asp_net_users_delivered_by_user_id",
                table: "deliveries");

            migrationBuilder.DropIndex(
                name: "ix_deliveries_cancelled_by_user_id",
                table: "deliveries");

            migrationBuilder.DropIndex(
                name: "ix_deliveries_delivered_by_user_id",
                table: "deliveries");

            migrationBuilder.DropColumn(
                name: "cancellation_reason",
                table: "deliveries");

            migrationBuilder.DropColumn(
                name: "cancelled_at_utc",
                table: "deliveries");

            migrationBuilder.DropColumn(
                name: "cancelled_by_user_id",
                table: "deliveries");

            migrationBuilder.DropColumn(
                name: "collected_by_name",
                table: "deliveries");

            migrationBuilder.DropColumn(
                name: "delivered_at_utc",
                table: "deliveries");

            migrationBuilder.DropColumn(
                name: "delivered_by_user_id",
                table: "deliveries");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "deliveries");
        }
    }
}
