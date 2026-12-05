# proyecto-oop-A00124137

**Proyecto final de Programación Orientada a Objetos: Gestión de eventos**

- **Estudiante:** Jean Paul Vergez Evins
- **Matrícula:** A00124137
- **Asignatura:** Programación Orientada a Objetos
- **Tema asignado:** Gestión de eventos

## Descripción

Sistema de gestión de eventos con una base de datos PostgreSQL y una aplicación de consola en C#. Permite administrar eventos, los lugares donde se realizan y los asistentes inscritos.

## Tecnologías

- PostgreSQL (administrado con pgAdmin)
- C# con .NET 10
- Npgsql (conexión a PostgreSQL)
- Visual Studio

## Estructura del repositorio

```
proyecto-oop-A00124137/
├── gestion_eventos.sql      Script de la base de datos
├── EventosApp/              Proyecto de consola en C#
│   ├── Program.cs           Menú principal
│   ├── Conexion.cs          Conexión a PostgreSQL
│   ├── Consultas.cs         Opciones 1 a 4 (lectura)
│   └── Operaciones.cs       Opciones 5 a 7 (INSERT, UPDATE, DELETE)
├── .gitignore
└── README.md
```

## Modelo de datos

| Tabla | Descripción |
|---|---|
| `lugares` | Sitios donde se realizan los eventos (nombre, ciudad, capacidad) |
| `eventos` | Tabla principal: nombre, categoría, fecha, precio y lugar |
| `asistentes` | Personas que asisten (nombre, email único, teléfono) |
| `inscripciones` | Tabla intermedia (muchos a muchos) entre eventos y asistentes |

Relaciones:

- Un lugar puede tener muchos eventos (`eventos.id_lugar` → `lugares.id_lugar`).
- Un evento puede tener muchos asistentes y un asistente puede inscribirse a muchos eventos, mediante `inscripciones`.

Restricciones utilizadas: `PRIMARY KEY`, `FOREIGN KEY`, `NOT NULL`, `UNIQUE` y `CHECK`.

## Cómo ejecutarlo

1. Abre pgAdmin y crea la base de datos:
   ```sql
   CREATE DATABASE gestion_eventos;
   ```
2. Conéctate a `gestion_eventos` y ejecuta el archivo `gestion_eventos.sql` (crea las tablas, inserta los datos y contiene las consultas SELECT).
3. Abre la carpeta `EventosApp` en Visual Studio (requiere .NET 10).
4. Verifica la conexión en `Conexion.cs`: host `localhost`, puerto `5432`, usuario `postgres`, base de datos `gestion_eventos`. Si tu configuración es distinta, ajústala ahí.
5. La contraseña no está escrita en el código. El programa la lee de la variable de entorno `EVENTOS_DB_PASSWORD` o la pide al iniciar.
6. Ejecuta el proyecto con F5.

## Menú de la aplicación

| Opción | Función |
|---|---|
| 1 | Listar eventos |
| 2 | Buscar eventos por categoría (consulta con parámetro) |
| 3 | Eventos con su lugar (INNER JOIN) |
| 4 | Estadística: inscritos por evento (COUNT + GROUP BY) |
| 5 | Agregar evento (INSERT) |
| 6 | Actualizar evento (UPDATE) |
| 7 | Eliminar evento con confirmación (DELETE) |
| 0 | Salir |

## Buenas prácticas aplicadas

- Todas las consultas usan parámetros (`@parametro`); nunca se concatena texto en el SQL.
- Validación de entradas: campos vacíos, números y fechas inválidos y opciones fuera de rango.
- Los errores de base de datos se manejan con `try/catch` y el programa no se cierra.
- Confirmación antes de eliminar un registro.

## Enlaces

- Video explicativo: *(agregar enlace)*
