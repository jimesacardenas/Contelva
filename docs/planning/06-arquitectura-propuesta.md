# 06 · Arquitectura propuesta

> Proyecto: **Contelva**. Fase: planificación (sin código). Fecha: 2026-10-23.
> Autor: arquitectura-dotnet (comité). Estado: **pendiente de aprobación humana**.
> Fuentes de planificación: registro vigente y trazabilidad de decisiones en `16-decisiones-arquitectonicas.md`; propuesta de producto en `02-vision-producto.md`; interfaz y experiencia en `09-propuesta-gui-ux.md`; referencias verificadas en `17-referencias-verificadas.md`.

> **Ruta y estado documental:** consulta el [README](../../README.md) para la entrada al proyecto y la [guía de demo TFM](18-despliegue.md) para el entorno previsto. Esta arquitectura es una propuesta de planificación, no implementación; el registro actual de decisiones es `16-decisiones-arquitectonicas.md`, incluidas sus enmiendas E-01..E-08, que prevalecen donde haya conflicto. La arquitectura se mantiene como propuesta de planificación y el registro vigente es `16-decisiones-arquitectonicas.md`.

El modelo de dominio y datos está en `08-modelo-dominio-datos.md`. Las enmiendas aprobadas al final de `16-decisiones-arquitectonicas.md` prevalecen sobre textos anteriores de ADR y propuestas de debate en los puntos que cubren; no convierten todos los detalles técnicos de este documento en decisiones aprobadas.

> **Nota (E-06, 2026-10-23):** tras E-06, `Treasury` se integra en `Invoicing`; donde diga `Treasury` léase `Invoicing` (cobros). Quedan 6 módulos y 12 proyectos de producción. Las enmiendas E-01..E-08 de `16-decisiones-arquitectonicas.md` (sección final) prevalecen sobre este documento; en particular, E-03 difiere a M2 el antivirus, el ADR de KMS, el rol de purga y la cadena hash segmentada, y elimina el tenant efímero de la demo.

---

## 1. Resumen

| Aspecto | Decisión | ADR |
|---|---|---|
| Estilo | Monolito modular, DDD pragmático, Vertical Slices y Clean como regla de dependencias | ADR-007 |
| Alcance de ingresos | Contelva **no emite** facturas en el MVP: registra las emitidas en otro sistema | ADR-001 |
| Plataforma | .NET 10 LTS, ASP.NET Core 10, EF Core 10, Npgsql 10, PostgreSQL 18 | ADR-007 |
| Módulos | `Accounts`, `Contacts`, `Invoicing` (incluye cobros, antes `Treasury`), `Expenses`, `Taxation`, `Notifications` (6 módulos, E-06) | ADR-007 |
| Persistencia | Una BD, un schema y un `DbContext` por módulo, **unidad de trabajo por petición** con conexión y transacción compartidas | ADR-007, ADR-010 |
| Integridad | Tablas fiscales de solo inserción, bloqueos asesores por documento y periodo, ETag = número de revisión | ADR-003, ADR-010 |
| Segundo plano | Una tabla `jobs` transaccional con *lease* | ADR-008 |
| Multi-tenant | `tenant_id`, filtro con nombre de EF Core, FKs compuestas y RLS (*spike* en el sprint 1) | ADR-009 |
| Frontend | Angular 22 con la SPA servida por la API en el mismo origen (BFF con cookie) | ADR-013, ADR-014 |

### Versiones de plataforma (VERIFICADO el 2026-10-23)

| Componente | Versión | Soporte | Fuente |
|---|---|---|---|
| .NET / ASP.NET Core | 10 (LTS), parche 10.0.13 | hasta el 14-11-2028 | https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core |
| EF Core | 10.0.x | hasta el 10-11-2028 | https://learn.microsoft.com/en-us/ef/core/what-is-new/ |
| Npgsql.EntityFrameworkCore.PostgreSQL | 10.0.x (10.0.3 a 10-07-2026) | — | https://www.nuget.org/packages/Npgsql.EntityFrameworkCore.PostgreSQL |
| PostgreSQL | 18 (18.6) | EOL el 14-11-2030 | https://www.postgresql.org/support/versioning/ |
| Angular | 22.x | activo hasta 2027-06, LTS hasta 2028-06 | https://angular.dev/reference/releases |

No se usan .NET 8/9 (fin de soporte el 10-11-2026) ni .NET 11 (RC2, será STS). La migración a .NET 12 LTS se planifica en 2028 (SUPUESTO: cadencia anual).

---

## 2. Vista de contexto

```mermaid
flowchart LR
  U[Autónomo<br/>navegador móvil/escritorio] -->|HTTPS, cookie HttpOnly| API[Contelva.Api<br/>SPA + API REST mismo origen]
  API --> DB[(PostgreSQL 18<br/>schema por módulo)]
  API --> OBJ[(Almacenamiento de objetos UE<br/>original + derivado, SSE-KMS)]
  W[Worker de jobs<br/>mismo binario] --> DB
  W --> OCR[Extractor OCR<br/>FakeDocumentDataExtractor en M1/demo<br/>proveedor UE en M2]
  W --> AV[Antivirus M2<br/>ClamAV contenedor aparte]
  W --> MAIL[Proveedor de email<br/>plazos fiscales]
  API -.fase 2.-> AEAT[AEAT VERI*FACTU / SPFE]
```

- **Un solo binario** con dos roles de proceso: API (con la SPA estática) y worker de `jobs`. Se pueden desplegar como dos instancias del mismo binario con distinta configuración. El worker usa una **cadena de conexión distinta** cuando necesita el rol técnico (ADR-009).
- Despliegues `demo` y `prod` **físicamente separados** (ADR-014). El `demo` nunca recibe datos reales.

---

## 3. Módulos y límites

| Módulo | Responsabilidad en el MVP | Fuera del MVP | Agregados principales |
|---|---|---|---|
| `Accounts` | Tenant (autónomo), **NIF único e inmutable por tenant**, perfil fiscal con fecha de efecto, `UserTenantMembership` N:M (sin interfaz multi-tenant), bloqueo de perfiles no soportados (ADR-004) | Acceso de gestorías | `Tenant`, `TaxpayerProfile` |
| `Contacts` | Clientes y proveedores, TaxId validado; se archivan, no se borran | VIES y consulta a la AEAT | `Contact` |
| `Invoicing` | **Facturas emitidas registradas** (en otro sistema): manual, PDF con QR VERI*FACTU, OCR; ordinaria o rectificativa (por diferencias o por sustitución); anulación registrada | Emisión (`InvoiceSeries`, `Invoice`, `BillingRecord`), proformas, UBL | `RegisteredIssuedInvoice` |
| `Expenses` | Documentos recibidos (subida, extracción, revisión), gastos confirmados, deducibilidad propuesta y confirmada | Buzón de email | `ExpenseDocument`, `Expense` |
| `Treasury` *(→ integrado en `Invoicing` por E-06)* | Cobros y pagos (solo inserción), cuentas por cobrar y por pagar, "Cobrado neto"; "Disponible para ti" con saldo declarado **en M2** (ADR-006) | Conciliación bancaria AISP | `Settlement`, `ReceivableAccount`, `PayableAccount`, `CashBalanceAnchor` (M2) |
| `Taxation` | **Único dueño de la lógica fiscal**: catálogo `TaxRule` versionado, validador de documentos, estimación del 303 y del 130 bajo demanda, reservas, `TaxPeriod` (cierre automático), `TaxFiling` (lo declarado), calendario fiscal, `retainUntil` | Otros regímenes, presentación telemática (fuera) | `TaxPeriod`, `TaxFiling` |
| `Notifications` | Bandeja de Inicio (máx. 3 tareas) y email de plazos fiscales | Push | `InboxTask` |

**Building blocks** (no son módulos de negocio):
- `Contelva.SharedKernel`: `Money`, la función de redondeo, `Percentage`, `TaxId`, `FiscalPeriod`, `TenantId`, `Result`. **Ninguna regla fiscal.**
- `Contelva.BuildingBlocks`:
  - unidad de trabajo y contexto de tenant;
  - `jobs`, idempotencia, auditoría y `security_events`;
  - bloqueos asesores;
  - adaptadores técnicos (almacenamiento, antivirus, email);
  - purga y reconciliación.

---

## 4. Estructura de la solución (backend)

El repositorio actual contiene documentación de planificación; la estructura de solución propuesta y sus convenciones de módulos se describen en este documento y en `16-decisiones-arquitectonicas.md`.

```
src/
  Contelva.Api/                     composition root, Identity + cookie, antiforgery, SPA estática,
                                    OpenAPI 3.1, endpoints de composición (dashboard), rate limiting
  Contelva.SharedKernel/
  Contelva.BuildingBlocks/
  Modules/
    Accounts/
      Contelva.Accounts/            internal: Domain/  Features/<Slice>/  Infrastructure/
      Contelva.Accounts.Contracts/  interfaces de consulta + DTO públicos
    Contacts/ … Invoicing/ … Expenses/ … Notifications/  (misma forma; Invoicing incluye cobros, E-06)
    Taxation/
      Contelva.Taxation/
      Contelva.Taxation.Contracts/
      Rules/<year>/*.json           catálogo TaxRule versionado (con sourceUrl), cargado por migración/seed
tests/
  Contelva.<Module>.UnitTests       uno por módulo
  Contelva.IntegrationTests         uno solo (Testcontainers + Respawn), carpetas por módulo
  Contelva.ArchitectureTests        ArchUnitNET
  fiscal-cases/<dominio>/<año>/*.yaml   golden (draft | expert-approved)
```

Un slice típico, por ejemplo `Features/RegisterIssuedInvoice/`:
- `RegisterIssuedInvoiceEndpoint`: `MapPost` y metadatos OpenAPI (`Idempotency-Key`);
- `RegisterIssuedInvoiceRequest` / `Response`: DTO y validación con `AddValidation()`;
- `RegisterIssuedInvoiceHandler`: `internal sealed`, `HandleAsync`.

---

## 5. Reglas de dependencia (verificadas con ArchUnitNET)

| # | Regla | Motivo |
|---|---|---|
| D1 | `Contelva.<A>` solo puede referenciar `Contelva.<B>.Contracts`, `SharedKernel` y `BuildingBlocks` | Frontera pública explícita |
| D2 | `*.Contracts` no referencia ningún proyecto interno ni otro `.Contracts`; solo contiene interfaces, DTO y enumerados | Evita ciclos |
| D3 | `*.Domain` no depende de `Microsoft.EntityFrameworkCore`, `Microsoft.AspNetCore`, `*.Infrastructure` ni `*.Features` | Clean (lección 025/09) |
| D4 | `Features` e `Infrastructure` son `internal` | Encapsulamiento |
| D5 | Un `DbContext` solo se usa dentro de su módulo | Sin lecturas cruzadas (lección 025/06) |
| D6 | Tipos con semántica fiscal (`*TaxCalculator*`, `*VatRate*`, `*Reserve*`) solo en `Taxation` o `SharedKernel.Money` | No duplicar lógica fiscal [PM] |
| D7 | Prohibidos `double`/`float` en `Domain` | Exactitud monetaria |
| D8 | Prohibidos `IgnoreQueryFilters`, `FromSqlRaw`, `SqlQuery`, `ExecuteSqlRaw` fuera de la lista blanca (`BuildingBlocks.Purge`, `BuildingBlocks.Reconciliation`); toda nueva entrada requiere CODEOWNERS | R5 A-16 |
| D9 | Paquetes prohibidos: MediatR (cualquier versión), AutoMapper ≥ 15, FluentAssertions ≥ 8, Hangfire, NBomber, Duende BFF, iText, Moq | Licencias (ADR-007, R5 L-01) |
| D10 | `EnableRetryOnFailure` prohibido en la configuración de los `DbContext` | Incompatible con la transacción compartida (ADR-010) |

Complementos fuera de ArchUnitNET:
- test SQL de catálogo que falla si existe una FK entre schemas distintos;
- test de privilegios (`information_schema.role_table_grants`) contra la lista versionada de tablas mutables (R5 A-14).

---

## 6. Comunicación entre módulos

- **Síncrona y en proceso**, siempre a través de interfaces de `.Contracts`. Ejemplos:
  - `IIncomeQueries.GetReceivable(documentId)`;
  - `ITaxRuleCatalog.GetValidRates(date)`;
  - `ITaxDocumentValidator.Validate(...)`;
  - `ITaxPeriodQueries.GetLockState(tenant, period)`;
  - `ITaxationReserveQueries.ComputeReserves(tenant, date)`.
- Las referencias a IDs de otro módulo se **validan en el handler** contra el tenant actual con una consulta de `.Contracts`. Si no existe para ese tenant, la respuesta es **404** (R5 A-09).
- **Sin eventos de integración, outbox ni inbox en el MVP** (ADR-007, ADR-008). Los eventos de dominio, si se usan, son internos al agregado y se despachan en la misma transacción.
- **Composición para la UI:** endpoints en `Contelva.Api` (por ejemplo `GET /api/dashboard`) que llaman a varias interfaces `.Contracts` en una sola petición. Nunca leen tablas.
- **Los efectos asíncronos** (OCR, email, purgas) se encolan como filas de `jobs` en la transacción de la petición.

```mermaid
flowchart TB
  subgraph Petición HTTP = 1 unidad de trabajo
    H[Handler del slice] --> C1[DbContext del módulo]
    H --> Q[.Contracts de otro módulo]
    Q --> C2[DbContext del otro módulo]
    H --> J[jobs]
    H --> AU[audit_log]
    H --> ID[idempotency_records]
  end
  C1 & C2 & J & AU & ID --> TX[(una NpgsqlConnection<br/>una NpgsqlTransaction)]
```

---

## 7. Transacciones y concurrencia

### 7.1 Unidad de trabajo por petición (ADR-010)

- Un *middleware* o endpoint filter de `BuildingBlocks` abre **una `NpgsqlConnection` y una `NpgsqlTransaction` por petición**. Todos los `DbContext` del *scope* se crean con `UseNpgsql(connection)` y `Database.UseTransaction(tx)`. `jobs`, auditoría e idempotencia escriben por esa misma conexión.
  - VERIFICADO: EF Core solo comparte una transacción entre contextos que comparten conexión y transacción, y el control manual de transacciones es incompatible con las estrategias de reintento implícitas — https://learn.microsoft.com/en-us/ef/core/saving/transactions (citado por R5 A-03).
- Las peticiones GET también se ejecutan en una transacción de solo lectura, para que `set_config('app.tenant_id', …, true)` (RLS) sea local a la transacción.
- **Reintentos:** sin `EnableRetryOnFailure`. Ante errores transitorios (40001 serialización, 40P01 *deadlock*, pérdida de conexión), el filtro de borde **reejecuta el handler completo** con la misma `Idempotency-Key`, como máximo 2 veces. Con el proveedor Npgsql 10.x hay que tratar `PostgresException` de forma explícita; desde la versión 11 llegan como `DbUpdateConcurrencyException` (VERIFICADO: https://www.npgsql.org/efcore/modeling/concurrency.html).

### 7.2 Bloqueos asesores (ADR-003, ADR-010)

| Clave | Quién la toma | Protege |
|---|---|---|
| `doc:{tenant}:{documentId}` | registrar/revisar/anular una factura registrada; registrar/anular un cobro o pago; confirmar/revisar un gasto | Σ cobros ≤ total vigente (R5 A-02); revisiones concurrentes |
| `period:{tenant}:{year}Q{q}` | toda escritura con efecto fiscal cuya `accrualDate` (o `paymentDate` si es de caja) cae en ese trimestre, **para el periodo anterior y el nuevo** si cambia la fecha; registrar una `TaxFiling`; el job de cierre automático | "lo declarado no cambia en silencio" (R5 A-01) |

- Implementación: `SELECT pg_advisory_xact_lock(hashtextextended(<clave>, 0))` como primeras sentencias de la transacción (VERIFICADO: https://www.postgresql.org/docs/18/explicit-locking.html#ADVISORY-LOCKS, citado por R5).
- **Orden fijo para evitar interbloqueos:** primero el documento y después los periodos en orden ascendente.
- Las lecturas cruzadas (por ejemplo, el total vigente desde Treasury) se hacen **después** de tomar el bloqueo.

### 7.3 Concurrencia optimista e idempotencia

- **Documentos fiscales** (solo inserción con revisiones): `ETag` = `revision_no` vigente. La revisión nueva se inserta con `revision_no = If-Match + 1` bajo `UNIQUE (tenant_id, document_id, revision_no)`. Una violación 23505 se traduce en **412** (R5 A-04).
- **Tablas mutables** (contactos, perfil, preferencias): `xmin` mapeado a `uint` con `IsRowVersion()` → `ETag`; un `If-Match` obsoleto da **412**.
- **409** para conflictos de estado de negocio (documento anulado, periodo bloqueado).
- **`Idempotency-Key`** obligatoria en todo POST con efecto económico o documental:
  - unicidad `UNIQUE (tenant_id, user_id, method, route_template, key)`;
  - huella SHA-256 del cuerpo canónico (otro cuerpo con la misma clave → 422; en curso → 409);
  - respuesta almacenada (estado y cuerpo);
  - TTL de 24 h, purgado por `jobs`;
  - escrita en la **misma transacción** que el efecto (R5 A-11).
- Contrato con el frontend: la clave es un UUID por **intención del usuario**, reutilizado en los reintentos.

---

## 8. Persistencia

- **PostgreSQL 18**, un schema por módulo (`accounts`, `contacts`, `invoicing`, `expenses`, `taxation`, `notifications`; las tablas de cobros van en `invoicing`, E-06) más `platform` para `jobs`, `idempotency_records`, `audit_log`, `security_events` e `integrity_findings`.
- **Sin FKs entre schemas.** Dentro de cada schema, **FKs compuestas** `(tenant_id, x_id) → (tenant_id, id)` (R5 A-09). Las referencias entre módulos se validan en el handler y se reconcilian cada noche: los huérfanos se **alertan** (`integrity_findings` y aviso al operador), nunca se borran, y un huérfano entre tenants se trata como incidente de seguridad (R5 A-15).
- **Claves:** UUIDv7 (`Guid.CreateVersion7()` → `uuidv7()` con `SetPostgresVersion(18, 0)`; VERIFICADO: https://www.npgsql.org/efcore/release-notes/10.0.html).
- **Solo inserción** en tablas fiscales:
  - el rol `contelva_app` tiene `GRANT SELECT, INSERT`;
  - trigger de segunda capa;
  - la única excepción es `DELETE` por el rol `contelva_purge` (`NOLOGIN`, asumido con `SET ROLE` solo desde el job de purga), si `retain_until < current_date` y no hay `legal_hold`, comprobado **en el trigger** (R5 A-05);
  - test que espera `42501` para `contelva_app`.
- **Migraciones:** *bundle* de EF (`dotnet ef migrations bundle`) en un paso de despliegue con el rol `contelva_migrator`, nunca al arrancar. Una tabla de historial por schema (`MigrationsHistoryTable("__ef_history", "<schema>")`) y `ALTER DEFAULT PRIVILEGES` por schema (R5 A-14, SUPUESTO sobre la API exacta).
- **Repositorios:** sin `IRepository<T>`. Los handlers usan el `DbContext` de su módulo. Los VOs se mapean como *complex types* de EF Core 10 (VERIFICADO: https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-10.0/whatsnew).
- **Precisión:** importes `numeric(18,2)`; precio unitario y cantidad `numeric(18,6)`; tipos y porcentajes `numeric(7,4)`.

Detalle de tablas y restricciones: `08-modelo-dominio-datos.md`.

---

## 9. Trabajos en segundo plano (ADR-008)

- **Tabla única** `platform.jobs`:
  - `id`, `tenant_id`, `type`, `payload` (sin datos personales o purgado a los 30 días);
  - `run_at`, `status ∈ {queued, running, done, dead}`;
  - `attempts`, `max_attempts`, `locked_until`, `locked_by`, `last_error`, `dedup_key`.
- **Toma de trabajo** con *lease*, incrementando `attempts` al tomarlo (VERIFICADO sobre `SKIP LOCKED`: https://www.postgresql.org/docs/18/sql-select.html#SQL-FOR-UPDATE-SHARE):

  ```sql
  UPDATE platform.jobs SET status='running', locked_until=now()+interval '5 min',
         locked_by=@worker, attempts=attempts+1
  WHERE id = (SELECT id FROM platform.jobs
              WHERE status='queued' AND run_at <= now()
              ORDER BY run_at FOR UPDATE SKIP LOCKED LIMIT 1)
  RETURNING *;
  ```

- **Recolector:** los `running` con `locked_until < now()` vuelven a `queued`. Si `attempts ≥ max_attempts`, pasan a `dead`. Tablero mínimo de trabajos muertos.
- **Sin transacciones largas:** la llamada externa (OCR, email) se hace **fuera** de la transacción de toma. El resultado se guarda en una transacción nueva.
- **Efectos externos idempotentes:** tabla `job_effects (job_id, effect_key)`; el email de plazos usa la clave natural `(tenant, obligación, periodo)`. Se acepta *at-least-once* y se documenta.
- **Contexto de tenant obligatorio:** el worker abre un *scope* con `ITenantContext = job.tenant_id` antes de invocar el handler (test obligatorio). Los trabajos entre tenants (purga, reconciliación) usan un rol técnico y su propia cadena de conexión.
- **Tipos en el MVP:**
  - `ScanDocument`;
  - `DeriveDocument`;
  - `ExtractDocument`;
  - `SendDeadlineEmail`;
  - `AutoLockTaxPeriods`;
  - `PurgeExpired`;
  - `ReconcileReferences`;
  - `ScrubDocuments`;
  - `CleanupIdempotency`;
  - `CleanupDemoTenants`.

---

## 10. Integraciones (puertos)

| Puerto | Adaptadores | Hito | Notas |
|---|---|---|---|
| `IDocumentStorage` | S3 compatible en la UE; disco local en desarrollo | M1 | Objeto escrito **antes** que la fila (clave = UUID); los objetos sin fila se limpian a las 24 h (R5 K-02). SSE con KMS del proveedor (ADR-012) |
| `IMalwareScanner` | ClamAV en contenedor aparte (GPL, sin enlazado), *fail-closed* con *timeout* | **M2** (ADR-012, E-03) | Test EICAR |
| `IDocumentDataExtractor` | `FakeDocumentDataExtractor` (M1/demo); proveedor elegido por benchmark en M2 (candidato Azure AI Document Intelligence en región UE frente a una alternativa europea) | M1 (Fake), M2 (real) | Un solo extractor en producción. Si el elegido es generativo, se aplican las defensas OWASP LLM desde la selección (R5 S-07) |
| `IFiscalQrReader` | Lector local (ZXing.Net, Apache-2.0, licencia PENDIENTE de verificar) | M1 | El QR prevalece sobre el OCR en NIF, número, fecha y total |
| `IEmailSender` | Proveedor transaccional | M1 | Solo plazos fiscales |
| `TimeProvider` | Plataforma / `FakeTimeProvider` | M1 | Sin `IClock` propio |
| `IFiscalReportingGateway` | AEAT VERI*FACTU o proveedor certificado | Fase 2 | ADR-001 |
| `IBankFeed` | Agregador AISP | Posterior | — |

**Subida de documentos** (ADR-012):
1. Multipart **a través de la API**, límite de 15 MB (`RequestSizeLimit` y `MultipartBodyLengthLimit`).
2. Lista cerrada de formatos (JPEG, PNG y PDF; HEIC excluido en M1 según R-01 de `16-decisiones-arquitectonicas.md`), validación por *magic bytes* y límite de megapíxeles y de páginas **antes** de decodificar.
3. SHA-256 calculado en el servidor.
4. Antivirus (en M2, E-03).
5. PDF analizado sin ejecutar JavaScript (PdfPig, Apache-2.0): se rechazan `/JavaScript`, `/OpenAction`, `/EmbeddedFiles` y `/Launch`.
6. Derivado sin EXIF generado en un job con límites de memoria y tiempo.

**Descarga:** solo por la API (`GET /documents/{id}/content`, autorizada por tenant), con `Content-Disposition: attachment` y `X-Content-Type-Options: nosniff`. Sin URL prefirmadas en el MVP (R-02 de `16-decisiones-arquitectonicas.md`).

---

## 11. Contrato de API

- **REST + OpenAPI 3.1** generado por ASP.NET Core 10 (VERIFICADO: https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0). El snapshot del spec se versiona y su diff bloquea el PR (QA).
- **Importes:** string decimal canónico (`Amount`: `^-?\d+\.\d{2}$`; `Decimal6`: hasta 6 decimales), con un `JsonConverter` global y un *schema transformer*. Un test de contrato falla si un importe aparece como `number`.
- **Fechas fiscales:** `YYYY-MM-DD` (`DateOnly`). Timestamps en UTC.
- **Errores:** ProblemDetails (RFC 9457) con `type` estables (`/errors/stale-version`, `/errors/period-locked`, `/errors/duplicate-invoice`…).
- **Cabeceras declaradas en el spec:** `If-Match` (obligatoria en comandos de edición), `ETag`, `Idempotency-Key`. Los DTO de lectura incluyen `version`.
- **Cifras fiscales:** incluyen `calculatedAt` y `isEstimate = true`.
- **Estado asíncrono** (OCR): *polling* con *backoff* (1, 2, 4 y 8 s), con corte a los 60 s en el estado "Está tardando; puedes rellenarlo a mano" (R5 A-08).

---

## 12. Seguridad de la arquitectura

Resumen; los controles completos están en `12-seguridad-y-pruebas.md`.

- **Sesión** (ADR-014): ASP.NET Core Identity con cookie `HttpOnly; Secure; SameSite=Lax` en el mismo origen; sin tokens en el navegador. MFA TOTP o passkeys (soportadas por Identity en .NET 10, VERIFICADO) obligatoria en producción; reautenticación en acciones sensibles; 30 min de inactividad y 12 h absolutas. Los endpoints con cookie devuelven 401/403 sin redirigir (VERIFICADO, release notes de ASP.NET Core 10).
- **Antiforgery explícito:** filtro de grupo en `/api` que valida todos los métodos no seguros, **incluido DELETE**; `HeaderName = "X-XSRF-TOKEN"`; cookie `XSRF-TOKEN` renovada tras el login; `Content-Type: application/json` exigido en los comandos. El antiforgery automático de Minimal APIs solo cubre formularios (R5 S-03, con fuente Microsoft Learn; `r5-resolucion-coordinador.md` lo deja PENDIENTE).
- **Tenant por petición:** el tenant activo se valida contra `UserTenantMembership` en cada petición, no solo en la cookie (R5 A-16).
- **Rate limiting** nativo (`AddRateLimiter`), más fuerte en la demo.
- **CSP** emitida por la API (detalle en el §15).

---

## 13. Escalabilidad

| Dimensión | Supuesto | Diseño |
|---|---|---|
| Volumen por tenant | < 5.000 documentos/año; ~35.000 revisiones en 7 años (SUPUESTO) | Cálculo bajo demanda; índices con prefijo `tenant_id`; tabla `current_revision` (§08) |
| Número de tenants | Cientos en M2, miles después | API stateless escalable en horizontal; varios workers con `SKIP LOCKED` |
| OCR | 30 documentos/usuario/mes (SUPUESTO de Producto) | Asíncrono por `jobs`; candidato a extracción como servicio si crece |
| Disparadores para cambiar | p95 de lectura > 500 ms (objetivo de QA) o > ~10 jobs/s sostenidos (IA) | Réplica de lectura, particionado por `tenant_id` o broker. Ninguno en el MVP |

---

## 14. Estrategia de pruebas del backend

Resumen; el detalle (herramientas, umbrales y DoD) está en `12-seguridad-y-pruebas.md`.

| Capa | Qué prueba | Herramienta (VERIFICADO por QA) | Gate |
|---|---|---|---|
| Unit de dominio | `Money`, redondeo, tolerancias, máquinas de estado, reglas fiscales | xUnit v3 + AwesomeAssertions | PR |
| Golden fiscal | Casos YAML con `legalBasis`; solo `expert-approved` bloquea; job "cambio fiscal sin caso" sobre `src/Modules/Taxation/**` | xUnit `[Theory]` | PR |
| PBT | Σ cobros ≤ total; un documento sin confirmar no altera reservas; cada cuota cuenta una vez; R303 bajo demanda = `TaxFiling` en periodos bloqueados salvo ajustes marcados | CsCheck 4.9.x | PR |
| Integración | PostgreSQL 18 real: `42501`, trigger de purga, RLS (a–h), bloqueos asesores (cobro frente a revisión; revisión frente a `FileTax`), 412 por `revision_no`, idempotencia, atomicidad de la unidad de trabajo (fallo tras el primer `SaveChanges` → 0 filas), *lease* de `jobs`, BOLA de lectura **y escritura** | Testcontainers + Respawn + WebApplicationFactory, **un solo proyecto** | PR (< 10 min, SUPUESTO) |
| Contrato | Snapshot de OpenAPI; ningún importe como `number` | Verify | PR |
| Arquitectura | Reglas D1–D10, FK entre schemas, privilegios | ArchUnitNET + SQL | PR |
| Mutación | `Taxation` (dominio) y `Money` | Stryker.NET | Nocturno; bloquea el release |

Prohibido mockear el `DbContext`. Los puertos externos se prueban con *fakes* escritos a mano.

---

## 15. Frontend (resumen)

Resumen de la propuesta de frontend; la experiencia y los criterios de interfaz están consolidados en `09-propuesta-gui-ux.md` y la decisión vigente de frontend en ADR-013 de `16-decisiones-arquitectonicas.md`.

| Aspecto | Decisión | Evidencia |
|---|---|---|
| Versión | Angular 22.x, TS 6.0, Node 24 LTS, `@angular/build` (esbuild), pnpm | VERIFICADO: https://angular.dev/reference/releases, https://angular.dev/reference/versions |
| Modelo | Standalone, **zoneless**, **OnPush**, signals, `inject()`; lecturas con `httpResource`, escrituras con servicios generados | VERIFICADO: https://angular.dev/guide/zoneless |
| Estado | Un store de signals por feature; el estado del servidor en `httpResource`; **el frontend no calcula impuestos ni totales** | [PM] no duplicar lógica fiscal |
| Formularios | Signal Forms si el changelog oficial los declara estables; si no, Reactive Forms tipados | PENDIENTE |
| UI | Angular Material M3 + CDK tras una fachada `shared/ui`; tokens de UX como única fuente; componentes propios `MoneyAmount`, `MoneyInput`, `ConfidenceField`, `DocumentViewer`, `TaskInboxItem` | `09-propuesta-gui-ux.md` |
| Estructura | Angular CLI en `apps/web`, sin Nx; `core/`, `shared/{ui,format,api}`, `features/` en espejo de los módulos; contenedor-presentacional; Sheriff con plan B `eslint-plugin-boundaries` | VERIFICADO (R5 L-01): Sheriff 0.20.0, *bus factor* 2 |
| Cliente API | Orval (modo `both`) desde el OpenAPI 3.1; Zod en desarrollo y tests; CI falla si el cliente regenerado difiere | VERIFICADO: https://orval.dev/docs/guides/angular |
| Subida | Multipart a la API con XHR (`withXhr()`) para el progreso; **sin compresión ni hash en el cliente**; aviso "Guarda el ticket en papel" | ADR-012 |
| Fuera del MVP | SSR, service worker, cola offline en IndexedDB, push, i18n marcado, pdf.js, SSE | ADR-013, R5 I-01 |
| Sesión | Cookie del BFF; XSRF nativo de `HttpClient`; aviso de expiración 2 min antes | ADR-014 |
| CSP | `default-src 'self'; script-src 'self'; style-src 'self' 'nonce-{n}'; img-src 'self' blob: data:; connect-src 'self'; frame-ancestors 'none'; object-src 'none'; base-uri 'self'; form-action 'self'`; *spike* de compatibilidad con Material | ADR-013 de `16-decisiones-arquitectonicas.md` |
| Rendimiento | Presupuestos initial 400/600 KB; lazy chunks ≤ 150 KB; LCP ≤ 2,5 s, INP ≤ 200 ms, CLS ≤ 0,1 (p75, móvil) | VERIFICADO: https://web.dev/articles/vitals |
| Pruebas | Vitest + Testing Library + fast-check; Playwright contra el backend real; axe (serious/critical bloquea) | `12-seguridad-y-pruebas.md` |

---

## 16. Hitos de arquitectura

| Hito | Contenido técnico |
|---|---|
| **M1 demo TFM** | Todo lo anterior con datos sintéticos, `FakeDocumentDataExtractor`, *spike* de RLS (RLS en M1 si pasa), demo solo con la cuenta de solo lectura restaurada cada noche (sin tenant efímero, E-03), sin AEAT |
| **M2 puerta de producción** | RLS obligatoria, MFA obligatoria, antivirus, ADR de KMS, rol de purga y cadena hash segmentada (E-03), adaptador OCR real, proveedor OCR real tras benchmark, restauración probada, réplica de objetos con *object lock*, EIPD y consulta a la AEAT o al asesor (no son horas de desarrollo), "Disponible para ti" con saldo declarado |
| **Fase 2** | Emisión (`InvoiceSeries` con contador transaccional, `Invoice`, `BillingRecord` encadenado **por NIF obligado**, `IFiscalReportingGateway`), factura electrónica B2B (XML como documento original sin derivado, parser sin DTD/XXE) |

La estimación en horas está en `13-mvp-backlog.md` (ADR-016).
