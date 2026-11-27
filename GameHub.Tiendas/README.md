# GameHub.Tiendas - Microservicio 2

Servicio pequeño (.NET 10) que informa las **tiendas donde se venden videojuegos**, tema
relacionado con el catálogo GameHub. Datos en memoria, sin base de datos y sin compartir
clases con GameHub.Api.

## Estructura
| Archivo | Función |
|---|---|
| `Modelos/Tienda.cs` | Registro: Id, Nombre, Ciudad, Direccion, Horario, Plataformas |
| `Datos/TiendaRepositorio.cs` | 4 tiendas en memoria |
| `Controllers/TiendasController.cs` | Endpoints GET |
| `Program.cs` | Validación JWT y política que exige autenticación en todo |

## Endpoints
| Método | Ruta directa | Por el gateway | Respuestas |
|---|---|---|---|
| GET | /api/tiendas | /gateway/tiendas | 200, 401 |
| GET | /api/tiendas/{id} | /gateway/tiendas/{id} | 200, 401, 404 |

## Seguridad
No emite tokens: solo valida los que emite el login de GameHub.Api, usando la misma clave,
emisor y audiencia. Además de `[Authorize]`, una `FallbackPolicy` exige usuario autenticado
en todos los endpoints. Cualquier rol (Catalogador o Curador) puede consultar.

## Ejecutar
```
dotnet user-secrets set "Jwt:Clave" "LA-MISMA-CLAVE-DE-TU-API" --project GameHub.Tiendas
dotnet run --project GameHub.Tiendas
```
Antes, completa `Jwt:Emisor` y `Jwt:Audiencia` en `appsettings.json`.
Puerto fijo: **http://localhost:5090**. Los datos vuelven a su estado inicial al reiniciar.
