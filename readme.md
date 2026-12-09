# API Portafolio

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?logo=postgresql&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/EF%20Core-10.0-512BD4)
![Swagger](https://img.shields.io/badge/Swagger-85EA2D?logo=swagger&logoColor=black)

API REST desarrollada con **ASP.NET Core 10** que expone, en una sola respuesta, toda la información de un currículum/portafolio: perfil, contactos, educación, habilidades, experiencia laboral, proyectos, aprendizajes e información adicional.

El objetivo del proyecto es servir como backend del portafolio personal y, al mismo tiempo, aplicar de forma práctica una arquitectura por capas con patrones de diseño habituales en aplicaciones .NET.

---

## Migración a .NET 10

El runtime 10 ya estaba instalado; el bloqueo era el `<TargetFramework>net8.0</TargetFramework>` declarado en los cuatro proyectos. La migración se hizo de forma completa:

- `net8.0` → `net10.0` en `Domain`, `Application`, `Infrastructure` y `WebApi`.
- Dependencias: EF Core y EF Core Design `10.0.15`, Npgsql `10.0.4`, `Microsoft.Extensions.DependencyInjection.Abstractions` `10.0.15` y Swashbuckle `11.0.1` (rama 11 compatible con net10.0).
- `global.json` fija el SDK `10.0.404` con `rollForward: latestFeature` y sin prereleases: acepta actualizaciones dentro de .NET 10, nunca .NET 11.
- CI (`setup-dotnet` → `10.0.x`), Dependabot y documentación actualizados. La rama `11.x` de EF Core, EF Core Design, Npgsql y DependencyInjection.Abstractions está excluida explícitamente en Dependabot; Swashbuckle 11.x se admite por su compatibilidad con net10.0.

Validación: `dotnet restore`, `dotnet build -c Release` (0 advertencias y 0 errores), arranque de la API y `200 OK` en `/swagger/v1/swagger.json`.

---

## Características

- Endpoint único que compone el currículum completo de un perfil.
- Habilidades organizadas por categoría y con jerarquía padre/hijo ilimitada.
- Habilidades asociadas a experiencias, proyectos y aprendizajes.
- Respuestas mediante DTOs, sin exponer entidades de persistencia.
- Filtrado de registros activos (soft delete) en todas las consultas.
- Documentación interactiva con Swagger/OpenAPI.
- CORS configurable por orígenes para consumir la API desde el frontend.
- Arquitectura por capas con inversión de dependencias.

---

## Stack tecnológico

| Tecnología | Uso |
|---|---|
| .NET 10 / ASP.NET Core | Framework de la API |
| Entity Framework Core 10 | Acceso a datos |
| Npgsql.EntityFrameworkCore.PostgreSQL | Proveedor de PostgreSQL |
| PostgreSQL | Base de datos |
| Proyecciones LINQ de EF Core | Mapeo entidad → DTO |
| Swashbuckle.AspNetCore | Documentación Swagger/OpenAPI |

---

## Arquitectura

La solución está dividida en cuatro proyectos con dependencias unidireccionales:

```text
Portafolio.WebApi
├── Portafolio.Application
│   └── Portafolio.Domain
└── Portafolio.Infrastructure
    └── Portafolio.Application
```

```mermaid
flowchart LR
    Client[Cliente / Frontend] --> WebApi[Portafolio.WebApi]
    WebApi --> Application[Portafolio.Application]
    WebApi --> Infrastructure[Portafolio.Infrastructure]
    Infrastructure --> Application
    Application --> Domain[Portafolio.Domain]
    Infrastructure --> DB[(PostgreSQL)]
```

### Responsabilidades por capa

| Proyecto | Responsabilidad |
|---|---|
| **Portafolio.WebApi** | Punto de entrada HTTP, controladores, configuración de Swagger, CORS y composición de dependencias. |
| **Portafolio.Application** | Contratos (interfaces de repositorios), DTOs y lógica de orquestación (`CurriculumService`). No conoce EF Core ni PostgreSQL. |
| **Portafolio.Domain** | Capa reservada para el modelo de dominio. Actualmente no contiene tipos propios. |
| **Portafolio.Infrastructure** | Implementación de repositorios, `DbContext`, entidades scaffolded, proyecciones entidad → DTO y helpers de persistencia. |

### Regla de dependencias

- `Application` define las interfaces que necesita (`IProfileRepository`, `ICurriculumService`, etc.).
- `Infrastructure` las implementa.
- `WebApi` actúa como **composition root**: registra las implementaciones y conecta todo en `Program.cs`.

Esto permite que la lógica de aplicación no dependa de la base de datos y que las implementaciones puedan reemplazarse sin tocar los casos de uso.

### Flujo de una petición

```text
HTTP GET /api/v1/curriculum
        │
        ▼
CurriculumController
        │
        ▼
CurriculumService  ──►  IProfileRepository
        │               IContactRepository
        │               IEducationRepository
        │               ICategoryRepository
        │               IExperienceRepository
        │               IProjectRepository
        │               ILearningRepository
        │               IAdditionalRepository
        ▼
CurriculumDto (respuesta compuesta)
        │
        ▼
HTTP 200 OK / 404 Not Found
```

---

## Patrones y decisiones de diseño

### Repository

Cada agregado de lectura tiene su interfaz en `Application` y su implementación en `Infrastructure`. Los repositorios encapsulan las consultas de EF Core y devuelven DTOs, de modo que los controladores y servicios no dependen del modelo de persistencia.

### Service Layer

`CurriculumService` no contiene acceso a datos: solo orquesta las llamadas a los repositorios y compone el `CurriculumDto`. Esto mantiene el caso de uso aislado y facilita testearlo con mocks de las interfaces.

### DTO / Read Model

La API no expone entidades. Se usan DTOs específicos para cada sección (`ContactDto`, `SkillDto`, `ExperienceDto`, etc.) y un DTO agregado (`CurriculumDto`) que representa la respuesta completa del currículum.

### Dependency Injection

Cada capa expone su propio método de extensión:

- `AddApplication()` en `Portafolio.Application`.
- `AddInfrastructure()` en `Portafolio.Infrastructure`.
- `AddDbContextExtensions()`, `AddCorsExtensions()` y `AddSwaggerExtensions()` en `Portafolio.WebApi`.

`Program.cs` queda como un punto de composición limpio y legible.

### Proyección y `AsNoTracking`

- Las consultas de solo lectura usan `AsNoTracking()` para evitar el tracking innecesario.
- Los mapeos simples usan proyecciones `Select` de LINQ, que EF Core traduce a SQL.
- Los DTOs con lógica adicional (por ejemplo, árboles de habilidades o fechas formateadas) usan proyección explícita en memoria después de cargar solo lo necesario.

### Soft delete

Las entidades incluyen `IsActive` y `DeletedAt`. Las consultas filtran siempre por `IsActive`, por lo que los registros se desactivan en lugar de eliminarse físicamente. Esto preserva el historial y evita romper relaciones.

### Jerarquía de habilidades

`Skill` se relaciona consigo misma mediante `FatherId`. El helper `SkillTreeBuilder` (en `Infrastructure/Common`) transforma una lista plana de skills en un árbol de `SkillDto`:

- `Build(skills)` construye el árbol desde las raíces (`FatherId == null`).

Se ubica en `Infrastructure` porque trabaja con la entidad de persistencia `Skill`; ponerlo en `Application` obligaría a esa capa a depender de EF Core.

### Base de datos primero

El modelo de persistencia se generó con `dotnet ef dbcontext scaffold` (enfoque *database-first*). Por eso las entidades viven en `Infrastructure` y no en `Domain`. Es una decisión pragmática: el esquema es la fuente de verdad y el scaffold mantiene las entidades sincronizadas con PostgreSQL.

> **Nota de arquitectura:** en una implementación *Clean Architecture* estricta, las entidades de dominio vivirían en `Portafolio.Domain`. Aquí se priorizó el enfoque database-first para mantener el esquema y el código alineados con poco esfuerzo.

---

## Modelo de datos

```mermaid
erDiagram
    PROFILES ||--o{ CONTACTS : tiene
    PROFILES ||--o{ EDUCATIONS : tiene
    PROFILES ||--o{ EXPERIENCES : tiene
    PROFILES ||--o{ PROJECTS : tiene
    PROFILES ||--o{ LEARNINGS : tiene
    PROFILES ||--o{ ADDITIONAL : tiene
    PROFILES ||--o{ CATEGORIES : tiene
    PROFILES ||--o{ SKILLS : tiene

    TYPE_CONTACTS ||--o{ CONTACTS : clasifica
    CATEGORIES ||--o{ SKILLS : agrupa
    SKILLS ||--o{ SKILLS : padre_hijo

    EXPERIENCES ||--o{ EXPERIENCE_SKILLS : compone
    SKILLS ||--o{ EXPERIENCE_SKILLS : usada_en

    PROJECTS ||--o{ PROJECT_SKILLS : compone
    SKILLS ||--o{ PROJECT_SKILLS : usada_en

    LEARNINGS ||--o{ LEARNING_SKILLS : compone
    SKILLS ||--o{ LEARNING_SKILLS : usada_en
```

### Entidades principales

| Entidad | Descripción |
|---|---|
| `Profile` | Datos principales del perfil. |
| `Contact` / `TypeContact` | Contactos y su clasificación (teléfono, correo, URL). |
| `Education` | Formación académica y certificaciones. |
| `Experience` / `ExperienceSkill` | Experiencia laboral y habilidades asociadas con meses de uso. |
| `Project` / `ProjectSkill` | Proyectos y habilidades utilizadas. |
| `Category` / `Skill` | Categorías y habilidades con jerarquía padre/hijo. |
| `Learning` / `LearningSkill` | Aprendizajes con contenido descriptivo y habilidades asociadas. |
| `Additional` | Información complementaria (idiomas, ubicación, disponibilidad, etc.). |

---

## API

### Obtener el currículum

```http
GET /api/v1/curriculum
```

Devuelve el primer perfil activo ordenado por `created_at` (con `id` como desempate) y compone todas sus secciones asociadas.

**Respuestas**

- `200 OK`: currículum completo.
- `404 Not Found`: no hay ningún perfil activo.

La respuesta es un objeto `CurriculumDto` con las secciones `profile`, `contact`, `education`, `category`, `experience`, `project`, `learning` y `additional`. Los nombres y tipos de cada campo se pueden consultar en Swagger.

Cada skill expone el campo numérico `monthsExperience`. En `category` representa el total calculado en memoria sumando todas sus relaciones activas con experiencias y proyectos; en `experience` y `project` representa los meses de la relación correspondiente. Las skills sin relaciones devuelven `0` en `category` y este cálculo no agrega consultas a la base de datos.

La respuesta se cachea en memoria durante 60 segundos por ruta y cabecera `Origin`. El caché usa la etiqueta `curriculum`, de modo que futuros endpoints de escritura puedan invalidarla con `IOutputCacheStore.EvictByTagAsync("curriculum", ...)`.

### Obtener el currículum de un perfil específico

```http
GET /api/v1/curriculum/{id}
```

| Parámetro | Tipo | Descripción |
|---|---|---|
| `id` | `Guid` | Identificador del perfil. |

Se mantiene para escenarios con más de un currículum. Aplica el mismo caché que el endpoint anterior.

**Respuestas**

- `200 OK`: currículum completo.
- `404 Not Found`: el perfil no existe o está inactivo.

---

## Puesta en marcha

### Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (fijado en `global.json`; `rollForward: latestFeature`, sin saltos a .NET 11)
- PostgreSQL 13 o superior
- `dotnet-ef` (solo si vas a regenerar el scaffold)

### 1. Crear la base de datos

Crea la base de datos `portafolio` y ejecuta el script `seed.sql` del repositorio del frontend/portafolio para cargar el esquema y los datos de ejemplo.

### 2. Configurar la conexión

Edita `Portafolio.WebApi/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=portafolio;Username=usr_portafolio;Password=secret"
  }
}
```

### 3. Configurar CORS

`Program.cs` registra la política `corspolicy` mediante `AddCorsExtensions(...)` y la aplica antes de `UseAuthorization()`. Los orígenes permitidos se definen en `Portafolio.WebApi/appsettings.json`:

```json
{
  "Cors": {
    "AllowedOrigins": [
      "http://localhost:4200",
      "http://127.0.0.1:4200"
    ]
  }
}
```

Si no se configuran orígenes, la política de CORS no permite ninguno. El valor `*` habilita cualquier origen. También se puede sobrescribir por variable de entorno: `Cors__AllowedOrigins__0=https://mi-portafolio.example`.

### 4. Restaurar y ejecutar

```bash
dotnet restore
dotnet build
dotnet run --project Portafolio.WebApi
```

La API queda disponible en:

- HTTP: `http://localhost:5141`
- HTTPS: `https://localhost:7184`
- Swagger UI: `https://localhost:7184/swagger`

### 5. Certificado HTTPS de desarrollo

El perfil `https` de `launchSettings.json` expone `https://localhost:7184`. Si el navegador muestra `NET::ERR_CERT_AUTHORITY_INVALID`, confía el certificado de desarrollo:

```bash
dotnet dev-certs https --trust
```

El estado se comprueba con `dotnet dev-certs https --check --trust`. El frontend apunta a `https://localhost:7184/api/v1/Curriculum` desde su `public/config.json`; con `dataSource: "fallback"` sigue mostrando el JSON local si falta el certificado o la API no está arrancada.

---

## Scaffold de la base de datos

El proyecto usa el enfoque *database-first*. Si el esquema cambia, regenera las entidades y el contexto:

```bash
dotnet tool install --global dotnet-ef --version 10.0.15

dotnet ef dbcontext scaffold "Host=localhost;Port=5432;Database=portafolio;Username=usr_portafolio;Password=secret" Npgsql.EntityFrameworkCore.PostgreSQL --project Portafolio.Infrastructure --startup-project Portafolio.WebApi --context PortafolioDbContext --context-dir Persistence/Contexts --output-dir Persistence/Entities --no-onconfiguring --force
```

> El scaffold sobrescribe las entidades. Cualquier ajuste manual en ellas debe revisarse después de regenerar.

### Paquetes utilizados

```bash
dotnet add Portafolio.Infrastructure package Microsoft.EntityFrameworkCore
dotnet add Portafolio.Infrastructure package Microsoft.EntityFrameworkCore.Design
dotnet add Portafolio.Infrastructure package Npgsql.EntityFrameworkCore.PostgreSQL

dotnet add Portafolio.WebApi package Microsoft.EntityFrameworkCore.Design
dotnet add Portafolio.WebApi package Swashbuckle.AspNetCore
```

---

## Convenciones del código

- **Nullable e ImplicitUsings** habilitados en todos los proyectos.
- **Primary constructors** en repositorios y servicios para reducir código repetitivo.
- **Collection expressions** (`[]`) para inicializar listas.
- **Soft delete**: filtrar siempre por `IsActive` en las consultas.
- **Sin entidades en las respuestas**: toda salida pasa por un DTO.
- **Consultas de lectura** con `AsNoTracking()`.
- **Comentarios XML** en los tipos públicos de la API para alimentar Swagger.

---

## Seguridad y CI

- **CodeQL**: análisis estático de C# en PRs, push a `main` y ejecución mensual.
- **Dependabot**: actualizaciones mensuales de paquetes NuGet, además de alertas de seguridad.
- **Auditoría de dependencias**: `dotnet list package --vulnerable --include-transitive` se ejecuta en el workflow de seguridad y deja el informe JSON como artifact/resumen.
- **CI**: restore, build y tests (cuando existan proyectos de prueba) en GitHub Actions con permisos mínimos por job.

---

## Estructura del repositorio

```text
portafolio-backend/
├── Portafolio.Domain/
├── Portafolio.Application/
│   ├── DTOs/
│   ├── Interfaces/
│   ├── Services/
│   └── DependencyInjection.cs
├── Portafolio.Infrastructure/
│   ├── Common/
│   │   └── SkillTreeBuilder.cs
│   ├── Persistence/
│   │   ├── Contexts/
│   │   └── Entities/
│   ├── Repositories/
│   └── DependencyInjection.cs
├── Portafolio.WebApi/
│   ├── Controllers/V1/
│   ├── Extensions/
│   ├── Program.cs
│   └── appsettings.json
└── portafolio-backend.sln
```

---

## Estado del proyecto

- [x] API de currículum completa.
- [x] Habilidades jerárquicas por categoría, experiencia, proyecto y aprendizaje.
- [x] Documentación Swagger.
- [x] CORS configurable para el frontend y certificado HTTPS de desarrollo.
- [x] CodeQL, Dependabot y auditoría NuGet en GitHub Actions.
- [x] Migración a .NET 10: SDK fijado, dependencias en rama 10 y CI actualizado.
- [ ] Pruebas unitarias e integración.
- [ ] Autenticación y autorización.
- [ ] Endpoints de escritura (CRUD).
- [ ] Migraciones de EF Core (actualmente se usa scaffold).
