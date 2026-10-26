# R3 — Agente 7: QA y fiabilidad (defensa y revisión)

Fecha: 2026-10-23. Clave: `qa-fiabilidad`. Marcas: **[V]** verificado hoy · **[S]** supuesto · **[P]** pendiente.

Verificación nueva de esta ronda:
- La FAQ de la AEAT sobre trazabilidad confirma que hay **una única cadena de registros por cada par SIF–obligado tributario**, con altas y anulaciones encadenadas en orden de generación e independientemente de la serie. [V] https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/caracteristicas-requisitos-sif-trazabilidad.html

---

## 1. Respuesta a las objeciones recibidas

| ID | Autor | Veredicto | Justificación con evidencia | Cambio aplicado |
|---|---|---|---|---|
| O-arquitectura-dotnet-13 | Arquitectura | **ACEPTADA** | En facturas recibidas o registradas se guardan los importes impresos (Fiscal R1 §2.2.5). El emisor puede haber redondeado por línea, así que un `CHECK` universal rechazaría documentos legítimos. | El `CHECK` aritmético solo se aplica a los desgloses que **calcula Contelva** (`CalculatedTaxBreakdown`: proformas, simulaciones y emisión en la fase 2). Los documentos de terceros (`DocumentTaxBreakdown`) llevan `consistency_status`, que calcula el validador único de Taxation (§2.6). |
| O-arquitectura-dotnet-14 | Arquitectura | **ACEPTADA** (ya en R2 §3.2) | Una lista blanca de columnas es una puerta de modificación. El cobro es un estado comunicado, no parte del documento (Legal F2). | Tablas cerradas sin columnas mutables. Cobros en `Treasury`, envíos en `submission_attempts` (fase 2). Trigger y `REVOKE` sin excepciones. |
| O-arquitectura-dotnet-15 | Arquitectura | **ACEPTADA** | Un gate que apunte a la ruta equivocada da falsos verdes. Las reglas viven como datos en el repositorio (O-arquitectura-dotnet-1, que apoyo). | El gate `fiscal-change-without-case` vigila `src/Modules/Taxation/**` y `src/Modules/Taxation/Rules/**`. Se añade una regla de ArchUnitNET que prohíbe tipos con nombre fiscal (`*Tax*Calculator*`, `*VatRate*`) y literales de tipo impositivo fuera de Taxation y SharedKernel. |
| O-arquitectura-dotnet-16 | Arquitectura | **ACEPTADA** | Lo cierra la FAQ de trazabilidad [V, arriba]. | Fase 2: cadena por (SIF, `IssuerTaxId`), con bloqueo por tenant al generar un registro. Los tests concurrentes y la PBT usan ese alcance. |
| O-fiscal-10 | Fiscal | **ACEPTADA** | El RD 1619/2012 no fija un método. Con banker's, 0,105 € pasa a 0,10 € (TC-05b), y la práctica administrativa es el redondeo aritmético (TEAC, [S] según Fiscal). | `MidpointRounding.AwayFromZero`, en un único punto (`Money`). Un test de arquitectura prohíbe `Math.Round` sin modo explícito fuera de `Money`. TC-05b pasa a ser golden obligatorio. |
| O-fiscal-11 | Fiscal | **ACEPTADA** | Es coherente con la opción (c). | Los *journeys* y los riesgos de emisión (R2, R3, R6 y R7 de R1) pasan a la sección "Fase 2" de la matriz. Los TC de emisión se reetiquetan como proforma o validación de documento registrado. Los 27 casos entran como `draft`. |
| O-frontend-angular-14 | Frontend | **ACEPTADA** | La concurrencia solo probada en el backend no verifica la UX del conflicto (O-ux-gui-24). | Se añaden dos E2E: conflicto 412 y doble clic con la misma `Idempotency-Key` (§2.10). |
| O-frontend-angular-15 | Frontend | **ACEPTADA PARCIAL** | El *tunnel* por el BFF mantiene `connect-src 'self'` y es coherente con la lección 068-02, que usa el *tunnel* contra los bloqueadores. Que el SDK 11.8 recoja Web Vitals es [S] y no lo he comprobado. | El *tunnel* va por la ruta del BFF. Los Web Vitals se recogen con Sentry solo si se confirma en la documentación oficial del SDK; si no, con la librería `web-vitals`. Ambas opciones solo con Sentry en región UE y DPA o, en su defecto, GlitchTip (O-legal-22). |
| O-ia-ocr-6 | IA/OCR | **ACEPTADA PARCIAL** | Tiene razón: las imágenes generadas sobrestiman la precisión, y la lección 081-03 pide un benchmark representativo, así que un dataset sintético no sirve para decidir proveedor. Mantengo, eso sí, la condición de Legal (R1 §4.13, "prohibido copiar datos reales a desarrollo"). Un ticket "anonimizado" sigue mostrando nombres, matrículas y NIF impresos, y tacharlos altera el problema que se mide. | Hay dos conjuntos. `eval-synthetic` (repositorio, CI, demo, casos de inyección). `eval-real`: tickets **del equipo y de pilotos con consentimiento explícito**, cubierto por la EIPD, cifrado, en un entorno de evaluación aislado y nunca en el repositorio ni en CI de PR. **Solo `eval-real` sirve para el umbral de aceptación del proveedor.** |
| O-ia-ocr-7 | IA/OCR | **ACEPTADA** (ya en R2 O-qa-27) | Las llamadas reales en cada PR son caras, no deterministas y exponen secretos en un repositorio público. | En el PR se usan respuestas grabadas (*record/replay*). La evaluación real es nocturna o se lanza al cambiar proveedor, modelo, prompt o umbrales, y bloquea el release (§2.9). |
| O-ia-ocr-8 | IA/OCR | **ACEPTADA** | Hace falta un solo nombre y una sola máquina de estados, y el nombre de negocio sigue la lección 025/08. | Puerto `IDocumentDataExtractor`. Estados `Uploaded → Queued → Extracting → Extracted \| ExtractionFailed → Confirmed \| Discarded`. Retiro `PendingExtraction` e `IOcrProvider`. |
| O-legal-18 | Legal | **ACEPTADA** (error factual mío) | La FAQ de trazabilidad lo dice de forma explícita [V]. | Cadena por (SIF, obligado), sin distinguir serie ni tipo de registro. |
| O-legal-19 | Legal | **ACEPTADA** | Duplica O-arquitectura-dotnet-14. | Ídem. |
| O-legal-20 | Legal | **ACEPTADA** | Coherente con (c). | El *journey* de emisión pasa a la fase 2. |
| O-legal-21 | Legal | **ACEPTADA** | El modo *compliance* impide la purga legal y choca con el RGPD. | *Object lock* en modo *governance*. La omisión del bloqueo se reserva a un rol separado con MFA y alerta. Test: la purga del job funciona solo con ese rol, y cualquier otro rol recibe un error. |
| O-legal-22 | Legal | **ACEPTADA** | Proveedor de EE. UU.: se aplica la misma condición que al resto (UE, DPA). | Sentry UE con DPA, o GlitchTip autoalojado en la UE. |
| O-producto-benchmark-13 | Producto | **ACEPTADA** | Ídem O-fiscal-11. | Ídem. |
| O-producto-benchmark-14 | Producto | **ACEPTADA PARCIAL** | Acepto separar *gates* de M1 y de M2. Rechazo bajar a M2 los controles baratos que sostienen la propia afirmación de calidad del TFM: golden, PBT, slice con PostgreSQL, arquitectura, BOLA, deriva de contrato, axe, secretos y dependencias. Con R2 suman unas 60 h [S]. Sin ellos, la DoD (§2.15) no se puede cumplir y el código generado por agentes queda sin red (regla del brief: "no presentar código como validado sin ejecutar pruebas"). | Reparto M1 / M2 en §2.12. Stryker como *gate*, k6, restauración, multinavegador, ZAP nocturno con reglas FAIL y evaluación OCR real pasan a M2. |
| O-producto-benchmark-15 | Producto | **ACEPTADA** | Los datos de la demo son sintéticos y llevan la etiqueta "Estimación". | La firma del asesor bloquea M2, no M1. |
| O-ux-gui-21 | UX | **ACEPTADA** | Coherente con (c). | Journey J1 (§2.10). |
| O-ux-gui-22 | UX | **ACEPTADA** | Un `disabled` nativo saca el botón del orden de foco y no lo anuncia (WCAG 4.1.2/4.1.3 [S]). | Patrón `aria-disabled` + "Guardando…" en `aria-live`. El E2E comprueba que el segundo clic no genera una segunda petición con efecto y que el anuncio existe. |
| O-ux-gui-23 | UX | **ACEPTADA** | La revisión automática solo cubre una parte de WCAG ([S]). Los criterios clave del producto (2.4.11, orden de foco, anuncio de importes) son manuales. | axe en cada PR, más una revisión manual con NVDA y TalkBack sobre T1–T8 y el criterio 2.4.11 con un checklist versionado: una vez antes de M1 (demo) y en cada release a partir de M2. |
| O-ux-gui-24 | UX | **ACEPTADA** | Falta la vista de usuario del contrato 409/412. | E2E del diálogo "Esto cambió en otro dispositivo". "Mantener mis cambios" solo aparece en entidades editables; en documentos cerrados no existe y hay un test negativo que lo comprueba. |

Además apoyo O-arquitectura-dotnet-1 y O-producto-benchmark-2: **las reglas fiscales se versionan como datos en el repositorio y no se editan en caliente**. Es la condición para que el gate golden tenga sentido.

---

## 2. Propuesta consolidada de QA y fiabilidad (versión final R3)

### 2.1 Principios

1. **El riesgo decide el esfuerzo** (lecciones 067-02 y 068-01). Lo que mueve dinero o cifras fiscales se prueba de forma exhaustiva (golden + PBT + mutación). La UI se prueba por comportamiento. Los tipos y constantes no se prueban.
2. **La cobertura es una señal, no un objetivo.** Solo bloquea en `Taxation` y en `Money` (con *ratchet*). La calidad de los tests se mide con mutación.
3. **CI es la autoridad.** Los hooks locales son opcionales (067-04) porque se saltan con `--no-verify`, mientras que CI no.
4. **Base de datos real.** Integración siempre con PostgreSQL 18 en Testcontainers. Nada de InMemory ni SQLite.
5. **Defensa en profundidad.** Las invariantes financieras se protegen en el dominio **y** en la BD (permisos, triggers y `CHECK` donde aplique).
6. **Ningún cambio crítico se aprueba solo por el agente que lo produce.** El revisor IA (052) comenta y la aprobación es humana (CODEOWNERS).

### 2.2 Herramientas (versiones, licencias y estado verificados en R1 y R2)

| Uso | Elegida | Licencia | Descartadas y por qué |
|---|---|---|---|
| Framework .NET | xUnit v3 4.0.2 | Apache-2.0 | NUnit 5 y MSTest 4: válidos pero sin ventaja diferencial. TUnit: soporte de Stryker y cobertura [P]. |
| Aserciones | AwesomeAssertions 9.6 | Apache-2.0 | FluentAssertions ≥ 8: comercial (Xceed). Shouldly: 21 meses sin release. |
| Dobles | Fakes escritos a mano para los puertos; NSubstitute 6.2 | BSD-3 | Moq: riesgo de gobernanza (SponsorLink, 2023). |
| BD de integración | Testcontainers.PostgreSql 4.16 + Respawn 7 + WebApplicationFactory 10 | MIT / Apache-2.0 / MIT | InMemory y SQLite: falsos verdes. |
| Arquitectura | TngTech.ArchUnitNET 0.13.4 | Apache-2.0 | NetArchTest: sin release desde 2021. |
| PBT | CsCheck 4.9.1 (.NET) y fast-check 4.10 (TS) | Apache-2.0 / MIT | FsCheck 3.6: válido, pero orientado a F#. |
| Snapshots | Verify.XunitV3 33.3 | MIT | — |
| Mutación | Stryker.NET 5.0 | Apache-2.0 | StrykerJS solo si el front llega a tener lógica de importes (no debería: el front no calcula). |
| Simulación HTTP | WireMock.Net 2.19 | Apache-2.0 | — |
| Datos sintéticos | Bogus 35.6 + generadores propios de NIF/IBAN válidos y ficticios | MIT | — |
| Frontend | Vitest 5 + @testing-library/angular + MSW (solo componente) | MIT | Karma (deprecado), Jest (un segundo runner). |
| E2E y accesibilidad | Playwright 1.64 + @axe-core/playwright 4.14 | Apache-2.0 / MPL-2.0 | — |
| Carga (M2) | k6 v2.3 (herramienta de CI, no se distribuye) | AGPL-3.0 | NBomber: de pago para uso organizacional. |
| DAST | ZAP 2.17 baseline | Apache-2.0 | — |
| SAST, SCA y secretos | CodeQL [S: gratuito en repositorio público], NuGetAudit, `npm audit`, Dependabot, gitleaks [S] | — | Snyk: de pago en repositorio privado. Renovate: más potente, pero añade una pieza. |
| Observabilidad | OpenTelemetry .NET 1.20; Sentry (UE + DPA) o GlitchTip | Apache-2.0 / MIT (SDK) | — |

Listas en CI:
- **Paquetes prohibidos:** `FluentAssertions` ≥ 8, `MediatR` ≥ 13, `AutoMapper` ≥ 15, `NBomber` y `Hangfire.*` (LGPL o comercial, [V] R2).
- **Licencias permitidas en *runtime*:** MIT, Apache-2.0, BSD, MPL-2.0 y PostgreSQL. AGPL solo en herramientas de CI.

### 2.3 Capas de prueba por hito

| Capa | M1 (demo TFM) | M2 (puerta de producción) | Fase 2 (emisión) |
|---|---|---|---|
| Unit de dominio (`Money`, validador, reglas, estados) | Bloquea el PR | Bloquea el PR | — |
| Golden fiscal | Runner y esquema; casos `draft` bloquean el PR como regresión | Solo `expert-approved` autoriza el cálculo en producción | Casos de emisión y rectificativas |
| PBT (invariantes de §2.5) | Bloquea el PR | Bloquea el PR | Numeración y cadena |
| Slice con PostgreSQL | Bloquea el PR | Bloquea el PR | — |
| Contrato OpenAPI (snapshot + deriva del cliente Orval + importes como `string`) | Bloquea el PR | Bloquea el PR | — |
| Arquitectura | Bloquea el PR | Bloquea el PR | — |
| BOLA: test negativo entre tenants por endpoint | Bloquea el PR | Bloquea el PR | — |
| RLS (4 tests del spike, R2 O-qa-3) | — | Bloquea el PR | — |
| E2E de humo (Chromium) contra el backend real | Bloquea el PR | Bloquea el PR | + emisión |
| E2E multinavegador | — | Nocturno, bloquea el release | — |
| axe (serious/critical) | Bloquea el PR | Bloquea el PR | — |
| Revisión manual de accesibilidad (T1–T8, NVDA + TalkBack, 2.4.11) | Una vez antes de la demo | En cada release | — |
| Mutación (Taxation + `Money`) | Informativa, nocturna | ≥ 80 % [S], bloquea el release | — |
| OCR: *replay* en PR / evaluación real | *Replay* en PR | + evaluación real nocturna, bloquea el release | — |
| Seguridad: secretos, NuGetAudit, `npm audit`, CodeQL | Bloquea el PR | Bloquea el PR | — |
| ZAP baseline | Informativo contra la demo | Reglas FAIL, bloquea el release | — |
| k6 | — | Antes de usuarios reales | — |
| Restauración de backup | — | Mensual automatizada + simulacro trimestral | — |

### 2.4 Golden fiscal

- **Reglas como datos en el repositorio:** `src/Modules/Taxation/Rules/<año>/*.json` (código, `validFrom`/`validTo`, valor, `sourceUrl`). Se cargan en BD en la migración o el *seed*. **No hay edición en caliente.**
- **Casos:** `tests/fiscal-cases/<dominio>/<ejercicio>/*.yaml`. Campos: `id`, `description`, `inputs`, `expected` (incluye las **casillas intermedias** del 303 y el 130, no solo el resultado), `legalBasis`, `validFrom`/`validTo`, `status` (`draft` | `expert-approved`), `validatedBy` y `validatedOn`. Los valida un JSON Schema en CI.
- **Reglas de diseño de casos:**
  - Ningún importe parcial repetido entre conceptos distintos (lección de TC-07).
  - Cada fórmula con al menos un caso límite: un trimestre a 0 seguido de uno positivo en el 130, la minoración, y el redondeo a 0,005.
  - Para cada regla, un caso dentro de vigencia y otro fuera (TC-24).
- **Dos caminos:**
  - `CalculatedTaxBreakdown`: proformas y fase 2, por tipo y por documento, con `AwayFromZero`.
  - `DocumentTaxBreakdown`: documentos registrados o recibidos. Guarda lo impreso y no se recalcula nunca, lo que tiene su propio test. Su `consistency_status` lo calcula el **validador único** con la tolerancia que fije Fiscal (±0,01 € por tipo, O-fiscal-12).
- **Gates:**
  - `fiscal-change-without-case`: un diff en `src/Modules/Taxation/**` sin un diff en `tests/fiscal-cases/**` hace fallar el PR.
  - CODEOWNERS humano en reglas, casos y snapshots.
  - Los 27 casos de Fiscal R1 entran como `draft` con las correcciones de R2: TC-07 con el ticket a 9,45 y TC-11 en `draft` hasta que se resuelva su contradicción con la fórmula B.

### 2.5 Invariantes PBT (CsCheck)

1. `Money`: solo `decimal`. Redondeo `AwayFromZero` a 2 decimales en un único punto. Sumas asociativas y conmutativas. Error si se mezclan monedas.
2. `CalculatedTaxBreakdown`: `total = Σ bases + Σ cuotas + recargo − retención`. La cuota por tipo se redondea una vez. El resultado no varía al permutar las líneas.
3. Validador de documentos: es determinista y simétrico, y nunca modifica los importes de entrada.
4. Cobros (`ReceivableAccount`): para cualquier secuencia de cobros y anulaciones, `0 ≤ Σ aplicado ≤ total`. Repetir el mismo comando con la misma `Idempotency-Key` equivale a ejecutarlo una vez.
5. Reservas (fórmula única de Taxation, Fiscal R2 C5):
   - Cada factura aporta su cuota a `reservaIVA` como mucho una vez.
   - Los resultados negativos no restan.
   - `disponible` puede ser negativo y se muestra.
   - Un pago de RETA ya registrado no se resta dos veces.
6. Estimaciones: el resultado del 303 es la suma de las contribuciones de cada documento confirmado. Los documentos no confirmados (OCR) aportan 0.
7. Retención: `retainUntil ≥ 31/12 de N+6` para todo documento fiscal [según la fórmula de Fiscal O-fiscal-5]. Con `legalHold` nunca se purga.
8. *(Fase 2)* Numeración por (tenant, serie, ejercicio): 1..n sin huecos tras rollbacks. La cadena por (SIF, obligado) detecta la alteración de cualquier campo de la huella en su índice.

### 2.6 Integridad de datos

- **Documentos registrados (opción c):** versionado *append-only*.
  - Corregir un error de transcripción (OCR, tecleo) crea **una nueva versión** con motivo, actor y fecha. La versión anterior se conserva y nunca se hace `UPDATE`.
  - Solo se pueden crear versiones si el periodo **no** está marcado como "presentado". Después, la corrección entra solo como **rectificativa registrada**.
  - Esto concilia la postura de Arquitectura (editable con auditoría) y la de Fiscal (rectificativa) (§3, punto 1).
  - El rol de la aplicación no tiene `UPDATE`/`DELETE` sobre las tablas de versiones; se comprueba con un test que espera `42501`.
- **`CHECK` aritmético** solo en tablas calculadas por Contelva. En las de terceros se usa `consistency_status`.
- **Unicidad:**
  - (tenant, NIF emisor, número de origen, fecha) en facturas registradas, como aviso fuerte de duplicado de negocio.
  - (tenant, SHA-256) en documentos: idempotente, devuelve el existente.
  - (tenant, `Idempotency-Key`).
- **FK** solo dentro de cada schema, sin borrado físico (se archiva), y un job nocturno de reconciliación referencial con test de detección.
- **Auditoría:** cadena de *hash* por tenant con payload **seudónimo** (IDs, campos y *hash* de valores). Los valores personales que deban conservarse van en una tabla por interesado cifrada con una clave por interesado (*crypto-shredding*). Tras una purga, el verificador sigue en verde (test).
- **Retención:** `retainUntil` por documento (fórmula de Fiscal O-fiscal-5) y `legalHold`. Job de purga con *dry-run*, registro y tests con `FakeTimeProvider`. La supresión RGPD equivale a un bloqueo hasta `retainUntil`.
- **Documentos:**
  - Se sube el **original** sin compresión en cliente.
  - El SHA-256 lo calcula el servidor sobre los bytes recibidos.
  - El servidor genera un derivado para OCR sin EXIF.
  - Antivirus con test EICAR.
  - Almacenamiento con versionado y *object lock* en modo *governance*.
  - *Scrubbing* semanal por muestreo rotatorio (100 % al mes) y detección de huérfanos en ambos sentidos. La métrica "justificantes perdidos = 0" se alimenta de este job.
- **Backups (M2):** PITR y copia lógica diaria cifrada en otra región del EEE. Restauración mensual automatizada en un contenedor (conteos, verificador de auditoría, muestreo de checksums y smoke de la API) y simulacro trimestral con RTO/RPO medidos.

### 2.7 Concurrencia e idempotencia

| Caso | Control | Prueba |
|---|---|---|
| Edición concurrente de una entidad editable | `xmin` → `ETag`; `If-Match` obligatorio → **412** | Slice: modificar por SQL entre lectura y escritura. E2E del diálogo de conflicto. |
| Conflicto de estado (documento ya confirmado o presentado) | **409** con `ProblemDetails` y código estable | Slice |
| Doble clic o reintento de red en un POST con efecto económico (cobro, confirmación de gasto, registro de factura) | `Idempotency-Key` + UNIQUE; misma clave con otro cuerpo → 422; en curso → 409 | 2 POST concurrentes → 1 efecto y respuestas idénticas. E2E de doble clic. |
| Cobros concurrentes sobre un mismo documento | `ReceivableAccount` local en `Treasury`, alimentada por el inbox y bloqueada al aplicar | N cobros concurrentes por el pendiente → 1 éxito |
| Subida repetida u offline | SHA-256 del servidor + `Idempotency-Key` persistida en IndexedDB | Playwright offline → online → recarga: 1 documento |
| Consumidores del outbox o de la cola | Inbox (`message_id`) | Entrega duplicada → 1 efecto |
| *(Fase 2)* Numeración y cadena | `UPDATE … RETURNING` en la transacción de emisión; bloqueo de la cabeza de la cadena por (SIF, obligado) | 50 emisiones paralelas → 1..50 y cadena íntegra |

### 2.8 Resiliencia

- **Una sola cola en PostgreSQL** (`SKIP LOCKED`) en `BuildingBlocks` para outbox, OCR, alertas y purgas, con *backoff*, *dead-letter* y alerta por antigüedad. Requisito de testabilidad: `DrainAsync()` para vaciarla de forma síncrona en los tests.
- **HTTP saliente** con `Microsoft.Extensions.Http.Resilience`:
  - Para OCR, el handler estándar con timeouts ajustados.
  - Para cualquier POST no idempotente, `DisableForUnsafeHttpMethods()` [V] y reintento a nivel de cola.
- **Degradación del OCR:** `ExtractionFailed` o un circuito abierto no bloquean la entrada manual, y la imagen queda guardada. Hay un interruptor de configuración para desactivar el proveedor. Se prueba con un fake que falla.
- **Health checks** de BD, almacenamiento y antigüedad de la cola, separados en *liveness* y *readiness*.

### 2.9 Calidad del OCR

- **PR:** tests deterministas de *mapping*, validador, *scoring* y estados con respuestas grabadas del proveedor (fixtures JSON versionados). Incluye casos adversariales de inyección en `eval-synthetic`.
- **Nocturno o al cambiar proveedor, modelo, prompt o umbrales:** evaluación real sobre `eval-real`, en un entorno protegido. Bloquea el release (M2).
- **Umbrales iniciales** (IA R2, [S], los fija el responsable): total ≥ 98 %, fecha ≥ 97 %, NIF del emisor ≥ 95 %, IVA por tipo ≥ 90 %, errores con confianza alta ≤ 1 %, más el coste y la latencia P95. Métricas: `extraction_accuracy_<campo>` (gate) y `ocr_accepted_without_edit` (producto).
- **Test de configuración:** *endpoint* en región UE, versión del modelo fijada (nunca `latest`) y ausencia de EXIF en el derivado enviado.

### 2.10 Journeys E2E de humo (M1, contra el backend real con Docker Compose)

- **J1.** Alta → registrar una factura emitida (PDF + QR VERI*FACTU o manual) → registrar cobro → IVA estimado y "Disponible para ti".
- **J2.** Foto de ticket → `Extracted` → revisión de los campos dudosos → confirmar → el IVA estimado cambia.
- **J3.** OCR caído (fake) → entrada manual con la imagen guardada.
- **J4.** Exportación de libros del trimestre: el CSV coincide con el golden.
- **J5.** Doble clic en "Registrar cobro" → 1 cobro; anuncio `aria-live`.
- **J6.** Conflicto 412 → diálogo; "Mantener mis cambios" no aparece en un documento cerrado.
- **J7** (si se aprueban las proformas). Proforma con marca de agua "NO ES FACTURA" y prefijo `PRO-`. Test de contrato: ningún endpoint genera un documento con serie y número de factura.

Cada journey incluye una pasada de axe. Se usa el Page Object Model, selectores `getByRole` y `trace: on-first-retry` (065-05, 067-03).

### 2.11 Seguridad (vista de pruebas)

- **Siempre:**
  - BOLA negativo por endpoint, más un test de arquitectura que exige el filtro de tenant con nombre.
  - CSRF: una petición sin `X-XSRF-TOKEN` recibe 400/403.
  - La cookie de sesión es `HttpOnly`, `Secure` y `SameSite`.
  - MFA con TOTP desde una semilla de prueba sembrada.
  - Reautenticación en acciones sensibles.
  - Canario de NIF/IBAN en los logs.
- **M2:** los 4 tests de RLS del spike (R2 O-qa-3), MFA obligatoria y la prueba de omisión del bloqueo del *object lock*.

### 2.12 Quality gates en CI

**Bloquean el PR (M1 en adelante):**
- *Build* y analizadores.
- Unit, slice, contrato, arquitectura y BOLA.
- Golden y `fiscal-change-without-case`.
- PBT.
- Cobertura de ramas ≥ 95 % en Taxation y `Money`, con *ratchet*.
- E2E de humo y axe.
- Secretos, NuGetAudit/`npm audit` (High y Critical) y CodeQL.
- Lista de paquetes prohibidos y de licencias permitidas.
- CODEOWNERS humano en Taxation, reglas, casos, snapshots, migraciones, auth/tenancy e inmutabilidad.

**Bloquean el release (M2):**
- Stryker ≥ 80 % [S].
- E2E multinavegador.
- ZAP con reglas FAIL.
- Evaluación OCR real.
- k6 frente a los SLO (p95 de lectura < 500 ms [S]).
- Restauración de backup en verde en los últimos 31 días.
- Revisión manual de accesibilidad.
- Casos `expert-approved` para todo perfil habilitado.

**Informativos:** cobertura global, Lighthouse y Stryker en M1.

Los secretos van en *environments* protegidos y nunca están disponibles para PR de forks.

### 2.13 Demo (M1) y datos

- Infraestructura separada de `prod`.
- Datos sintéticos (Bogus + NIF/IBAN válidos ficticios) con *seed* determinista y reset nocturno.
- `FakeExtractor` por defecto.
- Registro cerrado y *rate limiting*.
- Cuenta demo sin MFA, documentada en el README como excepción del entorno.
- Sin AEAT ni su entorno de pruebas.
- Banner "Datos ficticios. Sin validez fiscal".

### 2.14 Coste estimado de la infraestructura de calidad [S]

| Partida | M1 (h) | M2 (h) |
|---|---|---|
| Pipeline de CI y fixture de Testcontainers (un único proyecto de integración) | 12 | — |
| Tests de arquitectura y listas de paquetes y licencias | 5 | — |
| Runner golden, esquema y gate de rutas | 8 | — |
| PBT de dinero, reservas y cobros | 10 | — |
| Idempotencia, `xmin`/412, BOLA e inmutabilidad por versiones | 10 | — |
| E2E J1–J6 + axe | 16 | — |
| Gates de seguridad y canario de logs | 6 | — |
| Deriva del contrato | 4 | — |
| *Replay* de OCR | 4 | — |
| RLS (4 tests) | — | 6 |
| Job de restauración y simulacro | — | 10 |
| Stryker como gate | — | 4 |
| k6 | — | 10 |
| E2E multinavegador y ZAP con reglas | — | 5 |
| *Harness* de evaluación OCR real | — | 8 |
| *Scrubbing*, verificador de auditoría y purga | — | 8 |
| **Total** | **≈ 75** | **≈ 51** |

Los tests de cada funcionalidad no están aquí: van dentro de su épica, con un recargo de entre el 20 % y el 30 % [S].

### 2.15 Matriz de riesgos revisada

P = probabilidad, I = impacto (A/M/B).

**MVP (M1/M2):**

| # | Riesgo | P | I | Control | Prueba | Hito |
|---|---|---|---|---|---|---|
| R1 | Estimación de IVA/IRPF errónea (regla o redondeo) | M | A | Motor único en Taxation; reglas como datos versionados; `AwayFromZero` | Golden (casillas intermedias) + PBT 2, 5 y 6 + Stryker | M1 (`draft`) / M2 (firmados) |
| R2 | Cifra "Disponible para ti" incoherente o con doble cómputo | M | A | Fórmula única en Taxation (Fiscal R2 C5) | Golden + PBT 5 | M1 |
| R3 | Factura registrada alterada sin rastro o tras presentar el periodo | M | A | Versionado *append-only*; bloqueo tras "presentado"; `REVOKE` | Slice con SQL directo → 42501; test de periodo presentado | M1 |
| R4 | Documento de tercero rechazado o recalculado indebidamente | M | M | Dos caminos; `consistency_status`; validador único | Golden con redondeo por línea del emisor | M1 |
| R5 | Cobro duplicado o que supera el total | A | M | `Idempotency-Key`; `ReceivableAccount` con bloqueo | Concurrencia + PBT 4 + E2E J5 | M1 |
| R6 | Pérdida de cambios por edición concurrente | M | M | `ETag`/`If-Match` → 412 | Slice + E2E J6 | M1 |
| R7 | Fuga entre tenants | M | A | Filtro con nombre + BOLA (M1); RLS (M2) | BOLA por endpoint; 4 tests de RLS | M1/M2 |
| R8 | Pérdida o corrupción de un justificante | B | A | Original + SHA-256 en servidor + versionado/*object lock* + *scrubbing* | Upload idempotente; *scrubbing* y huérfanos | M1/M2 |
| R9 | Backup inservible | M | A | PITR + copia lógica + restauración mensual | Job de restauración | M2 |
| R10 | Caída del OCR que bloquea gastos | A | M | Cola + `ExtractionFailed` + entrada manual + interruptor | J3; fake que falla | M1 |
| R11 | OCR mal calibrado: el usuario confirma errores | M | A | Umbrales por campo; resaltado de campos dudosos; nada computa sin confirmar | Evaluación real; PBT 6 | M2 |
| R12 | Inyección de prompt mediante el documento | M | M | Salida con esquema; sin herramientas; validador determinista | Casos adversariales en `eval-synthetic` | M1 |
| R13 | Datos personales en logs, Sentry o el dataset | M | A | Redacción; `sendDefaultPii=false`; *replay* desactivado; `eval-real` aislado | Canario NIF/IBAN; revisión de la EIPD | M1/M2 |
| R14 | Auditoría o retención incompatibles con el RGPD | M | A | Payload seudónimo; *crypto-shredding*; `retainUntil` + `legalHold` | Purga → verificador en verde; `FakeTimeProvider` | M2 |
| R15 | Dependencia vulnerable o licencia incompatible | M | M | NuGetAudit, `npm audit`, Dependabot, listas | Gate de CI | M1 |
| R16 | El agente "arregla" un test cambiando el resultado esperado | A | A | CODEOWNERS en casos y snapshots; gate de rutas; mutación | Gate + revisión humana | M1 |
| R17 | Contrato front/back roto (importes como `number`) | M | M | Snapshot OpenAPI + Orval + importes `string` | Deriva del contrato + test de esquema | M1 |
| R18 | Tests inestables (*flaky*) | M | M | Imagen fijada; `TimeProvider`; *replay* de OCR; sin `sleep` | Cuarentena con *issue* obligatoria | M1 |
| R19 | Cambio normativo no reflejado | M | A | Vigencias; revisión trimestral; reglas por PR | Golden por ejercicio | M2 |
| R20 | Accesibilidad insuficiente | M | M | Componentes accesibles; `aria-disabled` | axe + revisión manual T1–T8 | M1/M2 |
| R21 | Confusión de proforma con factura (si hay proformas) | M | A | Marca de agua, prefijo `PRO-`, sin serie | J7 + test de contrato | M1 |
| R22 | Abuso de la demo pública (coste, datos reales) | M | M | `FakeExtractor`; registro cerrado; *rate limit*; reset | ZAP contra la demo; test de configuración | M1 |
| R23 | Rendimiento degradado | B | M | Índices (tenant, fecha); paginación | k6 | M2 |

**Fase 2 (emisión, archivados del MVP):**
- Números duplicados o con huecos.
- Doble emisión.
- Duplicado o pérdida en el envío a la AEAT.
- Ruptura de la cadena por (SIF, obligado).

Sus controles y pruebas son los de §2.7 (última fila) y la PBT 8.

### 2.16 Definition of Done revisada (tareas implementadas por agentes de IA)

Una tarea está **Done** solo con evidencia en el PR de cada punto aplicable:

1. **Trazabilidad:** enlace a la tarea o especificación y al ADR, más el alcance (qué cambia y qué no).
2. **Test primero:** se pega el RED observado y después el GREEN. Si no aplica (documentación, configuración), se justifica.
3. **Ejecución real:** enlace al run de CI en verde. Prohibido declarar "validado" sin haberlo ejecutado.
4. **Lógica fiscal:**
   - Solo en `src/Modules/Taxation/**`.
   - Todo cambio de regla o fórmula lleva su caso en `tests/fiscal-cases/**`.
   - Ningún caso `expert-approved` ni snapshot se modifica sin aprobación humana.
   - No aparece ningún literal de tipo impositivo fuera de Taxation.
5. **Dinero y fechas:** `decimal` y `Money`. Importes como `string` en JSON y fechas fiscales en formato `YYYY-MM-DD`.
6. **Datos:**
   - La migración se revisa como SQL; operaciones destructivas solo con etiqueta.
   - El test de migración pasa, desde cero y desde la versión anterior.
   - Sin `UPDATE`/`DELETE` sobre tablas cerradas o versionadas.
7. **Concurrencia:** todo POST con efecto económico lleva `Idempotency-Key` y su test concurrente. Toda entidad editable lleva `ETag` y su test de 412.
8. **Tenancy y seguridad:** test BOLA del endpoint nuevo; sin secretos; sin datos personales en logs (canario en verde).
9. **Dependencias:** cada paquete nuevo se justifica (necesidad, licencia, último release, mantenedores) y pasa las listas de CI.
10. **Contrato:** snapshot OpenAPI y cliente regenerados; las rupturas se declaran.
11. **UI:** estados de carga, vacío, error y conflicto; `aria-disabled` en los envíos; axe en verde.
12. **Observabilidad:** errores nuevos con log estructurado y `correlation_id`; los flujos de dinero con métrica o traza.
13. **Revisión:** comentarios del revisor IA resueltos o refutados por escrito; aprobación humana por CODEOWNERS en las rutas críticas. El agente autor no aprueba su propio cambio.
14. **Documentación:** README, ADR o documento de la funcionalidad actualizados si cambia el comportamiento visible o la operación.

### 2.17 Alternativas descartadas (resumen)

| Alternativa | Motivo |
|---|---|
| Cobertura global como objetivo | Lección 067-02 (inflación de cobertura). |
| E2E masivo o sobre mocks | Lección 065-02; no detecta los riesgos de integración. |
| Evaluación de OCR real en cada PR | Coste, falta de determinismo y exposición de secretos. |
| Edición en caliente de reglas fiscales | Rompe el gate golden y el art. 29.2.j LGT (Arquitectura O-1). |
| `CHECK` aritmético universal | Rechaza documentos legítimos de terceros. |
| Columnas mutables en documentos cerrados | Abre una puerta de modificación. |
| Hangfire, NBomber, FluentAssertions ≥ 8 y MediatR ≥ 13 | Licencias. |

---

## 3. Puntos aún en conflicto (para la Ronda 4)

1. **Corrección de facturas registradas (E1).**
   - Mi postura: versiones *append-only* con motivo mientras el periodo esté abierto; tras "presentado", solo rectificativa registrada. Es compatible con Fiscal O-fiscal-6 y con Arquitectura si "editable" se implementa como versión nueva y no como `UPDATE`.
   - Criterio de decisión: trazabilidad (art. 29.2.j) y coste de UX.
2. **Proformas en M1 (E1).**
   - Mi postura: neutral en el valor. Desde QA añaden R21 y unas 4 h (J7 + test de contrato).
   - Criterio: hipótesis H1 de Producto (valor percibido) frente al riesgo de confusión (Legal). Si no hay evidencia de valor, fuera de M1.
3. **RLS en M1 o en M2 (E6).**
   - Mi postura: M2, con la condición de que en M1 existan BOLA por endpoint, la regla de arquitectura del filtro con nombre, roles de BD separados (app ≠ owner) y el diseño preparado para RLS.
   - Criterio: en M1 solo hay datos sintéticos y un tenant demo con registro cerrado, así que el riesgo residual es bajo. Discrepo de Legal O-legal-7 solo en el hito, no en la obligación.
4. **Perfil fiscal del MVP (E7).**
   - Mi postura: la lista más corta (ED simplificada, régimen general, tipos 21/10/4).
   - Criterio objetivo: cada perfil o mecanismo adicional exige su batería golden firmada:
     - perfil exento: unos 8 casos [S];
     - ED normal: unos 6 [S];
     - inversión del sujeto pasivo recibida: unos 6 [S].
   - Entra solo lo que el asesor pueda firmar antes de M2.
5. **Umbral de mutación y de los proveedores de OCR.** Los valores son [S]. Se fijan con la primera medición real y con *ratchet* posterior.
6. **Estimación (E14).** Mis ≈ 75 h (M1) y ≈ 51 h (M2) de infraestructura de calidad deben sumarse a la estimación de Producto sin solaparse con el E0 de Arquitectura. La pipeline de CI cuenta una sola vez: propongo que viva en E0 y que mis 12 h se descuenten si Arquitectura ya la incluye.

---

## 4. Decisiones para aprobación humana (área QA, por prioridad)

1. **Asesor fiscal colegiado** que firme los casos `expert-approved`, con presupuesto y fecha. Bloquea M2.
2. **Reparto de gates entre M1 y M2** (§2.3 y §2.12) y aceptación de los mínimos de M1 (≈ 75 h).
3. **Origen y consentimiento de `eval-real`** (quién aporta los tickets y bajo qué EIPD). Bloquea la decisión de proveedor.
4. **Umbrales iniciales:** mutación ≥ 80 %, cobertura de ramas ≥ 95 % en Taxation y umbrales del OCR.
5. **Excepciones de la demo:** cuenta sin MFA, `FakeExtractor` por defecto y ZAP informativo.
6. **Presupuesto:** minutos de CI si el repositorio es privado, revisor IA y Sentry UE o GlitchTip.
7. **Política de corrección de facturas registradas:** versiones mientras el periodo está abierto y rectificativa tras "presentado".
