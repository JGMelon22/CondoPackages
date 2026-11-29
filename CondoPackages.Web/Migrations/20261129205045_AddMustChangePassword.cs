using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CondoPackages.Web.Migrations;

/// <inheritdoc />
public partial class _20261129205045_AddMustChangePassword : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "must_change_password",
            table: "AspNetUsers",
            type: "boolean",
            nullable: false,
            defaultValue: false);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "must_change_password",
            table: "AspNetUsers");
    }
}
