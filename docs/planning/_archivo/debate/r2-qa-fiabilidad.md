# R2 — Agente 7: QA y fiabilidad (crítica cruzada)

Fecha: 2026-10-23. Clave: `qa-fiabilidad`. Leídos con detalle: `r1-arquitectura-dotnet.md`, `r1-fiscal.md`, `r1-legal-seguridad.md`, `r1-producto-benchmark.md`, `r1-frontend-angular.md`, `r1-ia-ocr.md`, `r1-ux-gui.md`. Referencia propia: `r1-qa-fiabilidad.md`.

Marcas: **[V]** verificado hoy · **[S]** supuesto · **[P]** pendiente.

Verificaciones nuevas de esta ronda (en NuGet, leyendo el LICENSE dentro de cada paquete):
- Hangfire.Core 1.8.25 tiene licencia **LGPL-3.0 o comercial**; Hangfire.PostgreSql 1.21.1 es LGPL-3.0 [V].
- Mediator.SourceGenerator 3.0.2 es **MIT** [V], lo que cierra el PENDIENTE de Arquitectura §1.2.
- WolverineFx 6.51.3 es MIT; WireMock.Net 2.19.0 es Apache-2.0; ZXing.Net 0.16.11 es Apache-2.0; Bogus 35.6.5 es MIT [V].

---

## 1. Objeciones dirigidas

### A arquitectura-dotnet

**O-qa-1. Puede haber cobros que superen el pendiente de una factura.**
- Afirmación: el `Settlement` exige que "la suma aplicada a un documento no supera su pendiente" (§2.2), pero el saldo pendiente "es una proyección" que mantiene `Invoicing` con "consistencia eventual" (§2.2, §2.6).
- Por qué es un riesgo: `Treasury` no puede imponer esa invariante leyendo una proyección eventual de otro módulo. Si llegan dos cobros concurrentes, o un cobro mientras la proyección va con retraso, la suma puede superar el total. La regla 025/06 prohíbe leer tablas ajenas, y la propia arquitectura establece que una transacción toca un solo módulo.
- Propuesta: `Treasury` mantiene su propia `ReceivableAccount` por documento. Se crea al consumir `InvoiceRecorded` (o `InvoiceIssued`) por el inbox, con el total congelado, y se bloquea con `xmin` o `FOR UPDATE` al aplicar un cobro.
- Test obligatorio: N cobros concurrentes por el pendiente completo deben dar 1 éxito y N−1 respuestas 409.
- PBT: para cualquier secuencia de cobros, Σ aplicado ≤ total.

**O-qa-2. Sin FK entre schemas, las referencias huérfanas no se detectan.**
- Afirmación: "Sin claves foráneas entre schemas; las referencias entre módulos son IDs" (§2.6).
- Por qué es un riesgo: comparto la decisión de diseño, pero deja sin red de seguridad las referencias cruzadas (cobro → factura, gasto → proveedor). En mi R1 propuse "FKs con ON DELETE RESTRICT en todo lo fiscal", y eso ya no se sostiene para las referencias entre módulos (ver §3).
- Propuesta:
  1. FK solo dentro de cada schema.
  2. Prohibido el borrado físico de contactos y documentos (se archivan).
  3. Un job nocturno de reconciliación referencial (consultas de solo lectura por rol técnico) con alerta.
  4. Un test de integración que siembra una referencia rota y espera que el job la detecte.

**O-qa-3. El spike de RLS con pooling de Npgsql necesita criterios de aceptación ejecutables, no solo "coste".**
- Afirmación: "PENDIENTE (spike): cómo fijar `app.tenant_id` de forma segura con el pooling" (§2.7).
- Propuesta: el spike se da por cerrado solo con estos tests en verde (Testcontainers):
  - (a) Dos tenants intercalados sobre **la misma conexión física** (`Max Pool Size=1`): ninguno ve filas del otro.
  - (b) Una consulta sin `app.tenant_id` fijado devuelve 0 filas (comportamiento *fail-closed*).
  - (c) El rol de la aplicación no es propietario y no tiene `BYPASSRLS`. Se comprueba con una consulta a `pg_roles` en el test.
  - (d) Un `SaveChanges` que falla no deja el `set_config` aplicado a la siguiente petición.

**O-qa-4. Lista blanca de columnas en el trigger de inmutabilidad.**
- Afirmación: un trigger rechaza `UPDATE`/`DELETE` sobre filas `issued` "salvo columnas técnicas permitidas" (§2.8).
- Por qué es un riesgo: cada columna de la lista blanca es una puerta para modificar lo emitido. Yo cometí el mismo error en R1 al permitir las "columnas de estado de cobro" (ver §3).
- Propuesta: las tablas `invoices` emitidas, `invoice_lines` y `billing_records` quedan **sin `UPDATE`/`DELETE` concedidos al rol de la aplicación** (`REVOKE`), más un trigger como segunda capa sin excepciones. Todo estado mutable (cobro, envío, lectura) vive en tablas aparte. Test: SQL directo con el rol de la aplicación produce `42501` (permiso denegado).

**O-qa-5. La mutación figura como "opcional".**
- Afirmación: "Mutación (opcional) — Stryker.NET" (§2.12).
- Por qué es un error: la lección 067-02 advierte de la "coverage inflation". En código de cálculo fiscal generado por agentes, la cobertura sola no demuestra que los tests detecten errores.
- Propuesta: Stryker solo sobre `Taxation` (dominio) y `SharedKernel.Money`, en ejecución nocturna, con umbral de *break* en el release y no en el PR. Coste estimado de puesta en marcha: unas 4 h [S].

**O-qa-6. Un proyecto de tests de integración por módulo dispara el tiempo de CI.**
- Afirmación: "`Contelva.Modules.<X>.UnitTests / .IntegrationTests`" (§2.3).
- Por qué es un riesgo: 7 proyectos de integración supondrían arrancar 7 contenedores de PostgreSQL por ejecución, o montar fixtures duplicadas.
- Propuesta: unit tests por módulo, pero **un único proyecto `Contelva.IntegrationTests`** con una sola fixture de Testcontainers (una instancia por ejecución, una base de datos por clase o Respawn por test), organizado por carpetas de módulo. Objetivo: la suite de PR en menos de 10 minutos [S].

**O-qa-7. El primer incremento incluye numeración y `BillingRecord` aunque probablemente no habrá emisión.**
- Afirmación: "numeración + inmutabilidad + RLS + outbox … primer incremento" (§3.8).
- Por qué es un riesgo: si se aprueba C1 (c), la numeración sin huecos, la cadena de *hash* y el envío a la AEAT son YAGNI en el MVP (021/08). Además encarecen la parte de QA (tests de concurrencia de numeración, verificador de cadena, simulación de la AEAT).
- Propuesta: en el primer incremento, RLS + inmutabilidad de los registros (aplicable también a facturas *registradas*, art. 29.2.j LGT, Legal H12) + outbox + idempotencia. La numeración y `BillingRecord` pasan a la fase 2, con el modelo de datos preparado.

### A fiscal

**O-qa-8. TC-11 contradice la fórmula B del propio informe.**
- Afirmación: en la fórmula B, el gasto IRPF es "base + IVA no deducible". Pero TC-11 da "gasto IRPF deducible 6,00" con "IVA … por defecto 0" (§2.4.B y §6, `r1-fiscal.md`).
- Por qué es un error: si el IVA de la luz no se deduce (21,00), la fórmula B da 6 % × (100 + 21) = **7,26**, no 6,00. Un golden test no puede contener dos verdades.
- Propuesta: el asesor decide si el 30 % × superficie se aplica sobre la base o sobre base + IVA no deducible [P], y se corrige uno de los dos. Mientras tanto, TC-11 queda en estado `draft`.

**O-qa-9. TC-07 es un fixture débil por coincidencia de importes.**
- Afirmación: TC-07 usa un ticket sin NIF con "cuota 10,50" y un turismo con cuota 21,00 (deducible al 50 % = 10,50).
- Por qué es un riesgo: una implementación que dedujera el ticket y no el turismo daría también 220,50 y el test pasaría con un fallo real. Es un antipatrón de diseño de casos.
- Propuesta: cambiar el ticket a base 45,00 y cuota 9,45. El total esperado sigue siendo 220,50, pero un error de asignación pasaría a dar 219,45 o 230,95. Regla general para los golden: ningún importe parcial repetido entre conceptos distintos.

**O-qa-10. La fórmula C de reserva cuenta dos veces el IVA de facturas no cobradas.**
- Afirmación: "reservaIVA = max(0, resultado(T_actual)) + IVA de facturas emitidas pendientes de cobro (prudencia)" (§2.4.C).
- Por qué es un error: con criterio de devengo, `resultado(T)` ya incluye el IVA de todas las emitidas con `accrualDate ∈ T`, estén cobradas o no. Sumarlo otra vez duplica ese importe. Si la intención es la prudencia con trimestres anteriores ya liquidados, debe decirse explícitamente.
- Propuesta: `reservaIVA = max(0, resultado(T))`. Invariante PBT: cada factura aporta su cuota a la reserva como mucho una vez.

**O-qa-11. El 130 debe probarse con la estructura de casillas oficial.**
- Afirmación: "pago(T) = max(0, 20 % × RN_acum − retenciones_acum − Σ pagos(T') … − minoracion × T)".
- Por qué es un riesgo: no afirmo que sea un error. Con pagos previos netos de minoración y minoración acumulada, el resultado coincide con TC-09b. Pero la equivalencia con el modelo (minoración por trimestre y pagos previos según su casilla) puede romperse en los casos límite con trimestres a 0 por el `max(0, …)`. Esos casos no están en la tabla [P: contrastar con las instrucciones oficiales del modelo 130].
- Propuesta:
  - Que el golden calcule las casillas intermedias del 130 y no solo el resultado.
  - Añadir dos casos: 1T con resultado 0 y 2T positivo, y 1T negativo con minoración.

**O-qa-12. Precisión decimal: tres informes, tres esquemas.**
- Afirmación: Fiscal propone `numeric(18,2)` para importes y `numeric(18,6)` para precios y cantidades. Arquitectura propone `numeric(19,4)` para precios y `numeric(19,2)` para importes. Mi R1 proponía `numeric(18,2)` e importes y `numeric(9,4)` para tipos.
- Propuesta: un ADR único con importes `numeric(18,2)`, precio unitario y cantidad `numeric(18,6)` y tipos/porcentajes `numeric(7,4)`. Se refuerza con un **test de arquitectura sobre el modelo de EF** que falla si una propiedad `Money` o `decimal` de dominio no tiene la precisión del ADR, o si aparece `double`/`float` en Domain.

**O-qa-13. Tolerancias de validación contradictorias entre Fiscal e IA.**
- Afirmación: Fiscal admite "±0,01 € por tipo" (§2.2.5). IA admite "±0,01 € por línea y ±0,02 € en el total" (`r1-ia-ocr.md` D3).
- Propuesta: un único validador `DocumentArithmeticValidator` en `Taxation`, consumido por `Expenses`. IA no puede definir tolerancias fiscales (regla del brief "no duplicar lógica fiscal"). Lo decide Fiscal y lo blinda un golden test.

**O-qa-14. Ningún caso de la sección 6 está validado por un asesor.**
- Afirmación: la convención de la tabla (redondeo y otras reglas) depende de supuestos y pendientes (F-FAC-07, P1–P3).
- Propuesta: se importan como fixtures con `status: draft`. Se ejecutan en CI, pero **no autorizan cálculo en producción** hasta tener la firma de un asesor colegiado (`expert-approved`). TC-24 depende además del estado del RDL 7/2026 [P].

**O-qa-15. Contradicción de alcance con Producto en exentas y tipos.**
- Afirmación: Fiscal incluye en el MVP las exentas del art. 20 "si toda su actividad está exenta" y los tipos 21/10/4/0 (§2.1). Producto excluye del MVP las "actividades exentas (art. 20)" y admite 10 % y 4 % solo si se validan (`r1-producto-benchmark.md` §2.1).
- Propuesta: es una decisión humana (§4). Para QA, cada perfil que entra multiplica la matriz de golden tests: estimo que exentas + 3 tipos supone unos 15 casos más.

### A legal-seguridad

**O-qa-16. Una auditoría inmutable con datos personales choca con la supresión del RGPD (C7).**
- Afirmación: `AuditLog` "de solo inserción con *hash* encadenado (quién, qué, cuándo, valor anterior y posterior, IP), más exportación diaria a almacenamiento WORM" (§4.5). Al mismo tiempo, bloqueo y purga al vencer el plazo (§2.4).
- Por qué es una contradicción: no se puede purgar un valor personal que está dentro de una cadena de *hash* y en WORM sin romper la verificación ni violar la retención del *bucket*.
- Propuesta:
  - La auditoría guarda referencias seudónimas (IDs, nombres de campo, *hash* de los valores) y no los valores personales en claro.
  - Los valores personales que haga falta conservar van en una tabla por interesado, cifrada con una clave por interesado (*crypto-shredding*).
  - La cadena se calcula sobre el payload seudónimo, así que destruir la clave no la rompe.
  - Test: tras la purga de un interesado, el verificador de la cadena sigue en verde y ninguna consulta devuelve sus datos.

**O-qa-17. La opción (c) necesita más pruebas que la E2E de plantillas.**
- Afirmación: la evidencia de (c) es una "Prueba E2E: ningún documento generado contiene 'Factura' sin marca de agua" (§3).
- Propuesta: además de la E2E:
  - (a) Un test de contrato: ningún endpoint ni plantilla produce un documento con serie y número de factura propios de Contelva.
  - (b) Las proformas usan un espacio de numeración distinguible (prefijo `PRO-`) y nunca se convierten en factura dentro del sistema.
  - (c) Las facturas *registradas* son inmutables tras confirmarse (art. 29.2.j, H12), con los mismos tests de `REVOKE` y trigger que O-qa-4.
  - (d) Un test de que los libros se calculan solo con registros confirmados.

**O-qa-18. La MFA obligatoria choca con la demo pública y con la automatización E2E (C9, C10).**
- Afirmación: "MFA obligatoria (TOTP o *passkeys*)" (§4.2). Por otro lado, el TFM exige publicar usuario y contraseña de prueba.
- Propuesta:
  - MFA obligatoria en `prod`.
  - En `demo` (infraestructura separada, datos sintéticos) se desactiva la MFA para el usuario demo, o se publica su semilla TOTP de demo, documentado como excepción en el README.
  - Los E2E generan el TOTP desde una semilla de prueba sembrada (nunca una real).
  - El flujo de MFA se prueba en CI contra el entorno efímero.

**O-qa-19. Periodicidad de la prueba de restauración.**
- Afirmación: Legal la propone trimestral; mi R1, mensual.
- Propuesta: restauración **automatizada mensual** (es barata y la ejecuta un job) y **simulacro manual trimestral** documentado con RTO/RPO medidos. Sumo además el escaneo antivirus de Legal (§4.6) con un test que sube el fichero EICAR y espera el rechazo.

### A producto-benchmark

**O-qa-20. Las pruebas no son una épica final (C8).**
- Afirmación: "E10 Seguridad, pruebas y endurecimiento (transversal) 40/70/120 h" (§2.6).
- Por qué es un riesgo: presupuestar las pruebas como épica aparte invita a dejarlas para el final. Contradice 065-03 (TDD con IA) y la DoD de mi R1, que exige el RED observado por tarea.
- Propuesta:
  - Cada épica funcional absorbe sus tests (entre un 20 % y un 30 % de su estimación [S]).
  - E10 queda solo para la infraestructura de calidad. Mi mínimo con la opción (c), en horas [S]:

    | Partida | Horas |
    |---|---|
    | Pipeline CI y fixture de Testcontainers | 12 |
    | Tests de arquitectura | 4 |
    | Runner de golden y su esquema | 8 |
    | PBT de dinero e IVA | 10 |
    | Idempotencia, `xmin`, RLS e inmutabilidad | 10 |
    | E2E de 5 recorridos (*journeys*) y axe | 16 |
    | Gates de seguridad | 6 |
    | Job de restauración | 8 |
    | Detección de deriva de contrato | 4 |
    | **Total** | **≈ 78** |

  - Es compatible con los 70 h "probables" de E10 solo si no se emite (opción c) y si k6 se aplaza (ver §3).

**O-qa-21. "Tu dinero real" tiene tres fórmulas distintas (C5).**
- Afirmación:
  - Producto: "saldo cobrado − IVA repercutido pendiente + IVA soportado deducible − pago fraccionado − cuota RETA" (§2.3).
  - UX: "saldo − IVA a apartar − IRPF a apartar".
  - Fiscal: `reservaTotal` con retenciones 111/115 y el sobrante de O-qa-10.
- Por qué es un riesgo:
  - (i) "IVA repercutido pendiente" es ambiguo: ¿pendiente de ingresar a Hacienda o pendiente de cobrar?
  - (ii) La RETA se cuenta dos veces si el saldo ya refleja la cuota pagada.
  - (iii) Con criterio de devengo se debe IVA de facturas que no han generado caja.
  - (iv) La cifra protagonista del producto no es testeable sin una definición única.
- Propuesta: una sola fórmula, propiedad del módulo `Taxation`/`Treasury`, que use la de reservas de Fiscal corregida. Mi postura en C5: por defecto, **"cobrado − reservas" con su etiqueta**. El saldo manual queda como opción posterior, porque caduca y no se puede verificar. La RETA se incluye solo si está configurada y aún no registrada como pago.
- Tests:
  - Golden de la cifra.
  - Invariantes PBT: disponible ≤ cobrado cuando las reservas son ≥ 0; ningún pago se resta dos veces.

**O-qa-22. OCR real en la demo pública.**
- Afirmación: "OCR real con cuota baja o simulado con documentos de ejemplo" (§2.7.2).
- Por qué es un riesgo: en una demo pública con credenciales publicadas, un OCR real expone coste, permite subir datos personales reales de visitantes (Legal §4.13) y abre la puerta a la inyección de *prompt*.
- Propuesta: `FakeExtractor` con documentos sintéticos en la demo pública. El OCR real solo para un piloto autenticado con consentimiento.

### A frontend-angular

**O-qa-23. Comprimir en el cliente destruye el original y descuadra el hash.**
- Afirmación: el cliente redimensiona "a ~2400 px … `canvas.toBlob('image/jpeg', 0.85)`" y calcula SHA-256 "para detectar duplicados" (§2.7). En cambio, IA dice "Guardar el original inmutable" (D2) y Legal exige conservación.
- Por qué es una contradicción: el servidor solo recibiría un derivado. Además, el *hash* del derivado no es estable entre dispositivos, así que la deduplicación por SHA-256 de IA (D3a) falla con la misma foto.
- Propuesta:
  - Se sube el **original** (con límite de tamaño, p. ej. 15 MB [S]) y el servidor genera el derivado para OCR.
  - El SHA-256 de referencia lo calcula el servidor sobre los bytes recibidos. El *hash* del cliente es solo una pista.
  - Test: se sube dos veces el mismo fichero y el resultado es un único documento (idempotente).

**O-qa-24. E2E con MSW "sin backend".**
- Afirmación: los mocks MSW sirven "para Playwright sin backend" (§2.6).
- Por qué es un riesgo: unos E2E sobre mocks no detectan fallos de integración, autorización ni concurrencia, que son los riesgos de la matriz R1 (R2-R8).
- Propuesta: MSW solo en tests de componente. Los *journeys* E2E de humo corren contra el backend real con PostgreSQL (Docker Compose en CI).

**O-qa-25. Faltan pruebas de la cola offline (complemento).**
- Propuesta:
  - Test Playwright con `context.setOffline(true)` → captura → recarga → `online`: un único documento en el servidor y la misma `Idempotency-Key` persistida en IndexedDB.
  - Test de contrato que falla si un esquema OpenAPI de importe no es `type: string` (con su patrón decimal).

### A ia-ocr

**O-qa-26. El dataset de evaluación con documentos reales.**
- Afirmación: "200–300 documentos anonimizados (tickets térmicos…)" con *ground truth* "doble revisión" (D5).
- Por qué es un riesgo: choca con Legal §4.13 ("prohibido copiar datos reales a desarrollo") y con mi R1 (solo datos sintéticos). Los tickets reales contienen nombres, matrículas y NIF de terceros.
- Propuesta: dos conjuntos.
  - (a) `eval-synthetic`: tickets generados y tickets propios del equipo con consentimiento. Vive en el repositorio privado de evaluación y se usa en CI.
  - (b) `eval-pilot`: solo con consentimiento explícito, cubierto por la EIPD, cifrado y en un entorno de evaluación aislado. Nunca entra en CI ni en el repositorio público.

**O-qa-27. Regresión en CI llamando a proveedores de pago.**
- Afirmación: "la suite se ejecuta en CI ante cualquier cambio de proveedor, modelo, prompt o umbral" (D5).
- Por qué es un riesgo:
  - En un repositorio público, los secretos no deben estar disponibles para PR de forks.
  - Las respuestas no deterministas producen *gates* inestables (lección 067: métricas que no generan acción).
  - Hay coste por ejecución.
- Propuesta:
  - En el PR, tests deterministas con **respuestas grabadas** del proveedor (*replay*) que cubren el *mapping*, D3 y el *scoring*.
  - La evaluación en vivo es un *workflow* manual o nocturno en `main` con entorno protegido. Bloquea solo los PR que cambian proveedor, modelo o prompt, y se mide con umbrales agregados.
  - Acepto la postura de IA de usar métricas agregadas y no tests por documento.

### A ux-gui

**O-qa-28. El wireframe de "Emitir factura F-2026-0013" depende de C1.**
- Afirmación: la vista previa lleva a "[Emitir factura F-2026-0013]" (§2.5).
- Propuesta: si se aprueba (c), UX debe diseñar "Registrar factura emitida en otro sistema" y "Proforma (NO ES FACTURA)". Los *journeys* E2E y las plantillas legales dependen de ello.

**O-qa-29. Un duplicado exacto no es una preferencia de UX.**
- Afirmación: "Detección de duplicado … aviso no bloqueante" (§2.6). IA, en cambio, establece que un SHA-256 idéntico se bloquea.
- Propuesta: con bytes idénticos, la API responde de forma idempotente con el documento existente, como contrato de backend. El aviso no bloqueante queda solo para duplicados de negocio (proveedor + fecha + importe).

**O-qa-30. Lectores de pantalla en cada pantalla clave.**
- Afirmación: "probar NVDA + TalkBack + VoiceOver" en cada pantalla clave (§2.8).
- Propuesta: axe automático en cada PR. La pasada manual con lector de pantalla se hace por release y sobre los 5 *journeys*, con un checklist versionado, no por PR. Así el coste es sostenible para una sola persona.

---

## 2. Contradicciones entre informes (aunque no me afecten)

1. **Emisión en el MVP**: Legal y Producto proponen (c). UX diseña la emisión, Frontend la incluye en sus E2E y Arquitectura pone la numeración en el primer incremento.
2. **Precisión decimal**: ver O-qa-12.
3. **Tolerancias OCR**: ver O-qa-13.
4. **Cifra de disponible**: ver O-qa-21.
5. **Exentas y tipos en el MVP**: ver O-qa-15.
6. **Original del ticket**: ver O-qa-23.
7. **Retención de datos**: Legal propone 6 años por defecto, ampliables a 10. Fiscal propone 4 años o 6 según el Código de Comercio (C7).
8. **Cola de trabajos**: Arquitectura propone outbox propio con `SKIP LOCKED`. IA propone `document_jobs` o "Hangfire/Wolverine". Hangfire es LGPL-3.0 o comercial [V].
9. **Sesión**: Frontend propone BFF con cookie de sesión. Legal habla de "sesiones cortas con *refresh token* rotado", que es vocabulario de tokens en el cliente (C10).
10. **Fecha de convalidación del RDL 15/2025**: Legal da el 11/12/2025 y Producto el BOE del 16/12/2025. Probablemente sean la votación y la publicación; confirmarlo en `17-referencias`.
11. **Ámbito de la cadena de *hash***: Legal y Arquitectura la definen "por NIF emisor". Mi R1 decía "por obligado/serie" y me alineo con el emisor (§3).
12. **Accesibilidad**: los tres coinciden en WCAG 2.2 AA. UX y Legal coinciden en la no aplicabilidad de la Ley 11/2023 [P]. Sin conflicto.

---

## 3. Cambios de mi postura

1. **Numeración sin huecos, cadena de *hash*, outbox a la AEAT y sus tests salen del MVP** si se aprueba (c) (O-qa-7). Quedan diseñados para la fase 2.
2. **Sin columnas mutables en lo emitido o registrado**: retiro la excepción de R1 para el "estado de cobro". El cobro es una proyección o una tabla aparte, como propone Arquitectura.
3. **Conflictos de concurrencia: 412 con `ETag`/`If-Match`** (Arquitectura §2.8), no 409. El 409 se reserva para conflictos de estado (por ejemplo, una factura ya registrada) y de idempotencia en curso.
4. **FK solo dentro de cada schema**, más reconciliación nocturna (O-qa-2). Retiro "FK RESTRICT en todo lo fiscal".
5. **Auditoría con cadena de *hash* por tenant** (acepto la propuesta de Legal), con payload seudónimo (O-qa-16).
6. **Restauración**: mensual automatizada y trimestral manual (O-qa-19).
7. **k6 se aplaza** hasta antes de tener usuarios reales. No aporta al TFM con datos sintéticos y baja carga. **ZAP baseline y Stryker (solo `Taxation`) se mantienen**, porque son baratos.
8. **Evaluación OCR con métricas agregadas** (acepto la postura de IA). Tests deterministas solo para D3 y el *mapping* con respuestas grabadas.
9. **La cadena de *hash* de la fase 2 se encadena por NIF emisor**, no por serie.

---

## 4. Posición sobre los conflictos del coordinador

- **C1. ¿Emite facturas el MVP?** Apoyo (c). Desde QA elimina los riesgos R2, R3, R6 y R7 de mi matriz en el MVP. Exige los tests de O-qa-17. Si Contelva es o no SIF es una decisión legal; planifico con la fecha del 1/7/2027 hasta que el aplazamiento a 2028 aparezca en el BOE.
- **C2. Redondeo.** Apoyo a Fiscal: por tipo y por factura, con `AwayFromZero`. Requisitos:
  - Se aplica en un único punto, con PBT de igualdad y los golden TC-05/05b.
  - En facturas *registradas* se guardan los importes del documento y **nunca se recalculan** (Fiscal 2.2.5), con un test que lo verifique.
- **C3. Dónde vive el motor fiscal.**
  - Un único motor en `Taxation`: funciones puras más tablas de reglas versionadas.
  - Se consume a través de una interfaz (`ITaxCalculator`, `IDocumentArithmeticValidator`) declarada en `Taxation.Contracts`, que según Arquitectura solo contiene interfaces y DTO.
  - Test de arquitectura "no magic tax numbers": prohíbe literales como `0.21m` o `0.15m` fuera de `Taxation`.
  - Con (c), `FiscalRecords` no necesita ser un módulo nuevo en el MVP: basta una política de inmutabilidad con tests en `Invoicing` y `Expenses`. Se reevalúa con la emisión.
- **C4. Proveedor de OCR.** La residencia la decide Legal. QA exige:
  - Un benchmark con `eval-synthetic` antes de decidir.
  - Un test de configuración que verifica el *endpoint* en la UE y la versión fijada del modelo.
  - Un interruptor que permita desactivar el proveedor.
  - Tests de contrato por adaptador con respuestas grabadas.
- **C5. Cifra "Disponible para ti".** Ver O-qa-21.
- **C6. Handlers y cola.**
  - Handlers propios, o Mediator.SourceGenerator (MIT [V]) si se quiere un pipeline. MediatR se descarta por licencia.
  - **Una sola** implementación de cola en PostgreSQL dentro de `BuildingBlocks`, compartida por el outbox y los trabajos de OCR. Hangfire se descarta (LGPL-3.0 o comercial y un modelo de almacenamiento propio).
  - Requisito de testabilidad: el *dispatcher* debe poder vaciarse de forma síncrona en los tests (`DrainAsync`). Wolverine (MIT) es aceptable si se elige como único mecanismo.
- **C7. Retención de datos.**
  - Los plazos los deciden Legal y el asesor.
  - QA exige una política declarativa por tipo de documento y fecha de inicio, la marca de retención legal (*legal hold*), y un job de purga con simulacro previo (*dry-run*) y registro.
  - Tests con `FakeTimeProvider` y la separación de datos personales de O-qa-16.
- **C8. Estimación frente a fundaciones y mínimos de QA.** Es compatible solo con (c), con los tests dentro de cada épica y con k6 aplazado (O-qa-20). Si se incluye la emisión, se suman unas 25–35 h de QA [S] a las 140 h de E5b.
- **C9. Demo pública.**
  - Infraestructura y datos separados, datos sintéticos, `FakeExtractor`, registro cerrado, *rate limiting* y reset nocturno.
  - ZAP baseline contra la demo.
  - Los tests de aislamiento entre tenants corren en CI igualmente, porque el código es el mismo.
  - Secretos en *environments* protegidos de GitHub y ninguno disponible para PR de forks.
- **C10. BFF y MFA.** El BFF encaja con ASP.NET Core. QA pide:
  - Identidad testeable en local (ASP.NET Identity o un IdP en contenedor).
  - TOTP con semilla de prueba.
  - Tests de CSRF (petición sin `X-XSRF-TOKEN` → 400/403) y de cookie `HttpOnly`/`Secure`.
  - Ajustar el texto de Legal: con BFF no hay *refresh token* en el navegador.

---

## 5. Decisiones que deben subir a aprobación humana

1. C1: opción (c) para el MVP y consulta escrita a la AEAT o a un asesor sobre si Contelva es SIF.
2. Quién firma los golden fiscales (asesor colegiado) y el presupuesto para ello. Sin firma, no hay cálculo en producción real.
3. Alcance fiscal del MVP: exentas del art. 20 y tipos 10/4/0 (contradicción Fiscal-Producto).
4. Fórmula única y nombre de "Disponible para ti", y si el saldo se introduce a mano.
5. Precisión decimal y tolerancias (ADR único).
6. Redondeo por tipo y factura con `AwayFromZero`, pendiente de validar por el asesor.
7. Retención de datos y política de purga y bloqueo (C7).
8. Proveedor de OCR y su residencia (C4), y origen y consentimiento del dataset de evaluación.
9. Excepciones de seguridad en la demo pública (MFA y OCR simulado) frente a `prod`.
10. Presupuesto de CI (minutos de GitHub Actions si el repositorio es privado), del revisor IA y de Sentry.
11. Aplazar k6 y fijar el umbral de mutación del módulo fiscal.
12. Licencia del repositorio público.
