# R3 — Defensa y revisión · Arquitectura .NET y DDD (clave: `arquitectura-dotnet`)

Fecha: 2026-10-23. Leyenda: **VERIFICADO** (fuente consultada en R1–R3, con URL) · **SUPUESTO** · **PENDIENTE**.
Objeciones recibidas: 26 (Fiscal 2, Frontend 4, IA 2, Legal 5, Producto 4, QA 7, UX 2).

---

## 1. Respuesta a cada objeción recibida

| ID | Autor | Veredicto | Justificación con evidencia | Cambio aplicado |
|---|---|---|---|---|
| O-fiscal-8 | fiscal | **ACEPTADA** | La invariante de R1 omitía la retención. Las facturas de profesionales la llevan (RIRPF art. 95.1, VERIFICADO por Fiscal en R1), y el IGIC o el IPSI de un proveedor no es IVA deducible. | Invariante `total = Σbase_i + Σcuota_i − retención`, con la tolerancia de O-fiscal-12. Cada línea de impuesto lleva `TaxKind` (§2.3). |
| O-fiscal-9 | fiscal | **ACEPTADA** | Ya la asumí en R2 (§3.1). Construir numeración y `BillingRecord` sin emisión es YAGNI (021/08). | `InvoiceSeries`, `BillingRecord` e `IssueInvoice` pasan a la fase 2 (§2.11). |
| O-frontend-angular-5 | frontend | **ACEPTADA PARCIAL** | Acepto el string decimal canónico, el *schema transformer* y el test de contrato. ASP.NET Core 10 genera OpenAPI 3.1 de serie (VERIFICADO: https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0). Matiz: el patrón `^-?\d+\.\d{2}$` sirve para **importes**, pero no para precios unitarios y cantidades, que tienen hasta 6 decimales (`numeric(18,6)`, Fiscal). | Dos formatos: `Amount` con 2 decimales y `Decimal6` con hasta 6, cada uno con su patrón. Un test de contrato falla si algún campo monetario aparece como `number`. |
| O-frontend-angular-6 | frontend | **ACEPTADA** | Si `If-Match` no está en el spec, el cliente generado no lo tipa: es deriva del contrato. | `If-Match` es obligatorio en los comandos de edición y se declara en OpenAPI. Los DTO de lectura exponen `version`. ProblemDetails tiene `type` estables: 412 para versión obsoleta y 409 para conflicto de estado de negocio. |
| O-frontend-angular-7 | frontend | **ACEPTADA PARCIAL** | Con el cálculo bajo demanda (acepto O-producto-benchmark-10), las estimaciones salen consistentes con la escritura previa, así que `isStale` sobra en ellas. `calculatedAt` sigue siendo útil para la UX ("Calculado el …"). | Todas las cifras fiscales llevan `calculatedAt`. `isStale` solo existiría en futuras proyecciones asíncronas, que no hay en el MVP. |
| O-frontend-angular-8 | frontend | **ACEPTADA** | Una clave nueva en cada reintento anula la idempotencia. | La clave es un UUID por **intención del usuario**, reutilizado en los reintentos y declarado en OpenAPI. Respuestas: 409 `in-progress` con reintento y 422 si la misma clave llega con otro *payload*. |
| O-ia-ocr-9 | ia-ocr | **ACEPTADA** | Con PUT prefirmado, el servidor no ve los bytes, y encolar sin validar envía ficheros no confiables a un tercero (OWASP A08, citado por Legal S1). | El slice `CompleteUpload` valida *magic bytes*, tamaño y número de páginas, rechaza PDF con JavaScript o adjuntos embebidos y recalcula el SHA-256 **antes** de pasar a `Queued`. El antivirus se añade en M2. Si falla, `Rejected` y el objeto se borra. |
| O-ia-ocr-10 | ia-ocr | **ACEPTADA** | Coincide con R2 §3.10. Una regla que cambia por fecha no puede estar en el kernel. | Catálogo y validación de líneas en `Taxation.Contracts` (`ITaxRuleCatalog`, `ITaxDocumentValidator`). |
| O-legal-5 | legal | **ACEPTADA** | Una columna mutable en una tabla fiscal es una vía de alteración (RRSIF art. 8, VERIFICADO por Legal). Además, la lista blanca de columnas es un riesgo de mantenimiento, como reconoció QA (O-qa-4). | Las tablas fiscales son de **solo inserción**: el rol de la aplicación tiene `GRANT INSERT, SELECT` y un trigger de segunda capa sin excepciones. Todo estado mutable va en tablas aparte. En el MVP se aplica a las revisiones de facturas registradas, a los gastos confirmados y a `audit_log` (§2.6). |
| O-legal-6 | legal | **ACEPTADA** | Minimización (RGPD art. 5.1.c). Además, la purga de contactos que son personas físicas debe ser real. | Diff completo solo en entidades fiscales, con su mismo plazo de retención. En contactos, solo los nombres de campo. *Payloads* de `jobs` con datos personales purgados a los 30 días. |
| O-legal-7 | legal | **ACEPTADA PARCIAL** | Acepto que la RLS no pueda degradarse en silencio y que sea **obligatoria antes de cualquier dato real**. Reconsidero además el momento: los *jobs* sin contexto de tenant (purga, reconciliación, alertas) se diseñan de otra forma si la RLS existe desde el principio. Descubrirlo en M2 obligaría a retrabajo. Mantengo que en M1, con datos solo sintéticos, una fuga no constituye brecha (no hay datos personales reales). | *Spike* de RLS de ≤ 8 h **en el primer sprint de M1**, con los criterios de O-qa-3. Si sale en verde, RLS en M1. Si no, ADR con controles compensatorios (tests BOLA por endpoint y test de arquitectura del filtro) y RLS como bloqueante de M2. Ver §3, conflicto 1. |
| O-legal-8 | legal | **ACEPTADA** | Si Contelva asigna la numeración que el usuario entrega a su cliente, expide factura (H12, VERIFICADO por Legal). | El número externo se guarda como texto en la cabecera **inmutable**, con `UNIQUE (tenant_id, external_number)`. Cambiar el número exige anular y volver a registrar. No hay contador de facturas en el MVP. |
| O-legal-9 | legal | **ACEPTADA** | Acceso de terceros con autorización, contrato y auditoría: no cabe en el MVP. | Fuera del MVP. Modelo `UserTenantMembership` N:M desde el principio, sin interfaz (coincide con O-producto-benchmark-12). |
| O-producto-benchmark-9 | producto | **ACEPTADA** | Igual que O-fiscal-9. | Ver §2.11. |
| O-producto-benchmark-10 | producto | **ACEPTADA PARCIAL** | Acepto el cálculo **bajo demanda** de estimaciones, libros y saldo pendiente: el volumen es bajo (SUPUESTO: < 5.000 documentos/año por tenant) y da *read-your-writes* sin coste (lo pide O-ux-gui-19). También acepto que no haya *integration events*, outbox general ni inbox en el MVP. **Rechazo** que la cola de OCR sea un mecanismo aparte. Una sola tabla `jobs` insertada **en la misma transacción** que el cambio de negocio cubre OCR, alertas, purgas y reconciliación (lección 027/10: atomicidad entre registro y mensaje). Es el patrón outbox aplicado a trabajos, sin bus de eventos. | Lecturas síncronas entre módulos solo a través de `.Contracts`. `TaxEstimate` como *snapshot* solo al marcar un periodo como presentado. Un único mecanismo de `jobs` en PostgreSQL. Se cancela el *spike* de Wolverine: sin outbox de eventos, su valor diferencial desaparece. |
| O-producto-benchmark-11 | producto | **ACEPTADA** | Un *spike* sin límite es un riesgo de calendario. | ≤ 8 h, con los criterios de O-qa-3 (ver O-legal-7). |
| O-producto-benchmark-12 | producto | **ACEPTADA** | Igual que O-legal-9. | Ver O-legal-9. |
| O-qa-1 | qa | **ACEPTADA PARCIAL** | Tiene razón: Treasury no puede imponer "Σ cobros ≤ total" leyendo una proyección eventual. Pero con O-producto-benchmark-10 ya no hay proyección ni inbox, así que rechazo crear la cuenta por evento. | `ReceivableAccount` vive en el schema de Treasury y se crea de forma perezosa al primer cobro (`INSERT … ON CONFLICT DO NOTHING`). Se bloquea con `SELECT … FOR UPDATE` en cada cobro. El total vigente se lee de forma **síncrona** con `IIncomeQueries.GetReceivable(documentId)` dentro de la transacción. Una revisión que baje el total por debajo de lo cobrado se rechaza en Invoicing consultando `ITreasuryQueries.GetSettledAmount`. Queda un riesgo residual de carrera entre dos módulos, que cubre la reconciliación de O-qa-2. Tests: N cobros concurrentes dan 1 éxito y N−1 conflictos; PBT Σ aplicado ≤ total. |
| O-qa-2 | qa | **ACEPTADA** | Sin claves foráneas entre schemas, una referencia rota no se detecta. | Claves foráneas solo dentro de cada schema. Sin borrado físico de contactos ni documentos (se archivan o anulan). Job nocturno de reconciliación referencial con un rol técnico de solo lectura, como excepción documentada a la regla "sin lecturas cruzadas", más un test que siembra una referencia rota. |
| O-qa-3 | qa | **ACEPTADA** | Criterios ejecutables y *fail-closed*. | Los criterios (a)–(d) de QA son la definición de terminado del *spike* de RLS. |
| O-qa-4 | qa | **ACEPTADA** | Igual que O-legal-5. | `REVOKE UPDATE, DELETE` sobre las tablas fiscales y un test que espera el error SQL `42501`. |
| O-qa-5 | qa | **ACEPTADA** | La lección 067-02 advierte de la "coverage inflation". En código fiscal generado por agentes, la mutación mide la calidad real de los tests. | Stryker.NET nocturno sobre `Taxation` (dominio) y `SharedKernel.Money`. Bloquea el release, no el PR. |
| O-qa-6 | qa | **ACEPTADA** | Siete contenedores por ejecución dispararían el tiempo de CI. | Un solo proyecto `Contelva.IntegrationTests` con una fixture de Testcontainers y Respawn, organizado por carpetas de módulo. Objetivo: suite de PR en menos de 10 minutos (SUPUESTO). |
| O-qa-7 | qa | **ACEPTADA** | Igual que O-fiscal-9. | Primer incremento: `jobs` transaccional, idempotencia, tablas de solo inserción, auditoría, filtro de tenant y *spike* de RLS. |
| O-ux-gui-19 | ux | **ACEPTADA** | Mostrar una cifra antigua en la cifra principal destruye la confianza (071/04). | Cálculo bajo demanda. Cada comando con efecto fiscal devuelve, si la UI lo pide, la estimación recalculada (`?include=estimate`). |
| O-ux-gui-20 | ux | **ACEPTADA** | Igual que O-fiscal-9. | Slices separados: `RegisterIssuedInvoice` (MVP) e `IssueInvoice` (fase 2). |

Resumen: 21 aceptadas, 5 aceptadas parcialmente y 0 rechazadas por completo. Los rechazos parciales con evidencia son: crear la cuenta por cobrar mediante eventos (O-qa-1), una cola de OCR separada (O-producto-benchmark-10), el patrón de 2 decimales para todo campo numérico (O-frontend-angular-5) y la RLS obligatoria en M1 sin *spike* previo (O-legal-7).

---

## 2. Propuesta consolidada (versión final R3, autocontenida)

### 2.1 Plataforma (VERIFICADO en R1)
- **.NET 10 LTS** (soporte hasta el 14-11-2028) y **ASP.NET Core 10**. No usar .NET 8 ni .NET 9 (fin de soporte el 10-11-2026) ni .NET 11 (RC, y será STS). Fuente: https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core
- **EF Core 10** y **Npgsql.EntityFrameworkCore.PostgreSQL 10.0.x**. Fuentes: https://learn.microsoft.com/en-us/ef/core/what-is-new/ y https://www.nuget.org/packages/Npgsql.EntityFrameworkCore.PostgreSQL
- **PostgreSQL 18** (EOL 14-11-2030). Fuente: https://www.postgresql.org/support/versioning/
- Plan de migración: a **.NET 12 LTS** en 2028 (SUPUESTO: cadencia anual de Microsoft).

### 2.2 Estilo
Monolito modular, DDD pragmático, *vertical slices* y Clean Architecture **por límites lógicos verificados con tests**, no con proyectos por capa. Sin CQRS formal: comandos sobre agregados y consultas con proyección `AsNoTracking`. Sin *event sourcing*.

### 2.3 Módulos (bounded contexts) del MVP

| Módulo | MVP | Fase 2 |
|---|---|---|
| `Accounts` | Tenant (autónomo), perfil fiscal con fecha de efecto, `UserTenantMembership` N:M (sin interfaz multi-tenant) y bloqueo de perfiles no soportados | Acceso de gestorías |
| `Contacts` | Clientes y proveedores, TaxId validado y archivado (sin borrado físico) | Validación VIES y AEAT |
| `Invoicing` (ingresos) | `RegisteredIssuedInvoice` (factura emitida en otro sistema: manual, PDF con QR VERI*FACTU, OCR o UBL), ordinaria o rectificativa con referencia a la original | `InvoiceSeries`, `Invoice` emitida, `BillingRecord`, `IFiscalReportingGateway`, proformas |
| `Expenses` | `ExpenseDocument` (subida, extracción y revisión), `Expense` confirmado y deducibilidad (propuesta + confirmación del usuario) | Importación por email |
| `Treasury` | `Settlement` (cobros y pagos), `ReceivableAccount` y `PayableAccount`, ancla de saldo opcional y composición de "Disponible para ti" | Conciliación bancaria (AISP) |
| `Taxation` | **Único dueño de la lógica fiscal**: catálogo `TaxRule` versionado, calculadora y validador de documentos, libros, 303 y 130 bajo demanda, reservas, `TaxPeriod` (Open → Filed) con *snapshot* al presentar, calendario fiscal | Más regímenes |
| `Notifications` | Bandeja en Inicio y email de plazos fiscales (*jobs* programados) | Push |

Descartados: `FiscalRecords` como módulo, porque rompe la atomicidad con la emisión (Legal lo aceptó en R2). También `Reporting` y `Documents` como módulos: un módulo de informes que lee tablas ajenas viola la lección 025/06, y uno de documentos sería anémico.

**Shared kernel** mínimo: `Money`, la función de redondeo, `Percentage`, `TaxId`, `FiscalPeriod`, `TenantId` y `Result`. Ninguna regla fiscal.

### 2.4 Modelo táctico (MVP)
- **`Money`**: solo `decimal`, solo EUR en el MVP, redondeo `MidpointRounding.AwayFromZero` a 2 decimales en un único punto. Precisión: importes `numeric(18,2)`, precios y cantidades `numeric(18,6)`, tipos `numeric(9,4)`.
- **Fechas** (`DateOnly`): `issueDate`, `operationDate`, `accrualDate`, `registrationDate` y `paymentDate`. Marcas técnicas en `timestamptz` UTC. Los periodos se calculan en Europe/Madrid.
- **Líneas de impuesto** con `TaxKind`:
  - `Vat`;
  - `VatExempt(cause)`;
  - `NotSubject`;
  - `ReverseChargeReceived`: soporte mínimo que pide Fiscal; el 303 suma la misma cuota en devengado y en deducible;
  - `ForeignIndirectTax`: IGIC o IPSI recibidos, no deducibles como IVA y tratados como coste;
  - `EquivalenceSurchargeReceived`: no deducible.

  La catalogación y la deducibilidad las resuelve `Taxation`.
- **Invariantes de documentos de terceros**: se guardan los importes impresos, sin recalcularlos. Coherencia por tipo: `|cuota − round(base × tipo)| ≤ max(0,01; 0,005 × nº de líneas del tipo)`. Total: `|total − (Σbase + Σcuota − retención)| ≤ 0,01` (O-fiscal-12). Si no cuadra, `consistency = NeedsReview`, sin rechazar el documento.
- **Documentos calculados por Contelva** (proformas o emisión en la fase 2): desglose por tipo y por documento, más un `CHECK` aritmético en BD.
- **`RegisteredIssuedInvoice`**:
  - **Cabecera inmutable**: id, tenant, número externo, tipo y referencia a la original.
  - **Revisiones de solo inserción**: cada corrección de transcripción es una revisión nueva con **motivo obligatorio** y la anterior queda intacta. Solo se admiten mientras el `TaxPeriod` de su `accrualDate` esté `Open`.
  - Con el periodo `Filed`, la única vía es registrar una rectificativa (externa) o anular y volver a registrar con un periodo abierto. Esto concilia a Fiscal (O-fiscal-6: corrección con motivo y auditoría, nunca después de presentar) con Legal y QA (sin `UPDATE`).
- **`Expense`**: mismo patrón de cabecera más revisiones. La IA solo propone; nada computa sin confirmación del usuario.
- **Cobro**: nunca muta el documento. El estado ("cobrada parcial", "vencida") se calcula a partir de Treasury.

### 2.5 Estructura de la solución
```
src/
  Contelva.Api/                 host: composition root, Identity+cookie (BFF), SPA estática, OpenAPI, endpoints de composición (dashboard)
  Contelva.SharedKernel/
  Contelva.BuildingBlocks/      jobs (SKIP LOCKED), idempotencia, auditoría, tenant context, TimeProvider, puertos técnicos
  Modules/<Module>/
    Contelva.Modules.<Module>/            internal: Domain/, Features/<Slice>/, Infrastructure/
    Contelva.Modules.<Module>.Contracts/  queries públicas (interfaces + DTO), sin integration events en el MVP
  Modules/Taxation/Rules/<year>/*.json    catálogo TaxRule versionado (con sourceUrl), cargado por migración/seed
tests/
  Contelva.Modules.<Module>.UnitTests     (uno por módulo)
  Contelva.IntegrationTests               (uno solo; Testcontainers + Respawn; carpetas por módulo)
  Contelva.ArchitectureTests              (ArchUnitNET)
  fiscal-cases/<dominio>/<año>/*.yaml     (golden: draft | expert-approved)
```
- Descartado: cuatro proyectos por módulo (28+ proyectos, que inflan E0, según Producto). Descartado también un único proyecto por módulo sin `.Contracts`, porque no deja una frontera pública explícita.

### 2.6 Datos, integridad e inmutabilidad
- **Una base de datos, un schema por módulo y un `DbContext` por módulo**. Claves foráneas solo dentro de cada schema. Referencias entre módulos por UUIDv7 (`Guid.CreateVersion7()` traducido a `uuidv7()` en PostgreSQL 18, VERIFICADO: https://www.npgsql.org/efcore/release-notes/10.0.html).
- **Solo inserción** en tablas fiscales (revisiones de facturas registradas y de gastos confirmados, *snapshots* de `TaxPeriod`, `audit_log` y, en la fase 2, `billing_records` y emitidas): `GRANT INSERT, SELECT` al rol de la aplicación, trigger sin excepciones y test `42501`. Las migraciones usan un rol aparte.
- **Sin borrado físico** de documentos ni contactos con documentos: se archivan o anulan. Purga solo por retención (§2.9).
- **Reconciliación referencial** nocturna (O-qa-2).
- **Auditoría**: `audit_log` de solo inserción, encadenada por **tenant y ejercicio** con hash de anclaje entre segmentos (purgable por segmentos). Diff completo solo en entidades fiscales; contactos con nombres de campo sin valores; IP con plazo corto (PENDIENTE de Legal).
- **Repositorios**: sin `IRepository<T>` genérico. Los handlers usan el `DbContext` de su módulo. El dominio no depende de EF (configuración Fluent, *complex types* de EF 10 para los VOs, VERIFICADO: https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-10.0/whatsnew). Los riesgos críticos (solo inserción, RLS, `xmin`, concurrencia de cobros) solo se prueban contra PostgreSQL real.

### 2.7 Comunicación entre módulos y trabajos en segundo plano
- **Síncrona**: interfaces de consulta en `.Contracts`. Prohibido leer tablas de otro módulo (excepto el job de reconciliación, con un rol técnico). Composición para el dashboard en `Contelva.Api`.
- **Cálculo bajo demanda** de estimaciones, libros, pendientes y "Disponible", lo que da *read-your-writes*. *Snapshot* solo al presentar un periodo, por trazabilidad: guarda la versión de reglas y las entradas.
- **Una única tabla `jobs`** (`type`, `payload`, `tenant_id`, `run_at`, `attempts`, `status`, `last_error`) insertada en la misma transacción que el cambio, consumida con `FOR UPDATE SKIP LOCKED` por un `BackgroundService` y con un *scheduler* mínimo para recurrencias. Cubre OCR, alertas, purgas, reconciliación, limpieza de idempotencia y comprobaciones de integridad. Reintentos con *backoff* y estado `dead`. Los handlers de *jobs* son idempotentes.
- Sin bus de eventos, outbox de *integration events* ni inbox en el MVP. Se introducirán cuando aparezca el primer efecto externo que lo justifique (fase 2: envío a la AEAT o email transaccional por evento).
- **Sin MediatR** (RPL 1.5 o comercial desde v13, VERIFICADO: https://www.jimmybogard.com/automapper-and-mediatr-commercial-editions-launch-today/), **sin AutoMapper** y **sin Hangfire** (LGPLv3 o comercial, VERIFICADO: https://www.hangfire.io/licenses.html). Minimal APIs con handlers propios (`internal sealed`, `HandleAsync`) y endpoint filters para validación e idempotencia. Mediator (MIT, VERIFICADO: https://github.com/martinothamar/Mediator) queda como alternativa aceptable si hiciera falta un *pipeline* que no cubran los filtros. Hoy no hace falta.
- Wolverine (MIT): descartado en el MVP y cancelado su *spike*. Sin outbox de eventos ya no aporta frente a la tabla `jobs`.

### 2.8 Multi-tenancy y seguridad de datos
- Columna `tenant_id` en todas las tablas de negocio, **filtro de consulta con nombre `"Tenant"`** de EF 10 (VERIFICADO) y asignación automática al guardar.
- **RLS de PostgreSQL**: *spike* de ≤ 8 h en el sprint 1 de M1 con los criterios de QA:
  - (a) dos tenants intercalados sobre la misma conexión física, sin fugas;
  - (b) comportamiento *fail-closed* si no hay `app.tenant_id`;
  - (c) el rol de la aplicación no es propietario y no tiene `BYPASSRLS`;
  - (d) no hay arrastre tras un error.

  Si sale en verde, RLS en M1. Si no, ADR con controles compensatorios y RLS como bloqueante de M2. **No hay datos reales sin RLS.**
- Tests negativos BOLA por endpoint (obligatorios en M1) y test de arquitectura que exige el filtro.
- Los *jobs* entre tenants (purga, reconciliación) se ejecutan con un rol técnico explícito y auditado.

### 2.9 Retención y supresión
- `retainUntil` **por documento**, calculado por `Taxation` según la fórmula de Fiscal (O-fiscal-5): `max(31/12/N+6; regularización + 4; 10 años si hay compensaciones o deducciones pendientes)`, más `legalHold`. La fórmula exacta queda pendiente de la decisión humana C7 (Legal propone 31/12 de N+7).
- Baja de la cuenta: estado `Blocked` (art. 32 LOPDGDD, citado por Legal), con exportación y lectura auditada solamente. Purga por un *job* al vencer el plazo, por segmentos de auditoría.

### 2.10 Contrato de API y sesión
- REST con Minimal APIs, **OpenAPI 3.1 de serie** y **validación integrada `AddValidation()`** (VERIFICADO, release notes de ASP.NET Core 10). FluentValidation descartado.
- Importes como string decimal (`Amount`, `Decimal6`), fechas fiscales como `YYYY-MM-DD` y ProblemDetails (RFC 9457) con `type` estables.
- Concurrencia: `xmin` como `uint` con `IsRowVersion()` (VERIFICADO: https://www.npgsql.org/efcore/modeling/concurrency.html), `ETag` + `If-Match` obligatorio (412) y `version` en los DTO. Los errores 40001/40P01 con el proveedor 10.x se tratan de forma explícita.
- Idempotencia: `Idempotency-Key` por intención en los POST con efecto económico, en una tabla con `UNIQUE (tenant_id, key)`.
- Subida de documentos: original sin compresión (límite de tamaño, p. ej. 15 MB, PENDIENTE de UX) mediante PUT prefirmado, `CompleteUpload` con validación en servidor, original restringido y derivado sin EXIF para OCR y vista. El SHA-256 lo calcula el servidor. El estado del OCR se consulta por *polling* con *backoff*.
- **Sesión**: ASP.NET Core Identity con cookie `HttpOnly; Secure; SameSite=Strict` en el mismo origen (BFF sin IdP externo), antiforgery con `XSRF-TOKEN`, **passkeys y TOTP** de serie en .NET 10 (VERIFICADO), 401/403 sin redirección en la API (VERIFICADO) y reautenticación en acciones sensibles. Duende BFF descartado por ser comercial (VERIFICADO: https://duendesoftware.com/products/bff). MFA obligatoria en `prod`, opcional en la cuenta demo.
- Puertos: `IDocumentStorage`, `IDocumentDataExtractor` (un adaptador en producción y `FakeExtractor`), `IFiscalQrReader` (local), `IEmailSender` y `TimeProvider`. En la fase 2: `IFiscalReportingGateway` y `IBankFeed`. Sin abstraer: EF Core, `ILogger` y la configuración.

### 2.11 Fase 2 (emisión) sin rediseño
`InvoiceSeries` con contador transaccional (`UPDATE … SET next_value = next_value + 1 RETURNING`, nunca `SEQUENCE`, VERIFICADO: https://www.postgresql.org/docs/current/functions-sequence.html), `Invoice` emitida inmutable, `BillingRecord` como agregado separado dentro de `Invoicing` (cadena por obligado), `billing_record_submissions` de solo inserción, `IFiscalReportingGateway`, outbox de eventos y proformas. Los campos del modelo se nombran según EN 16931; la implementación UBL va en esta fase.

### 2.12 Calidad (coordinado con QA)
- Unit (xUnit v3), golden YAML (solo `expert-approved` bloquea) y PBT (CsCheck) para `Money`, tolerancias y cobros.
- Integración con PostgreSQL 18 real (Testcontainers): solo inserción y `42501`, RLS, `xmin`, concurrencia de cobros e idempotencia.
- Contrato OpenAPI (snapshot), ArchUnitNET y Stryker nocturno (Taxation + Money).
- Reglas de ArchUnitNET:
  - un módulo solo referencia `.Contracts` ajenos, `SharedKernel` y `BuildingBlocks`;
  - `Domain` no depende de EF ni de ASP.NET Core;
  - tipos fiscales solo en `Taxation` o `SharedKernel`;
  - ningún `DbContext` fuera de su módulo;
  - prohibidos MediatR, AutoMapper, FluentAssertions ≥ 8 y Hangfire;
  - sin `double`/`float` en `Domain`.
- Gate "cambio fiscal sin caso": rutas `src/Modules/Taxation/**` y `Rules/**`.

### 2.13 Hitos y estimación de fundaciones (SUPUESTO, h probables)
- **M1 demo TFM** (datos sintéticos, OCR simulado por defecto, sin AEAT): fundaciones y calidad ≈ **115–145 h**. Incluye CI con Testcontainers, `jobs`, idempotencia, solo inserción, auditoría, filtro de tenant, tests BOLA, ArchUnitNET, contrato OpenAPI, golden y PBT, Identity con cookie y *spike* de RLS. Baja respecto a R2 (130–160) al quitar outbox, inbox y *spike* de Wolverine.
- **M2 puerta de producción** ≈ **80–110 h**: RLS (si no entró en M1), MFA obligatoria, antivirus, KMS, WORM y *object lock*, restauración probada, ZAP, Sentry en la UE, purga y bloqueo. La EIPD y el asesor quedan fuera de las horas de desarrollo.

---

## 3. Puntos aún en conflicto (para R4)

| # | Conflicto | Partes | Mi postura final | Criterio de decisión en R4 |
|---|---|---|---|---|
| 1 | RLS en M1 o en M2 | Legal (M1) frente a Producto y Arquitectura | *Spike* de ≤ 8 h en el sprint 1. Si pasa, M1; si no, ADR y bloqueante de M2. Nunca datos reales sin RLS. | Seguridad (alto) frente a coste: el resultado del *spike* decide, no la opinión. |
| 2 | Proformas en el MVP | Legal sí; Producto, UX y Fiscal (riesgo O-fiscal-7) no | **Cambio de postura: fuera del MVP** (Could). No responden a J1–J4, añaden el riesgo de confusión con una factura (Legal R1 riesgo 7) y su coste de arquitectura es nulo si se aplazan. | Cumplimiento legal y simplicidad de uso. |
| 3 | Edición de facturas registradas | Fiscal (solo rectificativa, edición con motivo) frente a mi R2 (editable con el periodo abierto) | Consolidado en §2.4: revisiones de solo inserción con motivo mientras el periodo está `Open`; con `Filed`, solo rectificativa o anulación. Creo que satisface a ambos. | Corrección financiera y art. 29.2.j LGT; confirmación de Legal. |
| 4 | Perfil fiscal del MVP (exentos, ED normal, ISP recibida) | Fiscal frente a Producto | Lista cerrada mínima. Exentos fuera (Fiscal ya lo acepta). ED normal **dentro** si solo cambia la provisión de difícil justificación (coste marginal en `TaxRule`). ISP recibida **dentro** como `TaxKind` (coste bajo y necesario para el segmento). | Corrección fiscal para el segmento P1 y coste por regla con golden. |
| 5 | Saldo manual en "Disponible para ti" | Fiscal y UX (opcional) frente a Frontend (no) | La arquitectura soporta ambos (ancla opcional en Treasury). Recomiendo el ancla opcional con fecha y, sin ella, la etiqueta "Cobrado neto". | Validación con usuarios (H1 de Producto). |
| 6 | Fórmula de retención | Legal (31/12 de N+7, ampliable a 10) frente a Fiscal (por documento) | Neutral: `retainUntil` por documento como dato, con la fórmula de Fiscal por defecto. | Asesoría legal; coste nulo en arquitectura. |
| 7 | Riesgo residual de carrera entre cobro y revisión que baja el total | QA (eventos) frente a Producto (sin eventos) | Validación síncrona en ambos sentidos más reconciliación nocturna. La concurrencia real por tenant es mínima (un autónomo) y la doble acción la cubre la idempotencia. | Corrección financiera frente a complejidad. Si R5 encuentra un escenario realista, se pasa a un bloqueo compartido por documento. |

---

## 4. Decisiones para aprobación humana (área de arquitectura, priorizadas)

1. **Facturas registradas con cabecera inmutable más revisiones de solo inserción** (corrección con motivo solo con el periodo `Open`) y `REVOKE UPDATE/DELETE` sobre las tablas fiscales.
2. **RLS**: *spike* de ≤ 8 h en el sprint 1 de M1 con los criterios de QA. Con resultado negativo, ADR y bloqueante de M2. Prohibido cargar datos reales sin RLS.
3. **Cálculo bajo demanda y una única tabla `jobs` transaccional**, sin bus de eventos ni outbox de eventos en el MVP; cancelar el *spike* de Wolverine.
4. **Sin MediatR, AutoMapper, Hangfire ni FluentValidation**: Minimal APIs, handlers propios y `AddValidation()` de .NET 10.
5. **Sesión**: Identity con cookie en el mismo origen, passkeys y TOTP, sin Duende. MFA obligatoria en `prod` y opcional en la cuenta demo.
6. **Proformas fuera del MVP.**
7. **Estimación de fundaciones**: M1 ≈ 115–145 h y M2 ≈ 80–110 h, para que Producto recalcule con hitos.
8. **Catálogo `TaxRule` como dato versionado en el repositorio**, sin edición en caliente.
9. **.NET 10 LTS, EF Core 10, Npgsql 10 y PostgreSQL 18**, con migración a .NET 12 LTS planificada en 2028.
