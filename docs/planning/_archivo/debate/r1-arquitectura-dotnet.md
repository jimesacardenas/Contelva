# R1 — Arquitectura .NET y DDD (clave: `arquitectura-dotnet`)

Producto: **Contelva**. Fecha de referencia: 2026-10-23. Autor: Agente 1 (Arquitectura .NET y DDD).
Leyenda: **VERIFICADO** (fuente consultada hoy, con URL) · **SUPUESTO** (conocimiento previo o inferencia, no comprobado hoy) · **PENDIENTE** (requiere decisión o validación de otro experto o humana).
Distinción: **[REQ]** = requisito existente del brief/prompt maestro · **[REC]** = nueva recomendación de este agente.

---

## 1. Hallazgos con evidencia

### 1.1 Versiones de plataforma

| Componente | Versión recomendada | Soporte | Estado | Fuente |
|---|---|---|---|---|
| .NET | **.NET 10 (LTS)**, parche 10.0.13 (13-10-2026) | Activo hasta **14-11-2028** | VERIFICADO | https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core |
| .NET 8 (LTS) / .NET 9 (STS) | No usar | Fin de soporte **10-11-2026** (en 18 días) | VERIFICADO | misma URL |
| .NET 11 | No usar todavía | RC2 (13-10-2026), GA prevista en noviembre de 2026; versión STS | VERIFICADO (estado RC) | misma URL |
| EF Core | **EF Core 10.0.x** (LTS) | Hasta 10-11-2028; requiere runtime .NET 10 | VERIFICADO | https://learn.microsoft.com/en-us/ef/core/what-is-new/ y https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-10.0/whatsnew |
| Proveedor Npgsql EF | **Npgsql.EntityFrameworkCore.PostgreSQL 10.0.3** (10-07-2026), licencia PostgreSQL; depende de EF Core ≥10.0.4 <11 | — | VERIFICADO | https://www.nuget.org/packages/Npgsql.EntityFrameworkCore.PostgreSQL |
| PostgreSQL | **PostgreSQL 18** (minor 18.6) | EOL **14-11-2030** | VERIFICADO | https://www.postgresql.org/support/versioning/ |
| PostgreSQL 14 | No usar | EOL 12-11-2026 | VERIFICADO | misma URL |

Hallazgos relevantes para el diseño:
- Npgsql EF 10 soporta funcionalidades de PostgreSQL 18: columnas generadas virtuales y traducción de `Guid.CreateVersion7()` a `uuidv7()` con `SetPostgresVersion(18, 0)`. **VERIFICADO** — https://www.npgsql.org/efcore/release-notes/10.0.html. Recomiendo UUIDv7 como clave primaria (orden temporal, buen comportamiento de índices, no expone volumen de negocio como un entero secuencial).
- EF Core 10 introduce **filtros de consulta con nombre** (varios filtros por entidad, desactivables de forma selectiva, p. ej. `"TenantFilter"` y `"SoftDeletionFilter"`). **VERIFICADO** — whatsnew EF Core 10 (URL arriba). Encaja directamente con multi-tenancy.
- EF Core 10 recomienda **complex types** (con semántica de valor) frente a owned entities para table splitting y JSON. **VERIFICADO** — misma URL. Esto permite mapear value objects (`Money`, `Address`, `TaxId`) sin identidad artificial.
- EF Core 10 redacta por defecto las constantes inlined en el log de SQL (protección de datos personales). **VERIFICADO** — misma URL.
- Concurrencia optimista en Npgsql: mapear una propiedad `uint` a la columna de sistema `xmin` con `IsRowVersion()`/`[Timestamp]`. Desde el proveedor 11.0, los fallos de serialización (40001) y deadlocks (40P01) se exponen como `DbUpdateConcurrencyException`. **VERIFICADO** — https://www.npgsql.org/efcore/modeling/concurrency.html. Con el proveedor 10.x hay que tratar `PostgresException` 40001/40P01 explícitamente (**SUPUESTO**, deducido de que el cambio es "desde 11.0").
- Riesgo de calendario: .NET 11 se publica en noviembre de 2026; sería STS. La próxima LTS (.NET 12) llegaría previsiblemente en noviembre de 2027 (**SUPUESTO**, patrón anual de Microsoft). Plan: empezar en .NET 10 y migrar a .NET 12 LTS en 2028, antes del fin de soporte de .NET 10.

### 1.2 Licencias de librerías candidatas

| Librería | Hallazgo | Estado | Fuente |
|---|---|---|---|
| **MediatR** | Desde el 02-07-2025, doble licencia **RPL 1.5** (recíproca) + comercial Lucky Penny. Edición Community gratuita para empresas con ingresos brutos < 5 M USD, educación y entornos no productivos, pero **exige clave de licencia**. Las versiones anteriores a MediatR 13.0 conservan la licencia original (Apache 2.0). | VERIFICADO | https://www.jimmybogard.com/automapper-and-mediatr-commercial-editions-launch-today/ |
| AutoMapper | Mismo cambio de licencia (v15+). | VERIFICADO | misma URL |
| **WolverineFx** | 6.51.3 (23-10-2026), licencia MIT, net9/net10. | VERIFICADO | https://www.nuget.org/packages/WolverineFx |
| **NetArchTest.Rules** | Última versión 1.3.2, publicada el **23-05-2021**; sin actividad desde hace más de 5 años. | VERIFICADO | https://www.nuget.org/packages/NetArchTest.Rules |
| **ArchUnitNET** (TngTech) | 0.13.4, actualizada el **20-08-2026**, Apache 2.0. | VERIFICADO | https://www.nuget.org/packages/TngTech.ArchUnitNET |
| Mediator (source generator, martinothamar) | 3.0.2 (22-03-2026); la licencia no se pudo confirmar desde NuGet. | PENDIENTE | https://www.nuget.org/packages/Mediator.SourceGenerator |

### 1.3 Lecciones del máster aplicadas

- `025-introduccion-a-la-arquitectura-de-software/06-estilos-de-arquitectura-monolito-modular.md`: evitar consultas cruzadas directas entre tablas de módulos distintos (usar eventos internos o proyecciones locales); un bus de eventos in-memory desacopla hoy y facilita extraer módulos mañana; extraer un módulo solo ante ritmos de cambio distintos, escalado asimétrico o autonomía de equipos. Aplicado en §2.6 y §2.10.
- `025-.../08-estilos-de-arquitectura-hexagonal-ports-adapters.md`: nombrar los puertos por función de negocio (`PaymentPort`), no por proveedor (`StripeService`); advierte de que en MVP la estructura completa de capas puede ser sobreingeniería. Aplicado en §2.4.
- `025-.../09-estilos-de-arquitectura-clean-architecture.md`: evitar dominio anémico; DTOs por caso de uso; composition root único; "evaluar siempre el ROI de la abstracción". Aplicado en §2.2 y §2.3.
- `026-aplicando-clean-architecture-con-typescript/03-estructura-de-carpetas-en-un-proyecto-clean.md`: dos sabores (mínima vs. escalable); el dominio nunca importa aplicación ni infraestructura; convenciones de nombres (casos de uso con verbo, adaptadores con sufijo técnico). Aplicado en §2.3.
- `027-arquitecturas-distribuidas-y-comunicacion-entre/04-monolitos-modulares.md`: el peligro no es el monolito sino el acoplamiento interno; extracción solo por necesidad de carga. Aplicado en §2.10.
- `027-.../10-introduccion-al-patron-outbox.md`: atomicidad negocio + evento en la misma transacción; índice en el estado de procesamiento; purga de la tabla outbox; consumidores idempotentes. Aplicado en §2.6.
- `021-buenas-practicas-y-principios-de-diseno/08-dry-kiss-yagni.md`: la duplicación entre dominios distintos puede ser una salvaguarda contra el acoplamiento; YAGNI frente a abstracción prematura. Aplicado en §2.1 (shared kernel mínimo) y §2.4 (sin repositorio genérico).

---

## 2. Propuesta concreta

### 2.1 DDD estratégico: bounded contexts

**[REC] Decisión: 7 módulos de negocio + building blocks técnicos.** Se acepta la hipótesis del brief (monolito modular) con fusiones deliberadas para no sobre-fragmentar.

| Módulo | Responsabilidad | Fusiones / justificación |
|---|---|---|
| `Accounts` | Tenant (autónomo), usuarios y pertenencia, **perfil fiscal** (régimen de IVA, régimen de IRPF, epígrafe IAE, domicilio fiscal, recargo de equivalencia, series por defecto) | Fusiona "Identity/Tenant" y "Perfil fiscal": cambian juntos y el perfil es la raíz del tenant. La autenticación técnica (tokens, contraseñas) es infraestructura, no dominio. |
| `Contacts` | Clientes y proveedores (TaxId, dirección, condiciones de pago) | Separado: lo consumen Invoicing, Expenses y Treasury. CRUD con validación de NIF; dominio delgado. |
| `Invoicing` | Facturas emitidas, series y numeración, rectificativas, registro de facturación y encadenamiento (VERI*FACTU si aplica) | Núcleo con más invariantes legales. El envío a AEAT es un adaptador del módulo, no un módulo propio en el MVP. |
| `Expenses` | Facturas recibidas, tickets, documentos adjuntos, extracción OCR con revisión humana, clasificación de deducibilidad | Fusiona "Gastos" y "Documentos": el documento solo existe para producir un gasto. El almacenamiento binario es un puerto técnico compartido, no un bounded context. |
| `Treasury` | Cobros y pagos (liquidaciones contra facturas), cuentas, reservas fiscales, conciliación bancaria futura | Fusiona "Tesorería" y "Cobros/Pagos". Deja la factura emitida inalterada al cobrarla (§2.2). |
| `Taxation` | Libros registro (proyecciones), estimaciones de IVA (modelo 303) e IRPF (modelo 130), versionado de reglas fiscales, exportaciones fiscales | Absorbe "Informes/Exportaciones" fiscales: los libros e informes son vistas de lectura de este contexto. Debe ser el **único** lugar con lógica de cálculo fiscal agregada [REQ: "no duplicar lógica fiscal"]. |
| `Notifications` | Alertas (vencimientos, plazos trimestrales, documentos pendientes de revisión), email | Módulo técnico-funcional pequeño; solo consume eventos. |

Descartado:
- Módulo `Reporting` independiente: el dashboard y los informes son consultas de lectura que viven en el módulo propietario de los datos o en `Taxation`; un módulo de informes que lea tablas de todos viola la regla de 025/06.
- Módulo `Documents` independiente: sería un contexto anémico (subir/descargar ficheros).
- Módulo `Compliance/Verifactu` separado en el MVP: el registro de facturación nace de forma atómica con la emisión; separarlo obliga a una consistencia eventual en un punto legalmente sensible. Se reevalúa si crece (p. ej., SII o TicketBAI).

**Shared kernel mínimo** [REC] (`Contelva.SharedKernel`): `Money`, `Percentage`, `TaxId`, `FiscalPeriod`, `TenantId`, tipos base de eventos y `Result`. Nada de reglas fiscales en el shared kernel (021/08: mejor duplicar un DTO que acoplar dominios).

### 2.2 DDD táctico

**Agregados e invariantes clave** [REC]:

| Módulo | Agregado raíz | Invariantes clave |
|---|---|---|
| Accounts | `Tenant` (con `TaxpayerProfile` como complex type) | Un único perfil fiscal vigente; los cambios de régimen tienen fecha de efecto y no reescriben periodos cerrados. |
| Contacts | `Contact` | TaxId válido según tipo (NIF/NIE/CIF/VAT intracomunitario); unicidad (tenant, TaxId). |
| Invoicing | `InvoiceSeries` | Contador monotónico por (tenant, serie, año fiscal si la serie se reinicia); sin huecos. |
| Invoicing | `Invoice` (con `InvoiceLine` como entidades internas) | Estado `Draft → Issued`; solo `Draft` es editable; al emitir se asigna número, se congela un **snapshot** de emisor y destinatario y se calculan totales; `Issued` es inmutable; corrección solo mediante una factura rectificativa que referencia a la original. |
| Invoicing | `BillingRecord` (registro de alta/anulación encadenado) | Hash encadenado con el registro anterior del mismo emisor; solo se añaden registros (append-only). PENDIENTE de Fiscal/Legal sobre su aplicabilidad y calendario. |
| Expenses | `ExpenseDocument` | `Uploaded → Extracted → Reviewed`; los datos OCR son una propuesta y nunca se contabilizan sin revisión humana. |
| Expenses | `Expense` (factura recibida o ticket) | Totales coherentes (base + cuotas = total, con tolerancia de redondeo definida por Fiscal); % deducible entre 0 y 100; `Approved` solo con categoría y fecha de operación. |
| Treasury | `Settlement` (cobro/pago) | La suma aplicada a un documento no supera su pendiente; la moneda coincide. |
| Taxation | `TaxEstimate` (snapshot por periodo) | Reproducible: guarda la versión de reglas y los totales de entrada; un periodo presentado no se recalcula en silencio. |

**Value objects** [REC]:
- `Money(decimal Amount, Currency Currency)`: solo `decimal`, nunca `double`. Solo EUR en el MVP. El redondeo es explícito (`Round(MidpointRounding.AwayFromZero, 2)`) y se aplica en un único punto del dominio. **PENDIENTE (Fiscal)**: redondeo por línea frente a por total de base/cuota, y precisión de precio unitario (propongo `numeric(19,4)` para precios unitarios y `numeric(19,2)` para importes).
- `TaxId`: valida NIF, NIE y CIF (dígito/letra de control) y admite NIF-IVA de la UE sin validar el checksum de cada país.
- `VatRate`: tipo (general, reducido, superreducido, 0 %, exento con causa, no sujeto, inversión del sujeto pasivo) y porcentaje, con vigencia temporal. Los porcentajes vienen de una tabla de reglas versionada, no de constantes. **PENDIENTE (Fiscal)**: catálogo exacto y si IGIC/IPSI (Canarias, Ceuta y Melilla) quedan fuera del MVP.
- `WithholdingRate` (retención IRPF), `EquivalenceSurchargeRate` (recargo de equivalencia).
- `InvoiceNumber(SeriesCode, Year, Sequence)` con formato determinista.
- `FiscalPeriod(Year, Quarter | Month)` con límites en zona horaria Europe/Madrid; fechas de negocio como `DateOnly`; marcas de tiempo técnicas como `timestamptz` en UTC.

**Domain events** [REC]: `InvoiceIssued`, `InvoiceRectified`, `ExpenseDocumentUploaded`, `ExpenseExtracted`, `ExpenseApproved`, `SettlementRegistered`, `TaxProfileChanged`, `TaxPeriodClosed`. Los eventos de dominio son internos al módulo; los que cruzan módulos se publican como **integration events** en el proyecto `.Contracts` (§2.6).

**Cobro de facturas**: el estado "cobrada/pendiente" no se guarda mutando la factura emitida; es una proyección (`Treasury` publica `SettlementRegistered`; `Invoicing` mantiene una vista de lectura de saldo pendiente). Así se respeta la inmutabilidad [REQ: "no modificar facturas emitidas de forma no conforme"].

**Repositorios** [REC]: **no** se usa un repositorio genérico `IRepository<T>` ni se esconde EF Core detrás de una interfaz. Cada módulo tiene un `DbContext` interno (que ya implementa Unit of Work + Repository) usado directamente por los handlers de su módulo. Argumentos:
- La lección 025/08 pide aislar el dominio de la infraestructura; eso se cumple porque **las entidades no dependen de EF** (configuración solo con Fluent API en `Infrastructure/`, sin atributos). El handler (capa de aplicación) sí conoce el `DbContext` de su módulo: es un compromiso explícito.
- Los riesgos críticos de Contelva (numeración sin huecos, RLS, `xmin`, unicidad) **solo** se prueban contra PostgreSQL real; un repositorio en memoria daría falsa confianza.
- El repositorio genérico duplica `DbSet` y oculta capacidades (proyecciones, `ExecuteUpdate`, `FOR UPDATE`).
- Excepción admitida: si un agregado tiene una carga compleja (p. ej. `Invoice` con líneas + snapshot), un método de carga en una clase interna del módulo (`InvoiceLoader`) o una extensión de `DbSet`, no una interfaz.

Alternativa descartada: repositorio por agregado con interfaz en el dominio (Clean "de libro"). Aporta intercambiabilidad que no necesitamos (PostgreSQL es una decisión firme) y duplica tests.

### 2.3 Clean Architecture: estructura de proyectos

Comparativa:

| Opción | Pros | Contras | Veredicto |
|---|---|---|---|
| 4 proyectos por módulo (Domain/Application/Infrastructure/Api) | El compilador impone las dependencias | 28+ proyectos para 7 módulos; fricción, ceremonia y builds lentos; contradice el brief | Descartada |
| 1 proyecto por módulo con carpetas | Simple | Otros módulos podrían referenciar tipos internos | Insuficiente sola |
| **2 proyectos por módulo: `Module` + `Module.Contracts`** | Frontera pública explícita; tipos internos `internal`; 14 proyectos | Las capas internas se protegen con tests, no con el compilador | **Elegida** |

**[REC] Estructura**:
```
src/
  Contelva.Api/                         # host: composition root, auth, middleware, OpenAPI
  Contelva.SharedKernel/                # VOs transversales mínimos
  Contelva.BuildingBlocks/              # outbox/inbox, idempotencia, auditoría, tenant context, puertos técnicos
  Modules/
    Invoicing/
      Contelva.Modules.Invoicing/       # todo internal salvo el registro del módulo
        Domain/                         # agregados, VOs, eventos; sin dependencias externas
        Features/IssueInvoice/          # vertical slice: endpoint + command + handler + validator
        Infrastructure/                 # DbContext, configuraciones EF, adaptadores
      Contelva.Modules.Invoicing.Contracts/   # integration events + interfaces de consulta públicas
    (Accounts, Contacts, Expenses, Treasury, Taxation, Notifications con la misma forma)
tests/
  Contelva.ArchitectureTests/
  Contelva.Modules.<X>.UnitTests / .IntegrationTests
```
Es el sabor "mínimo que escala" de 026/03. Si `Taxation/Domain` crece (motor de reglas), se puede extraer **solo ese** a `Contelva.Modules.Taxation.Domain` para que el compilador garantice su pureza; decisión diferida (YAGNI, 021/08).

### 2.4 Hexagonal: qué puertos abstraer

| Puerto (nombre de negocio) | ¿Abstraer? | Motivo |
|---|---|---|
| `IDocumentStorage` | Sí | S3-compatible / Azure Blob / disco local en dev; cambia por entorno. |
| `IDocumentDataExtractor` (OCR/IA) | Sí | El brief exige proveedores desacoplados [REQ]; devuelve una propuesta con confianza por campo. |
| `IBillingRecordSubmitter` (envío a AEAT) | Sí | Externo, con entorno de pruebas, reintentos y certificados; aislarlo permite simularlo. PENDIENTE de alcance (Fiscal/Legal). |
| `IEmailSender` | Sí | Proveedor intercambiable; fake en tests. |
| `IBankFeed` | Sí, pero **no en el MVP** (solo la interfaz cuando llegue) | Integración bancaria futura (agregador PSD2). |
| Reloj | **No crear uno propio**: usar `TimeProvider` de .NET (y `FakeTimeProvider` en tests) | Ya es la abstracción de la plataforma. SUPUESTO (disponible desde .NET 8; no consultado hoy). |
| Hash del registro de facturación | **No es puerto**: función pura del dominio (algoritmo fijado por la normativa) | Debe probarse con vectores oficiales. PENDIENTE (Fiscal: especificación del algoritmo). |
| Firma electrónica | Puerto `ISigner` solo si se confirma que hace falta | PENDIENTE (Fiscal/Legal). |
| `ICurrentTenant` / `ICurrentUser` | Sí (interno en BuildingBlocks) | Lo resuelve el pipeline HTTP; lo consumen DbContext y la auditoría. |
| EF Core / `DbContext` | **No** | Ver §2.2. |
| `ILogger`, configuración | **No** | Ya son abstracciones de la plataforma. |

### 2.5 Vertical Slices y mediador

**[REC] Decisión: Minimal APIs + handlers propios, sin MediatR, Wolverine ni AutoMapper.**
- Cada slice (`CreateInvoice`, `IssueInvoice`, `RegisterSettlement`, `UploadExpenseDocument`, `ReviewExtractedExpense`, `ApproveExpense`, `CalculateTaxEstimate`) contiene endpoint, request/response DTO, handler y validación. El endpoint resuelve el handler por DI (una clase `internal sealed` con `HandleAsync`). Sin una interfaz `IRequestHandler` genérica salvo que un pipeline la necesite.
- Comportamientos transversales: **endpoint filters** (validación, idempotencia), middleware (correlación, ProblemDetails, tenant) e interceptores de EF (auditoría, outbox, `tenant_id`). Esto sustituye a los *pipeline behaviors* de MediatR.
- Mapeo manual (métodos `ToResponse()`), sin AutoMapper.
- Motivos para descartar MediatR: la licencia RPL 1.5 es recíproca y la edición Community exige una clave de licencia aunque sea gratuita (VERIFICADO, §1.2); en un repositorio público de TFM añade ambigüedad legal y una dependencia innecesaria [REQ: "revisar licencia; no dependencias innecesarias"]. Fijar MediatR 12.x (Apache) supone quedarse sin parches de seguridad.
- Wolverine (MIT, mantenido) es la **alternativa seria**: ofrece handlers, outbox transaccional con EF Core/PostgreSQL y reintentos. Se descarta en R1 por la curva de aprendizaje y la "magia" basada en convenciones, que dificulta la revisión de código generado por agentes. Se reabre en R2 si el outbox propio resulta frágil.
- Validación de entrada: la validación sintáctica se hace en el slice; las invariantes, en el dominio. Librería concreta (validación integrada de Minimal APIs en .NET 10 o FluentValidation): **PENDIENTE** de verificar licencia y API.

### 2.6 Comunicación entre módulos, eventos y transacciones

- **Una base de datos PostgreSQL, un schema por módulo** (`accounts`, `contacts`, `invoicing`, ...), **un `DbContext` por módulo** con `HasDefaultSchema`. Sin claves foráneas entre schemas; las referencias entre módulos son IDs (UUID). Sin consultas cruzadas a tablas ajenas (025/06).
- **Síncrono (lectura)**: interfaces de consulta en `.Contracts` (p. ej. `IContactsQueries.GetPartySnapshotAsync`) implementadas por el módulo propietario. Se usan, por ejemplo, para congelar el snapshot del cliente al emitir.
- **Asíncrono (efectos)**: integration events escritos en la tabla `outbox` del schema del módulo **en la misma transacción** que el cambio de negocio (027/10). Un `BackgroundService` lee con `FOR UPDATE SKIP LOCKED`, despacha a handlers in-process y marca como procesado; los consumidores registran el `message_id` en una tabla `inbox` (idempotencia). Purga programada de mensajes procesados.
- **Transacciones**: una transacción = un agregado = un módulo. La única excepción deliberada es `IssueInvoice`, que toca `Invoice`, `InvoiceSeries` y `BillingRecord`, los tres en el mismo módulo y el mismo `DbContext`.
- Consistencia eventual aceptada para: libros registro y estimaciones (`Taxation`), saldo pendiente de facturas, notificaciones y dashboard. La UI debe mostrar "actualizando" si hay retardo (conflicto con Frontend).

### 2.7 Multi-tenancy

**[REC]** Tenant = cuenta del autónomo. Modelo **row-level**: columna `tenant_id` en todas las tablas de negocio + **dos capas de defensa**:
1. Filtro de consulta con nombre `"Tenant"` en EF Core 10 (VERIFICADO que existe) y asignación automática de `tenant_id` en `SaveChanges`.
2. **PostgreSQL Row-Level Security** como red de seguridad: política `tenant_id = current_setting('app.tenant_id')::uuid`; la aplicación se conecta con un rol que **no** es propietario de las tablas y no tiene `BYPASSRLS`; las migraciones usan otro rol.

Descartados: schema por tenant (N migraciones, explosión de objetos, pooling) y base de datos por tenant (coste). **PENDIENTE (spike)**: cómo fijar `app.tenant_id` de forma segura con el pooling de Npgsql (`set_config(..., true)` local a la transacción frente a variable de sesión con reset al devolver la conexión) y su coste. **PENDIENTE (Producto/Legal)**: si una gestoría podrá acceder a varios tenants (afecta al modelo de pertenencia en `Accounts`).

### 2.8 Concurrencia, idempotencia, numeración, inmutabilidad y auditoría

- **Concurrencia optimista**: `xmin` mapeado como `uint Version` con `IsRowVersion()` en agregados editables (`Invoice` en borrador, `Expense`, `Contact`, `Tenant`). En REST se expone como `ETag` y se exige `If-Match` en PUT/PATCH/acciones de estado, con respuesta 412/409 y `ProblemDetails`.
- **Idempotencia**: cabecera `Idempotency-Key` obligatoria en comandos con efectos no repetibles (`IssueInvoice`, `RegisterSettlement`, `UploadExpenseDocument`). Tabla `(tenant_id, key)` única con hash de la petición y respuesta almacenada; misma clave con otro cuerpo devuelve 422. Además: unicidad natural `(tenant_id, series_id, fiscal_year, sequence)` en facturas emitidas y detección de duplicados en gastos por SHA-256 del fichero y `(proveedor TaxId, número de factura del proveedor)`.
- **Numeración correlativa sin huecos**: **no** se usan secuencias de PostgreSQL (no son transaccionales y dejan huecos tras un rollback; SUPUESTO, comportamiento documentado de `nextval`, no consultado hoy). El borrador no tiene número. En `IssueInvoice`, dentro de una sola transacción: `SELECT ... FROM invoicing.invoice_series WHERE id = @id FOR UPDATE` → `next = last + 1` → actualizar el contador → asignar número y snapshot → insertar `BillingRecord` encadenado (la cabeza de la cadena se bloquea con la misma estrategia) → outbox `InvoiceIssued` → commit. Un rollback deshace también el contador, así que no hay huecos. La contención es por serie de un único autónomo: despreciable. Requiere un test de concurrencia (N emisiones en paralelo → números 1..N sin duplicados ni huecos). **PENDIENTE (Fiscal)**: reglas de series (reinicio anual, serie de rectificativas, fecha de emisión frente a orden de numeración).
- **Inmutabilidad de emitidas**: (a) máquina de estados del dominio; (b) un trigger de BD que rechaza `UPDATE`/`DELETE` sobre filas `issued` de `invoices`, `invoice_lines` y `billing_records` salvo columnas técnicas permitidas; (c) hash de contenido almacenado. Las correcciones solo se hacen mediante rectificativa o registro de anulación (PENDIENTE: Fiscal).
- **Auditoría**: tabla `audit.audit_log` append-only (tenant, usuario, timestamp UTC, entidad, acción, diff JSON, correlation id) escrita por un interceptor de `SaveChanges` en la misma transacción. **PENDIENTE (Legal)**: conflicto entre retención fiscal y supresión del RGPD, y si el diff puede contener datos personales.

### 2.9 CQRS ligero

- **Sí**: lecturas con `AsNoTracking()` y proyección directa a DTO en el slice de consulta (sin pasar por el agregado); dashboard y listados como consultas específicas; proyecciones materializadas mantenidas por eventos para libros registro (`Taxation`) y saldo pendiente.
- **No**: base de datos de lectura separada, event sourcing o buses distintos para comandos y consultas. Con el volumen de un autónomo (SUPUESTO: menos de 5.000 documentos/año), las consultas bajo demanda sobre índices `(tenant_id, fecha)` bastan.
- `TaxEstimate` se persiste como snapshot no por CQRS sino por **trazabilidad** (qué reglas y qué datos produjeron la cifra).

### 2.10 Reglas de dependencias verificables

**[REC] ArchUnitNET** (mantenido, Apache 2.0); **NetArchTest descartado** (sin publicar desde 2021, VERIFICADO). Reglas mínimas:
1. Un módulo solo puede referenciar `.Contracts` de otros módulos, `SharedKernel` y `BuildingBlocks`.
2. `*.Domain` no depende de `Microsoft.EntityFrameworkCore`, `Microsoft.AspNetCore`, `*.Infrastructure` ni `*.Features`.
3. `.Contracts` no referencia el proyecto interno de ningún módulo y solo contiene DTOs/records/interfaces.
4. Los tipos de `Features` e `Infrastructure` son `internal`.
5. Ningún `DbContext` se usa fuera de su módulo.
6. Prohibidas dependencias de `MediatR` y `AutoMapper` (guardarraíl para agentes programadores [REQ]).
Complemento en SQL: test que falla si existe una FK entre schemas distintos.

### 2.11 Escalabilidad

- La API es stateless y escala horizontalmente; el cuello de botella previsible es el procesamiento de OCR (asíncrono, tabla de trabajos en PostgreSQL con `SKIP LOCKED`; sin broker en el MVP).
- El dispatcher del outbox admite varias instancias gracias a `SKIP LOCKED`.
- Índices con prefijo `tenant_id`. Particionado y réplicas de lectura no son necesarios hasta tener miles de tenants activos (SUPUESTO).
- Extraer un módulo a servicio solo con los criterios de 025/06 y 027/04; el candidato más probable es la extracción OCR/IA (perfil de carga y coste distinto).

### 2.12 Estrategia de pruebas de backend (propuesta para QA)

| Nivel | Objetivo | Herramienta (licencia PENDIENTE de verificar por QA) |
|---|---|---|
| Unitarias de dominio | VOs, máquinas de estado, cálculo de totales e impuestos | xUnit |
| Tablas de casos fiscales (golden) | Casos de IVA/IRPF validados por el agente Fiscal; cada cambio de regla actualiza los casos [REQ] | xUnit con datos de teoría |
| Basadas en propiedades | `Money`/redondeo: base + cuota = total, sin pérdida al repartir | FsCheck o CsCheck |
| Integración | Handlers contra PostgreSQL 18 real: RLS, `xmin`, numeración concurrente, triggers de inmutabilidad, outbox | Testcontainers |
| API | Contrato HTTP, ProblemDetails, `ETag`, idempotencia | `WebApplicationFactory` |
| Arquitectura | §2.10 | ArchUnitNET |
| Adaptadores | OCR/AEAT con fakes + tests de contrato contra sandbox (manuales/nocturnos) | — |
| Mutación (opcional) | Solo para `Taxation.Domain` e `Invoicing.Domain` | Stryker.NET |

---

## 3. Riesgos y preguntas abiertas (decisión humana)

1. **Alcance de VERI*FACTU y del registro de facturación en el MVP** (afecta al agregado `BillingRecord`, al hash y al puerto de envío). Decide: Fiscal/Legal + humano.
2. **Facturación en el MVP condicionada al cumplimiento** [REQ]: si se aplaza, `Invoicing` se reduce a borradores/proformas y la numeración legal queda fuera; el diseño lo soporta, pero cambia el backlog.
3. **Spike de RLS + pooling de Npgsql**: si resulta frágil o costoso, quedarse solo con filtros de EF supone menor defensa en profundidad. Decisión tras el spike.
4. **Gestorías con acceso a varios tenants**: cambia el modelo de usuario-tenant y RLS.
5. **Ámbito territorial**: ¿solo IVA de territorio común? IGIC, IPSI y forales (TicketBAI) quedarían fuera del MVP.
6. **Outbox propio frente a Wolverine**: el propio es pequeño pero lo mantiene el equipo; Wolverine reduce código pero añade un framework. Reevaluar en R2.
7. **.NET 10 frente a .NET 11**: recomiendo 10 LTS; .NET 11 STS no aporta nada imprescindible y obliga a migrar antes.
8. **Riesgo de calendario**: la combinación numeración + inmutabilidad + RLS + outbox es la base técnica más cara del MVP; debe planificarse como primer incremento junto a `Accounts` y `Contacts`.

---

## 4. Necesidades y conflictos previstos con otros expertos

- **Fiscal**: redondeo (línea frente a total) y precisión; catálogo de tipos de IVA, exenciones, inversión del sujeto pasivo, recargo de equivalencia y retenciones; reglas de series y rectificativas; especificación del hash/encadenamiento; versionado de reglas por fecha de efecto. Conflicto previsto: Fiscal puede pedir lógica de impuestos en `Invoicing` y `Expenses`; propongo que el cálculo por documento (cuotas de cada línea) viva en un componente de dominio de `Taxation` expuesto vía `.Contracts` o en `SharedKernel` como función pura única, para no duplicar reglas. Hay que decidirlo en R2.
- **Legal/RGPD**: retención de facturas y auditoría frente al derecho de supresión; residencia de datos de proveedores OCR/IA y almacenamiento; base legal del log de auditoría. Conflicto: el log append-only y los triggers de inmutabilidad chocan con peticiones de borrado.
- **Frontend**: contrato de errores `ProblemDetails`, `ETag`/`If-Match` y la UX de conflicto 409/412, generación de `Idempotency-Key` en cliente, cliente TypeScript generado desde OpenAPI (SUPUESTO: .NET 10 genera OpenAPI de forma integrada; verificar), estados de consistencia eventual ("calculando estimación"), autoguardado de borradores frente a factura emitida no editable. Conflicto probable: Frontend querrá un único endpoint "guardar y emitir" y endpoints de dashboard que mezclen módulos; propongo endpoints de composición en `Contelva.Api` que llamen a interfaces `.Contracts`, nunca a tablas.
- **QA**: Testcontainers en CI (tiempo y coste), umbrales de cobertura por módulo (alto en dominio fiscal, no global), tests de concurrencia obligatorios para numeración, verificación de licencias de las librerías de test.
- **Seguridad/DevOps**: roles de PostgreSQL (app sin `BYPASSRLS`, migrador separado), gestión de certificados para AEAT, despliegue de una o varias instancias (dispatcher del outbox), copias de seguridad y PITR para no perder documentos.
- **IA/OCR**: contrato `IDocumentDataExtractor` (campos, confianza por campo, versión del modelo) y política de reintentos y coste.
