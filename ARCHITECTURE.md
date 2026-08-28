# Arquitectura de Precotex.Laboratorio

Este documento complementa `AGENTS.md`. Debe leerse antes de agregar carpetas, clases, proyectos o dependencias a la solución.

## Objetivo

La solución es la base del módulo de Laboratorio y Tintorería de Precotex. Debe crecer por submódulos sin incorporar reglas de negocio, patrones o tecnologías antes de que exista una necesidad real.

## Proyectos y referencias

```text
Precotex.Laboratorio.API             -> Application, Infrastructure
Precotex.Laboratorio.Application     -> Domain
Precotex.Laboratorio.Infrastructure  -> Application, Domain
Precotex.Laboratorio.Domain          -> ninguna capa
```

La referencia `API -> Infrastructure` se permite exclusivamente porque API es el Composition Root: registra las implementaciones técnicas en el contenedor de Dependency Injection. La lógica de Application y Domain nunca depende de Infrastructure.

## Responsabilidades

### Domain

- Contiene entidades y reglas puras de negocio cuando estén definidas.
- Contiene los contratos específicos de repositorios en `Interfaces/Repositories`.
- No conoce Dapper, SQL Server, ASP.NET Core, configuración ni clases HTTP.
- No crear entidades, value objects, enums, excepciones ni contratos de negocio de forma anticipada.

### Application

- Contiene interfaces de servicios y sus implementaciones.
- Coordina casos de uso usando contratos definidos en Domain.
- Define los envelopes genéricos de salida `Result<T>` y `PagedResult<T>`.
- No conoce `SqlConnection`, Dapper, cadenas de conexión ni detalles de servidores SQL Server.
- No usar CQRS, MediatR ni un servicio gigante.

Al existir un submódulo real, organizarlo por funcionalidad. Ejemplo futuro:

```text
Application/Colorantes/
  Interfaces/IColoranteService.cs
  Services/ColoranteService.cs
  Responses/ColoranteResponse.cs

Domain/Colorantes/
  Entities/Colorante.cs
  Interfaces/Repositories/IColoranteRepository.cs

Infrastructure/Persistence/Colorantes/
  ColoranteRepository.cs

API/Controllers/
  ColorantesController.cs
```

No crear estas carpetas ni esos archivos hasta que el caso de uso esté definido.

### Infrastructure

- Implementa los contratos de repositorio definidos en Domain.
- Contiene Dapper, SQL Server, stored procedures, Connection Factory y futuros adaptadores de APIs externas.
- No crear `GenericRepository<T>` ni `UnitOfWork` genérico.
- Las consultas deben ser asíncronas, parametrizadas y recibir `CancellationToken` cuando corresponda.

### API

- Usa Controllers delgados.
- Recibe solicitudes HTTP, invoca servicios de Application y devuelve respuestas HTTP.
- Mantiene el Composition Root mediante extensiones en `Extensions` invocadas desde `Program.cs`.
- Centraliza errores mediante `ProblemDetails`; no mezcla excepciones técnicas dentro de las respuestas exitosas.
- No accede directamente a Dapper, SQL Server ni repositorios concretos desde controllers.

## Respuestas estándar

Application expone dos tipos genéricos de salida:

- `Result<T>` para CRUD, detalle y listas no paginadas. Contiene `Data` y un mensaje opcional.
- `PagedResult<T>` para búsquedas o listas paginadas. Contiene elementos, número de página, tamaño de página, total de registros y total de páginas.

No retornar entidades de Domain desde controllers. Cada servicio transforma la entidad a un modelo de respuesta de su funcionalidad cuando exista dicho caso de uso.

Los errores de validación, no encontrado y excepciones se devuelven como `ProblemDetails` desde API. Los envelopes de Application representan respuestas exitosas.

## Múltiples conexiones SQL Server

La infraestructura usa:

```text
IDbConnectionFactory
  -> SqlConnectionFactory
  -> SqlServerConnectionsOptions
```

`IDbConnectionFactory` y `SqlConnectionFactory` pertenecen a Infrastructure porque son detalles técnicos. La factoría recibe un nombre lógico de conexión y crea una `SqlConnection` nueva para la operación. No abre ni conserva una conexión global.

Los nombres de conexión son controlados por código de Infrastructure, nunca por parámetros enviados por el cliente. Cada repositorio solicita solamente el origen de datos que necesita.

SQL Client administra el pool de conexiones; crear y liberar una conexión por operación es el comportamiento esperado.

La sección de configuración es:

```text
SqlServerConnections
  ConnectionStrings
    Laboratorio
    Tintoreria
    Maestros
```

Los tres nombres actuales son ejemplos de desarrollo. Sustituirlos por nombres técnicos reales únicamente cuando se confirme cada origen de datos. Las cadenas de `appsettings.Development.json` son placeholders y no deben conectarse a servidores reales tal como están.

Para otros entornos, usar variables de entorno con esta forma:

```text
SqlServerConnections__ConnectionStrings__Laboratorio
SqlServerConnections__ConnectionStrings__Tintoreria
SqlServerConnections__ConnectionStrings__Maestros
```

Nunca versionar credenciales, tokens ni cadenas reales.

## Configuración y DI

- La configuración de conexiones se enlaza mediante Options Pattern.
- API registra `IDbConnectionFactory` y `SqlConnectionFactory` como singleton: la factoría no conserva conexiones abiertas ni estado mutable.
- Cada repositorio debe liberar la conexión creada cuando termine la operación.
- `Program.cs` debe ser breve; el registro se organiza en extensiones de `IServiceCollection` dentro de API.

## Dependencias actuales

Solo Infrastructure contiene dependencias de persistencia:

- `Dapper`
- `Microsoft.Data.SqlClient`
- `Microsoft.Extensions.Options`

No agregar por ahora EF Core, MediatR, CQRS, FluentValidation, Serilog, JWT, OpenAPI/Swagger, Redis, Docker, YARP, mensajería ni frameworks de testing.

## Regla de crecimiento

Antes de agregar un nuevo submódulo:

1. Confirmar el requisito y las reglas de negocio.
2. Definir la entidad y el contrato de repositorio en Domain solo si son necesarios.
3. Definir la interfaz y el servicio del caso de uso en Application.
4. Implementar el repositorio Dapper en Infrastructure.
5. Crear el controller delgado en API.
6. Registrar dependencias en API/Extensions.
7. Compilar y ejecutar las pruebas existentes.

No crear carpetas vacías ni clases de ejemplo. La estructura aparece cuando existe una responsabilidad real.
