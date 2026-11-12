# GameHub – API REST en capas con DTOs y AutoMapper

Web API REST en **ASP.NET Core (.NET 10)** + **Entity Framework Core 10** + **AutoMapper** para gestionar un catálogo de videojuegos: **Estudios** (1) ⟶ **Videojuegos** (N).
La API **solo expone DTOs**; las entidades nunca salen de la capa de Negocio, por eso no hay ciclos de JSON ni `[JsonIgnore]`.

## Arquitectura (referencias en cadena)

```
GameHub.Api  ──►  GameHub.Negocio  ──►  GameHub.Datos  ──►  GameHub.Entidades
(controladores,   (servicios, reglas,   (DbContext,         (entidades y DTOs)
 Program.cs)       MappingProfile)       repositorios)
```

| Proyecto | Contenido |
|---|---|
| `GameHub.Entidades` | `Estudio`, `Videojuego` (generadas con Scaffold) y `Dtos/` (lectura, crear, actualizar) |
| `GameHub.Datos` | `GameHubContext`, `IEstudioRepository`/`EstudioRepository`, `IVideojuegoRepository`/`VideojuegoRepository` |
| `GameHub.Negocio` | `IEstudioService`/`EstudioService`, `IVideojuegoService`/`VideojuegoService`, `MappingProfile`, `ReglaNegocioException`, `RecursoNoEncontradoException` |
| `GameHub.Api` | `EstudiosController`, `VideojuegosController`, `Program.cs` (DI, OpenAPI, Swagger UI) |

El controlador usa **solo servicios (por su interfaz) y DTOs**: nunca el `DbContext` ni las entidades.

## Requisitos

- .NET 10 SDK
- SQL Server (LocalDB, Express o Developer) y SSMS / Azure Data Studio
- Visual Studio 2022 (17.14+) / Visual Studio 2026, o VS Code

## Puesta en marcha

### 1. Crear la base de datos
Ejecuta el script completo [`db/GameHubDB.sql`](db/GameHubDB.sql). Crea la base `GameHubDB`, las tablas `Estudio` y `Videojuego` y carga datos de ejemplo (6 estudios y 12 videojuegos).

### 2. Configurar la cadena de conexión (sin subirla al repositorio)
`appsettings.json` solo trae un marcador (`TU_SERVIDOR`). Tu cadena real se guarda en **User Secrets**:

```bash
dotnet user-secrets set "ConnectionStrings:GameHubDb" "Server=(localdb)\\MSSQLLocalDB;Database=GameHubDB;Trusted_Connection=True;TrustServerCertificate=True;" --project GameHub.Api
```

En Visual Studio: clic derecho en `GameHub.Api` → **Administrar secretos de usuario** y pega:

```json
{
  "ConnectionStrings": {
    "GameHubDb": "Server=(localdb)\\MSSQLLocalDB;Database=GameHubDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Ajusta `Server=` a tu instancia (por ejemplo `localhost\\SQLEXPRESS` o `localhost,1433` con `User Id`/`Password`).

### 3. Ejecutar
```bash
dotnet run --project GameHub.Api
```
Swagger UI se abre en `http://localhost:5080/swagger` (o `https://localhost:7080/swagger` con el perfil https).

## Endpoints (11)

| Método | Ruta | Descripción | Códigos |
|---|---|---|---|
| GET | `/api/estudios?nombre=&pais=` | Lista con filtros (query string) | 200 |
| GET | `/api/estudios/{id}` | Detalle | 200, 404 |
| GET | `/api/estudios/{estudioId}/videojuegos` | **Ruta anidada**: juegos de un estudio | 200, 404 |
| POST | `/api/estudios` | Crear | 201, 400, 409 |
| PUT | `/api/estudios/{id}` | Actualizar | 204, 400, 404, 409 |
| DELETE | `/api/estudios/{id}` | Eliminar | 204, 404, 409 |
| GET | `/api/videojuegos?titulo=&genero=&plataforma=&precioMax=&estudioId=` | Lista con filtros (query string) | 200 |
| GET | `/api/videojuegos/{id}` | Detalle | 200, 404 |
| POST | `/api/videojuegos` | Crear | 201, 400, 409 |
| PUT | `/api/videojuegos/{id}` | Actualizar | 204, 400, 404, 409 |
| DELETE | `/api/videojuegos/{id}` | Eliminar | 204, 404 |

## Reglas de negocio (capa de Negocio → `ReglaNegocioException` → 409)

1. **Nombre de estudio único** (al crear y al actualizar).
2. **Año de fundación coherente**: no puede ser posterior al primer videojuego ya registrado del estudio.
3. **No eliminar un estudio con videojuegos**.
4. **Lanzamiento coherente**: un videojuego no puede lanzarse antes del año de fundación de su estudio.
5. **Sin duplicados**: un estudio no puede repetir el mismo título en la misma plataforma.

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

## Notas

- Los paquetes de EF Core están fijados en la versión **10.\***: la 11 no es compatible con .NET 10.
- **AutoMapper 16** muestra una advertencia de licencia en el log; es normal en desarrollo.
- Swagger UI (Swashbuckle) lee el documento OpenAPI generado por `Microsoft.AspNetCore.OpenApi` (`/openapi/v1.json`): solo aparecen DTOs.
- Las pruebas se hacen desde Swagger UI; la guía de casos está en [`docs/Entregables.md`](docs/Entregables.md).
