using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace examen1.Migrations
{
    public partial class borrarfunciones : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreateBy",
                table: "Tipo");

            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "Tipo");

            migrationBuilder.DropColumn(
                name: "IsSoftDeleted",
                table: "Tipo");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "Tipo");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "Tipo");

            migrationBuilder.DropColumn(
                name: "CreateBy",
                table: "Genero");

            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "Genero");

            migrationBuilder.DropColumn(
                name: "IsSoftDeleted",
                table: "Genero");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "Genero");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "Genero");

            migrationBuilder.DropColumn(
                name: "IsSoftDeleted",
                table: "Catalogo");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CreateBy",
                table: "Tipo",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "Tipo",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsSoftDeleted",
                table: "Tipo",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "ModifiedBy",
                table: "Tipo",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "Tipo",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreateBy",
                table: "Genero",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "Genero",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsSoftDeleted",
                table: "Genero",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "ModifiedBy",
                table: "Genero",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "Genero",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsSoftDeleted",
                table: "Catalogo",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
