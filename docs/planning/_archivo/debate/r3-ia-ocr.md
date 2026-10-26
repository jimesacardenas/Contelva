# R3 — Agente 6 (IA, OCR y automatizaciones): defensa y revisión

Fecha de referencia: 2026-10-23. Clave: `ia-ocr`. Fuentes: secciones `### A ia-ocr` de los siete `r2-*.md`, contradicciones que me afectan y consenso emergente E1–E14.
Leyenda: **VERIFICADO** · **SUPUESTO** · **PENDIENTE**. Las URL ya citadas en R1/R2 no se repiten salvo que sean necesarias.

---

## 1. Respuesta a las objeciones recibidas

| ID objeción | Autor | Veredicto | Justificación con evidencia | Cambio aplicado |
|---|---|---|---|---|
| O-arquitectura-dotnet-20 | Arquitectura | **ACEPTADA** | Cada proveedor de IA añade un subencargado, un DPA, una evaluación de transferencia y una entrada en la EIPD (Legal R1 R3/R5, O-legal-15). En el MVP la "segunda opinión" con LLM no tiene datos que la justifiquen: no hay métricas del extractor primario todavía. La lección 046/04 advierte contra adoptar IA "por FOMO". | Un solo extractor en producción, más `FakeDocumentDataExtractor`. El LLM solo corre como *challenger* en el benchmark offline. |
| O-producto-benchmark-16 | Producto | **ACEPTADA** | Mismo argumento que la anterior. El lector de QR es local, sin red ni subencargado, así que no suma superficie legal. | Categoría sugerida solo con reglas (aprendidas del usuario y del sistema). LLM de categoría y de segunda opinión pasan a fase posterior, condicionados a métricas. |
| O-arquitectura-dotnet-21 | Arquitectura | **ACEPTADA** | El hash perceptual exige una dependencia de imagen (licencia y mantenimiento por revisar) y genera falsos positivos. El SHA-256 del original y la clave de negocio cubren los duplicados de mayor impacto. | Hash perceptual pasa a post-MVP, condicionado a la métrica de duplicados confirmados por el usuario. |
| O-arquitectura-dotnet-22 | Arquitectura | **ACEPTADA PARCIAL** | Acepto que el catálogo de tipos *deducibles* del MVP sea solo IVA de territorio común. No acepto tratar IGIC, IPSI y RE como "desconocido": el OCR los encontrará en facturas reales (un proveedor canario, o el recargo de equivalencia que repercute un mayorista). Reconocerlos permite cuadrar la aritmética y explicar al usuario por qué no se deducen. | Adopto la semántica de O-fiscal-13 (`taxKind`, `deductibleInVat303`). Si un impuesto no está en el catálogo, se trata como no deducible y se marca para revisión. Queda PENDIENTE que Fiscal confirme si se registra como mayor coste. |
| O-arquitectura-dotnet-23 | Arquitectura | **ACEPTADA** | La latencia esperada es de segundos y la UX ya asume "te avisamos al terminar". SSE añade conexiones largas a través del BFF sin beneficio perceptible. | *Polling* con *backoff* (ver O-frontend-17). |
| O-fiscal-12 | Fiscal | **ACEPTADA** | Es la misma conclusión que mi O-ia-ocr-5 de R2: con 3 líneas de 0,07 € al 21 %, la diferencia legítima ya es de 0,01 € (TC-05). Mi D3 de R1 (±0,01 € por línea) era incorrecta. | Por tipo: `|cuota − round(base × tipo)| ≤ max(0,01; 0,005 × nLíneas)`. En el total: ±0,01 €. Las dos solo avisan; nunca corrigen. |
| O-qa-13 | QA | **ACEPTADA** | Regla del brief: "no duplicar lógica fiscal". La tolerancia es un criterio fiscal, no de IA. | El validador `DocumentArithmeticValidator` vive en `Taxation`. `Expenses` lo consume por `.Contracts`. Hay golden test de la tolerancia. |
| O-fiscal-13 | Fiscal | **ACEPTADA** | Evita que el IGIC o el RE se cuelen como IVA deducible en el 303. | Catálogo con `taxKind ∈ {IVA, IGIC, IPSI, RE}` y `deductibleInVat303`. |
| O-fiscal-14 | Fiscal | **ACEPTADA** | El IVA soportado antes del inicio de la actividad puede ser deducible (art. 111 LIVA; SUPUESTO de Fiscal). Bloquear sería un error fiscal. | Fecha anterior al alta: aviso para confirmar el vínculo con la actividad. Fecha futura: campo marcado para revisión obligatoria (no se puede confirmar sin corregirla). |
| O-fiscal-15 | Fiscal | **ACEPTADA** | El art. 7.2 del RD 1619/2012 está VERIFICADO por Fiscal en R1. | Si falta el NIF del titular o la cuota desglosada, el IVA deducible es 0 % por defecto (regla en `Taxation`). Microcopy de UX (O-ux-gui-6). |
| O-fiscal-20 y O-legal-23 (dirigidas a Frontend; contradicen mi O-ia-ocr-18 de R2) | Fiscal, Legal | **ACEPTADA** (rectifico mi R2) | Sostuve en R2 que bastaba el derivado porque el papel debe conservarse. Legal aporta que el valor probatorio de la copia mejora con el fichero tal como lo entrega el dispositivo y su SHA-256. Además, la calidad de entrada del OCR no debe degradarse sin medirla. Es el consenso E4. | Se sube el original (≤ 15 MB). El servidor genera el derivado. El SHA-256 de referencia se calcula en servidor sobre el original. |
| O-frontend-angular-16 | Frontend | **ACEPTADA** | Si las coordenadas no se refieren a la imagen que se sirve, el resaltado sale desplazado. Azure devuelve polígonos en unidades de la página analizada (píxeles en imágenes, pulgadas en PDF; SUPUESTO, revisar en el SDK). | `BoundingBox {page, x, y, w, h}` relativo (0..1) sobre el **derivado**. El adaptador normaliza. El API sirve ese mismo derivado en la revisión. |
| O-frontend-angular-17 | Frontend | **ACEPTADA** | Ver O-arquitectura-23. | `GET /expense-documents/{id}` con *backoff* de 1, 2, 4 y 8 s hasta 60 s, solo mientras haya documentos en `Queued` o `Extracting`. |
| O-legal-14 | Legal | **ACEPTADA** | Las imágenes "anonimizadas" sin un proceso definido siguen siendo datos personales. La seudonimización no saca el dato del RGPD. | Origen del dataset en este orden: tickets propios del equipo con consentimiento documentado, facturas de personas jurídicas, voluntarios con consentimiento y sintéticos. Almacenamiento privado en la UE, plazo de borrado, cubierto por la EIPD. Prohibido usar documentos de producción sin consentimiento separado. |
| O-legal-15 | Legal | **ACEPTADA** | Coincide con mi postura de R2 sobre C4. Añade condiciones contractuales verificables. Nunca propuse la API directa de Claude como primaria: en R1 señalé que no tiene geografía UE. | Condiciones C4 en §2.9. El adaptador de Azure llama a *Delete Analyze Result* tras persistir el resultado. Los "≈24 h" de retención siguen como SUPUESTO hasta confirmarlos en el contrato. |
| O-legal-16 | Legal | **ACEPTADA** | El envío desde Contelva convierte a Contelva en encargado de comunicaciones con terceros y exige dominio, SPF y DKIM. | Recordatorios de cobro: texto editable con `mailto:` o copiar. El usuario lo envía. |
| O-ux-gui-14 | UX | **ACEPTADA** | Igual que O-legal-16. | Igual. |
| O-legal-17 | Legal | **ACEPTADA PARCIAL** | Coincido en que no es un sistema de alto riesgo y en la explicabilidad. La obligación de alfabetización del art. 4 del Reglamento (UE) 2024/1689 se aplica a proveedores y responsables del despliegue respecto de su **personal**, no al usuario final (SUPUESTO; PENDIENTE de verificar en EUR-Lex). Para un equipo de una persona es un registro documental, no una funcionalidad. | Nota en la EIPD o en la documentación de gobierno de IA. Sin impacto en el backlog. |
| O-producto-benchmark-17 | Producto | **ACEPTADA PARCIAL** | Acepto el v0 de 60–80 documentos para el hito M1 y el presupuesto corregido de E4. Matizo que con n = 70 el intervalo de confianza del 95 % de una precisión del 98 % es de unos ±3,3 puntos (aproximación normal: 1,96·√(0,98·0,02/70) ≈ 0,033). Sirve para descartar proveedores claramente peores, no para certificar un umbral del 98 %. | v0 (60–80) para elegir proveedor en M1, con umbrales **provisionales** y su intervalo declarado. v1 (≥ 200) obligatorio antes de M2. |
| O-producto-benchmark-18 | Producto | **ACEPTADA** | Ya convergimos en R2 (O-ia-ocr-15). | `extraction_accuracy_<campo>` (elección y regresión del proveedor) y `ocr_straight_through` (producto). |
| O-producto-benchmark-19 | Producto | **ACEPTADA** | Mismo cambio que hice en R2 (cambio 5). El QR de las facturas recibidas aporta poco hasta 2027–2028; el de las facturas emitidas con la app de la AEAT aporta ya. | El QR se lee siempre (coste nulo). Su valor principal en el MVP está en el registro de facturas emitidas (E1). |
| O-qa-26 | QA | **ACEPTADA PARCIAL** | Acepto los dos conjuntos y su aislamiento. Discrepo en un punto: `eval-synthetic` no puede ser el conjunto que **elige el proveedor**, porque las imágenes generadas sobrestiman la precisión en papel térmico (mi O-ia-ocr-6). Los tickets propios del equipo con consentimiento son reales y sí valen. | `eval-ci`: sintéticos y respuestas grabadas. `eval-pilot`: documentos reales con consentimiento (v0 y v1), con el que se elige el proveedor y se regresa. Detalle en §2.8. |
| O-qa-27 | QA | **ACEPTADA** | Secretos no expuestos a PR de *forks*, *gates* deterministas y coste controlado. | Evaluación en vivo como *workflow* manual o nocturno en un entorno protegido. Es obligatoria y bloqueante para los PR que cambian proveedor, modelo, prompt o umbrales. |
| O-ux-gui-13 | UX | **ACEPTADA** | Hay que definir la degradación. Sin LLM en el MVP, el único caso sin caja es `Source = FiscalQr`. | Sin caja: imagen completa con zoom por botones y la etiqueta "Leído del código QR" (o "Leído por IA" en el futuro). |
| O-ux-gui-15 | UX | **ACEPTADA** | Lección 071-03: no culpar al usuario. | No se crea el duplicado. Mensaje: "Ya subiste este archivo el 21/10. [Ver gasto]". |

No rechazo ninguna objeción completa. Las tres parciales mantienen, con evidencia, puntos propios: el reconocimiento de IGIC/IPSI/RE, el límite estadístico del v0 y que el dataset sintético no elige proveedor.

---

## 2. Propuesta consolidada del área IA/OCR (versión final R3)

### 2.1 Principios
1. **La IA propone, `Taxation` valida y el usuario confirma.** Solo un gasto o una factura registrada **confirmados** computan en libros, estimaciones y reservas.
2. **Una fuente de IA en producción** en el MVP. Toda la lógica fiscal (tipos, tolerancias, deducibilidad) vive en `Taxation`.
3. **Ninguna captura se pierde.** Si el OCR falla, se completa el gasto a mano con la imagen adjunta.
4. **La foto no sustituye al papel.** Aviso en la confirmación (Orden EHA/962/2007, Legal R1 D1/D2).

### 2.2 Componentes del MVP
| Componente | Decisión | Estado |
|---|---|---|
| Extractor en producción | **Uno**, elegido en el benchmark entre **Azure AI Document Intelligence v4.0** (`prebuilt-receipt` y `prebuilt-invoice`, región UE; candidato provisional) y un **proveedor con sede en la UE** (Mistral OCR con anotaciones; Klippa si da precio). | Azure: español verificado en facturas y tickets térmicos ([idiomas](https://learn.microsoft.com/en-us/azure/ai-services/document-intelligence/language-support/prebuilt)). Precio y EUDB: SUPUESTO/PENDIENTE. |
| Extractor de demo y tests | `FakeDocumentDataExtractor` con respuestas grabadas. | — |
| Lector de QR | Local (biblioteca .NET; licencia PENDIENTE). Lee VERI*FACTU (`nif`, `numserie`, `fecha`, `importe`) y TicketBAI (`id`, `s`, `nf`, `i`, `cr` con CRC-8). | Parámetros: SUPUESTO por fuentes secundarias. Texto de la Orden HAC/1177/2024: PENDIENTE con Legal. |
| Clasificación | Reglas: (1) regla del usuario por NIF del proveedor; (2) reglas del sistema por palabras clave o tipo de proveedor, como datos versionados de `Taxation`. Cada sugerencia muestra su origen. | — |
| LLM | **Fuera de producción en el MVP.** Solo como *challenger* en el benchmark offline, con endpoint UE (Vertex o Bedrock UE). Nunca la API directa de Claude, que no tiene geografía UE. | VERIFICADO (`inference_geo` "us"/"global"). |

### 2.3 Contrato del puerto `IDocumentDataExtractor` (módulo `Expenses`)
```
ExtractAsync(DerivedDocument doc, ExtractionHints hints, CancellationToken) -> ExtractionResult
ExtractionResult { Fields, ProviderId, ModelVersion (fijada, nunca "latest"), LatencyMs, CostEstimate, RawResponseRef }
ExtractedField<T> { Value, Confidence?, Source ∈ {FiscalQr, Provider, UserInput, SupplierRule}, BoundingBox? {page, x, y, w, h en 0..1 sobre el derivado} }
Campos: issuerTaxId, issuerName, recipientTaxId?, documentNumber, issueDate,
        taxLines[{taxKind?, rate, base, amount}], withholding?, total,
        paymentMethod?, lineCount?, documentKind (derivado por reglas, no por el proveedor)
```
`documentKind` (`ticket`/`simplified`/`full`/`unknown`) y la deducibilidad los decide `Taxation` con reglas, a partir de la presencia de `recipientTaxId` igual al NIF del tenant y del desglose de cuotas.

### 2.4 Pipeline y estados
1. **Subida:** `POST /expenses/uploads` (con `Idempotency-Key`) devuelve una URL prefirmada PUT del **original** (≤ 15 MB; imagen o PDF ≤ 10 páginas). La cola offline del cliente en IndexedDB se borra al subir con éxito, al cerrar sesión o a los 7 días (O-legal-24).
2. **`CompleteUpload` (servidor):** valida *magic bytes*, tamaño y páginas; calcula el **SHA-256 del original**; ejecuta el antivirus. Si falla, el documento pasa a `Rejected` y se borra el objeto. Si el SHA-256 coincide con uno existente, no se crea el duplicado y se muestra el mensaje de UX.
3. **Almacenamiento:**
   - `original/`: cifrado, acceso restringido, nunca se envía a terceros y solo se descarga de forma explícita.
   - `derived/`: lado largo de 2.400 px, JPEG, sin EXIF ni GPS. Es el que se envía al OCR y se muestra. La calidad JPEG (0,85 frente a 0,92) se fija en el benchmark. Los PDF nativos se envían sin recodificar.
4. **Cola:** un trabajo en la **cola única de PostgreSQL** de `BuildingBlocks` (`SKIP LOCKED`), compartida con el outbox, las alertas y las purgas (E8). Reintentos con *backoff*, idempotencia por `document_id` y *dead-letter*.
5. **QR primero, luego extractor.** Los valores del QR prevalecen. Si el OCR discrepa del QR, se registra como error del OCR para la evaluación.
6. **Validación determinista en `Taxation`** (§2.5) y marcado de campos para revisión.
7. **Revisión y confirmación** con un toque. Se resaltan solo los campos dudosos (UX). Los tickets sin NIF del titular muestran una línea informativa y no suman toques (O-ux-gui-6).
8. **Estados:** `Uploaded → Queued → Extracting → Extracted | ExtractionFailed → Confirmed | Discarded` (más `Rejected` en la subida). La UI consulta el estado por *polling* con *backoff*.
9. **Registro de facturas emitidas en otro sistema (E1):** mismo pipeline. Si hay QR, se exige que `nif` del QR = NIF del tenant; si no coincide, se bloquea con explicación. La base y la cuota salen del OCR y las confirma el usuario.

### 2.5 Validaciones (propiedad de `Taxation` salvo que se indique)
| Regla | Efecto |
|---|---|
| NIF/NIE/CIF con dígito de control (`TaxId` del SharedKernel, según Arquitectura) | Inválido: campo a revisar. Nunca se autocorrige. |
| Por tipo: `|cuota − round(base × tipo)| ≤ max(0,01; 0,005 × nLíneas)`; total: ±0,01 € | Aviso; se guarda el importe del documento. |
| Tipo en el catálogo versionado por fecha con `taxKind` y `deductibleInVat303` | IGIC, IPSI y RE se reconocen y no son deducibles en el 303. Un impuesto desconocido no es deducible y queda para revisión. |
| `recipientTaxId` ausente o distinto del NIF del tenant, o sin cuota desglosada | IVA deducible 0 % por defecto (art. 7.2 RD 1619/2012). |
| Fecha futura | Revisión obligatoria. |
| Fecha anterior al alta | Aviso, sin bloqueo. |
| Duplicados | SHA-256 del original: no se crea. NIF + número (+ total): aviso fuerte. Proveedor + fecha + total sin número: aviso débil en la bandeja. Hash perceptual: post-MVP. |
| `paymentMethod` | Dato de entrada para la regla de manutención (pago electrónico, F-IRPF-09). |

### 2.6 Privacidad y seguridad
- **Minimización en dos niveles:**
  - Al extractor contratado se envía solo el derivado (sin EXIF), sin datos del perfil ni histórico.
  - Si en el futuro se usa un LLM de texto, recibirá solo campos estructurados, con IBAN, número de tarjeta, nombres de personas físicas y NIF del destinatario enmascarados antes de la llamada. El test de Legal se aplica a ese nivel.
- **Retención:**
  - El resultado del proveedor se borra en el proveedor tras persistirlo (API de borrado).
  - En Contelva, la respuesta cruda se guarda **90 días** (solo depuración y evaluación); el original, el derivado y los datos confirmados, con el plazo fiscal que se decida en E9.
  - Nada de contenido OCR en los logs (test canario de QA).
- **Salida no confiable:** validación de tipos y rangos, interpolación en Angular (nunca `innerHTML`) y límites de tamaño y frecuencia por tenant. Las defensas contra inyección de prompt de OWASP LLM (lección 090) se exigen cuando entre un LLM.
- **Demo pública (M1):** extractor simulado por defecto. El OCR real solo se activa bajo bandera para grabar el vídeo, con cuota diaria y el banner "No subas documentos reales".

### 2.7 Condiciones del proveedor (C4, según O-legal-15)
1. DPA firmado (art. 28), con **no entrenamiento** y retención mínima confirmada en el contrato.
2. Procesamiento en región UE. Para Azure: confirmar en los Product Terms que el servicio está dentro del EU Data Boundary (PENDIENTE).
3. Base del capítulo V: DPF si el proveedor está certificado, **y** cláusulas tipo de respaldo, más una evaluación del riesgo de la transferencia en la EIPD. Riesgo conocido: la casación C-703/25 P sobre el DPF sigue pendiente (SUPUESTO, fuentes secundarias en R2).
4. **Plan B probado:** un adaptador del proveedor europeo implementado y evaluado en el benchmark, que se activa por configuración.

### 2.8 Evaluación (LLMOps, lección 081)
- **Conjuntos:**
  - `eval-ci`: sintéticos más respuestas grabadas. Va en el repositorio de evaluación y cubre *mapping*, validadores y casos adversariales.
  - `eval-pilot v0`: 60–80 documentos reales con consentimiento. Elige el proveedor en M1.
  - `eval-pilot v1`: ≥ 200 documentos. Obligatorio antes de M2.

  Los `eval-pilot` se guardan cifrados en la UE, fuera del repositorio público, con plazo de borrado, y quedan cubiertos por la EIPD.
- **Métricas:**
  - Precisión por campo: total ±0,01 €; fecha exacta; NIF exacto normalizado; desglose por tipo correcto.
  - Tasa de documentos completos sin error.
  - **Errores con confianza alta** (calibración).
  - Coste por documento y latencia P50/P95.
  - Para producto, `ocr_straight_through`.
- **Umbrales objetivo de M2:** total ≥ 98 %, fecha ≥ 97 %, NIF ≥ 95 %, desglose de IVA ≥ 90 %, errores con confianza alta ≤ 1 %. En M1 son provisionales y se publican con su intervalo de confianza.
- **CI:** en PR se ejecuta `eval-ci` (determinista). En vivo se ejecuta `eval-pilot` como *workflow* manual o nocturno en un entorno protegido; es obligatorio y bloquea los cambios de proveedor, modelo, prompt o umbral. La versión del modelo está fijada y se vigila la deriva (lección 081-03).

### 2.9 Automatizaciones
- **MVP:**
  - Bandeja en Inicio (tickets por revisar, datos que faltan).
  - **Email de plazos fiscales** (303/130), con un calendario como datos versionados de `Taxation` y un trabajo en la cola única (E13).
  - Recordatorios de cobro mediante plantilla con `mailto:`, que envía el usuario.
- **Post-MVP:**
  - Recepción de facturas **UBL/Facturae** (Legal R2): prioridad alta en 2027–2028; es un dato estructurado que reduce el uso del OCR en facturas B2B.
  - Buzón de email para importar documentos.
  - Segunda opinión y categoría con LLM, si las métricas lo justifican.
  - Conciliación bancaria AISP con Enable Banking o Salt Edge. **GoCardless queda descartado**: según una fuente secundaria (julio de 2026), ha cerrado las altas nuevas.

### 2.10 Coste (SUPUESTO: 30 documentos por usuario y mes)
Un solo extractor (Azure, ~10 USD por 1.000 páginas, fuente de terceros): **≈25 USD/mes con 100 usuarios y ≈300 USD/mes con 1.000**. Con el proveedor europeo, OCR 3 cuesta 3 USD por 1.000 páginas anotadas (VERIFICADO); OCR 4 rondaría los 5 USD (SUPUESTO). Benchmark: < 20 USD. Sin coste de LLM en el MVP.

### 2.11 Alternativas descartadas
- **LLM en producción en el MVP**: más subencargados y sin métricas que lo justifiquen.
- **Google Document AI**: 0,10 USD por documento de una página, y español no confirmado para Expense.
- **Veryfi**: mínimo de 500 USD/mes.
- **Nanonets**: 0,30 USD/página.
- **OCR local** (Tesseract/PaddleOCR): devuelve texto, no campos; habría que construir el parser y operar la infraestructura.
- **SSE**: el *polling* basta.
- **Hangfire**: LGPL o comercial; la cola única es suficiente.
- **Hash perceptual en el MVP**.
- **Envío de correos a clientes desde Contelva**.
- **Compresión en el cliente como única copia.**

---

## 3. Puntos aún en conflicto

| # | Conflicto | Mi postura final | Criterio para decidirlo en R4 |
|---|---|---|---|
| K1 | C4: hiperescalador de EE. UU. con región UE frente a proveedor europeo | Cualquiera de los dos vale si cumple §2.7. A igual precisión (diferencia dentro del intervalo del v0), **preferir el europeo**, como Producto. | Precisión y calibración en `eval-pilot`, coste por documento, riesgo de transferencia en la EIPD y decisión humana. |
| K2 | Original con GPS: guardarlo intacto (yo, Fiscal y Legal en O-23) o eliminar solo el GPS al recibir (Frontend X2) | Intacto, cifrado y con acceso restringido, porque modificarlo rompe el SHA-256 probatorio. El GPS nunca sale del almacenamiento: el derivado no lo lleva. | Lo decide Legal: valor probatorio frente a minimización (art. 5.1.c RGPD). |
| K3 | Cola única desde M1 (E8) frente a "outbox cuando haya un efecto externo" (Producto R2) | Cola única en `BuildingBlocks` desde M1: el OCR ya la necesita, y los emails de plazos son un efecto externo del MVP. | Coste incremental real del outbox sobre la cola (Arquitectura) frente a duplicar mecanismos. |
| K4 | Retención de las respuestas crudas del proveedor: 90 días (yo) frente al plazo fiscal general (E9) | 90 días. No son justificante: el justificante es el original y el dato confirmado. | Lo decide Legal (minimización) con Fiscal. |
| K5 | Impuestos no IVA en gastos (IGIC/RE recibidos): ¿más coste en IRPF? | Reconocer y no deducir en el 303. El tratamiento en IRPF lo decide Fiscal. | Criterio de Fiscal con caso golden. |

---

## 4. Decisiones para aprobación humana (área IA/OCR, por prioridad)

1. **C4: proveedor del extractor en producción** con las condiciones de §2.7, más el plan B europeo. La elección final depende del benchmark v0.
2. **Origen y consentimiento del dataset `eval-pilot`** (v0 de 60–80 para M1; v1 ≥ 200 para M2): quién aporta los documentos, cómo se recoge el consentimiento y dónde y cuánto tiempo se guardan.
3. **Umbrales de aceptación del extractor** (§2.8): provisionales en M1 y vinculantes en M2.
4. **Política de la demo M1**: extractor simulado por defecto y OCR real solo bajo bandera y con cuota.
5. **Retención de las respuestas crudas del proveedor (90 días)** y conservación del original con GPS (K2, K4).
6. **Presupuesto de E4** según la corrección de Producto (35/60/100 h), que ya incluye el dataset v0 y el benchmark.
