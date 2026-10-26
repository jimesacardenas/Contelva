# R2 — Crítica cruzada · Arquitectura .NET y DDD (clave: `arquitectura-dotnet`)

Fecha: 2026-10-23. Leyenda: **VERIFICADO** (fuente consultada hoy, con URL) · **SUPUESTO** · **PENDIENTE**.
Informes leídos: `r1-fiscal.md`, `r1-legal-seguridad.md`, `r1-producto-benchmark.md`, `r1-qa-fiabilidad.md`, `r1-frontend-angular.md`, `r1-ia-ocr.md`, `r1-ux-gui.md` (este último, por secciones relevantes para backend).

Verificaciones nuevas de hoy que uso en esta ronda:
- ASP.NET Core 10: Identity soporta **passkeys (WebAuthn/FIDO2)**; **validación integrada en Minimal APIs** (`builder.Services.AddValidation()`); **OpenAPI 3.1** generado de serie; los endpoints de API protegidos con cookie devuelven **401/403 en lugar de redirigir**. **VERIFICADO** — https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0
- Mediator (source generator, martinothamar): licencia **MIT**. **VERIFICADO** — https://github.com/martinothamar/Mediator
- Hangfire Core: LGPLv3 o licencia comercial de pago para distribución comercial. **VERIFICADO** — https://www.hangfire.io/licenses.html
- Duende BFF: producto **comercial**, incluido en los planes de Duende IdentityServer. **VERIFICADO** — https://duendesoftware.com/products/bff

---

## 1. Objeciones dirigidas

### A fiscal

**O-arquitectura-dotnet-1 — Reglas fiscales "sin desplegar código".**
- Afirmación: "Las reglas temporales [...] se gestionan sin desplegar código. Cada regla tiene una prueba asociada" (`r1-fiscal.md` §2.2.7).
- Problema: son dos objetivos incompatibles tal como están escritos. Si una regla se cambia en BD en caliente (por un panel o con SQL), ningún gate de CI puede exigir su caso de prueba. QA propone justamente un job que bloquea cambios de reglas sin fixture (`r1-qa-fiabilidad.md` §2.4). Además, una tabla editable en producción es una superficie de manipulación de cálculos fiscales: choca con la trazabilidad e inalterabilidad que exige el art. 29.2.j LGT (citado por Legal, H1).
- Alternativa: el catálogo `TaxRule(code, validFrom, validTo, value, sourceUrl)` se versiona **como datos en el repositorio** (p. ej. `src/Modules/Taxation/Rules/2026/*.json`) y se carga en BD con la migración o el seed del despliegue. Todo cambio pasa por un PR con su caso golden y la aprobación humana de CODEOWNERS. Las vigencias por fecha resuelven las rebajas temporales sin redesplegar cuando se conocen de antemano. Un cambio urgente obliga a desplegar, lo cual es asumible con CI/CD. No habrá edición en caliente en el MVP.

**O-arquitectura-dotnet-2 — El redondeo por tipo y factura solo vale para lo que Contelva calcula.**
- Afirmación: "`taxAmount[rate] = round(taxBase[rate] × rate)`: se redondea una vez por tipo y por factura" (§2.2.3).
- Problema: lo acepto (cambio de postura, §3). Pero hay que acotarlo. En las facturas **recibidas** o **registradas de otro sistema**, el emisor puede haber redondeado por línea, y el propio informe dice que se guardan los importes del documento (§2.2.5). Si QA impone un `CHECK (total = base + vat + surcharge − withholding)` sobre todas las tablas, o si el dominio recalcula, Contelva rechazaría o alteraría documentos legítimos de terceros.
- Alternativa: hay dos caminos en el dominio. `CalculatedTaxBreakdown` (proformas, simulaciones y la futura emisión) aplica la regla por tipo. `DocumentTaxBreakdown` (recibidas y registradas) guarda lo impreso y valida contra la tolerancia (±0,01 € por tipo, según Fiscal). Hay que unificar esa tolerancia con IA, que propone ±0,01 € por **línea** y ±0,02 € en el total (`r1-ia-ocr.md` D3): es una contradicción (§2).

**O-arquitectura-dotnet-3 — "Taxation consumido por Facturación, Gastos y Tesorería" necesita un contrato concreto.**
- Afirmación: "módulo `Taxation` como única fuente de lógica fiscal [...] consumido por Facturación, Gastos y Tesorería" (§4).
- Problema: hay riesgo de ciclo y de acoplamiento si "consumir" significa leer las tablas de Taxation, o si Taxation lee las de Expenses (contradice la lección 025/06, ver mi R1 §1.3).
- Alternativa: ver la resolución de C3 en §1 «A legal-seguridad» y en la lista de decisiones. Las dependencias quedan así: los módulos llaman a `Taxation.Contracts` (calculadora pura y catálogo), y Taxation consume integration events de los demás. Ningún proyecto `.Contracts` referencia a otro, así que no hay ciclo de proyectos.

**O-arquitectura-dotnet-4 — Perfil del MVP con dos definiciones (contradicción con Producto).**
- Fiscal incluye en el MVP la estimación directa "normal o simplificada" y las actividades **totalmente exentas** del art. 20. Producto (`r1-producto-benchmark.md` §2.1) restringe a ED **simplificada** y deja las exentas fuera.
- Impacto en arquitectura: cada régimen admitido es un valor del enumerado de perfil, con su bloque de reglas y su batería golden. Pido una lista cerrada única antes de R4. Mi preferencia es la de Producto, por ser la más pequeña.

### A legal-seguridad

**O-arquitectura-dotnet-5 — `FiscalRecords` como bounded context separado rompe la atomicidad.**
- Afirmación: "Pido un *bounded context* `FiscalRecords` con reglas propias y tests de arquitectura que lo protejan" (`r1-legal-seguridad.md` §6).
- Problema: el registro de alta debe nacer **en la misma transacción** que la emisión y que la asignación de número (QA, §2.5, "Cadena hash bajo concurrencia"). Si lo pongo en otro módulo, hay dos salidas: (a) una transacción que cruza módulos, que es justo lo que prohíbo para mantener la modularidad (025/06); o (b) consistencia eventual entre factura emitida y registro, que es inaceptable para la inalterabilidad.
- Alternativa (acepto el fondo y cambio la forma): `BillingRecord` es un **agregado separado** de `Invoice` dentro de `Invoicing`, con tabla propia de solo inserción. El rol de la aplicación no tiene `UPDATE`/`DELETE` sobre ella (`GRANT INSERT, SELECT`), y un test de ArchUnitNET prohíbe que cualquier tipo fuera de `Invoicing.Domain.BillingRecords` lo construya. Con la opción (c), **este agregado sale del MVP** (§3).

**O-arquitectura-dotnet-6 — "Secuencia por tenant" para numerar es un error técnico.**
- Afirmación: "Numeración y encadenamiento serializados por emisor (bloqueo pesimista o secuencia por *tenant*)" (§2.2).
- Problema: una `SEQUENCE` de PostgreSQL no garantiza la ausencia de huecos: `nextval` no se revierte al abortar. **VERIFICADO** por QA: https://www.postgresql.org/docs/current/functions-sequence.html
- Alternativa: solo el contador transaccional en fila (`UPDATE ... RETURNING` en la misma transacción) más `UNIQUE`. Hay que retirar "secuencia" del vocabulario de requisitos.

**O-arquitectura-dotnet-7 — Auditoría con hash encadenado frente a purga por retención (riesgo de diseño).**
- Afirmación: "tabla `AuditLog` de solo inserción con *hash* encadenado (quién, qué, cuándo, valor anterior y posterior, IP)" (§4.5), junto con "purga al terminar el plazo" (§2.4).
- Problema: si la cadena es continua, purgar las entradas antiguas rompe la verificación de todo lo posterior. Si la cadena es **global** (todos los tenants), además se serializan todas las escrituras de la plataforma. Por último, el valor anterior/posterior y la IP son datos personales que la purga del RGPD tiene que alcanzar.
- Alternativa:
  - La cadena se segmenta **por tenant y por ejercicio fiscal**. Al cerrar un segmento se guarda su hash final como ancla en el segmento siguiente. La purga elimina segmentos enteros vencidos y deja una "lápida" con el hash del ancla.
  - El diff de auditoría guarda referencias (IDs y campos cambiados) y no valores de datos personales de terceros. El valor completo está en el registro de negocio, que tiene su propia política de retención.
  - La IP se conserva menos tiempo (p. ej. 12 meses; PENDIENTE de Legal).

**O-arquitectura-dotnet-8 — Modelo EN 16931: sí como vocabulario, no como implementación en el MVP.**
- Afirmación: "Modelo semántico alineado con EN 16931 para serializar a UBL sin pérdida" (§2.2).
- Problema: implementar el modelo completo en el MVP (sin emisión) es trabajo especulativo (YAGNI, 021/08).
- Alternativa: los campos de factura (emitida registrada, recibida y proforma) se **nombran y tipan** según los términos de negocio de EN 16931 (anotando el BT-xx en la configuración de EF), lo que cuesta casi nada. El mapeo a UBL y la validación de esquema se quedan en la fase 2. La importación de UBL de facturas recibidas, que Legal recomienda en el MVP, puede entrar como *Should* sin modelo completo.

**O-arquitectura-dotnet-9 — EXIF frente a original inmutable (contradicción interna con IA y Frontend).**
- Afirmación: "eliminación de EXIF y geolocalización de las fotos" (§4.6).
- Problema: IA exige "Guardar el original inmutable" (D2), y Fiscal y Legal necesitan el justificante fiel. Si se elimina el EXIF del original, deja de ser el original. Frontend, por su parte, recomprime en el cliente antes de subir (`r1-frontend-angular.md` §2.7), así que el original ni siquiera llegaría al servidor.
- Alternativa: se sube **el fichero original** (límite de tamaño, p. ej. 15 MB). El servidor guarda dos objetos: `original/` (cifrado, acceso restringido, nunca enviado a terceros ni servido al navegador salvo para descargarlo de forma explícita) y `derived/` (normalizado, sin EXIF, el que se envía a OCR y se muestra). El SHA-256 de referencia lo calcula el **servidor**: el hash del cliente solo vale para avisar pronto de duplicados, no como prueba.

### A producto-benchmark

**O-arquitectura-dotnet-10 — Tres fórmulas distintas para "Disponible para ti" (C5).**
- Producto: "saldo cobrado − IVA repercutido pendiente + IVA soportado deducible − pago fraccionado IRPF estimado − cuota RETA del periodo" (§2.3.1). Fiscal: "reservaIVA + reservaIRPF + retenciones practicadas pendientes" (§2.4.C). UX: "saldo − IVA a apartar − IRPF a apartar" (`r1-ux-gui.md` §2.6).
- Problemas:
  1. Si la cifra no tiene un único dueño, se duplicará lógica fiscal entre el dashboard, el frontend y Tesorería (lo prohíbe el brief).
  2. La fórmula de Producto mezcla caja (lo cobrado) con devengo (IVA repercutido de facturas pendientes de cobro).
  3. Restar la "cuota RETA del periodo" **cuenta dos veces** si el usuario ya registró el pago de la cuota como gasto pagado, que es lo que propone Fiscal (TC-12).
- Alternativa (arquitectura; la fórmula exacta la decide el humano con Fiscal):
  - `AvailableAmount = baseDeCaja − reservas(Taxation) − compromisosPendientes`.
  - `baseDeCaja` = saldo manual opcional con fecha más cobros y pagos registrados después de esa fecha; si no hay saldo, cobros menos pagos del periodo, con otra etiqueta.
  - `reservas` sale de **una** función de `Taxation`, expuesta en sus contratos.
  - `compromisosPendientes` incluye la RETA **solo si su pago del mes no está registrado**.
  - La cifra la compone `Treasury` (dueño de cobros, pagos y saldo) y se expone en un único endpoint de dashboard, con casos golden propios.

**O-arquitectura-dotnet-11 — "Emisión en modo demo como borrador SIN VALIDEZ" contradice las condiciones de la opción (c).**
- Afirmación: "Posterior — Should, con *feature flag*; en el modo demo solo como borrador marcado 'SIN VALIDEZ FISCAL'" (§2.4, fila 3b).
- Problema: Legal condiciona (c) a "No generar ningún documento titulado 'Factura' ni con numeración de serie que el usuario pueda entregar" (`r1-legal-seguridad.md` §2.1). La demo es pública y está desplegada, y cualquiera puede descargar un PDF con aspecto de factura. Además, el código de emisión estaría en un repositorio público presentado como parte del producto, y eso acerca a Contelva a la figura de productor (art. 3.2 RRSIF) sin declaración responsable.
- Alternativa: **ningún flujo de emisión en el MVP, tampoco en la demo**. Solo proformas con la mención "NO ES FACTURA", un identificador no fiscal (`PRO-…`) y sin serie. Una proforma nunca se "convierte" en factura: en la fase 2 se crea una factura nueva a partir de ella.

**O-arquitectura-dotnet-12 — E0 y E10 están infraestimados frente a los mínimos que piden QA y Legal (C8).**
- Afirmación: "E0 Fundaciones [...] 40 / 70 / 120" y "E10 Seguridad, pruebas y endurecimiento 40 / 70 / 120" (§2.6).
- Problema: solo los mínimos no negociables de QA (§6 de su informe) y los 13 controles de Legal (§4) incluyen, entre otros: CI con Testcontainers, runner golden con esquema, ArchUnitNET, idempotencia, auditoría, filtros de tenant con tests negativos, MFA, escaneo antivirus, KMS, WORM, PITR más restauración probada, SAST/DAST/SCA, Sentry con redacción y denylist de licencias. Con 140 h probables entre E0 y E10 no cabe todo eso. Mi estimación (SUPUESTO) es de **210–260 h** probables si se hace todo antes de la demo.
- Alternativa: hay que separar **dos hitos**:
  - **M1 "TFM demo"** (datos sintéticos): todo lo que protege la corrección (golden, PBT de dinero, Testcontainers, idempotencia, filtros de tenant con tests negativos, arquitectura, auditoría simple, secretos fuera del repositorio, SAST básico). E0+E10 ≈ 130–160 h.
  - **M2 "puerta de producción"** (antes del primer dato real): RLS, MFA obligatoria, antivirus, KMS, WORM y *object lock*, restauración probada, ZAP, EIPD, DPA, Sentry en la UE. ≈ 80–110 h más.
  - Así la cifra de Producto (≈500 h sin emisión) solo es compatible con M1+M2 en el escenario pesimista bajo. Debe recalcularse.

### A qa-fiabilidad

**O-arquitectura-dotnet-13 — `CHECK` aritmético universal (ver O-2).**
- Afirmación: "`CHECK (total = base + vat + surcharge - withholding)`" (§2.6).
- Problema: solo es válido para importes calculados por Contelva. En documentos de terceros rompería la ingesta (O-2).
- Alternativa: el `CHECK` se aplica a las tablas de documentos calculados (proformas y la futura emisión). En los documentos de terceros, la columna `consistency_status` la decide el dominio con la tolerancia acordada.

**O-arquitectura-dotnet-14 — Factura emitida con columnas mutables de "estado de cobro y envío".**
- Afirmación: "trigger [...] que rechaza cambios en facturas `Issued` salvo en las columnas de estado de cobro y envío" (§2.6).
- Problema: un trigger con lista blanca de columnas sobre la tabla de facturas abre un hueco permanente. Cada migración puede ampliar la lista sin que nadie lo note, y el cobro **no** es un dato de la factura (Legal, F2: el pago efectivo es un **estado comunicado**, distinto del documento).
- Alternativa: la tabla de facturas emitidas no tiene ninguna columna mutable. El cobro vive en `Treasury` (liquidaciones) y el estado del envío en una tabla aparte (`submission_attempts`). El estado "cobrada parcial / vencida" es una proyección. Así el trigger es trivial: rechaza todo `UPDATE`/`DELETE`.

**O-arquitectura-dotnet-15 — El gate "fiscal-change-without-case" debe apuntar al módulo real.**
- Afirmación: diff de rutas `src/**/Fiscal/**` (§2.4).
- Problema: en mi propuesta el código fiscal vive en `Modules/Taxation/**` (dominio y catálogo de reglas). Si las rutas no coinciden, el gate da un falso verde.
- Alternativa: el gate apunta a `src/Modules/Taxation/**` y a los ficheros de reglas (O-1). Además, ArchUnitNET prohíbe tipos con nombres fiscales (`*TaxCalculator*`, `*VatRate*`) fuera de Taxation y SharedKernel.

**O-arquitectura-dotnet-16 — Concurrencia de la cadena hash con el alcance aún abierto.**
- No es un error de QA, sino un hueco. Legal fija el encadenamiento **por NIF emisor** (`r1-legal-seguridad.md` §2.2) y QA lo deja "por obligado/serie [S]". En arquitectura, una cadena por emisor implica un bloqueo por tenant en cada emisión, sea cual sea la serie. Fase 2: hay que cerrarlo con Legal, apoyándose en las especificaciones de la AEAT.

### A frontend-angular

**O-arquitectura-dotnet-17 — Compresión en el cliente antes de subir (ver O-9).**
- Afirmación: "se redimensiona a ~2400 px [...] `canvas.toBlob('image/jpeg', 0.85)`" antes de subir (§2.7).
- Problema: se pierde el original (que IA y Legal requieren) y además degrada la entrada del OCR sin medirlo.
- Alternativa: se sube el original. El redimensionado en cliente solo sirve para la miniatura local. Si el tamaño es un problema real en redes móviles, se pone un límite duro de tamaño y un aviso, no una recompresión silenciosa. El backend valida tras `complete`: tamaño, tipo MIME por *magic bytes*, SHA-256 recalculado y antivirus (control M2).

**O-arquitectura-dotnet-18 — BFF: sí, pero sin Duende y con un alcance claro (C10).**
- Afirmación: "ASP.NET Core actúa como cliente OIDC confidencial [...] cookie de sesión `HttpOnly; Secure; SameSite=Lax` (o Strict...)" (§2.11).
- Encaje con el backend (lo acepto): mismo origen, Angular servido como estáticos por el host `Contelva.Api`, cookie de autenticación y antiforgery con el patrón `XSRF-TOKEN`.
- Precisiones:
  1. **Sin IdP externo en el MVP**: ASP.NET Core Identity con cookie *es* el BFF (no hay tokens que mediar). Ya soporta **passkeys** y TOTP en .NET 10 (VERIFICADO, release notes de ASP.NET Core 10), así que la MFA obligatoria de Legal no requiere terceros.
  2. Los endpoints de API con cookie devuelven 401/403 sin redirigir desde .NET 10 (VERIFICADO), justo lo que necesita la SPA.
  3. **Descartado Duende BFF**: es comercial (VERIFICADO).
  4. `SameSite=Strict` solo es viable sin IdP externo. Si en el futuro hay OIDC externo, la cookie de *callback* requiere `Lax`.
- Riesgo: el `SameSite` no sustituye al antiforgery. Lo exigiré en todos los métodos no seguros de los endpoints con cookie (las Minimal APIs no lo aplican por defecto a JSON: SUPUESTO, verificar en la fase de diseño).

**O-arquitectura-dotnet-19 — Contrato de importes y fechas (acepto, con un matiz).**
- Afirmación: "los importes viajan como string decimal [...] fechas fiscales `format: date`" (§2.6).
- Acepto: `decimal` se serializa como cadena con un `JsonConverter` global y `DateOnly` se serializa como `YYYY-MM-DD`. Matiz: el esquema OpenAPI 3.1 generado (VERIFICADO, de serie en .NET 10) debe declarar esos importes como `type: string, format: decimal` mediante un *schema transformer*. Si no, Orval generaría `number`. Es una tarea explícita de E0.

### A ia-ocr

**O-arquitectura-dotnet-20 — Dos proveedores de IA en el MVP (segunda opinión con LLM) multiplica superficie legal y coste de integración.**
- Afirmación: "El LLM solo se usa como *second opinion* cuando hay campos críticos con confianza baja" (D2.4), además de la sugerencia de categoría con LLM (D4).
- Problema: son dos subencargados más en el inventario RGPD (Legal R5), cada uno con su DPA, región y EIPD, y con dos adaptadores de producción que mantener desde el día 1. Para el MVP es complejidad injustificada (046/01: "un único problema clave").
- Alternativa: en el MVP, **un** extractor en producción (el que gane el benchmark) más `FakeExtractor`. El *challenger* solo corre en el benchmark *offline* con datos anonimizados. La categoría se sugiere con reglas deterministas (usuario → proveedor → palabras clave), sin LLM en el MVP.

**O-arquitectura-dotnet-21 — Hash perceptual para duplicados: posponer.**
- Afirmación: "(b) hash perceptual de la imagen [...] → aviso" (D3).
- Alternativa: en el MVP basta con el SHA-256 exacto (servidor) y la clave de negocio (NIF emisor + número + fecha + total). El hash perceptual añade una dependencia de imagen y falsos positivos. Fase 2, si la métrica de duplicados lo justifica.

**O-arquitectura-dotnet-22 — Catálogo IGIC/IPSI/RE en el validador: alcance.**
- Afirmación: "Tipo impositivo válido según un catálogo versionado por fecha y territorio (IVA peninsular, IGIC, IPSI y recargo de equivalencia)" (D3).
- Problema: Fiscal y Producto dejan esos regímenes fuera del MVP. Aun así hay un caso real que nadie trata: un autónomo peninsular **recibe** una factura de un proveedor canario con IGIC. Esa cuota no es IVA deducible.
- Alternativa: el catálogo del MVP solo contiene IVA de territorio común. Cualquier impuesto indirecto no reconocido se registra como "impuesto no deducible como IVA" (coste) y se marca para revisión. Pregunta para Fiscal: ¿es correcto ese tratamiento?

**O-arquitectura-dotnet-23 — SSE frente a *polling*.**
- Se deja abierto en D2. Mi decisión: **polling con *backoff*** (1 s → 5 s, con tope) sobre `GET /expense-documents/{id}`. SSE añade conexiones largas a través del host, reconexión y pruebas más difíciles, para una latencia de OCR de segundos.

### A ux-gui

**O-arquitectura-dotnet-24 — Los wireframes de emisión y gestión de series asumen la emisión en el MVP.**
- Afirmación: "→ Vista previa (PDF) → [Emitir factura F-2026-0013]" y "gestión de series" en escritorio (§2.5, §2.6).
- Problema: contradice la opción (c) que proponen Legal y Producto (contradicción entre informes, §2).
- Alternativa: si se aprueba (c), el flujo del MVP es "Registrar factura emitida en otro programa" (manual, CSV, UBL u OCR del PDF) más "Crear proforma". La pantalla de cobros ("Te deben") funciona igual sobre facturas registradas.

**O-arquitectura-dotnet-25 — "Deshacer" en *snackbar* para acciones con efecto fiscal.**
- Afirmación: snackbar "con acción 'Deshacer'" (§2.9).
- Alternativa: "Deshacer" solo en acciones no fiscales o dentro de un borrador. Registrar un cobro o confirmar un gasto se revierte con una **operación compensatoria auditada** ("Anular cobro"), no con un borrado. En la API esto exige endpoints de anulación explícitos, no `DELETE`.

---

## 2. Contradicciones detectadas entre informes

| # | Contradicción | Informes | Propuesta de resolución |
|---|---|---|---|
| X1 | ¿Hay emisión en el MVP? Legal y Producto dicen que no (c). UX (wireframes), Frontend (E2E de "emisión de factura") y QA (journey "alta → emitir factura → cobrar") asumen que sí. | legal, producto vs. ux, frontend, qa | Decisión humana C1. Si se aprueba (c), UX, Frontend y QA reescriben sus flujos críticos. |
| X2 | Tolerancia de coherencia: ±0,01 € por tipo (Fiscal) frente a ±0,01 € por línea y ±0,02 € en el total (IA). | fiscal vs. ia-ocr | Una sola constante en `Taxation` (propuesta: la de Fiscal) consumida por el validador de IA. |
| X3 | Precisión numérica: importes `numeric(18,2)` y precios `numeric(18,6)` (Fiscal); tipos `numeric(9,4)` (QA); mi R1 proponía `(19,4)/(19,2)`. | fiscal, qa, arquitectura | Adopto la de Fiscal más la de QA para tipos (§3). |
| X4 | Fórmula de "Disponible para ti": tres versiones distintas. | producto, fiscal, ux | O-10; decisión humana C5. |
| X5 | Perfil fiscal del MVP: ED normal y simplificada más exentas totales (Fiscal) frente a solo ED simplificada sin exentas (Producto). Proveedores en RECC: mínimo en el MVP (Fiscal) frente a fuera (Producto). | fiscal vs. producto | Lista cerrada única antes de R4. |
| X6 | Original del ticket: recompresión en cliente (Frontend) frente a original inmutable (IA) y frente a eliminación de EXIF (Legal). | frontend, ia-ocr, legal | O-9 y O-17: original más derivado. |
| X7 | Retención: 4 años (prescripción) o 6 (Código de Comercio) según Fiscal; 6 por defecto ampliable a 10 según Legal; QA no fija plazo. | fiscal, legal | Parámetro por tipo de documento; decisión humana C7. |
| X8 | MFA obligatoria (Legal) frente a usuario y contraseña de prueba publicados en el README (TFM, Producto y QA). | legal vs. producto, qa | Decisión humana C9/C10: MFA obligatoria en producción y opcional para la cuenta demo, por configuración del entorno. |
| X9 | Intracomunitarias: "Fase 2 con prioridad alta" (Fiscal) frente a "Fuera" (Producto). | fiscal vs. producto | No afecta al MVP; afecta al roadmap. |
| X10 | Cadena hash por emisor (Legal) frente a "por obligado/serie [S]" (QA). | legal vs. qa | O-16, en fase 2. |
| X11 | Envío a la AEAT o al entorno de pruebas de la AEAT en la demo (QA y Producto lo contemplan) frente a ninguna emisión en (c). | qa, producto vs. legal | Con (c): sin envío ni entorno de pruebas de la AEAT en el MVP. |
| X12 | "Secuencia por tenant" para numerar (Legal) frente a la prohibición de `SEQUENCE` (QA, VERIFICADO). | legal vs. qa | O-6. |

---

## 3. Cambios en mi propia postura

1. **Apoyo la opción (c) para el MVP (C1)** y, en consecuencia, **saco del MVP**:
   - la numeración legal;
   - el agregado `BillingRecord` y la cadena hash;
   - el puerto `IBillingRecordSubmitter`, que paso a llamar `IFiscalReportingGateway` como propone Legal;
   - el trigger de emitidas.

   `Invoicing` se queda en el MVP con dos agregados: `RegisteredIssuedInvoice` (factura emitida en otro sistema, con su número y fecha de origen y el PDF/XML como prueba, tipo ordinaria o rectificativa con referencia a la original) y `Proforma`. Se mantienen la inmutabilidad tras el cierre del periodo (art. 29.2.j LGT) y la auditoría. La emisión es una ampliación de la fase 2 que no exige reescribir nada.
   - Matiz para Legal: los datos registrados se pueden corregir mientras el trimestre está abierto, con auditoría completa. Una vez que el usuario marca el periodo como "presentado", solo se corrigen con registros de ajuste. PENDIENTE de validar.
2. **Redondeo (C2)**: adopto el de Fiscal (por tipo y por factura, mitades alejándose de cero) para los importes calculados, con la salvedad de O-2 para los documentos de terceros.
3. **Precisión**: importes `numeric(18,2)`, precios y cantidades `numeric(18,6)`, tipos `numeric(9,4)`.
4. **Fechas**: adopto el conjunto de Fiscal: `issueDate`, `operationDate`, `accrualDate`, `registrationDate`, `paymentDate` (todas `DateOnly`), más la marca `supplierCashBasis`.
5. **Validación**: elijo `AddValidation()` integrado en .NET 10 (VERIFICADO) y **descarto FluentValidation** (cierro mi PENDIENTE de R1).
6. **RLS**: pasa de requisito del MVP a **requisito de la puerta de producción M2**. En M1 basta con el filtro con nombre de EF 10, la asignación automática de `tenant_id` y tests negativos BOLA por endpoint (QA, Legal §4.1). Es una cesión por coste (C8): con datos sintéticos el riesgo residual es aceptable. Con datos reales, no.
7. **Trabajos en segundo plano (C6)**: cambio a un **único mecanismo** en PostgreSQL. La lista de trabajos asíncronos creció en R1:
   - outbox;
   - OCR (IA, D2);
   - alertas programadas (IA, D8);
   - purga por retención (Legal);
   - *scrubbing* de documentos, verificador de auditoría y restauración (QA);
   - limpieza de idempotencia.

   Construir dos o tres mecanismos caseros sería un error. Propuesta: una tabla `jobs(id, type, payload, tenant_id, run_at, attempts, status, last_error)` con `FOR UPDATE SKIP LOCKED` (outbox incluido) y un *scheduler* de recurrencia mínimo. **Antes de construirlo, un spike de 1 día con Wolverine (MIT, VERIFICADO en R1)** con estos criterios: outbox transaccional con EF Core y PostgreSQL, mensajes programados, reintentos, legibilidad del código para revisión humana y coste de arranque. Gana Wolverine si cumple los cinco; si no, se usa el mecanismo propio. Hangfire queda **descartado** (LGPLv3 o licencia comercial, VERIFICADO; añade un dashboard y un modelo propio que no necesitamos). Mediator (MIT, VERIFICADO) es aceptable en licencia, pero sigo sin verle necesidad: Minimal APIs más handlers bastan.
8. **Contador de numeración (fase 2)**: adopto la forma de QA (`UPDATE ... SET next_value = next_value + 1 RETURNING` en la misma transacción) en lugar de `SELECT ... FOR UPDATE` seguido de `UPDATE`. Es equivalente y más simple.
9. **Defensa en profundidad en BD** (QA): la acepto plenamente para tablas cerradas y calculadas. No es "solo dominio".
10. **Motor fiscal (C3)**: confirmo `Taxation` como único dueño. Lo concreto así:
    - **(a)** `Taxation.Contracts.ITaxCalculator`: funciones puras para el desglose de documentos calculados y la validación de la coherencia de documentos de terceros.
    - **(b)** `ITaxRuleCatalog`: tipos y parámetros vigentes en una fecha.
    - **(c)** proyecciones de libros y estimaciones de los modelos 303 y 130 a partir de integration events.
    - El catálogo es un dato versionado en el repositorio (O-1).
    - Rechazo un módulo `FiscalRecords` separado (O-5) y un "motor" fuera de Taxation.

---

## 4. Posición sobre los conflictos del coordinador

- **C1**: (c) en el MVP, sin ningún flujo de emisión ni en la demo (O-11), y con el modelo preparado para la fase 2 (§3.1). Sobre si registrar facturas externas convierte a Contelva en SIF: según la FAQ de la AEAT que cita Legal (H12), no queda sujeta al RRSIF pero sí al art. 29.2.j. Eso es una FAQ, no un criterio vinculante: requiere consulta escrita (Legal). El anuncio del 05/10/2026 de aplazar a 2028 **no cambia** la arquitectura: el modelo de fase 2 no depende de la fecha.
- **C2**: resuelto en §3.2 y O-2.
- **C3**: resuelto en §3.10, O-3 y O-5.
- **C4**: la arquitectura es neutral gracias al puerto (`IDocumentExtractor`, en Expenses). Requisito arquitectónico: el proveedor, la región y la versión del modelo se registran por extracción, y cambiar de proveedor es configuración más un adaptador. Si basta "región UE + DPA" lo decide Legal. Si se exige un proveedor europeo, el coste arquitectónico es un adaptador nuevo, no un rediseño.
- **C5**: O-10. `Treasury` compone la cifra y `Taxation` aporta las reservas. Sin integración bancaria, el saldo manual es opcional y está fechado. La RETA solo se descuenta si su pago del mes no está registrado.
- **C6**: §3.7.
- **C7**: arquitectura: política de retención **por tipo de documento** como dato; estado de tenant `Blocked` (art. 32 LOPDGDD, citado por Legal), en el que solo se permiten exportación y lectura auditada; *job* de purga por segmentos (O-7). El plazo concreto lo decide el humano.
- **C8**: no son compatibles tal como están; propuesta de hitos M1/M2 en O-12.
- **C9**: despliegues separados (`demo` y `prod`) con la misma imagen y configuración por entorno:
  - un tenant demo sembrado por un *seeder* determinista y reiniciado cada noche;
  - el registro abierto deshabilitado en la demo;
  - el OCR real con cuota baja o `FakeExtractor`;
  - las credenciales de demo válidas solo para ese tenant;
  - MFA obligatoria en `prod` y opcional para la cuenta demo (X8).

  Los controles de M2 no se exigen en la demo.
- **C10**: O-18. Encaja: Identity con cookie en el mismo origen es el BFF más simple y soporta passkeys y TOTP de serie en .NET 10.

---

## 5. Decisiones que deben subir a aprobación humana

1. **C1**: aprobar la opción (c), es decir, MVP sin emisión, también en la demo. Encargar la consulta escrita a la AEAT o a un asesor sobre H12.
2. Política de corrección de facturas registradas: editables con auditoría mientras el periodo está abierto y solo mediante ajustes una vez "presentado" (§3.1, PENDIENTE de Legal).
3. **C5**: fórmula única de "Disponible para ti" y si el saldo manual es opcional (O-10).
4. Perfil fiscal cerrado del MVP (X5): ¿ED simplificada solamente? ¿Exentas? ¿Proveedor en RECC?
5. Catálogo de reglas fiscales como dato versionado en el repositorio, sin edición en caliente en el MVP (O-1).
6. **C8**: aceptar dos hitos (M1 demo TFM y M2 puerta de producción) y recalcular la estimación con M1+M2.
7. RLS diferido a M2 (§3.6).
8. **C6**: spike de 1 día de Wolverine frente al mecanismo propio de *jobs* en PostgreSQL, con los criterios de §3.7.
9. **C7**: plazos de retención por tipo de documento y tiempo de conservación de IPs en auditoría.
10. MFA: obligatoria en producción y opcional en la cuenta demo (X8).
11. **C4**: proveedor de OCR (región UE más DPA frente a proveedor europeo) y un único extractor en producción en el MVP (O-20).
12. Original del ticket: subir siempre el original y derivar en el servidor; límite de tamaño (O-9, O-17).
