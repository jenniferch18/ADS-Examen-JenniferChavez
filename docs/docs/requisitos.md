# Huellitas de amor – Requisitos y casos de uso

**Autora:** Jennifer Chávez
**Sistema:** Gestión de una clínica veterinaria

## 1. Alcance

Sistema web para registrar dueños, mascotas, veterinarios y servicios, y agendar citas con sus servicios (maestro-detalle). Incluye búsqueda, filtros y un reporte de citas del día.

## 2. Requisitos funcionales

| Código | Requisito |
|---|---|
| RF-01 | Registrar, listar, ver, editar y eliminar dueños. |
| RF-02 | Registrar, listar, ver, editar y eliminar mascotas asociadas a un dueño. |
| RF-03 | Registrar, listar, ver, editar y eliminar veterinarios asociados a una especialidad. |
| RF-04 | Registrar, listar, ver, editar y eliminar servicios con precio y duración. |
| RF-05 | Agendar una cita con una mascota, un veterinario y uno o varios servicios. |
| RF-06 | Calcular automáticamente el total de la cita a partir de sus servicios. |
| RF-07 | Impedir dos citas del mismo veterinario en horarios que se traslapan. |
| RF-08 | Buscar dueños, mascotas, veterinarios y servicios por texto. |
| RF-09 | Filtrar citas por fecha, veterinario y estado. |
| RF-10 | Mostrar el reporte de citas del día (mascota, dueño, veterinario, servicios y total). |
| RF-11 | Mostrar un dashboard con resumen general de la clínica. |
| RF-12 | Pedir confirmación antes de eliminar cualquier registro. |

## 3. Requisitos no funcionales

| Código | Requisito |
|---|---|
| RNF-01 | API REST con ASP.NET Core, arquitectura en capas (API, Lógica, Datos). |
| RNF-02 | Base de datos SQL Server creada desde migraciones de Entity Framework Core. |
| RNF-03 | Validación de datos en el frontend y en la API. |
| RNF-04 | Mensajes claros de éxito y error para el usuario. |
| RNF-05 | Interfaz ordenada y legible, con menú de navegación. |
| RNF-06 | La URL de la API se configura en un solo archivo del frontend. |
| RNF-07 | Las entidades nunca se devuelven directamente: la API usa DTOs. |

## 4. Casos de uso principales

| Caso de uso | Actor | Descripción |
|---|---|---|
| CU-01 Gestionar dueños | Recepcionista | Crea, consulta, edita y elimina dueños. No se elimina un dueño con mascotas. |
| CU-02 Gestionar mascotas | Recepcionista | Registra mascotas con su dueño, especie, raza, nacimiento y peso. |
| CU-03 Gestionar veterinarios | Administrador | Mantiene el personal médico y su especialidad. |
| CU-04 Gestionar servicios | Administrador | Mantiene el catálogo de servicios y precios. |
| CU-05 Agendar cita | Recepcionista | Elige mascota, veterinario, fecha y servicios; el sistema calcula el total y valida el horario. |
| CU-06 Consultar citas | Recepcionista | Filtra la agenda por fecha, veterinario y estado. |
| CU-07 Ver reporte del día | Recepcionista | Consulta las citas de una fecha con sus ingresos. |

## 5. Reglas de negocio

- No se elimina un dueño que tiene mascotas.
- No se elimina una mascota ni un veterinario que tienen citas.
- No se elimina un servicio usado en citas.
- No se elimina una cita completada.
- La fecha de una cita nueva no puede estar en el pasado.
- La fecha de nacimiento de una mascota no puede ser futura.
- El estado de una cita es Programada, Completada o Cancelada.