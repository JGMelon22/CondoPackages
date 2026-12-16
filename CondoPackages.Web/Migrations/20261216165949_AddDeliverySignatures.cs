using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CondoPackages.Web.Migrations;

/// <inheritdoc />
public partial class _20261216165949_AddDeliverySignatures : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "delivery_signatures",
            columns: table => new
            {
                delivery_id = table.Column<int>(type: "integer", nullable: false),
                content = table.Column<byte[]>(type: "bytea", nullable: false),
                content_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_delivery_signatures", x => x.delivery_id);
                table.ForeignKey(
                    name: "fk_delivery_signatures_deliveries_delivery_id",
                    column: x => x.delivery_id,
                    principalTable: "deliveries",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "delivery_signatures");
    }
}
