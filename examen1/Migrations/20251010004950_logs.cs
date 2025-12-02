using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace examen1.Migrations
{
    public partial class logs : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "Genero",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "Createby",
                table: "Genero",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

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

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "Catalogo",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "Createby",
                table: "Catalogo",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<bool>(
                name: "IsSoftDeleted",
                table: "Catalogo",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "ModifiedBy",
                table: "Catalogo",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "Catalogo",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "Genero");

            migrationBuilder.DropColumn(
                name: "Createby",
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
                name: "CreateDate",
                table: "Catalogo");

            migrationBuilder.DropColumn(
                name: "Createby",
                table: "Catalogo");

            migrationBuilder.DropColumn(
                name: "IsSoftDeleted",
                table: "Catalogo");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "Catalogo");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "Catalogo");
        }
    }
}
