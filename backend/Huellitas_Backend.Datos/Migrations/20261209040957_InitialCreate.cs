using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Huellitas_Backend.Datos.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Duenos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Apellido = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Direccion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Duenos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Especialidades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Especialidades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Servicios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Precio = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    DuracionMinutos = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Servicios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Mascotas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Especie = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Raza = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    FechaNacimiento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Peso = table.Column<decimal>(type: "decimal(6,2)", nullable: false),
                    DuenoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mascotas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Mascotas_Duenos_DuenoId",
                        column: x => x.DuenoId,
                        principalTable: "Duenos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Veterinarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Apellido = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    EspecialidadId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Veterinarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Veterinarios_Especialidades_EspecialidadId",
                        column: x => x.EspecialidadId,
                        principalTable: "Especialidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Citas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaHora = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Total = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    MascotaId = table.Column<int>(type: "int", nullable: false),
                    VeterinarioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Citas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Citas_Mascotas_MascotaId",
                        column: x => x.MascotaId,
                        principalTable: "Mascotas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Citas_Veterinarios_VeterinarioId",
                        column: x => x.VeterinarioId,
                        principalTable: "Veterinarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetallesCita",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CitaId = table.Column<int>(type: "int", nullable: false),
                    ServicioId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetallesCita", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DetallesCita_Citas_CitaId",
                        column: x => x.CitaId,
                        principalTable: "Citas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DetallesCita_Servicios_ServicioId",
                        column: x => x.ServicioId,
                        principalTable: "Servicios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Duenos",
                columns: new[] { "Id", "Apellido", "Correo", "Direccion", "Nombre", "Telefono" },
                values: new object[,]
                {
                    { 1, "Fernández", "maria.fernandez@correo.com", "Barrio El Centro, Santa Rosa de Copán", "María", "9876-1234" },
                    { 2, "Martínez", "jose.martinez@correo.com", "Colonia Miraflores, Tegucigalpa", "José", "3345-6789" },
                    { 3, "Rodríguez", "ana.rodriguez@correo.com", "Barrio Suyapa, San Pedro Sula", "Ana", "9456-7812" },
                    { 4, "Mejía", "carlos.mejia@correo.com", "Colonia Los Pinos, La Entrada", "Carlos", "3278-9045" },
                    { 5, "Castillo", "sofia.castillo@correo.com", "Barrio Concepción, Copán Ruinas", "Sofía", "9612-3478" }
                });

            migrationBuilder.InsertData(
                table: "Especialidades",
                columns: new[] { "Id", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, "Consultas y chequeos generales", "Medicina general" },
                    { 2, "Procedimientos quirúrgicos", "Cirugía" },
                    { 3, "Enfermedades de la piel", "Dermatología" },
                    { 4, "Salud dental", "Odontología veterinaria" },
                    { 5, "Conejos, aves y reptiles", "Animales exóticos" }
                });

            migrationBuilder.InsertData(
                table: "Servicios",
                columns: new[] { "Id", "Descripcion", "DuracionMinutos", "Nombre", "Precio" },
                values: new object[,]
                {
                    { 1, "Revisión y diagnóstico general", 30, "Consulta general", 300.00m },
                    { 2, "Aplicación de vacunas", 15, "Vacunación", 250.00m },
                    { 3, "Tratamiento antiparasitario", 15, "Desparasitación", 180.00m },
                    { 4, "Higiene y estética", 60, "Baño y corte", 350.00m },
                    { 5, "Profilaxis dental", 45, "Limpieza dental", 800.00m },
                    { 6, "Procedimiento quirúrgico menor", 90, "Cirugía menor", 1500.00m }
                });

            migrationBuilder.InsertData(
                table: "Mascotas",
                columns: new[] { "Id", "DuenoId", "Especie", "FechaNacimiento", "Nombre", "Peso", "Raza" },
                values: new object[,]
                {
                    { 1, 1, "Perro", new DateTime(2020, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Max", 28.50m, "Labrador" },
                    { 2, 1, "Gato", new DateTime(2021, 7, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Luna", 4.20m, "Siamés" },
                    { 3, 2, "Perro", new DateTime(2019, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rocky", 32.00m, "Pastor alemán" },
                    { 4, 3, "Gato", new DateTime(2022, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Michi", 3.80m, "Mestizo" },
                    { 5, 4, "Perro", new DateTime(2023, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Coco", 2.50m, "Chihuahua" },
                    { 6, 5, "Conejo", new DateTime(2022, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pelusa", 1.60m, "Enano" }
                });

            migrationBuilder.InsertData(
                table: "Veterinarios",
                columns: new[] { "Id", "Apellido", "Correo", "EspecialidadId", "Nombre", "Telefono" },
                values: new object[,]
                {
                    { 1, "Hernández", "luis.hernandez@huellitas.com", 1, "Luis", "9800-1111" },
                    { 2, "Pineda", "karla.pineda@huellitas.com", 2, "Karla", "9800-2222" },
                    { 3, "Reyes", "daniel.reyes@huellitas.com", 3, "Daniel", "9800-3333" },
                    { 4, "Ortiz", "gabriela.ortiz@huellitas.com", 4, "Gabriela", "9800-4444" },
                    { 5, "Flores", "andres.flores@huellitas.com", 5, "Andrés", "9800-5555" }
                });

            migrationBuilder.InsertData(
                table: "Citas",
                columns: new[] { "Id", "Estado", "FechaHora", "MascotaId", "Observaciones", "Total", "VeterinarioId" },
                values: new object[,]
                {
                    { 1, "Programada", new DateTime(2026, 12, 11, 9, 0, 0, 0, DateTimeKind.Unspecified), 1, "Chequeo anual", 550.00m, 1 },
                    { 2, "Programada", new DateTime(2026, 12, 11, 10, 30, 0, 0, DateTimeKind.Unspecified), 2, "Refuerzo de vacunas", 430.00m, 1 },
                    { 3, "Programada", new DateTime(2026, 12, 12, 8, 0, 0, 0, DateTimeKind.Unspecified), 3, "Cirugía programada", 1500.00m, 2 },
                    { 4, "Completada", new DateTime(2026, 12, 8, 14, 0, 0, 0, DateTimeKind.Unspecified), 4, "Limpieza sin complicaciones", 800.00m, 4 },
                    { 5, "Completada", new DateTime(2026, 12, 9, 11, 0, 0, 0, DateTimeKind.Unspecified), 5, "Control de piel", 650.00m, 3 }
                });

            migrationBuilder.InsertData(
                table: "DetallesCita",
                columns: new[] { "Id", "Cantidad", "CitaId", "PrecioUnitario", "ServicioId", "Subtotal" },
                values: new object[,]
                {
                    { 1, 1, 1, 300.00m, 1, 300.00m },
                    { 2, 1, 1, 250.00m, 2, 250.00m },
                    { 3, 1, 2, 180.00m, 3, 180.00m },
                    { 4, 1, 2, 250.00m, 2, 250.00m },
                    { 5, 1, 3, 1500.00m, 6, 1500.00m },
                    { 6, 1, 4, 800.00m, 5, 800.00m },
                    { 7, 1, 5, 300.00m, 1, 300.00m },
                    { 8, 1, 5, 350.00m, 4, 350.00m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Citas_MascotaId",
                table: "Citas",
                column: "MascotaId");

            migrationBuilder.CreateIndex(
                name: "IX_Citas_VeterinarioId",
                table: "Citas",
                column: "VeterinarioId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesCita_CitaId",
                table: "DetallesCita",
                column: "CitaId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesCita_ServicioId",
                table: "DetallesCita",
                column: "ServicioId");

            migrationBuilder.CreateIndex(
                name: "IX_Mascotas_DuenoId",
                table: "Mascotas",
                column: "DuenoId");

            migrationBuilder.CreateIndex(
                name: "IX_Veterinarios_EspecialidadId",
                table: "Veterinarios",
                column: "EspecialidadId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DetallesCita");

            migrationBuilder.DropTable(
                name: "Citas");

            migrationBuilder.DropTable(
                name: "Servicios");

            migrationBuilder.DropTable(
                name: "Mascotas");

            migrationBuilder.DropTable(
                name: "Veterinarios");

            migrationBuilder.DropTable(
                name: "Duenos");

            migrationBuilder.DropTable(
                name: "Especialidades");
        }
    }
}
