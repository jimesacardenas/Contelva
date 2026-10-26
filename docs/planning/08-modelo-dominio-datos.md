# 08 · Modelo de dominio y datos

> Proyecto: **Contelva**. Fase: planificación (sin código). Fecha: 2026-10-23.
> Autor: arquitectura-dotnet (comité). Estado: **pendiente de aprobación humana**.
> Fuentes de planificación: decisiones vigentes y trazabilidad en `16-decisiones-arquitectonicas.md`; fuentes externas verificadas en `17-referencias-verificadas.md`.

> **Ruta y estado documental:** el [README](../../README.md) es la entrada al proyecto; la [guía de demo](18-despliegue.md) describe el límite de datos sintéticos y solo lectura. Este modelo sigue siendo una propuesta de planificación; las decisiones y enmiendas vigentes se consultan en `16-decisiones-arquitectonicas.md`. Las estructuras SQL aquí descritas son ilustrativas, no migraciones ni implementación.

Este documento define agregados, invariantes, value objects, el ciclo de periodos y declaraciones (`TaxFiling`), el patrón de revisiones y el esquema de datos por schema con sus restricciones clave.
- La arquitectura está en `06-arquitectura-propuesta.md` y las decisiones en `16-decisiones-arquitectonicas.md`.
- Las **fórmulas fiscales** (303, 130, reservas) y su batería de casos son propiedad de Fiscal y se documentan en `04-investigacion-normativa.md` y `12-seguridad-y-pruebas.md`. Aquí solo aparece la estructura que las soporta.
- El SQL es **ilustrativo**: fija restricciones, no es una migración.

> **Nota (E-06, 2026-10-23):** tras E-06, `Treasury` se integra en `Invoicing`; donde diga `Treasury` léase `Invoicing` (cobros). El schema `treasury` de §5.5 pasa a ser parte del schema `invoicing`. Además, E-03 difiere a M2 el rol `contelva_purge` y la cadena hash segmentada de la auditoría (ver `16-decisiones-arquitectonicas.md`, sección final).

---

## 1. Principios del modelo

| # | Principio | Origen |
|---|---|---|
| P1 | Contelva **registra** facturas emitidas en otro sistema; nunca numera ni expide | ADR-001 [HUMANA] |
| P2 | Los datos fiscales **nunca se sobrescriben**: cabecera inmutable más revisiones de solo inserción; anulaciones y rectificativas como registros nuevos | ADR-003, ADR-010; art. 29.2.j LGT (VERIFICADO por Legal: https://www.boe.es/buscar/act.php?id=BOE-A-2003-23186) |
| P3 | En documentos de terceros **se guarda lo impreso**, sin recalcular; la coherencia se valida con tolerancia y solo genera avisos | ADR-012, ADR-012 de `16-decisiones-arquitectonicas.md` |
| P4 | Lo **declarado** (`TaxFiling`) es un hecho registrado; el motor nunca lo recalcula ni lo reescribe | ADR-003 (D-03 bis) |
| P5 | Todo dato con un TTL corto (IP, *payloads* con datos personales) vive **fuera** de las estructuras de solo inserción de vida larga | ADR-010, R5 A-06 |
| P6 | Toda tabla de negocio lleva `tenant_id`; las FKs dentro de un schema son **compuestas** con `tenant_id`; no hay FKs entre schemas | ADR-009, R5 A-09 |
| P7 | Dinero en `decimal`/`numeric`, nunca coma flotante | ADR-005 |

---

## 2. Value objects

| Value object | Definición | Reglas |
|---|---|---|
| `Money` | `decimal Amount`, `Currency` (solo `EUR` en el MVP) | Suma y resta solo con la misma moneda; `Round()` = `MidpointRounding.AwayFromZero` a 2 decimales en **un único punto** (`SharedKernel`); en BD `numeric(18,2)` |
| `UnitPrice` / `Quantity` | `decimal` | `numeric(18,6)`; intermedios sin redondear hasta el punto definido |
| `Percentage` / `TaxRate` | `decimal` 0–100 | `numeric(7,4)` |
| `TaxId` | valor normalizado y `TaxIdKind ∈ {NIF, NIE, CIF, EU_VAT, OTHER}` | NIF/NIE/CIF con dígito o letra de control; EU_VAT sin checksum por país; nunca se corrige de forma automática |
| `FiscalPeriod` | `(Year, Quarter)` | Límites en Europe/Madrid |
| `TaxLine` | `TaxKind`, `TaxRate`, `Base`, `Amount` | Ver `TaxKind` |
| `TaxKind` | `VAT`, `VAT_EXEMPT(cause)`, `NOT_SUBJECT`, `REVERSE_CHARGE_RECEIVED`, `FOREIGN_INDIRECT_TAX` (IGIC/IPSI recibido), `EQUIVALENCE_SURCHARGE_RECEIVED` | Solo `VAT` y `REVERSE_CHARGE_RECEIVED` intervienen en la deducción del 303; IGIC, IPSI y RE son coste en el IRPF (SUPUESTO, asesor) |
| `Withholding` | `TaxRate`, `Amount` | Retención IRPF en ingresos (15 % / 7 %) o en gastos (alquiler 19 %, profesionales) |
| `DocumentKind` | `TICKET`, `SIMPLIFIED`, `QUALIFIED_SIMPLIFIED`, `FULL` | Lo decide `Taxation`; sin NIF del titular o sin cuota desglosada → IVA deducible 0 % con aviso (RD 1619/2012 art. 7.2, VERIFICADO por Fiscal) |
| `ExternalInvoiceNumber` | texto original y `NormalizedNumber` | Normalización: sin espacios ni separadores y sin ceros a la izquierda (R5 D-12 bis) |
| `ConsistencyStatus` | `OK`, `NEEDS_REVIEW` | Tolerancia por tipo `max(0,01; 0,005 × nº de líneas del tipo)` y en el total `0,01` |
| `DocumentDates` | `IssueDate`, `OperationDate?`, `AccrualDate`, `RegistrationDate`, `PaymentDate?` (`DateOnly`) | `AccrualDate` = `OperationDate` por defecto si consta en el documento; si no, `IssueDate`, con aviso cuando caen en trimestres distintos (R-08). Editable; el trimestre se asigna por devengo |

---

## 3. Agregados e invariantes por módulo

### 3.1 `Accounts`

**`Tenant`** (raíz).
- I-ACC-1: **un NIF = un tenant**. El NIF es único entre tenants activos o bloqueados y **no puede cambiarse**; un NIF nuevo implica un tenant nuevo (R5 E-01, D-01 bis). El conflicto se comunica con un mensaje genérico para no revelar la existencia de otra cuenta (canal encubierto, R5 A-13).
- I-ACC-2: estados `Active → Closing → Returned` y `Active ↔ Blocked`.
  - `Blocked` = supresión RGPD durante el plazo: solo lectura y exportación auditadas.
  - `Closing` = baja: exportación, periodo de gracia y devolución más supresión (ADR-011).

**`TaxpayerProfile`** (versiones por fecha de efecto, solo inserción).
- I-ACC-3: perfil soportado según ADR-004. Un perfil fuera de alcance bloquea las estimaciones con el mensaje "aún no lo soportamos".
- I-ACC-4: un cambio de régimen tiene `effective_from` y nunca altera periodos bloqueados.
- Atributos:
  - método IRPF (`ED_NORMAL` | `ED_SIMPLIFIED`);
  - fecha de inicio de actividad (retención del 7 %);
  - colchón de Renta (`OFF` | 20 | 25 | 30 %);
  - cuota RETA mensual y día de cargo;
  - obligado al 130 (calculado por `Taxation` con la regla del 70 %).

**`UserTenantMembership`**: N:M, sin interfaz multi-tenant en el MVP. El tenant activo se valida en cada petición. Rol `demo_readonly` para la cuenta del TFM (ADR-014).

### 3.2 `Contacts`

**`Contact`** (mutable, con `xmin`).
- I-CON-1: `TaxId` válido según su tipo.
- I-CON-2: unicidad `(tenant, TaxId)` entre contactos no archivados.
- I-CON-3: un contacto con documentos no se borra, se archiva.
- Los documentos guardan un **snapshot** del contacto (nombre y TaxId) en cada revisión, así que editar un contacto no reescribe los documentos.

### 3.3 `Invoicing` — `RegisteredIssuedInvoice`

Factura emitida por el autónomo **en otro sistema** y registrada en Contelva (ADR-001).

```
RegisteredIssuedInvoice (cabecera inmutable)
 ├─ kind: ORDINARY | CORRECTIVE
 ├─ correctiveMethod: DIFFERENCES | SUBSTITUTION   (si CORRECTIVE)
 ├─ originalInvoiceId                              (si CORRECTIVE)
 ├─ externalNumber (+ normalized), issuerTaxId (= NIF del tenant)
 ├─ sourceSystem? , attachmentDocumentId?          (al menos uno)
 ├─ Revisions[1..n]  (solo inserción, revisionNo 1..n)
 │    customer snapshot, DocumentDates, TaxLines[], Withholding, Total,
 │    consistency, reason (obligatorio si revisionNo > 1), postFilingAdjustment
 └─ Annulment?       (solo inserción, como mucho una)
```

Invariantes:
- I-INV-1: el número es **libre**: lo teclea el usuario o lo extrae el QR/OCR. Contelva **nunca** lo sugiere ni lo autoincrementa, y no genera ningún PDF de factura (D-01 bis).
- I-INV-2: el registro exige **adjunto o sistema de origen declarado** (D-01 bis).
- I-INV-3: duplicado. `(issuerTaxId, ejercicio, normalizedNumber)` ya activo → **bloqueo**, con la opción explícita y auditada "es otra factura" (R5 D-12 bis). La unicidad vive en la tabla no fiscal `active_invoice_numbers`, que se libera al anular para poder volver a registrar el mismo número (R5 A-12).
- I-INV-4: `total = Σ base + Σ cuota − retención` dentro de la tolerancia; si no cuadra → `NEEDS_REVIEW`. **No se rechaza ni se recalcula.**
- I-INV-5: **revisión de transcripción** (nueva `revisionNo = If-Match + 1`, motivo obligatorio) solo si los periodos de la `AccrualDate` **anterior y nueva** están abiertos (ADR-003). En un periodo bloqueado solo caben una rectificativa registrada o una anulación registrada.
- I-INV-6: un **registro nuevo** con `AccrualDate` en un periodo bloqueado se permite, marcado `postFilingAdjustment = true`. Entra en el aviso de diferencias y nunca altera `TaxFiling`.
- I-INV-7: una rectificativa por **sustitución** anula el efecto de la original en el cómputo; una por **diferencias** suma sus importes con signo (D-05 bis). La imputación temporal exacta queda PENDIENTE del asesor.
- I-INV-8: el total vigente nunca puede quedar por debajo de lo cobrado: una revisión que baje el total se comprueba contra Σ cobros bajo el bloqueo `doc:` (R5 A-02).
- I-INV-9: una factura anulada no admite revisiones ni cobros nuevos. Los cobros existentes se anulan con registros compensatorios en Treasury.

### 3.4 `Expenses`

**`ExpenseDocument`**: el fichero subido, inmutable, con su máquina de estados en una tabla aparte.

```
Uploaded → Scanning → Rejected
                    → Queued → Extracting → Extracted | ExtractionFailed → Confirmed | Discarded
```

- I-EXD-1: SHA-256 calculado en el servidor. Un hash exacto ya presente en el tenant devuelve el documento existente si no está `Discarded`; si lo está, se reactiva mediante una inserción de estado (R5 A-11).
- I-EXD-2: el original se guarda tal cual; el derivado (sin EXIF) se usa para el OCR y la vista previa.
- I-EXD-3: un documento extraído pero **no confirmado no computa** en ningún cálculo fiscal.

**`Expense`**: cabecera inmutable, revisiones de solo inserción y anulación. Solo existe tras la confirmación del usuario.
- I-EXP-1: `total = Σ base_i + Σ cuota_i − retención`, con la tolerancia de I-INV-4 (corrige R1, O-fiscal-8).
- I-EXP-2: la deducibilidad la **propone** `Taxation` (por categoría y `DocumentKind`) y la confirma el usuario. Hay `vatDeductiblePct` por línea y `irpfDeductiblePct`.
- I-EXP-3: duplicado semántico. Coincidencia `(NIF del proveedor + número + total)` o `(NIF + fecha + total)` → **aviso** antes de confirmar, sin bloqueo (R5 A-07). Para confirmar el duplicado hace falta la marca explícita `duplicateOverride`.
- I-EXP-4: con `supplierCashBasis`, la deducción se imputa en la `PaymentDate` de los pagos registrados en Treasury. Esos pagos toman también el bloqueo del periodo (R5 A-01, escenario 3).
- I-EXP-5: con `REVERSE_CHARGE_RECEIVED`, la cuota cuenta en devengado y en deducible (efecto neto 0 **solo** con gasto 100 % afecto), con aviso de las obligaciones ROI/349. Antes de registrar se comprueba la afectación del 100 % y un proveedor UE: en M1 completo, la afectación parcial y los proveedores de fuera de la UE se **bloquean** con explicación hasta M2; en M1-mínimo se bloquea toda la ISP recibida (R-10).
- I-EXP-6: revisión y registro en periodo bloqueado: misma regla que I-INV-5 e I-INV-6.

### 3.5 `Treasury` *(→ integrado en `Invoicing` por E-06)*

**`Settlement`**: cobro o pago, de solo inserción. Se anula con un `SettlementAnnulment`.
- `direction ∈ {IN, OUT}`;
- `target ∈ {INVOICE, EXPENSE, TAX_PAYMENT, SOCIAL_SECURITY, OTHER}`;
- `paymentDate` (fecha efectiva del cargo o abono; RD 238/2026 art. 10 según Legal), `amount > 0`, `method`.

**`ReceivableAccount` / `PayableAccount`**: agregados **reconstruidos** a partir del total vigente del documento (lectura de `.Contracts`) y de los `Settlement` no anulados. **No tienen tabla propia**: la serialización la da el bloqueo `doc:{tenant}:{documentId}`.
- I-TRE-1: Σ cobros vigentes ≤ total vigente, verificado **dentro** del bloqueo, después de leer el total (R5 A-02).
- I-TRE-2: el documento referenciado existe **en el mismo tenant**; si no, 404 (R5 A-09).
- I-TRE-3: anular un cobro es una inserción, nunca un `DELETE`.

**`CashBalanceAnchor`** (M2, ADR-006): saldo declarado con fecha, de solo inserción. "Disponible para ti" se muestra solo si existe, con la antigüedad visible y un aviso a partir de 7 días.

### 3.6 `Taxation` — periodos y declaraciones

**`TaxRule`**: catálogo de referencia global (sin tenant), versionado en el repositorio (`Rules/<year>/*.json`) y cargado por migración.
- Campos: `code`, `valid_from`, `valid_to`, `value`, `source_url`, `rule_set_version`.
- Sin edición en caliente (ADR-005).

**`TaxPeriod`**: `(tenant, model, year, quarter)`, con `model` ∈ {303, 130, 115}. El bloqueo es **por modelo** (ADR-003 punto 3): su estado se **deriva** por (modelo, periodo) de hechos insertados; no hay una columna mutable de estado. El bloqueo asesor de concurrencia sigue siendo por periodo.

```mermaid
stateDiagram-v2
  [*] --> Open
  Open --> Locked: vence el plazo del modelo en el trimestre (job AutoLockTaxPeriods)
  Open --> Locked: el usuario registra la TaxFiling de ese modelo y periodo
  Locked --> Locked: TaxFiling de corrección (vía por modelo, R-09)
  note right of Locked
    Sin desbloqueo en el MVP.
    Documentos nuevos o anulaciones → postFilingAdjustment
    + aviso de diferencias; TaxFiling no cambia.
  end note
```

- I-TAX-1: un periodo bloqueado **no se desbloquea** en el MVP (D-03 bis 5).
- I-TAX-2: el cierre automático, el registro de una `TaxFiling` y toda escritura con efecto fiscal sobre el periodo se serializan con `period:{tenant}:{year}Q{q}` (ADR-010).
- I-TAX-3: un (modelo, periodo) bloqueado sin `TaxFiling` genera la tarea de bandeja "¿Presentaste el 303 y el 130 del 1T? Registra los importes" y sigue sumando en "Impuestos a apartar" como "Fuera de plazo – pendiente de registrar" (R-06).

**`TaxFiling`**: hecho registrado e inmutable (D-03 bis).

```
TaxFiling
  model: M303 | M130 | M115
  period: (year, quarter)        (M115 también trimestral)
  kind: ORIGINAL | RECTIFYING    (RECTIFYING → supersedesFilingId)
  filedOn: DateOnly
  origin: CONTELVA_DRAFT_ACCEPTED | USER_ENTERED
  boxes: { casillas clave declaradas }      p. ej. 303: devengado, deducible, resultado, a compensar;
                                             130: c01..c19
  resultAmount: Money, settlementOption: PAY | COMPENSATE | REFUND | ZERO   (4T: el usuario elige REFUND o COMPENSATE)
  paymentDueDate: DateOnly?
  ruleSetVersion, inputsDigest       (trazabilidad del borrador, si procede)
```

- I-FIL-1: como mucho **una** `ORIGINAL` por `(tenant, model, period)`; las correcciones son `RECTIFYING` vinculadas.
- I-FIL-2: las casillas que remiten a periodos anteriores (130 c05 "pagos fraccionados anteriores", compensaciones del 303) se alimentan de **lo declarado**, no de un recálculo (D-03 bis 2).
- I-FIL-3: **aviso de diferencias**. Para cada periodo bloqueado, si `recalculo(T) ≠ TaxFiling(T)`, se muestra la diferencia con la vía de corrección **por modelo** (R-09): 303, "puede que necesites una autoliquidación rectificativa"; 130, declaración complementaria si resulta más a ingresar y solicitud de rectificación en otro caso; 115, sin nombrar la vía hasta que la confirme el asesor. Nunca se reescribe.
- I-FIL-4: solo la `COMPENSATE` de un 4T se arrastra al ejercicio siguiente.

**Reservas e "Impuestos a apartar"** (fórmulas de Fiscal; estructura según ADR-005 y ADR-006):
- Suman los periodos abiertos y no declarados (D-06 bis) y, además, los periodos vencidos sin `TaxFiling`, con la etiqueta **"Fuera de plazo – pendiente de registrar"**, hasta que exista la `TaxFiling` o el usuario indique que no aplica (R-06).
- Lo declarado se muestra como "pendiente de pago" hasta `paymentDueDate` y luego desaparece.
- El colchón de Renta se calcula **por ejercicio** y persiste hasta que el usuario registra la Renta de ese ejercicio (`IncomeTaxReturnRegistration`, D-05 bis).
- Única salida: `ITaxationReserveQueries.ComputeReserves(tenant, date)`.

### 3.7 `Notifications`

**`InboxTask`** (mutable): como mucho 3 visibles. Tipos: `RegisterTaxFiling`, `ReviewDocument`, `PostFilingDifference`, `IntegrityFinding` y `DeadlineApproaching`.

---

## 4. Patrón de revisiones (común a facturas registradas y gastos)

```
document (cabecera, inmutable)          revision (solo inserción)                  current_revision (mutable, no fiscal)
 id, tenant_id, kind, ...  1───n        id, tenant_id, document_id,        1───1   tenant_id, document_id,
                                         revision_no, reason, payload...            revision_id, revision_no, accrual_date
                                        UNIQUE (tenant_id, document_id, revision_no)
```

- **Escritura:**
  1. bloqueo `doc:`;
  2. bloqueos `period:` del periodo anterior y del nuevo;
  3. lectura de `current_revision`;
  4. comprobar `If-Match == revision_no`;
  5. `INSERT revision (revision_no + 1)`;
  6. `UPDATE current_revision`.

  Una violación de `UNIQUE` (23505) devuelve **412** (R5 A-04).
- **Lectura del vigente:** `current_revision` con índice `(tenant_id, accrual_date)`, que sirve a los cálculos por trimestre y evita `DISTINCT ON` (R5 P-01).
- **ETag** del documento = `revision_no`.

---

## 5. Esquema de datos por schema

Convenciones:
- `snake_case`;
- todas las tablas de negocio con `tenant_id uuid NOT NULL`, PK `id uuid` (UUIDv7) y `UNIQUE (tenant_id, id)` como destino de las FKs compuestas;
- `created_at timestamptz` y `created_by uuid`;
- **F** = tabla fiscal de solo inserción (rol `contelva_app`: `SELECT, INSERT`); **M** = mutable (`SELECT, INSERT, UPDATE`, con `xmin` como token).

### 5.1 `accounts`

| Tabla | Tipo | Columnas clave | Restricciones |
|---|---|---|---|
| `tenants` | M | `tax_id`, `tax_id_kind`, `legal_name`, `status`, `closing_started_at` | `UNIQUE (tax_id) WHERE status IN ('active','blocked')`; trigger que impide cambiar `tax_id` |
| `taxpayer_profiles` | F | `effective_from`, `irpf_method`, `activity_start_date`, `income_tax_buffer_pct`, `reta_monthly_amount`, `reta_charge_day` | `PK (tenant_id, effective_from)`; `CHECK (irpf_method IN ('ED_NORMAL','ED_SIMPLIFIED'))` |
| `user_tenant_memberships` | M | `user_id`, `role`, `revoked_at` | `UNIQUE (user_id, tenant_id)`; `CHECK (role IN ('owner','demo_readonly'))` |

Identity (usuarios, credenciales, passkeys) vive en el schema `identity`, gestionado por ASP.NET Core Identity.

### 5.2 `contacts`

| Tabla | Tipo | Columnas clave | Restricciones |
|---|---|---|---|
| `contacts` | M | `roles` (customer/supplier), `tax_id`, `tax_id_kind`, `name`, `country`, `address` (complex type), `archived_at` | `UNIQUE (tenant_id, tax_id) WHERE archived_at IS NULL AND tax_id IS NOT NULL` |

### 5.3 `invoicing`

| Tabla | Tipo | Columnas clave | Restricciones |
|---|---|---|---|
| `registered_issued_invoices` | F | `kind`, `corrective_method`, `original_invoice_id`, `external_number`, `normalized_number`, `issuer_tax_id`, `source_system`, `attachment_document_id` | `CHECK (source_system IS NOT NULL OR attachment_document_id IS NOT NULL)`; `CHECK ((kind='CORRECTIVE') = (original_invoice_id IS NOT NULL))`; `FK (tenant_id, original_invoice_id) → (tenant_id, id)` |
| `registered_issued_invoice_revisions` | F | `invoice_id`, `revision_no`, `reason`, `customer_contact_id`, `customer_name`, `customer_tax_id`, `issue_date`, `operation_date`, `accrual_date`, `withholding_rate`, `withholding_amount`, `total`, `consistency_status`, `post_filing_adjustment` | `UNIQUE (tenant_id, invoice_id, revision_no)`; `CHECK (revision_no >= 1)`; `CHECK (revision_no = 1 OR reason IS NOT NULL)`; `FK (tenant_id, invoice_id)` |
| `registered_issued_invoice_tax_lines` | F | `revision_id`, `line_no`, `tax_kind`, `rate numeric(7,4)`, `base numeric(18,2)`, `amount numeric(18,2)` | `PK (tenant_id, revision_id, line_no)` |
| `registered_issued_invoice_annulments` | F | `invoice_id`, `reason`, `annulled_at` | `UNIQUE (tenant_id, invoice_id)` |
| `active_invoice_numbers` | M (no fiscal, admite `DELETE`) | `issuer_tax_id`, `fiscal_year`, `normalized_number`, `disambiguator`, `invoice_id` | `PK (tenant_id, issuer_tax_id, fiscal_year, normalized_number, disambiguator)`; `disambiguator > 0` solo con la marca "es otra factura" auditada |
| `current_revision` | M (no fiscal) | `document_id`, `revision_id`, `revision_no`, `accrual_date` | `PK (tenant_id, document_id)`; índice `(tenant_id, accrual_date)` |
| `document_retention` | M (solo amplía) | `document_id`, `fiscal_year`, `retain_until` | Lo mantiene `Taxation` vía `.Contracts`; lo consulta el trigger de purga |

### 5.4 `expenses`

| Tabla | Tipo | Columnas clave | Restricciones |
|---|---|---|---|
| `expense_documents` | F | `sha256 bytea`, `original_object_key`, `derived_object_key`, `mime`, `size_bytes`, `pages`, `pixels` | `UNIQUE (tenant_id, sha256)`; `CHECK (mime IN (<lista cerrada>))`; `CHECK (size_bytes <= 15728640)` |
| `expense_document_states` | F | `document_id`, `state`, `at`, `detail` | Historial de la máquina de estados |
| `expense_document_current_state` | M | `document_id`, `state` | `PK (tenant_id, document_id)` |
| `extractions` | F (TTL de la respuesta cruda PENDIENTE de la EIPD) | `document_id`, `provider`, `model_version`, `fields jsonb` (valor, confianza, origen, bbox relativa), `raw_ref` | La respuesta cruda se guarda como objeto con su propio TTL, fuera de la fila |
| `expenses` | F | `document_id` (nullable: gasto sin ticket) | `FK (tenant_id, document_id)` |
| `expense_revisions` | F | `expense_id`, `revision_no`, `reason`, `supplier_contact_id`, `supplier_tax_id`, `supplier_name`, `document_kind`, `document_number`, `issue_date`, `registration_date`, `supplier_cash_basis`, `category`, `irpf_deductible_pct`, `withholding_rate`, `withholding_amount`, `total`, `consistency_status`, `duplicate_override`, `post_filing_adjustment` | `UNIQUE (tenant_id, expense_id, revision_no)`; mismas reglas de `reason`; índice `(tenant_id, supplier_tax_id, issue_date, total)` para duplicados |
| `expense_tax_lines` | F | `revision_id`, `line_no`, `tax_kind`, `rate`, `base`, `amount`, `vat_deductible_pct` | `PK (tenant_id, revision_id, line_no)` |
| `expense_annulments` | F | `expense_id`, `reason` | `UNIQUE (tenant_id, expense_id)` |
| `current_revision`, `document_retention` | M | igual que en `invoicing` | — |
| `supplier_category_rules` | M | `supplier_tax_id`, `category`, `deductible_pcts`, `learned_from` | Reglas aprendidas del usuario (IA D4) |

### 5.5 `treasury` *(→ tablas del schema `invoicing` por E-06)*

| Tabla | Tipo | Columnas clave | Restricciones |
|---|---|---|---|
| `settlements` | F | `direction`, `target`, `target_document_id`, `payment_date`, `amount numeric(18,2)`, `method` | `CHECK (amount > 0)`; `CHECK ((target IN ('INVOICE','EXPENSE')) = (target_document_id IS NOT NULL))`; índice `(tenant_id, target_document_id)` |
| `settlement_annulments` | F | `settlement_id`, `reason` | `UNIQUE (tenant_id, settlement_id)`; `FK (tenant_id, settlement_id)` |
| `cash_balance_anchors` (M2) | F | `as_of_date`, `amount`, `declared_at` | — |

### 5.6 `taxation`

| Tabla | Tipo | Columnas clave | Restricciones |
|---|---|---|---|
| `tax_rules` | Referencia (solo la migración escribe) | `code`, `valid_from`, `valid_to`, `value jsonb`, `source_url`, `rule_set_version` | `EXCLUDE` o comprobación de no solapamiento de vigencias por `code`; `source_url NOT NULL` |
| `tax_period_locks` | F | `model`, `year`, `quarter`, `locked_at`, `reason ∈ {DEADLINE, FILED}` | `PK (tenant_id, model, year, quarter)`. La ausencia de fila significa abierto |
| `tax_filings` | F | `model`, `year`, `quarter`, `kind`, `supersedes_filing_id`, `filed_on`, `origin`, `boxes jsonb`, `result_amount`, `settlement_option`, `payment_due_date`, `rule_set_version`, `inputs_digest` | `UNIQUE (tenant_id, model, year, quarter) WHERE kind='ORIGINAL'`; `CHECK ((kind='RECTIFYING') = (supersedes_filing_id IS NOT NULL))` |
| `income_tax_return_registrations` | F | `fiscal_year`, `filed_on` | `UNIQUE (tenant_id, fiscal_year)` |

### 5.7 `notifications`

| Tabla | Tipo | Columnas clave | Restricciones |
|---|---|---|---|
| `inbox_tasks` | M | `type`, `subject_ref`, `status`, `due_on` | `UNIQUE (tenant_id, type, subject_ref) WHERE status='open'` |

### 5.8 `platform` (building blocks)

| Tabla | Tipo | Columnas clave | Restricciones / notas |
|---|---|---|---|
| `jobs` | M | `type`, `payload`, `run_at`, `status`, `attempts`, `max_attempts`, `locked_until`, `locked_by`, `last_error`, `dedup_key` | Índice `(status, run_at)`; `UNIQUE (dedup_key) WHERE dedup_key IS NOT NULL`; *payloads* personales purgados a los 30 días |
| `job_effects` | M | `job_id`, `effect_key` | `UNIQUE (effect_key)` |
| `idempotency_records` | M | `user_id`, `method`, `route_template`, `key`, `request_hash`, `status`, `response_status`, `response_body`, `expires_at` | `UNIQUE (tenant_id, user_id, method, route_template, key)`; TTL 24 h |
| `audit_log` | F | `segment_id`, `seq`, `actor_ref`, `action`, `entity`, `entity_id`, `changed_fields`, `value_digests`, `security_event_id`, `prev_hash`, `hash` | `UNIQUE (segment_id, seq)`. Cadena **por tenant y ejercicio**. Sin IP ni valores personales en claro. Digests con HMAC por tenant (recomendación por R5 S-06, ver `12-seguridad-y-pruebas.md`) |
| `audit_segments` | F | `tenant_id`, `fiscal_year`, `opening_anchor_hash`, `closing_hash`, `closed_at` | La purga borra segmentos completos y deja una lápida |
| `security_events` | M (TTL 12 meses) | `ip`, `user_agent`, `event`, `at` | **Fuera** de la cadena (R5 A-06) |
| `integrity_findings` | M | `kind`, `refs`, `severity`, `status` | Alimentada por la reconciliación; un huérfano entre tenants es un incidente de seguridad |
| `legal_holds` | F (alta y liberación como inserciones) | `scope`, `reason`, `released_at_event` | Suspende la purga |

---

## 6. Restricciones transversales (SQL ilustrativo)

**FK compuesta dentro de un schema** (R5 A-09):

```sql
ALTER TABLE expenses.expense_revisions
  ADD CONSTRAINT fk_rev_expense
  FOREIGN KEY (tenant_id, expense_id) REFERENCES expenses.expenses (tenant_id, id);
```

**Solo inserción con la única excepción de purga** (R5 A-05, ADR-010, ADR-011):

```sql
REVOKE UPDATE, DELETE ON ALL TABLES IN SCHEMA invoicing FROM contelva_app;  -- y GRANT UPDATE solo a tablas M
-- Trigger BEFORE UPDATE OR DELETE en cada tabla F:
--   UPDATE  -> RAISE EXCEPTION siempre.
--   DELETE  -> permitido solo si current_user = 'contelva_purge'
--              AND ( (retain_until < current_date AND NOT legal_hold_activo)
--                    OR tenant en Closing con periodo de gracia vencido y sin obligación legal de Contelva )
--              y se escribe una lápida en platform.audit_log.
```

**Cierre por periodo (comprobación en el handler, bajo bloqueo):**

```sql
SELECT pg_advisory_xact_lock(hashtextextended('period:'||@tenant||':'||@y||'Q'||@q, 0));
SELECT 1 FROM taxation.tax_period_locks WHERE tenant_id=@tenant AND model=@model AND year=@y AND quarter=@q;
```

La lectura del bloqueo de periodo se hace a través de `ITaxPeriodQueries`. Al compartir la unidad de trabajo por petición, se ejecuta en la misma transacción.

**RLS (si el *spike* pasa; ADR-009):**

```sql
ALTER TABLE expenses.expenses ENABLE ROW LEVEL SECURITY;
ALTER TABLE expenses.expenses FORCE ROW LEVEL SECURITY;
CREATE POLICY tenant_isolation ON expenses.expenses
  USING (tenant_id = current_setting('app.tenant_id', true)::uuid)
  WITH CHECK (tenant_id = current_setting('app.tenant_id', true)::uuid);
```

VERIFICADO (citado por R5 A-13): el propietario ignora la RLS sin `FORCE`, `BYPASSRLS` la ignora siempre y las comprobaciones de `UNIQUE`/FK no aplican RLS (https://www.postgresql.org/docs/18/ddl-rowsecurity.html).

---

## 7. Retención (estructura)

- `retain_until` **por documento** = `max(31/12 de N+7; ampliaciones por regularizaciones o compensaciones pendientes, hasta 10 años)`, con `legal_hold` (ADR-011). El cálculo lo hace `Taxation` y lo materializa en `document_retention`, que solo se amplía.
- **Baja de la cuenta:** `Closing`, exportación completa y legible, periodo de gracia configurable, y después **devolución y supresión** (art. 28.3.g RGPD), salvo una obligación legal de Contelva. Requiere revisión de un jurista antes de M2 [HUMANA].
- **Almacenamiento de objetos:** la purga borra **todas las versiones** de `original/` y `derived/`. Test: `ListObjectVersions` sobre el prefijo devuelve 0 (R5 K-02).

---

## 8. Fase 2 (diseñada, no construida)

| Elemento | Diseño |
|---|---|
| `InvoiceSeries` | Contador transaccional `UPDATE … SET next_value = next_value + 1 RETURNING` en la transacción de emisión; sin `SEQUENCE` (VERIFICADO: https://www.postgresql.org/docs/current/functions-sequence.html) |
| `Invoice` emitida | Inmutable; nombres de campos según EN 16931; sin columnas mutables (cobro en Treasury; envío en `billing_record_submissions`) |
| `BillingRecord` | Agregado separado dentro de `Invoicing`, de solo inserción, SHA-256 encadenado **por NIF obligado** (no por `tenant_id`; R5 E-01) |
| Factura electrónica recibida | Documento XML como original legal, sin derivado y sin OCR; parser con DTD y entidades externas desactivadas (R5 E-02) |

---

## 9. Observaciones para el coordinador

1. **Excepción de purga por baja de cuenta.** El trigger de R5 A-05 solo admite `DELETE` con `retain_until < current_date`. D-11 bis exige además **suprimir en la baja** tras el periodo de gracia, antes de `retain_until`. He añadido esa segunda condición al trigger (§6). Debe confirmarse con el jurista, porque convierte la baja en la vía principal de borrado anticipado.
2. **Periodos bloqueados sin `TaxFiling`.** D-06 bis hace que "Impuestos a apartar" solo sume periodos abiertos y no declarados. Un trimestre bloqueado por plazo vencido **sin** `TaxFiling` registrada deja de sumar aunque el usuario aún no haya pagado (por ejemplo, presentación tardía). Propongo mostrarlo como "pendiente de registrar" con su estimación, sin restarlo de la cifra principal. Hay que validarlo con Fiscal y UX. *→ Resuelta por R-06: sigue sumando con la etiqueta "Fuera de plazo – pendiente de registrar" (ver §3.6).*
3. **Precisión de tipos.** Uso `numeric(7,4)` (Fiscal R3, O-qa-12) en lugar del `numeric(9,4)` de mi R2. No hay ningún D-xx que lo fije; queda dentro de ADR-005.
