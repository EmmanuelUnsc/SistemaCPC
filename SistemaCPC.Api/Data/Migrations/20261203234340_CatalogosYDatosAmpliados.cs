using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaCPC.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class CatalogosYDatosAmpliados : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Carreras",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carreras", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Modalidades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modalidades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Universidades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Direccion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Autoridad = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Cargo = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Universidades", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Carreras_Nombre",
                table: "Carreras",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Modalidades_Nombre",
                table: "Modalidades",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Universidades_Nombre",
                table: "Universidades",
                column: "Nombre",
                unique: true);

            migrationBuilder.AddColumn<string>(
                name: "Correo",
                table: "Usuarios",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Documentacion",
                table: "Usuarios",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaNacimiento",
                table: "Usuarios",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Genero",
                table: "Usuarios",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Grado",
                table: "Usuarios",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ObservacionTribunal",
                table: "Usuarios",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Profesion",
                table: "Usuarios",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "TallerAprobado",
                table: "Usuarios",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Telefono",
                table: "Usuarios",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Titulos",
                table: "Usuarios",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TribunalCarrera",
                table: "Usuarios",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TribunalUniversidad",
                table: "Usuarios",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UniversidadEgreso",
                table: "Usuarios",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Detalle",
                table: "Pagos",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Universidad",
                table: "Pagos",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Aula",
                table: "Defensas",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CarreraId",
                table: "Defensas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Direccion",
                table: "Defensas",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Estudiante",
                table: "Defensas",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaRecepcion",
                table: "Defensas",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<TimeOnly>(
                name: "Hora",
                table: "Defensas",
                type: "time",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ModalidadId",
                table: "Defensas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OficioUniversidad",
                table: "Defensas",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UniversidadId",
                table: "Defensas",
                type: "int",
                nullable: true);

            migrationBuilder.Sql(@"
                INSERT INTO Universidades (Nombre)
                SELECT DISTINCT CASE WHEN LTRIM(RTRIM(Universidad)) = N'' THEN N'Sin dato' ELSE LTRIM(RTRIM(Universidad)) END
                FROM Defensas;");

            migrationBuilder.Sql(@"
                UPDATE d
                SET UniversidadId = u.Id
                FROM Defensas d
                JOIN Universidades u
                  ON u.Nombre = CASE WHEN LTRIM(RTRIM(d.Universidad)) = N'' THEN N'Sin dato' ELSE LTRIM(RTRIM(d.Universidad)) END;");

            migrationBuilder.AlterColumn<int>(
                name: "UniversidadId",
                table: "Defensas",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.DropColumn(
                name: "Universidad",
                table: "Defensas");

            migrationBuilder.Sql(@"
                WITH Repetidos AS (
                    SELECT Id, NumeroOficio, ROW_NUMBER() OVER (PARTITION BY NumeroOficio ORDER BY Id) AS Orden
                    FROM Defensas)
                UPDATE Repetidos
                SET NumeroOficio = LEFT(NumeroOficio, 30 - LEN(N' (' + CAST(Id AS nvarchar(10)) + N')'))
                                   + N' (' + CAST(Id AS nvarchar(10)) + N')'
                WHERE Orden > 1;");

            migrationBuilder.CreateIndex(
                name: "IX_Defensas_NumeroOficio",
                table: "Defensas",
                column: "NumeroOficio",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Defensas_CarreraId",
                table: "Defensas",
                column: "CarreraId");

            migrationBuilder.CreateIndex(
                name: "IX_Defensas_ModalidadId",
                table: "Defensas",
                column: "ModalidadId");

            migrationBuilder.CreateIndex(
                name: "IX_Defensas_UniversidadId",
                table: "Defensas",
                column: "UniversidadId");

            migrationBuilder.AddForeignKey(
                name: "FK_Defensas_Carreras_CarreraId",
                table: "Defensas",
                column: "CarreraId",
                principalTable: "Carreras",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Defensas_Modalidades_ModalidadId",
                table: "Defensas",
                column: "ModalidadId",
                principalTable: "Modalidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Defensas_Universidades_UniversidadId",
                table: "Defensas",
                column: "UniversidadId",
                principalTable: "Universidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Defensas_Carreras_CarreraId",
                table: "Defensas");

            migrationBuilder.DropForeignKey(
                name: "FK_Defensas_Modalidades_ModalidadId",
                table: "Defensas");

            migrationBuilder.DropForeignKey(
                name: "FK_Defensas_Universidades_UniversidadId",
                table: "Defensas");

            migrationBuilder.DropIndex(
                name: "IX_Defensas_CarreraId",
                table: "Defensas");

            migrationBuilder.DropIndex(
                name: "IX_Defensas_ModalidadId",
                table: "Defensas");

            migrationBuilder.DropIndex(
                name: "IX_Defensas_NumeroOficio",
                table: "Defensas");

            migrationBuilder.DropIndex(
                name: "IX_Defensas_UniversidadId",
                table: "Defensas");

            migrationBuilder.AddColumn<string>(
                name: "Universidad",
                table: "Defensas",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql(@"
                UPDATE d
                SET Universidad = u.Nombre
                FROM Defensas d
                JOIN Universidades u ON u.Id = d.UniversidadId;");

            migrationBuilder.DropColumn(
                name: "Correo",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "Documentacion",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "FechaNacimiento",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "Genero",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "Grado",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "ObservacionTribunal",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "Profesion",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "TallerAprobado",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "Telefono",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "Titulos",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "TribunalCarrera",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "TribunalUniversidad",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "UniversidadEgreso",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "Detalle",
                table: "Pagos");

            migrationBuilder.DropColumn(
                name: "Universidad",
                table: "Pagos");

            migrationBuilder.DropColumn(
                name: "Aula",
                table: "Defensas");

            migrationBuilder.DropColumn(
                name: "CarreraId",
                table: "Defensas");

            migrationBuilder.DropColumn(
                name: "Direccion",
                table: "Defensas");

            migrationBuilder.DropColumn(
                name: "Estudiante",
                table: "Defensas");

            migrationBuilder.DropColumn(
                name: "FechaRecepcion",
                table: "Defensas");

            migrationBuilder.DropColumn(
                name: "Hora",
                table: "Defensas");

            migrationBuilder.DropColumn(
                name: "ModalidadId",
                table: "Defensas");

            migrationBuilder.DropColumn(
                name: "OficioUniversidad",
                table: "Defensas");

            migrationBuilder.DropColumn(
                name: "UniversidadId",
                table: "Defensas");

            migrationBuilder.DropTable(
                name: "Carreras");

            migrationBuilder.DropTable(
                name: "Modalidades");

            migrationBuilder.DropTable(
                name: "Universidades");
        }
    }
}
