PROYECTO UNIDAD III PROGRAMACION ORIENTADA A OBJETOS 

Emilio Lopez
Hector Garcia
Dulce Molina

---

# API de Donación de Comida

API REST en C# con ASP.NET Core para registrar donantes y las donaciones de alimentos que hacen.

## Arquitectura
| Carpeta | Contenido |
|---|---|
| `Controllers` | Reciben las peticiones HTTP y llaman al servicio (`DonorsController`) |
| `Services` | Lógica de negocio, con interfaz (`IDonorService`, `IDonationService`) inyectada por Dependency Injection |
| `Dtos` | Objetos de entrada y salida de la API |
| `Entities` | Modelos de la base de datos (`DonorEntity`, `DonationEntity`) |
| `Mappers` | Convierten Entity ⇄ Dto |
| `DataBase` | `DonacionesDbContext` (Entity Framework Core + SQLite) |
| `Validations` | `DNIAttribute`: valida DNI de 13 dígitos |
| `Codes` | Constantes de códigos HTTP y mensajes de respuesta |

## Modelo de datos
Dos tablas con relación 1:N: un **Donor** tiene muchas **Donations** (`donations.donor_id → donors.id`).

## Endpoints (`/api/donors`)
| Método | Ruta | Descripción |
|---|---|---|
| GET | `/AllDonors?searchTerm=&page=1&pageSize=10` | Lista paginada de donantes con búsqueda por nombre, tipo o DNI |
| GET | `/AllDonations?searchTerm=&page=1&pageSize=10` | Lista paginada de donaciones con búsqueda por comida, descripción o nombre del donante |
| GET | `/{id}/GetId` | Un donante con todas sus donaciones |
| GET | `/{id}/GetDonation` | Una donación con los datos de su donante |
| POST | `/PostDonor` | Crea un donante |
| POST | `/{donorId}/PostDonation` | Registra una donación de ese donante |
| PUT | `/{id}/UpdateDonor` | Edita un donante |
| PUT | `/{id}/UpdateDonation` | Edita una donación |
| DELETE | `/{id}/DeleteDonor` | Elimina un donante (409 si tiene donaciones) |
| DELETE | `/{id}/DeleteDonation` | Elimina una donación |

Cuando algo falla (no existe el registro, DNI repetido, etc.) el service devuelve un `ResponseDto` con `status: false`, un mensaje y su código HTTP (400, 404 o 409).

## Reglas de negocio
- DNI de donante repetido al crear o editar → 409.
- No se puede eliminar un donante que tiene donaciones → 409.
- La cantidad de una donación debe ser mayor a 0 → 400.
- No se aceptan alimentos ya vencidos → 400.
- El vencimiento no puede ser anterior a la fecha de la donación → 400.

## Cómo ejecutarla
1. En `Donaciones_Alimentos`: `dotnet ef database update` (la migración `InitialCreate` ya está en el repo).
2. `dotnet run --launch-profile http`. Documentación interactiva (Scalar/OpenAPI) en `http://localhost:5043/scalar/v1`.
3. Pruebas: abre la carpeta `bruno/API_Donaciones` en Bruno, elige el entorno `Local` y ejecuta la colección en orden.
