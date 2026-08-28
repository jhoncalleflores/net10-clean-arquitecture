# CONTEXTO DEL PROYECTO

## Objetivo

Crear desde cero una solución base en .NET 10 para el módulo de Laboratorio y Tintorería de Precotex.

Este proyecto será la base sobre la cual se desarrollará posteriormente un módulo grande, por lo que desde el inicio debe tener una arquitectura limpia, mantenible, escalable y fácil de refactorizar.

En esta primera etapa NO se debe implementar funcionalidad de negocio.

El objetivo es construir únicamente una base arquitectónica sólida.

---

# TECNOLOGÍA

- .NET 10
- ASP.NET Core Web API
- C#
- SQL Server
- Dapper
- Dependency Injection

La aplicación utilizará Dapper como tecnología principal de acceso a datos.

No utilizar Entity Framework Core.

---

# ARQUITECTURA

Utilizar Clean Architecture.

La solución debe estar separada inicialmente en cuatro proyectos:

- Precotex.Laboratorio.API
- Precotex.Laboratorio.Application
- Precotex.Laboratorio.Domain
- Precotex.Laboratorio.Infrastructure

La arquitectura debe respetar inversión de dependencias.

Las dependencias permitidas son:

API
    ↓
Application
    ↓
Domain

API puede referenciar Infrastructure únicamente para realizar el Composition Root y registrar implementaciones concretas mediante Dependency Injection.

Infrastructure
    ↓
Application
    ↓
Domain

Domain no debe depender de ningún otro proyecto de la solución.

Application no debe depender directamente de Infrastructure.

---

# DOMAIN

Domain representa el núcleo del negocio.

Debe ser independiente de:

- SQL Server
- Dapper
- ASP.NET Core
- Controllers
- configuración
- infraestructura
- acceso a datos

Puede contener:

- Entities
- Value Objects
- Enums
- Domain Exceptions
- reglas de dominio
- interfaces necesarias para inversión de dependencias

No agregar entidades de negocio que todavía no hayan sido definidas.

---

# APPLICATION

Application contiene la lógica de aplicación y los casos de uso.

Debe actuar como intermediario entre API y Domain.

Puede contener:

- DTOs
- Interfaces
- Application Services
- validaciones de aplicación
- casos de uso

La estructura debe permitir crecer por funcionalidades.

No crear un único servicio gigante para todo el módulo.

No utilizar CQRS.

No utilizar MediatR.

No introducir patrones innecesarios.

---

# INFRASTRUCTURE

Infrastructure contiene las implementaciones técnicas.

Responsabilidades principales:

- Dapper
- SQL Server
- acceso a datos
- repositories
- Connection Factory
- configuración relacionada con infraestructura

Application no debe crear directamente conexiones SQL.

Infrastructure debe implementar las abstracciones necesarias definidas por las capas internas.

---

# DAPPER

Utilizar Dapper de manera directa y sencilla.

No utilizar Entity Framework Core.

No crear un Generic Repository<T>.

Los repositories deben representar necesidades reales del sistema.

Ejemplo:

IColoranteRepository
IRecetaRepository

y sus implementaciones:

ColoranteRepository
RecetaRepository

No crear repositories genéricos solamente para evitar repetición de código.

Utilizar métodos asíncronos.

Cuando corresponda, utilizar CancellationToken.

Utilizar parámetros SQL.

Nunca concatenar valores proporcionados por el usuario directamente en consultas SQL.

---

# CONNECTION FACTORY

Implementar una abstracción para la creación de conexiones SQL.

Ejemplo conceptual:

IDbConnectionFactory
        ↓
SqlConnectionFactory

La responsabilidad de crear conexiones debe estar centralizada.

Las clases de Application no deben conocer:

- SqlConnection
- connection strings
- detalles de SQL Server

La connection string no debe estar escrita directamente en el código.

---

# CONFIGURACIÓN

Utilizar la configuración estándar de ASP.NET Core.

Las connection strings deben almacenarse mediante configuración.

Utilizar:

- appsettings.json
- appsettings.Development.json
- variables de entorno cuando corresponda

No almacenar credenciales reales en el repositorio.

Cuando una configuración represente una sección concreta de la aplicación, preferir Options Pattern y clases fuertemente tipadas.

---

# DEPENDENCY INJECTION

Utilizar Dependency Injection de ASP.NET Core.

Las dependencias deben ser proporcionadas mediante DI.

Evitar crear manualmente dependencias mediante new cuando estas representen servicios o componentes que deban ser administrados por DI.

Mantener el Composition Root organizado.

No colocar toda la configuración de servicios directamente en un Program.cs gigante.

Cuando sea conveniente, utilizar extensiones de IServiceCollection para organizar el registro de dependencias.

---

# API

La API debe utilizar Controllers.

Los Controllers deben ser delgados.

Responsabilidades:

- recibir HTTP requests
- recibir parámetros
- llamar a Application
- devolver HTTP responses

No colocar lógica de negocio en Controllers.

No acceder directamente a Dapper desde Controllers.

No acceder directamente a SQL Server desde Controllers.

---

# ASYNC

Utilizar async/await correctamente.

Las operaciones de acceso a datos deben ser asíncronas.

Cuando una operación pueda ser cancelada, utilizar CancellationToken.

Evitar métodos async que no tengan operaciones asíncronas reales.

---

# CALIDAD DEL CÓDIGO

Priorizar:

- SOLID
- DRY
- KISS
- alta cohesión
- bajo acoplamiento
- separación de responsabilidades
- nombres claros
- métodos pequeños
- clases con responsabilidad única
- código fácil de leer
- código fácil de probar
- facilidad de refactorización

No aplicar patrones de diseño solamente por utilizarlos.

La simplicidad es una prioridad.

---

# ESCALABILIDAD

La solución debe estar preparada para crecer en funcionalidades sin convertir las capas en estructuras difíciles de mantener.

La organización debe permitir agregar posteriormente funcionalidades relacionadas con:

- Laboratorio
- Tintorería
- Colorantes
- Colores
- Recetas
- Cartas
- procesos relacionados

No crear todavía estas funcionalidades.

Solamente preparar una estructura que permita incorporarlas posteriormente.

---

# TESTABILIDAD

La arquitectura debe permitir realizar pruebas unitarias posteriormente.

Las dependencias importantes deben poder abstraerse mediante interfaces cuando exista una razón real para hacerlo.

No agregar todavía proyectos de pruebas ni frameworks de testing.

---

# REGLAS IMPORTANTES

En esta primera etapa NO implementar:

- JWT
- autenticación
- autorización
- YARP
- API Gateway
- balanceadores
- Docker
- Redis
- microservicios
- CQRS
- MediatR
- Event Sourcing
- RabbitMQ
- Kafka
- Kubernetes
- Entity Framework Core

La primera etapa debe concentrarse exclusivamente en construir correctamente la base de Clean Architecture.

---

# REGLA DE TRABAJO

Antes de modificar archivos:

1. Analizar los requisitos.
2. Proponer la estructura.
3. Explicar las referencias entre proyectos.
4. Explicar la responsabilidad de cada proyecto.
5. Explicar cómo se implementará Dapper.
6. Explicar cómo funcionará Connection Factory.
7. Explicar cómo se registrarán las dependencias.
8. Esperar aprobación antes de realizar cambios importantes.

No generar código innecesario.

No crear funcionalidad de negocio.

El objetivo inicial es una solución base limpia, simple y profesional sobre .NET 10.

---

# DOCUMENTACIÓN ARQUITECTÓNICA VIGENTE

Antes de crear o modificar proyectos, carpetas, clases o configuraciones, leer también `ARCHITECTURE.md` en la raíz de la solución.

Ese documento define las convenciones concretas ya aprobadas: ubicación de contratos de repositorio, respuestas estándar, crecimiento por submódulos, Dapper, múltiples conexiones SQL Server y composición de dependencias.
