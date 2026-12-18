using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CondoPackages.Web.Migrations;

/// <inheritdoc />
public partial class _20261218212848_AddKeyLoans : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "key_loans",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                area = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                apartment = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                resident_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                active_area = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                picked_up_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                picked_up_by_user_id = table.Column<string>(type: "text", nullable: false),
                returned_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                returned_by_user_id = table.Column<string>(type: "text", nullable: true),
                cancelled_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                cancelled_by_user_id = table.Column<string>(type: "text", nullable: true),
                cancellation_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_key_loans", x => x.id);
                table.ForeignKey(
                    name: "fk_key_loans_asp_net_users_cancelled_by_user_id",
                    column: x => x.cancelled_by_user_id,
                    principalTable: "AspNetUsers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_key_loans_asp_net_users_picked_up_by_user_id",
                    column: x => x.picked_up_by_user_id,
                    principalTable: "AspNetUsers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_key_loans_asp_net_users_returned_by_user_id",
                    column: x => x.returned_by_user_id,
                    principalTable: "AspNetUsers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ix_key_loans_active_area",
            table: "key_loans",
            column: "active_area",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_key_loans_cancelled_by_user_id",
            table: "key_loans",
            column: "cancelled_by_user_id");

        migrationBuilder.CreateIndex(
            name: "ix_key_loans_picked_up_by_user_id",
            table: "key_loans",
            column: "picked_up_by_user_id");

        migrationBuilder.CreateIndex(
            name: "ix_key_loans_returned_by_user_id",
            table: "key_loans",
            column: "returned_by_user_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "key_loans");
    }
}
