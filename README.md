# Carglass Technical Assessment API

API REST de gestión de **clientes** y **productos** hecha con ASP.NET Core (.NET 6), separada por capas y con repositorios en memoria. Es la resolución de la prueba técnica de backend: CRUD de clientes con validaciones de negocio, CRUD de productos, endpoint de health check, errores homogéneos y tests unitarios y de integración.

<p align="left">
  <img src="https://img.shields.io/badge/.NET-6.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 6" />
  <img src="https://img.shields.io/badge/C%23-10-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C# 10" />
  <img src="https://img.shields.io/badge/ASP.NET%20Core-Web%20API-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt="ASP.NET Core" />
  <img src="https://img.shields.io/badge/Autofac-7.1-1B6AC6?style=for-the-badge" alt="Autofac" />
  <img src="https://img.shields.io/badge/xUnit-2.6-512BD4?style=for-the-badge" alt="xUnit" />
</p>

---

## Cómo lanzar el proyecto

### Requisitos

- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
- Un editor o IDE con soporte para C# (Visual Studio, Rider, VS Code)
- Opcional: un cliente HTTP para probar los endpoints (curl, Postman o el propio Swagger)

### Arrancar la API

Desde la raíz del repositorio:

```bash
dotnet restore
dotnet run --project Carglass.TechnicalAssessment.Backend.Api
```

Con el perfil de `launchSettings.json`, la API queda disponible en:

| Recurso | URL |
|---|---|
| Swagger UI | https://localhost:7139/swagger |
| Swagger (HTTP) | http://localhost:5118/swagger |
| OpenAPI JSON | https://localhost:7139/swagger/v1/swagger.json |
| Health check | https://localhost:7139/healthcheck |
| Health check (alias) | https://localhost:7139/healthcheck/keepalive |

> La primera vez puede pedirte confiar en el certificado de desarrollo con `dotnet dev-certs https --trust`.

### Ejecutar los tests

```bash
# Todos los tests: unitarios + integración
dotnet test

# Solo los unitarios
dotnet test Carglass.TechnicalAssessment.Backend.UnitTests

# Solo los de integración
dotnet test Carglass.TechnicalAssessment.Backend.IntegrationTests
```

Ahora mismo la suite tiene **86 tests unitarios** y **30 de integración**, todos en verde.

### Cobertura

El proyecto ya incluye `coverlet.collector`, así que basta con pedir la recogida de cobertura al lanzar los tests:

```bash
dotnet test --collect:"XPlat Code Coverage"
```

Se genera un `coverage.cobertura.xml` dentro de `TestResults/<guid>/`. Para convertirlo en un informe HTML:

```bash
dotnet tool install -g dotnet-reportgenerator-globaltool

reportgenerator \
  -reports:"TestResults/**/coverage.cobertura.xml" \
  -targetdir:"TestResults/CoverageReport" \
  -reporttypes:Html
```

Después abres `TestResults/CoverageReport/index.html`. La carpeta `TestResults/` ya está en `.gitignore`, por lo que no se sube al repositorio.

### Comandos útiles

```bash
# Compilar toda la solución
dotnet build Carglass.TechnicalAssessment.Backend.sln

# Limpiar artefactos
dotnet clean

# Lanzar los tests sin reconstruir
dotnet test --no-build
```

Los logs de la API se escriben por consola y en `Carglass.TechnicalAssessment.Backend.Api/logs/carglass-YYYYMMDD.log` (se conservan 7 días).

---

## Qué incluye

- **CRUD de clientes** en `/clients`:
  - Valida que el `Id` no sea 0, que `docType` sea `nif`, `nie` o `cif` y que el documento no pase de 12 caracteres.
  - Si el tipo es `nif`, exige el formato de 8 dígitos y una letra.
  - Valida que el email tenga formato correcto.
  - Impide repetir `Id` y `DocNum` (comparando el documento sin distinguir mayúsculas).
- **CRUD de productos** en `/products`:
  - Valida que el `Id` no sea 0 y que `productName` sea obligatorio y no supere 100 caracteres.
  - Impide repetir `Id`.
  - `soldAt` acepta `yyyy-MM-dd HH:mm:ss` y también ISO 8601; al serializar devuelve siempre `yyyy-MM-dd HH:mm:ss`.
- **Health check** en `/healthcheck` y `/healthcheck/keepalive`, para monitorización.
- **Errores uniformes** con `ProblemDetails`, un campo `code` traducible por el frontend y `traceId` para correlacionar con los logs.
- **Validación con FluentValidation** dentro de los servicios de aplicación, así que también aplica si se llama a la lógica de negocio sin pasar por HTTP.
- **Registro por convención con Autofac**: validadores, servicios de aplicación y repositorios se encuentran por sufijo (`*Validator`, `*AppService`, `*Repository`). Añadir uno nuevo no obliga a tocar los módulos.
- **Logging estructurado con Serilog** y un middleware que registra método, ruta, estado y duración de cada petición.
- **Swagger con comentarios XML** para que la documentación salga de los `///` del código.
- **Repositorios en memoria singleton y thread-safe**, con datos de ejemplo para arrancar sin configuración.
- **Operaciones asíncronas con `CancellationToken`** en repositorios, servicios y controllers.

---

## Arquitectura

```mermaid
flowchart TB
    Client["Cliente HTTP / Swagger / Postman"] --> Middleware["RequestLoggingMiddleware + ExceptionHandler"]
    Middleware --> Controllers["Controllers<br/>Clients / Products / HealthCheck"]

    subgraph BL["BL · Lógica de negocio"]
        direction TB
        Services["IClientAppService / IProductAppService<br/>ClientAppService / ProductAppService"]
        Validators["FluentValidation<br/>ClientDtoValidator / ProductDtoValidator"]
        Contracts["ICrudRepository&lt;T&gt;<br/>ICrudAppService&lt;TDto&gt;"]
    end

    Controllers --> Services
    Services --> Validators
    Services --> Contracts

    subgraph DL["DL · Acceso a datos"]
        direction TB
        Repos["InMemoryClientRepository<br/>InMemoryProductRepository<br/>Dictionary + lock"]
    end

    Contracts -. implementa .-> Repos

    subgraph Dtos["Dtos"]
        DTO["ClientDto / ProductDto<br/>DocType / SoldAtJsonConverter<br/>ErrorCodes"]
    end

    subgraph Entities["Entities"]
        ENT["Client / Product"]
    end

    Controllers --> DTO
    Services --> DTO
    Services --> ENT
    Services --> Mapper["AutoMapper Profiles"]
    Repos --> ENT

    API["API Host"] --> BL
    API --> DL
    API --> Dtos
```

### Capas del proyecto

| Proyecto | Responsabilidad |
|---|---|
| `...Backend.Api` | Host, controllers, middleware de logging, manejo global de excepciones, Swagger y configuración de DI/Serilog |
| `...Backend.BL` | Interfaces CRUD, servicios de aplicación, `AppException`, perfiles de AutoMapper y módulo de Autofac |
| `...Backend.DL` | Repositorios en memoria y su módulo de Autofac |
| `...Backend.Dtos` | DTOs, validadores FluentValidation, enum `DocType`, converter de `SoldAt`, `ErrorCodes` y módulo de Autofac |
| `...Backend.Entities` | Entidades `Client` y `Product` |
| `...Backend.UnitTests` | Tests de validadores, converter, repositorios, servicios, módulos, middleware y `ProblemDetails` |
| `...Backend.IntegrationTests` | Tests de la API con `WebApplicationFactory<Program>` |

### Esquema del repositorio

```text
Carglass/
├── Carglass.TechnicalAssessment.Backend.sln
├── MEJORAS.md
├── Carglass.TechnicalAssessment.Backend.Api/
│   ├── Controllers/
│   │   ├── ClientsController.cs
│   │   ├── ProductsController.cs
│   │   └── HealthCheckController.cs
│   ├── Errors/ExceptionProblemDetails.cs
│   ├── Extensions/
│   │   ├── ApiBehaviorExtensions.cs
│   │   ├── ExceptionHandlingExtensions.cs
│   │   ├── HttpContextExtensions.cs
│   │   └── SerilogExtensions.cs
│   ├── Middleware/RequestLoggingMiddleware.cs
│   ├── Program.cs
│   ├── appsettings.json
│   └── Properties/launchSettings.json
├── Carglass.TechnicalAssessment.Backend.BL/
│   ├── Clients/ClientAppService.cs, IClientAppService.cs, Profiles/ClientProfile.cs
│   ├── Products/ProductAppService.cs, IProductAppService.cs, Profiles/ProductProfile.cs
│   ├── Repositories/ICrudRepository.cs
│   ├── _Base/  # ICrudAppService, AppException, ErrorCategory, ValidationResultExtensions
│   └── Module.cs
├── Carglass.TechnicalAssessment.Backend.DL/
│   ├── Repositories/InMemory/Clients/InMemoryClientRepository.cs
│   ├── Repositories/InMemory/Products/InMemoryProductRepository.cs
│   └── Module.cs
├── Carglass.TechnicalAssessment.Backend.Dtos/
│   ├── Clients/ClientDto.cs, ClientDtoValidator.cs, DocType.cs
│   ├── Products/ProductDto.cs, ProductDtoValidator.cs, SoldAtJsonConverter.cs
│   ├── ErrorCodes.cs
│   └── Module.cs
├── Carglass.TechnicalAssessment.Backend.Entities/
│   ├── Clients/Client.cs
│   └── Products/Product.cs
├── Carglass.TechnicalAssessment.Backend.UnitTests/
└── Carglass.TechnicalAssessment.Backend.IntegrationTests/
```

### Flujo de una petición

```mermaid
sequenceDiagram
    autonumber
    participant C as Cliente
    participant L as RequestLoggingMiddleware
    participant E as ExceptionHandler
    participant Ctrl as Controller
    participant S as AppService
    participant V as Validator
    participant R as Repositorio en memoria

    C->>L: POST /clients
    L->>E: next()
    E->>Ctrl: Enruta la petición
    Ctrl->>S: CreateAsync(dto, ct)
    S->>R: GetByIdAsync(id)
    alt Id duplicado
        S-->>E: AppException(Conflict)
        E-->>C: 409 ProblemDetails + code
    else Id libre
        S->>V: ValidateAsync(dto)
        alt DTO inválido
            V-->>S: Errores
            S-->>E: AppException(Validation)
            E-->>C: 400 ProblemDetails + errors + code
        else DTO válido
            S->>R: GetAllAsync() para comprobar DocNum
            S->>R: CreateAsync(entity)
            R-->>S: OK
            S-->>Ctrl: OK
            Ctrl-->>C: 201 Created
        end
    end
    L->>L: Log HTTP POST /clients 201 en X ms
```

---

## Endpoints

La API no tiene prefijo `/api`: las rutas cuelgan directamente de la raíz.

### Clientes

| Método | Ruta | Body | Respuestas |
|---|---|---|---|
| `GET` | `/clients` | — | `200` listado |
| `GET` | `/clients/{id}` | — | `200`, `404` |
| `POST` | `/clients` | `ClientDto` | `201`, `400`, `409` |
| `PUT` | `/clients` | `ClientDto` | `200`, `400`, `404`, `409` |
| `DELETE` | `/clients` | `ClientDto` (solo se usa `id`) | `204`, `404` |

`ClientDto`:

```json
{
  "id": 2,
  "docType": "nif",
  "docNum": "12345678A",
  "email": "ada@example.com",
  "givenName": "Ada",
  "familyName1": "Lovelace",
  "phone": "600111222"
}
```

### Productos

| Método | Ruta | Body | Respuestas |
|---|---|---|---|
| `GET` | `/products` | — | `200` listado |
| `GET` | `/products/{id}` | — | `200`, `404` |
| `POST` | `/products` | `ProductDto` | `201`, `400`, `409` |
| `PUT` | `/products` | `ProductDto` | `200`, `400`, `404` |
| `DELETE` | `/products` | `ProductDto` (solo se usa `id`) | `204`, `404` |

`ProductDto`:

```json
{
  "id": 2222222,
  "productName": "Parabrisas delantero",
  "productType": 25,
  "numTerminal": 933933933,
  "soldAt": "2024-05-01 10:30:00"
}
```

### Health check

| Método | Ruta | Respuesta |
|---|---|---|
| `GET` | `/healthcheck` | `200 OK` |
| `GET` | `/healthcheck/keepalive` | `200 OK` |

---

## Ejemplos con curl

Crear un cliente:

```bash
curl -X POST https://localhost:7139/clients \
  -H "Content-Type: application/json" \
  -d '{
    "id": 2,
    "docType": "nif",
    "docNum": "12345678A",
    "email": "ada@example.com",
    "givenName": "Ada",
    "familyName1": "Lovelace",
    "phone": "600111222"
  }'
```

Consultar y actualizar:

```bash
curl https://localhost:7139/clients/2

curl -X PUT https://localhost:7139/clients \
  -H "Content-Type: application/json" \
  -d '{
    "id": 2,
    "docType": "nif",
    "docNum": "12345678A",
    "email": "ada@lovelace.dev",
    "givenName": "Ada",
    "familyName1": "Lovelace",
    "phone": "600111333"
  }'
```

Eliminar (el `DELETE` recibe el DTO en el body, como venía en el esqueleto):

```bash
curl -X DELETE https://localhost:7139/clients \
  -H "Content-Type: application/json" \
  -d '{ "id": 2 }'
```

Crear un producto:

```bash
curl -X POST https://localhost:7139/products \
  -H "Content-Type: application/json" \
  -d '{
    "id": 2222222,
    "productName": "Parabrisas delantero",
    "productType": 25,
    "numTerminal": 933933933,
    "soldAt": "2024-05-01 10:30:00"
  }'
```

Comprobar que la API sigue viva:

```bash
curl https://localhost:7139/healthcheck/keepalive
```

---

## Errores

Todos los errores controlados salen con `Content-Type: application/problem+json` y la misma forma:

```json
{
  "type": "https://httpstatuses.io/409",
  "title": "Conflicto",
  "status": 409,
  "detail": "Ya existe un cliente con este Id",
  "traceId": "00-...",
  "code": "ERRORS.CLIENT.ALREADY_EXISTS"
}
```

En errores de validación se añade `errors`, con el campo en camelCase y los códigos de error:

```json
{
  "type": "https://httpstatuses.io/400",
  "title": "Error de validación",
  "status": 400,
  "detail": "El cliente especificado no cumple los requisitos de validación. Errores: ...",
  "traceId": "00-...",
  "code": "ERRORS.VALIDATION_ERROR",
  "errors": {
    "docNum": ["ERRORS.CLIENT.DOC_NUM_INVALID_NIF"],
    "email": ["ERRORS.CLIENT.EMAIL_INVALID"]
  }
}
```

- `code` y los códigos de `errors` son claves tipo `ngx-translate` (`ERRORS.CLIENT.NOT_FOUND`, `ERRORS.PRODUCT.NAME_REQUIRED`, etc.), centralizadas en `ErrorCodes`. La API no traduce nada; el frontend decide el idioma.
- Los `400` que genera ASP.NET Core antes de entrar al controller (JSON mal formado, enum inválido, etc.) pasan por `ApiBehaviorExtensions` y salen con este mismo formato.
- Los errores no esperados devuelven `500` con `code: "ERRORS.INTERNAL_ERROR"`. En `Development` se añade la excepción completa para depurar; en otros entornos no se filtra.
- `traceId` coincide con el que aparece en los logs de Serilog, así que es fácil seguir una petición concreta.

---

## Datos de ejemplo

Los repositorios son singleton y guardan los datos en un `Dictionary<int, T>` protegido con `lock`, así que el estado se mantiene entre peticiones mientras la API está levantada y se pierde al reiniciarla.

| Entidad | Id | Datos |
|---|---|---|
| Cliente | `1` | Enriqueta Romani, NIF `11223344E`, `eromani@sample.com` |
| Producto | `1111111` | Cristal ventanilla delantera, tipo `25`, terminal `933933933`, vendido el `2019-01-09 14:26:17` |

---

## Decisiones técnicas

- **Capas como en el esqueleto original.** Se mantienen `Api`, `BL`, `DL`, `Dtos` y `Entities`; no se han añadido piezas que la prueba no pidiera.
- **Servicios contra interfaces.** `ClientAppService` y `ProductAppService` dependen de `ICrudRepository<T>`, no de la clase concreta del repositorio, y se registran por convención en `BL/Module.cs`.
- **Validadores por convención.** `Dtos/Module.cs` registra cualquier `*Validator` como `IValidator<T>`. `ProductDtoValidator` se añadió sin tocar el módulo.
- **Validación en el servicio, no solo en el controller.** Así las reglas se aplican igual si mañana se llama a la lógica desde otro sitio que no sea HTTP.
- **`DocType` como enum en minúsculas.** El valor 0 queda fuera para que un `docType` sin informar sea inválido, y en JSON se ve `"nif"`, `"nie"` o `"cif"`, igual que en el contrato.
- **`SoldAtJsonConverter`.** El enunciado pedía `yyyy-MM-dd HH:mm:ss`; el converter lo acepta tanto al leer como al escribir y además admite ISO 8601 en la entrada.
- **Repositorios con `Dictionary` y `lock`.** `Dictionary` localiza por Id sin depender de `Equals`/`GetHashCode` de las entidades, y el `lock` evita condiciones de carrera porque los repositorios son singleton.
- **Todo asíncrono con `CancellationToken`.** Aunque ahora mismo la implementación sea en memoria, las firmas ya están preparadas para cambiar a base de datos o a una API externa sin romper controllers ni servicios.
- **AutoMapper solo para DTO ↔ entidad.** Los perfiles son pequeños y explícitos.
- **Swagger con XML.** `GenerateDocumentationFile` está activado en API y Dtos para que Swagger muestre las descripciones de endpoints y DTOs.

En [`MEJORAS.md`](MEJORAS.md) hay una lista honesta de lo que se podría mejorar en una siguiente vuelta: pasar los DTOs a `record`, validación de duplicados atómica con restricciones `UNIQUE`, endpoints REST con id en la ruta, paginación, CORS, autenticación, actualización de framework y dependencias, tests de concurrencia, etc.

---

## Tests

```text
Carglass.TechnicalAssessment.Backend.UnitTests/
├── Clients/ClientAppServiceTests.cs
├── Products/ProductAppServiceTests.cs
├── Validators/ClientDtoValidatorTests.cs
├── Validators/ProductDtoValidatorTests.cs
├── Validators/SoldAtJsonConverterTests.cs
├── Repositories/InMemoryClientRepositoryTests.cs
├── Repositories/InMemoryProductRepositoryTests.cs
├── Modules/DlModuleTests.cs, DtosModuleTests.cs
├── Errors/ExceptionProblemDetailsTests.cs
└── Middleware/RequestLoggingMiddlewareTests.cs

Carglass.TechnicalAssessment.Backend.IntegrationTests/
├── ClientsApiTests.cs
├── ProductsApiTests.cs
├── HealthCheckTests.cs
├── GlobalExceptionHandlingTests.cs
└── Controllers/TestExceptionsController.cs
```

- Los tests unitarios cubren casos felices y errores de validación, duplicados, formatos de `soldAt`, repositorios, registro de módulos, middleware y construcción de `ProblemDetails`.
- Los de integración levantan la API real con `WebApplicationFactory<Program>` y comprueban rutas, códigos de estado, cabeceras y cuerpo de los errores. `Program` es `partial` precisamente para que el factory pueda usarlo.
- `TestExceptionsController` solo existe en el proyecto de integración y sirve para lanzar excepciones controladas desde una ruta de test.
