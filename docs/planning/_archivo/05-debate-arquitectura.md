# 05 · Debate de arquitectura

> Proyecto: **Contelva**. Fase: planificación (sin código). Fecha: 2026-10-23.
> Autor: arquitectura-dotnet (comité). Estado: **pendiente de aprobación humana**.
> Fuentes: `debate/r1-arquitectura-dotnet.md`, `debate/r2-*.md`, `debate/r3-arquitectura-dotnet.md`, `debate/r3-qa-fiabilidad.md`, `debate/r3-fiscal.md`, `debate/r4-seleccion-coordinador.md`, `debate/r5-auditoria-tecnica.md`, `debate/r5-resolucion-coordinador.md`.

> **Nota de vigencia (2026-10-23):** tras las enmiendas E-01..E-08 (final de `16-decisiones-arquitectonicas.md`), `Treasury` se integra en `Invoicing` (6 módulos), el antivirus y el ADR de KMS pasan a M2, la demo usa solo la cuenta de solo lectura (sin tenant efímero) y el motor fiscal va primero. Donde este documento diga otra cosa, prevalece `16`.


Este documento recoge **cómo** se llegó a la arquitectura: qué se evaluó, con qué criterios, qué cambió en cada ronda y por qué. La arquitectura resultante está en `06-arquitectura-propuesta.md`, el modelo en `08-modelo-dominio-datos.md` y las decisiones formales en `16-decisiones-arquitectonicas.md`.

---

## 1. Punto de partida

**[PM]** Stack: Angular + TypeScript, ASP.NET Core / .NET, PostgreSQL, monolito modular, REST, EF Core (sujeto a evaluación), almacenamiento de objetos y proveedores de OCR/IA desacoplados.

**[PM] Hipótesis a evaluar:** "Monolito modular + DDD pragmático + Vertical Slices, aplicando Clean Architecture donde aporte valor. No imponer 4 proyectos por módulo sin justificar. No CQRS complejo por defecto."

**[TFM]** El trabajo final no fija ni stack ni arquitectura (`01-analisis-documentacion.md`). Lo que sí exige (repositorio público, despliegue y usuario de prueba) condiciona la seguridad de la demo (ADR-014).

**Criterios de decisión** (`r4-seleccion-coordinador.md`), en orden de prioridad cuando chocan:
1. cumplimiento legal;
2. corrección financiera;
3. seguridad;
4. simplicidad de uso;
5. complejidad de implementación;
6. mantenibilidad;
7. coste;
8. rendimiento.

---

## 2. Evaluación de estilos y patrones

### 2.1 Estilo de despliegue: monolito modular frente a microservicios

| Criterio | Monolito modular | Microservicios | Monolito sin módulos |
|---|---|---|---|
| Corrección financiera (transacciones) | ++ una sola BD y transacciones locales | −− sagas o consistencia eventual en cobros e impuestos | + |
| Complejidad para 1 desarrollador con agentes | + | −− | ++ al principio, −− después |
| Mantenibilidad | + (fronteras verificables) | + | −− ("bola de barro") |
| Coste de operación | ++ (un despliegue, un VPS UE) | −− | ++ |
| Escalabilidad necesaria (miles de autónomos, < 5.000 documentos/año cada uno, SUPUESTO) | suficiente | sobredimensionado | suficiente |

**Veredicto: monolito modular.** Evidencia del máster:
- `025-introduccion-a-la-arquitectura-de-software/06-estilos-de-arquitectura-monolito-modular.md`: extraer un módulo solo ante ritmos de cambio distintos, escalado asimétrico o autonomía de equipos; evitar consultas cruzadas entre tablas de módulos.
- `027-arquitecturas-distribuidas-y-comunicacion-entre/04-monolitos-modulares.md`: "el peligro real no es la arquitectura monolítica, sino el desorden interno".

El único candidato a extracción futura es la extracción OCR/IA, por su perfil de carga y coste distinto. No se extrae en el MVP.

### 2.2 DDD

**Estratégico.** En R1 se propusieron 7 módulos. El debate (Legal pidió un contexto `FiscalRecords` y Producto un motor fiscal único) acabó confirmando los 7 con dos ajustes:
- **`FiscalRecords` rechazado** como módulo. El registro de facturación (fase 2) debe nacer en la misma transacción que la emisión; separarlo obliga a transacciones entre módulos o a consistencia eventual en el punto legalmente más sensible. Legal lo aceptó en R3.
- **`Taxation` como único dueño de la lógica fiscal**: catálogo de reglas, validador de documentos, estimaciones 303/130, reservas, periodos y declaraciones registradas (`TaxFiling`).
- Se descartaron `Reporting` (leería tablas ajenas) y `Documents` (sería anémico) como módulos propios.

**Táctico.** DDD se aplica **solo donde hay invariantes**, en línea con la lección de dominio anémico de `025-.../09-estilos-de-arquitectura-clean-architecture.md` y con YAGNI de `021-buenas-practicas-y-principios-de-diseno/08-dry-kiss-yagni.md`. Los agregados con comportamiento son:
- factura registrada (con revisiones);
- gasto;
- cobro/pago;
- cuenta por cobrar;
- perfil fiscal;
- periodo y declaración (`TaxPeriod`, `TaxFiling`).

Contactos y preferencias son CRUD validado, sin "DDD de ceremonia".

**Veredicto: DDD pragmático, aprobado.**

### 2.3 Clean Architecture

| Opción | Proyectos (7 módulos) | Ventaja | Inconveniente | Veredicto |
|---|---|---|---|---|
| 4 proyectos por módulo (Domain/Application/Infrastructure/Api) | ~28 | el compilador impone las dependencias | ceremonia, builds lentos, infla las fundaciones (Producto R1) | descartada |
| 1 proyecto por módulo | 7 | simple | sin frontera pública explícita | descartada |
| **2 proyectos por módulo** (`Contelva.<Module>` + `Contelva.<Module>.Contracts`) | 14 | frontera pública explícita y tipos `internal` | las capas internas se protegen con tests, no con el compilador | **elegida** |

La regla de dependencias de Clean (`Domain` no conoce EF Core ni ASP.NET Core; dependencias hacia dentro) se aplica **dentro** de cada módulo con carpetas y se verifica con ArchUnitNET (`026-aplicando-clean-architecture-con-typescript/03-estructura-de-carpetas-en-un-proyecto-clean.md`: estructura "mínima" frente a "escalable"). Si el dominio de `Taxation` crece, se puede extraer solo ese a su propio proyecto.

**Veredicto: Clean como regla de dependencias verificada, no como 4 proyectos.**

### 2.4 Hexagonal (puertos y adaptadores)

Se abstraen solo las dependencias que **cambian por entorno o por proveedor**, con nombres de negocio (`025-.../08-estilos-de-arquitectura-hexagonal-ports-adapters.md`: `PaymentPort`, no `StripeService`):
- `IDocumentStorage`;
- `IDocumentDataExtractor`;
- `IFiscalQrReader`;
- `IMalwareScanner`;
- `IEmailSender`;
- `TimeProvider` (de la plataforma);
- en la fase 2, `IFiscalReportingGateway` e `IBankFeed`.

**No se abstrae EF Core** detrás de un `IRepository<T>` genérico:
- el `DbContext` ya es una unidad de trabajo con repositorios;
- los riesgos críticos de Contelva (solo inserción y SQLSTATE `42501`, RLS, bloqueos asesores, concurrencia) **solo** se prueban contra PostgreSQL real. Un repositorio en memoria daría falsos verdes, como también argumentó QA;
- el dominio sigue siendo puro: configuración Fluent en `Infrastructure/`, sin atributos de EF en las entidades.

**Veredicto: hexagonal selectivo.**

### 2.5 Vertical Slices y mediador

Cada caso de uso es un slice (endpoint + request/response + handler + validación). El debate sobre el mediador:

| Opción | Licencia (VERIFICADO) | Veredicto |
|---|---|---|
| MediatR (cualquier versión) | RPL 1.5 recíproca o comercial desde el 02-07-2025; edición Community con clave de licencia — https://www.jimmybogard.com/automapper-and-mediatr-commercial-editions-launch-today/ | descartado (licencia en repositorio público y dependencia innecesaria) |
| MediatR 12.x (Apache) | sin parches de seguridad | descartado |
| Mediator (source generator) | MIT — https://github.com/martinothamar/Mediator | aceptable, pero innecesario |
| Wolverine | MIT — https://www.nuget.org/packages/WolverineFx | descartado; el *spike* se canceló al quitar el outbox de eventos |
| **Handlers propios + Minimal APIs + endpoint filters** | — | **elegido** |

Los comportamientos transversales (validación, idempotencia, antiforgery, unidad de trabajo) son endpoint filters y middleware. La validación usa `AddValidation()` de .NET 10 (VERIFICADO: https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0). FluentValidation queda descartado.

**Veredicto: Vertical Slices, aprobado, sin librería de mediador.**

### 2.6 CQRS

| Variante | Veredicto | Motivo |
|---|---|---|
| CQRS con BD de lectura separada o *event sourcing* | descartado | complejidad sin necesidad de volumen |
| Proyecciones materializadas por eventos (propuesta de R1) | **descartado en R2/R3** | Producto (O-producto-benchmark-10) y UX (O-ux-gui-19): la consistencia eventual en la cifra principal destruye la confianza ("muestra el dato viejo"); el volumen permite calcular bajo demanda |
| **CQRS ligero**: comandos sobre agregados; consultas `AsNoTracking` con proyección a DTO; estimaciones calculadas **bajo demanda** | **elegido** | se lee lo que se acaba de escribir sin coste |

Solo hay *snapshot* persistido en `TaxFiling` (lo declarado), por trazabilidad y no por rendimiento.

### 2.7 Event-driven, outbox e integración

- R1 proponía integration events con outbox/inbox (`027-.../10-introduccion-al-patron-outbox.md`).
- R3 los retiró del MVP: sin emisión no hay efectos externos que lo justifiquen, y el cálculo bajo demanda elimina las proyecciones.
- Se conserva el **principio de atomicidad** de la lección 027/10 en una forma más simple: una tabla `jobs` insertada en la **misma transacción** que el cambio de negocio (ADR-008).
- La auditoría técnica R5 (A-03) demostró que con un `DbContext` por módulo esa atomicidad **no** se da sola. De ahí la **unidad de trabajo por petición** con conexión y transacción compartidas (ADR-010).
- En la fase 2, los efectos externos se introducirán como tipos de *job*, sin bus (por ejemplo, comunicar a la AEAT o el estado de pago de la factura electrónica: hallazgo R5 E-02).

### 2.8 Multi-tenancy

| Opción | Veredicto | Motivo |
|---|---|---|
| BD por tenant | descartada | coste y operación |
| Schema por tenant | descartada | N migraciones, explosión de objetos, *pooling* |
| **Fila (`tenant_id`) + filtro con nombre de EF Core 10 + RLS de PostgreSQL** | **elegida** | filtros con nombre VERIFICADOS (https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-10.0/whatsnew) |

Hubo debate sobre la RLS (Legal: obligatoria en M1; Producto y Arquitectura: con *spike* acotado). Se resolvió con un *spike* de ≤ 8 h en el sprint 1 con criterios ejecutables y la regla **"nunca datos reales sin RLS"** (ADR-009).

---

## 3. Evolución del debate (solo cambios de arquitectura)

| Ronda | Cambio | Detonante (evidencia) |
|---|---|---|
| R1 | 7 módulos, 2 proyectos por módulo, sin MediatR, outbox/inbox, numeración transaccional, RLS con *spike* | Investigación de versiones y licencias |
| R2 | Opción (c): sin emisión en el MVP, por lo que la numeración y `BillingRecord` pasan a la fase 2; redondeo de Fiscal; validación integrada de .NET 10; RLS a M2 (luego revisado) | Legal (FAQ AEAT H12, art. 201 bis LGT), Fiscal |
| R3 | Tablas fiscales de **solo inserción** (sin `UPDATE`/`DELETE`); facturas registradas con cabecera más revisiones; cálculo bajo demanda; una sola tabla `jobs`; sin outbox/inbox; *spike* de RLS en el sprint 1; proformas fuera | O-legal-5, O-qa-4, O-producto-benchmark-10, O-ux-gui-19 |
| R4 | Selección formal D-01..D-16; hipótesis inicial **aprobada con modificaciones** | `r4-seleccion-coordinador.md` |
| R5 | Unidad de trabajo por petición; bloqueos asesores por documento y periodo; ETag = número de revisión; `TaxFiling` y cierre automático de periodos; rol de purga; IP fuera de la cadena; FKs compuestas con `tenant_id`; `jobs` con *lease*; demo con tenant efímero; NIF único por tenant | `r5-auditoria-tecnica.md` (A-01..A-16, S-01..S-07, E-01), `r5-resolucion-coordinador.md` |

**Lección del proceso:** las tres correcciones más graves de R5 (A-01, A-02 y A-03) afectaban a **la frontera entre módulos dentro de una misma operación de negocio**. El monolito modular no elimina los problemas de concurrencia entre módulos: los hace baratos de resolver (una conexión, bloqueos asesores), siempre que se diseñen explícitamente.

---

## 4. Veredicto sobre la hipótesis inicial

**APROBADA CON MODIFICACIONES** (ADR-007).

| Elemento de la hipótesis | Veredicto | Modificación |
|---|---|---|
| Monolito modular | Aprobado | 7 módulos, un schema y un `DbContext` por módulo, sin FKs entre schemas, **unidad de trabajo por petición** compartida |
| DDD pragmático | Aprobado | Agregados solo donde hay invariantes; `Taxation` como único dueño de la lógica fiscal |
| Vertical Slices | Aprobado | Minimal APIs y handlers propios, sin MediatR ni Wolverine |
| Clean Architecture donde aporte valor | Aprobado con matiz | Regla de dependencias verificada con ArchUnitNET; 2 proyectos por módulo, no 4 |
| Sin CQRS complejo | Aprobado | CQRS ligero; cálculo bajo demanda; sin proyecciones ni eventos en el MVP |
| EF Core (a evaluar) | Aprobado | EF Core 10 + Npgsql 10; sin repositorio genérico; sin reintentos implícitos (incompatibles con la transacción compartida) |

**Lo que el debate añadió y no estaba en la hipótesis:**
- inmutabilidad a nivel de base de datos (solo inserción);
- serialización por bloqueos asesores;
- cierre de periodos con declaraciones registradas;
- tabla única de trabajos con *lease*;
- defensa multi-tenant en tres capas (filtro, FK compuesta y RLS).

---

## 5. Alternativas descartadas globales

| Alternativa | Motivo |
|---|---|
| Emisión de facturas en el MVP (VERI*FACTU o no VERI*FACTU) | Legal y complejidad (ADR-001). Diseñada para la fase 2 |
| Broker de mensajes (RabbitMQ, Service Bus) | Sin necesidad de volumen; la tabla `jobs` basta (ADR-008) |
| Hangfire | LGPLv3 o comercial (VERIFICADO: https://www.hangfire.io/licenses.html); dashboard y modelo propio innecesarios |
| Duende BFF | Comercial (VERIFICADO: https://duendesoftware.com/products/bff); Identity con cookie basta (ADR-014) |
| Secuencias de PostgreSQL para numerar (fase 2) | No transaccionales, dejan huecos (VERIFICADO: https://www.postgresql.org/docs/current/functions-sequence.html) |
| NetArchTest | Sin release desde el 23-05-2021 (VERIFICADO: https://www.nuget.org/packages/NetArchTest.Rules); se usa ArchUnitNET |
| EF Core InMemory/SQLite para pruebas de integración | No reproduce `xmin`, permisos, triggers, RLS ni bloqueos |
| Cifrado de documentos en la aplicación en el MVP | Riesgo de pérdida de claves (R5 K-01); se usa SSE con KMS del proveedor (ADR-012) |
