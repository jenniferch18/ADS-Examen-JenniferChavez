using Huellitas_Backend.Datos.Models;
using Microsoft.EntityFrameworkCore;

namespace Huellitas_Backend.Datos;

public static class DatosIniciales
{
    public static void Sembrar(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Especialidad>().HasData(
            new Especialidad { Id = 1, Nombre = "Medicina general", Descripcion = "Consultas y chequeos generales" },
            new Especialidad { Id = 2, Nombre = "Cirugía", Descripcion = "Procedimientos quirúrgicos" },
            new Especialidad { Id = 3, Nombre = "Dermatología", Descripcion = "Enfermedades de la piel" },
            new Especialidad { Id = 4, Nombre = "Odontología veterinaria", Descripcion = "Salud dental" },
            new Especialidad { Id = 5, Nombre = "Animales exóticos", Descripcion = "Conejos, aves y reptiles" });

        modelBuilder.Entity<Dueno>().HasData(
            new Dueno { Id = 1, Nombre = "María", Apellido = "Fernández", Telefono = "9876-1234", Correo = "maria.fernandez@correo.com", Direccion = "Barrio El Centro, Santa Rosa de Copán" },
            new Dueno { Id = 2, Nombre = "José", Apellido = "Martínez", Telefono = "3345-6789", Correo = "jose.martinez@correo.com", Direccion = "Colonia Miraflores, Tegucigalpa" },
            new Dueno { Id = 3, Nombre = "Ana", Apellido = "Rodríguez", Telefono = "9456-7812", Correo = "ana.rodriguez@correo.com", Direccion = "Barrio Suyapa, San Pedro Sula" },
            new Dueno { Id = 4, Nombre = "Carlos", Apellido = "Mejía", Telefono = "3278-9045", Correo = "carlos.mejia@correo.com", Direccion = "Colonia Los Pinos, La Entrada" },
            new Dueno { Id = 5, Nombre = "Sofía", Apellido = "Castillo", Telefono = "9612-3478", Correo = "sofia.castillo@correo.com", Direccion = "Barrio Concepción, Copán Ruinas" });

        modelBuilder.Entity<Mascota>().HasData(
            new Mascota { Id = 1, Nombre = "Max", Especie = "Perro", Raza = "Labrador", FechaNacimiento = new DateTime(2020, 3, 15), Peso = 28.50m, DuenoId = 1 },
            new Mascota { Id = 2, Nombre = "Luna", Especie = "Gato", Raza = "Siamés", FechaNacimiento = new DateTime(2021, 7, 2), Peso = 4.20m, DuenoId = 1 },
            new Mascota { Id = 3, Nombre = "Rocky", Especie = "Perro", Raza = "Pastor alemán", FechaNacimiento = new DateTime(2019, 11, 20), Peso = 32.00m, DuenoId = 2 },
            new Mascota { Id = 4, Nombre = "Michi", Especie = "Gato", Raza = "Mestizo", FechaNacimiento = new DateTime(2022, 1, 10), Peso = 3.80m, DuenoId = 3 },
            new Mascota { Id = 5, Nombre = "Coco", Especie = "Perro", Raza = "Chihuahua", FechaNacimiento = new DateTime(2023, 5, 5), Peso = 2.50m, DuenoId = 4 },
            new Mascota { Id = 6, Nombre = "Pelusa", Especie = "Conejo", Raza = "Enano", FechaNacimiento = new DateTime(2022, 9, 18), Peso = 1.60m, DuenoId = 5 });

        modelBuilder.Entity<Veterinario>().HasData(
            new Veterinario { Id = 1, Nombre = "Luis", Apellido = "Hernández", Telefono = "9800-1111", Correo = "luis.hernandez@huellitas.com", EspecialidadId = 1 },
            new Veterinario { Id = 2, Nombre = "Karla", Apellido = "Pineda", Telefono = "9800-2222", Correo = "karla.pineda@huellitas.com", EspecialidadId = 2 },
            new Veterinario { Id = 3, Nombre = "Daniel", Apellido = "Reyes", Telefono = "9800-3333", Correo = "daniel.reyes@huellitas.com", EspecialidadId = 3 },
            new Veterinario { Id = 4, Nombre = "Gabriela", Apellido = "Ortiz", Telefono = "9800-4444", Correo = "gabriela.ortiz@huellitas.com", EspecialidadId = 4 },
            new Veterinario { Id = 5, Nombre = "Andrés", Apellido = "Flores", Telefono = "9800-5555", Correo = "andres.flores@huellitas.com", EspecialidadId = 5 });

        modelBuilder.Entity<Servicio>().HasData(
            new Servicio { Id = 1, Nombre = "Consulta general", Descripcion = "Revisión y diagnóstico general", Precio = 300.00m, DuracionMinutos = 30 },
            new Servicio { Id = 2, Nombre = "Vacunación", Descripcion = "Aplicación de vacunas", Precio = 250.00m, DuracionMinutos = 15 },
            new Servicio { Id = 3, Nombre = "Desparasitación", Descripcion = "Tratamiento antiparasitario", Precio = 180.00m, DuracionMinutos = 15 },
            new Servicio { Id = 4, Nombre = "Baño y corte", Descripcion = "Higiene y estética", Precio = 350.00m, DuracionMinutos = 60 },
            new Servicio { Id = 5, Nombre = "Limpieza dental", Descripcion = "Profilaxis dental", Precio = 800.00m, DuracionMinutos = 45 },
            new Servicio { Id = 6, Nombre = "Cirugía menor", Descripcion = "Procedimiento quirúrgico menor", Precio = 1500.00m, DuracionMinutos = 90 });

        modelBuilder.Entity<Cita>().HasData(
            new Cita { Id = 1, FechaHora = new DateTime(2026, 12, 11, 9, 0, 0), Estado = "Programada", Observaciones = "Chequeo anual", Total = 550.00m, MascotaId = 1, VeterinarioId = 1 },
            new Cita { Id = 2, FechaHora = new DateTime(2026, 12, 11, 10, 30, 0), Estado = "Programada", Observaciones = "Refuerzo de vacunas", Total = 430.00m, MascotaId = 2, VeterinarioId = 1 },
            new Cita { Id = 3, FechaHora = new DateTime(2026, 12, 12, 8, 0, 0), Estado = "Programada", Observaciones = "Cirugía programada", Total = 1500.00m, MascotaId = 3, VeterinarioId = 2 },
            new Cita { Id = 4, FechaHora = new DateTime(2026, 12, 8, 14, 0, 0), Estado = "Completada", Observaciones = "Limpieza sin complicaciones", Total = 800.00m, MascotaId = 4, VeterinarioId = 4 },
            new Cita { Id = 5, FechaHora = new DateTime(2026, 12, 9, 11, 0, 0), Estado = "Completada", Observaciones = "Control de piel", Total = 650.00m, MascotaId = 5, VeterinarioId = 3 });

        modelBuilder.Entity<DetalleCita>().HasData(
            new DetalleCita { Id = 1, CitaId = 1, ServicioId = 1, Cantidad = 1, PrecioUnitario = 300.00m, Subtotal = 300.00m },
            new DetalleCita { Id = 2, CitaId = 1, ServicioId = 2, Cantidad = 1, PrecioUnitario = 250.00m, Subtotal = 250.00m },
            new DetalleCita { Id = 3, CitaId = 2, ServicioId = 3, Cantidad = 1, PrecioUnitario = 180.00m, Subtotal = 180.00m },
            new DetalleCita { Id = 4, CitaId = 2, ServicioId = 2, Cantidad = 1, PrecioUnitario = 250.00m, Subtotal = 250.00m },
            new DetalleCita { Id = 5, CitaId = 3, ServicioId = 6, Cantidad = 1, PrecioUnitario = 1500.00m, Subtotal = 1500.00m },
            new DetalleCita { Id = 6, CitaId = 4, ServicioId = 5, Cantidad = 1, PrecioUnitario = 800.00m, Subtotal = 800.00m },
            new DetalleCita { Id = 7, CitaId = 5, ServicioId = 1, Cantidad = 1, PrecioUnitario = 300.00m, Subtotal = 300.00m },
            new DetalleCita { Id = 8, CitaId = 5, ServicioId = 4, Cantidad = 1, PrecioUnitario = 350.00m, Subtotal = 350.00m });
    }
}