# Huellitas de amor

Sistema de gestión para una clínica veterinaria: dueños, mascotas, veterinarios, servicios y citas con detalle (maestro-detalle).

**Autora:** Jennifer Chávez
**Número de cuenta:** 122390013
**Tablero de Trello:** https://trello.com/invite/b/6b161f3707c265e1ac57fb4d/ATTI95416fb0b29399a0120d98ad3d8a5cd2DAA6DB7A/huellitas-de-amor-jenniferchavez

## Tecnologías

| Parte | Tecnología |
|---|---|
| API | ASP.NET Core Web API (C#), Entity Framework Core (Code First), Swagger |
| Base de datos | SQL Server (creada desde migraciones de EF Core) |
| Frontend | Angular (formularios reactivos, HttpClient), CSS propio |

## Estructura del repositorio

```
backend/
  Huellitas_Backend/          API: Controllers, Infrastructure (middleware), Program.cs
  Huellitas_Backend.Logica/   Services, Dtos, Exceptions
  Huellitas_Backend.Datos/    Models, Mappings, AppDbContext, Migrations, seed
frontend/                     Proyecto Angular
docs/                         Requisitos, diagramas y capturas
```

Referencias: API → Lógica y Datos; Lógica → Datos; Datos no referencia a ningún proyecto.

## Requisitos previos

- .NET SDK 9 o superior
- SQL Server (local) y herramienta `dotnet-ef`
- Node.js 20.19 o superior y Angular CLI

```
dotnet tool install --global dotnet-ef
npm install -g @angular/cli
```

## Cadena de conexión

Está en `backend/Huellitas_Backend/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=HuellitasDeAmorDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Si su SQL Server es una instancia con nombre, cambie solo `Server=localhost` (por ejemplo `Server=localhost\\SQLEXPRESS`).

## Pasos para ejecutar

1. Clonar el repositorio.
2. Crear la base de datos con tablas, relaciones y datos de prueba:

```
cd backend
dotnet ef database update --project Huellitas_Backend.Datos --startup-project Huellitas_Backend
```

En Visual Studio también sirve `Update-Database` con proyecto de inicio la API y proyecto predeterminado `.Datos`.

3. Ejecutar la API (queda en `https://localhost:7237`, Swagger en `/swagger`):

```
dotnet run --project Huellitas_Backend --launch-profile https
```

4. En otra terminal, ejecutar el frontend:

```
cd frontend
npm install
ng serve
```

5. Abrir la dirección que indique `Local:` (normalmente `http://localhost:4200`).

La URL de la API del frontend se configura en un solo lugar: `frontend/src/environments/environment.ts` (`apiUrl`).

## Endpoints

| Recurso | Métodos |
|---|---|
| `/api/Duenos` | GET (con `?buscar=`), GET `/{id}`, POST, PUT `/{id}`, DELETE `/{id}` |
| `/api/Mascotas` | GET (con `?buscar=`), GET `/{id}`, POST, PUT `/{id}`, DELETE `/{id}` |
| `/api/Veterinarios` | GET (con `?buscar=`), GET `/{id}`, POST, PUT `/{id}`, DELETE `/{id}` |
| `/api/Servicios` | GET (con `?buscar=`), GET `/{id}`, POST, PUT `/{id}`, DELETE `/{id}` |
| `/api/Especialidades` | GET |
| `/api/Citas` | GET (filtros `?fecha=`, `?veterinarioId=`, `?estado=`), GET `/{id}`, POST, PUT `/{id}`, DELETE `/{id}` |
| `/api/Reportes/citas-del-dia` | GET (`?fecha=`) |
| `/api/Reportes/resumen` | GET |

Códigos de respuesta: 200, 201, 204, 400 (validación o regla de negocio) y 404. Los errores devuelven `{ "status": ..., "mensaje": "..." }`.

## Funcionalidades

- CRUD completo de dueños, mascotas, veterinarios y servicios, con confirmación antes de eliminar.
- Citas con detalle (maestro-detalle): total calculado y validación de horarios del veterinario.
- Búsqueda por texto y filtros de citas por fecha, veterinario y estado.
- Reporte de citas del día que combina citas, mascotas, dueños, veterinarios y servicios.
- Validación de datos en el frontend y en la API, con mensajes de éxito y error.

## Modelo de datos

Siete entidades: Dueño, Mascota, Especialidad, Veterinario, Servicio, Cita y DetalleCita. Más detalle en [docs/requisitos.md](docs/requisitos.md) y [docs/diagramas.md](docs/diagramas.md).

![Diagrama ER](docs/diagrama-er.png)
![Arquitectura](docs/diagrama-arquitectura.png)

## Capturas

![Dashboard](docs/captura-dashboard.png)
![Dueños](docs/captura-duenos.png)
![Citas](docs/captura-citas.png)
![Agendar cita](docs/captura-agendar.png)
![Reporte del día](docs/captura-reporte.png)
![Swagger](docs/captura-swagger.png)