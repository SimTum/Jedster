using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jedster.Plugins.EntityFrameworkCorePSQL.Migrations;

/// <inheritdoc />
public partial class _20261203180031_JedsterDeployed1 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "UserName",
            table: "AspNetUsers");

        migrationBuilder.RenameColumn(
            name: "Username",
            table: "AspNetUsers",
            newName: "UserName");

        migrationBuilder.AlterColumn<string>(
            name: "UserName",
            table: "AspNetUsers",
            type: "character varying(256)",
            maxLength: 256,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "text",
            oldNullable: true);

        migrationBuilder.AlterColumn<int>(
            name: "TeacherId",
            table: "AspNetUsers",
            type: "integer",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "integer");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "UserName",
            table: "AspNetUsers",
            newName: "Username");

        migrationBuilder.AlterColumn<string>(
            name: "Username",
            table: "AspNetUsers",
            type: "text",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "character varying(256)",
            oldMaxLength: 256,
            oldNullable: true);

        migrationBuilder.AlterColumn<int>(
            name: "TeacherId",
            table: "AspNetUsers",
            type: "integer",
            nullable: false,
            defaultValue: 0,
            oldClrType: typeof(int),
            oldType: "integer",
            oldNullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UserName",
            table: "AspNetUsers",
            type: "character varying(256)",
            maxLength: 256,
            nullable: true);
    }
}
