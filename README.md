# GameHub – API REST en capas con DTOs, AutoMapper y JWT

Web API REST en **ASP.NET Core (.NET 10)** + **Entity Framework Core 10** + **AutoMapper** para gestionar un catálogo de videojuegos: **Estudios** (1) ⟶ **Videojuegos** (N).
La API **solo expone DTOs**; las entidades nunca salen de la capa de Negocio, por eso no hay ciclos de JSON ni `[JsonIgnore]`.

Desde la semana 14, la API está protegida con **autenticación JWT** y **roles propios del negocio** (Catalogador y Curador).

## Arquitectura (referencias en cadena)

```
GameHub.Api  ──►  GameHub.Negocio  ──►  GameHub.Datos  ──►  GameHub.Entidades
(controladores,   (servicios, reglas,   (DbContext,         (entidades y DTOs)
 Program.cs)       MappingProfile,       repositorios)
                   autenticación)
```

| Proyecto            | Contenido                                                                                                                                                                                              |
| ------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `GameHub.Entidades` | `Estudio`, `Videojuego` (generadas con Scaffold), `Usuario`, `Roles` y `Dtos/` (lectura, crear, actualizar y `AuthDtos`: login, registro, token y perfil)                                              |
| `GameHub.Datos`     | `GameHubContext`, `IEstudioRepository`/`EstudioRepository`, `IVideojuegoRepository`/`VideojuegoRepository`, `IUsuarioRepositorio`/`UsuarioRepositorio`                                                 |
| `GameHub.Negocio`   | `IEstudioService`/`EstudioService`, `IVideojuegoService`/`VideojuegoService`, `IAuthServicio`/`AuthServicio`, `JwtOpciones`, `MappingProfile`, `ReglaNegocioException`, `RecursoNoEncontradoException` |
| `GameHub.Api`       | `EstudiosController`, `VideojuegosController`, `AuthController`, `BearerTransformer`, `Program.cs` (DI, JWT, OpenAPI, Swagger UI)                                                                      |

El controlador usa **solo servicios (por su interfaz) y DTOs**: nunca el `DbContext` ni las entidades.

## Requisitos

- .NET 10 SDK
- SQL Server (LocalDB, Express o Developer) y SSMS / Azure Data Studio
- Visual Studio 2022 (17.14+) / Visual Studio 2026, o VS Code

## Puesta en marcha

### 1. Crear la base de datos

Ejecuta el script completo [`db/GameHubDB.sql`](db/GameHubDB.sql). Crea la base `GameHubDB`, las tablas `Estudio`, `Videojuego` y `Usuarios`, y carga datos de ejemplo (6 estudios, 12 videojuegos y 2 usuarios de prueba).

### 2. Configurar los secretos (sin subirlos al repositorio)

`appsettings.json` solo trae marcadores: la cadena de conexión dice `TU_SERVIDOR` y `Jwt:Clave` está vacía. Los valores reales se guardan en **User Secrets**:

```bash
dotnet user-secrets init --project GameHub.Api

dotnet user-secrets set "ConnectionStrings:GameHubDb" "Server=(localdb)\\MSSQLLocalDB;Database=GameHubDB;Trusted_Connection=True;TrustServerCertificate=True;" --project GameHub.Api

dotnet user-secrets set "Jwt:Clave" "una-clave-secreta-de-minimo-32-caracteres-!" --project GameHub.Api
```

La clave JWT debe tener **al menos 32 caracteres**; si no, la API no arranca.

En Visual Studio: clic derecho en `GameHub.Api` → **Administrar secretos de usuario** y pega:

```json
{
  "ConnectionStrings": {
    "GameHubDb": "Server=(localdb)\\MSSQLLocalDB;Database=GameHubDB;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Clave": "una-clave-secreta-de-minimo-32-caracteres-!"
  }
}
```

Ajusta `Server=` a tu instancia (por ejemplo `localhost\\SQLEXPRESS` o `localhost,1433` con `User Id`/`Password`).

### 3. Ejecutar

```bash
dotnet run --project GameHub.Api
```

Swagger UI se abre en `http://localhost:5080/swagger` (o `https://localhost:7080/swagger` con el perfil https).

## Autenticación y roles (JWT)

### Roles

| Rol             | Qué puede hacer                                                 |
| --------------- | --------------------------------------------------------------- |
| **Catalogador** | Registra y edita estudios y videojuegos (POST y PUT)            |
| **Curador**     | Todo lo del Catalogador y además **elimina** registros (DELETE) |

El rol lo decide siempre el servidor: todo usuario que se registra por `POST /api/auth/registro` queda como **Catalogador**. Para ser Curador, el rol se cambia directamente en la base de datos.

### Usuarios de prueba (incluidos en el script SQL)

| Correo                    | Rol         | Clave        |
| ------------------------- | ----------- | ------------ |
| `catalogador@gamehub.com` | Catalogador | `Clave12345` |
| `curador@gamehub.com`     | Curador     | `Clave12345` |

Las claves se guardan como **hash BCrypt**, nunca en texto plano.

### Token

- El login devuelve un JWT firmado (HS256) con los claims `sub` (Id), `email`, `role` y `jti`.
- Se valida emisor, audiencia, vencimiento y firma.
- El emisor, la audiencia y los minutos de vida (60 por defecto) están en la sección `Jwt` de `appsettings.json`; la clave va en User Secrets.
- Un login con correo inexistente o clave incorrecta responde **401** igual, para no revelar qué correos están registrados.

### Usar el token en Swagger

1. Haz `POST /api/auth/login` y copia el valor de `token`.
2. Pulsa el botón **Authorize**, pega el token (sin escribir "Bearer") y confirma.

## Matriz de permisos

| Endpoint                                    | Sin token | Rol Catalogador | Rol Curador |
| ------------------------------------------- | --------- | --------------- | ----------- |
| POST /api/auth/registro                     | Sí        | Sí              | Sí          |
| POST /api/auth/login                        | Sí        | Sí              | Sí          |
| GET /api/auth/perfil                        | No (401)  | Sí              | Sí          |
| GET /api/estudios, /api/estudios/{id}       | Sí        | Sí              | Sí          |
| GET /api/estudios/{estudioId}/videojuegos   | Sí        | Sí              | Sí          |
| POST /api/estudios                          | No (401)  | Sí              | Sí          |
| PUT /api/estudios/{id}                      | No (401)  | Sí              | Sí          |
| DELETE /api/estudios/{id}                   | No (401)  | No (403)        | Sí          |
| GET /api/videojuegos, /api/videojuegos/{id} | Sí        | Sí              | Sí          |
| POST /api/videojuegos                       | No (401)  | Sí              | Sí          |
| PUT /api/videojuegos/{id}                   | No (401)  | Sí              | Sí          |
| DELETE /api/videojuegos/{id}                | No (401)  | No (403)        | Sí          |

## Endpoints (14)

| Método | Ruta                                                                 | Descripción                                  | Códigos                 |
| ------ | -------------------------------------------------------------------- | -------------------------------------------- | ----------------------- |
| POST   | `/api/auth/registro`                                                 | Registrar usuario (rol Catalogador)          | 201, 400, 409           |
| POST   | `/api/auth/login`                                                    | Iniciar sesión y obtener el token            | 200, 400, 401           |
| GET    | `/api/auth/perfil`                                                   | Correo y rol tomados de los claims del token | 200, 401                |
| GET    | `/api/estudios?nombre=&pais=`                                        | Lista con filtros (query string)             | 200                     |
| GET    | `/api/estudios/{id}`                                                 | Detalle                                      | 200, 404                |
| GET    | `/api/estudios/{estudioId}/videojuegos`                              | **Ruta anidada**: juegos de un estudio       | 200, 404                |
| POST   | `/api/estudios`                                                      | Crear                                        | 201, 400, 401, 409      |
| PUT    | `/api/estudios/{id}`                                                 | Actualizar                                   | 204, 400, 401, 404, 409 |
| DELETE | `/api/estudios/{id}`                                                 | Eliminar (solo Curador)                      | 204, 401, 403, 404, 409 |
| GET    | `/api/videojuegos?titulo=&genero=&plataforma=&precioMax=&estudioId=` | Lista con filtros (query string)             | 200                     |
| GET    | `/api/videojuegos/{id}`                                              | Detalle                                      | 200, 404                |
| POST   | `/api/videojuegos`                                                   | Crear                                        | 201, 400, 401, 409      |
| PUT    | `/api/videojuegos/{id}`                                              | Actualizar                                   | 204, 400, 401, 404, 409 |
| DELETE | `/api/videojuegos/{id}`                                              | Eliminar (solo Curador)                      | 204, 401, 403, 404      |

## Reglas de negocio (capa de Negocio → `ReglaNegocioException` → 409)

1. **Nombre de estudio único** (al crear y al actualizar).
2. **Año de fundación coherente**: no puede ser posterior al primer videojuego ya registrado del estudio.
3. **No eliminar un estudio con videojuegos**.
4. **Lanzamiento coherente**: un videojuego no puede lanzarse antes del año de fundación de su estudio.
5. **Sin duplicados**: un estudio no puede repetir el mismo título en la misma plataforma.
6. **Correo de usuario único**: no se puede registrar dos veces el mismo correo.

Además, un `EstudioId` inexistente al crear un videojuego devuelve **400** (`ValidationProblem`).

## Cómo se generó el modelo (Scaffold, base de datos primero)

El modelo ya viene generado y movido a `GameHub.Entidades`. Si quieres repetirlo (desde la carpeta de la solución):

```bash
dotnet tool install --global dotnet-ef   # una sola vez

dotnet ef dbcontext scaffold "<cadena de conexión>" \
  Microsoft.EntityFrameworkCore.SqlServer \
  --project GameHub.Datos --startup-project GameHub.Api \
  --output-dir Models --context GameHubContext --no-onconfiguring --force
```

Después se mueven `Estudio.cs` y `Videojuego.cs` de `GameHub.Datos/Models` a `GameHub.Entidades` y se ajusta su namespace a `GameHub.Entidades`.
En la Consola del Administrador de paquetes (Visual Studio): `-Project GameHub.Datos -StartupProject GameHub.Api -OutputDir Models -Context GameHubContext -NoOnConfiguring -Force`.

**Ojo:** `Usuario` se agregó a mano (entidad y mapeo en `GameHubContext`). Si vuelves a ejecutar Scaffold con `--force`, se sobrescribe el `DbContext` y hay que volver a agregar el `DbSet<Usuario>` y su configuración.
