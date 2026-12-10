# Huellitas de amor – Diagramas

## 1. Diagrama entidad-relación

```mermaid
erDiagram
    DUENO ||--o{ MASCOTA : tiene
    ESPECIALIDAD ||--o{ VETERINARIO : clasifica
    MASCOTA ||--o{ CITA : recibe
    VETERINARIO ||--o{ CITA : atiende
    CITA ||--|{ DETALLE_CITA : contiene
    SERVICIO ||--o{ DETALLE_CITA : se_incluye_en

    DUENO {
        int Id PK
        string Nombre
        string Apellido
        string Telefono
        string Correo
        string Direccion
    }
    MASCOTA {
        int Id PK
        string Nombre
        string Especie
        string Raza
        date FechaNacimiento
        decimal Peso
        int DuenoId FK
    }
    ESPECIALIDAD {
        int Id PK
        string Nombre
        string Descripcion
    }
    VETERINARIO {
        int Id PK
        string Nombre
        string Apellido
        string Telefono
        string Correo
        int EspecialidadId FK
    }
    SERVICIO {
        int Id PK
        string Nombre
        string Descripcion
        decimal Precio
        int DuracionMinutos
    }
    CITA {
        int Id PK
        datetime FechaHora
        string Estado
        string Observaciones
        decimal Total
        int MascotaId FK
        int VeterinarioId FK
    }
    DETALLE_CITA {
        int Id PK
        int CitaId FK
        int ServicioId FK
        int Cantidad
        decimal PrecioUnitario
        decimal Subtotal
    }
```

**Relaciones 1:N:** Dueño–Mascota, Especialidad–Veterinario, Mascota–Cita, Veterinario–Cita, Servicio–DetalleCita.
**Maestro-detalle:** Cita (maestro) – DetalleCita (detalle).

## 2. Diagrama de arquitectura

```mermaid
flowchart LR
    A[Angular<br/>frontend] -->|HTTP / JSON| B[Huellitas_Backend<br/>API REST - Controllers<br/>Middleware, Swagger, CORS]
    B --> C[Huellitas_Backend.Logica<br/>Services, DTOs, Excepciones]
    C --> D[Huellitas_Backend.Datos<br/>Models, Mappings, AppDbContext, Migrations]
    D --> E[(SQL Server<br/>HuellitasDeAmorDB)]
```

**Referencias entre proyectos:** API → Lógica y Datos; Lógica → Datos; Datos no referencia a ninguno.