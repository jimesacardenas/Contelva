# R2 — Agente 6 (IA, OCR y automatizaciones): crítica cruzada

Fecha de referencia: 2026-10-23. Clave: `ia-ocr`. He leído los ocho `r1-*.md` y he usado el mío como referencia.
Leyenda: **VERIFICADO** (fuente consultada hoy) · **SUPUESTO** · **PENDIENTE**.

---

## 1. Objeciones dirigidas

### A legal-seguridad

**O-ia-ocr-1. La regla de minimización no puede cumplirse tal como está redactada.**
- **Afirmación criticada** (`r1-legal-seguridad.md` §2.4): "Prohibido enviar al LLM el DNI completo o el IBAN cuando no sea necesario (minimizar y enmascarar)". El test asociado (§3) es: "el prompt enviado no contiene campos excluidos".
- **Por qué es un problema:** la extracción trabaja sobre la **imagen** del documento, y la imagen ya contiene el NIF, a veces el IBAN o los últimos dígitos de la tarjeta. No se puede enmascarar antes de leer: para saber dónde está el IBAN, primero hay que hacer OCR. Si la regla se aplica a la letra, impide el OCR. Si se ignora, el test es decorativo.
- **Propuesta:**
  1. **Extracción** (imagen → campos): solo con el proveedor contratado como encargado (DPA, región UE, sin entrenamiento). Se envía la imagen sin EXIF y nada más: ni datos del perfil ni histórico.
  2. **Clasificación y sugerencias** (LLM de texto): solo recibe los campos estructurados necesarios (emisor, NIF del emisor, conceptos de línea e importes). IBAN, número de tarjeta, nombres de personas físicas y NIF del destinatario se enmascaran de forma determinista **antes** de la llamada.
  3. El test de Legal se aplica al paso 2, no al 1.

**O-ia-ocr-2. "Región EEE" no resuelve la cuestión que plantea C4; hace falta un plan B ya probado.**
- **Afirmación criticada** (§2.4): "Proveedores de IA: región EEE, sin retención o con retención mínima, sin uso para entrenamiento, con DPA firmado. Si no existe esa opción, OCR local o en la UE". Y R5: validez del DPF "no comprobada hoy".
- **Por qué es incompleto:**
  - El Tribunal General desestimó el recurso Latombe contra el DPF el 03-09-2025, pero hay recurso de casación pendiente ante el TJUE (C-703/25 P). SUPUESTO por fuentes secundarias ([WilmerHale](https://www.wilmerhale.com/en/insights/blogs/wilmerhale-privacy-and-cybersecurity-law/20251201-european-court-of-justice-to-review-challenge-to-eu-us-data-privacy-framework), [FKKS](https://technologylaw.fkks.com/post/102l2zs/eu-general-court-upholds-eu-u-s-data-privacy-framework)). Queda PENDIENTE confirmarlo en curia.europa.eu.
  - Con un proveedor de EE. UU., aunque procese en la UE, persiste el riesgo de acceso extraterritorial (CLOUD Act) y de una anulación tipo "Schrems III".
  - Que Azure Document Intelligence esté dentro del **EU Data Boundary** de Microsoft es una inferencia (servicio regional desplegado en región UE). No encontré el servicio citado expresamente. PENDIENTE ([EUDB](https://learn.microsoft.com/privacy/eudb); el documento definitivo son los Product Terms).
- **Propuesta (postura para C4):** se acepta "región UE + DPA + no entrenamiento + SCC como respaldo si el DPF cae" como **suficiente para el MVP**, con dos condiciones verificables:
  - (a) El benchmark del dataset v1 incluye **obligatoriamente un proveedor con sede en la UE** (Mistral OCR o Klippa) además de Azure.
  - (b) El adaptador europeo queda implementado detrás del mismo puerto, para cambiar de proveedor por configuración en días, no en semanas.

  Si la persona responsable rechaza los proveedores estadounidenses, el europeo pasa a primario sin tocar el dominio. Decisión humana en §4.

**O-ia-ocr-3. Falta trasladar al flujo de OCR el aviso de conservar el ticket en papel.**
- **Afirmación** (§1.4 D2): sin digitalización homologada, "el autónomo no puede destruir el ticket en papel" y la interfaz debe advertirlo.
- **Hueco:** ni UX (wireframe de captura y revisión) ni Producto ("Captura en 10 segundos") lo incluyen.
- **Propuesta:** microcopy fijo en la pantalla de confirmación del gasto ("Guarda el ticket original: la foto no lo sustituye legalmente"), configurable para mostrarse solo las primeras N veces. Prueba E2E de presencia del aviso (ya está en la tabla de Legal).

### A fiscal

**O-ia-ocr-4. Los campos a extraer deben fijarse ya; afecta a proveedor, evaluación y UX.**
- **Afirmación** (`r1-fiscal.md` §4 y R3): se requieren NIF del emisor, NIF del destinatario, número, fecha, bases y cuotas por tipo, retención y total. Además, "el OCR nunca marca `deducible` para IVA si no detecta el NIF del titular y la cuota desglosada".
- **Lo que falta:** F-IRPF-09 exige pago por medios electrónicos para deducir la manutención, pero el **método de pago** no figura en la lista. Los tickets lo imprimen ("TARJETA", "VISA ****1234"). Si no se extrae, Fiscal no podrá aplicar su propia regla.
- **Propuesta:** contrato mínimo de campos `{issuerTaxId, issuerName, recipientTaxId?, documentNumber, issueDate, taxLines[{rate, base, amount, surchargeRate?, surchargeAmount?}], withholding?, total, paymentMethod?, documentKind (ticket | simplified | full | unknown)}`.
  - Regla determinista, propiedad de `Taxation`: `recipientTaxId` vacío o distinto del NIF del tenant → IVA deducible 0 % por defecto (TC-07).
  - El LLM nunca decide `documentKind = full`. Se deduce por reglas: presencia del NIF del destinatario y desglose de cuotas.

**O-ia-ocr-5. Hay que compatibilizar el criterio de redondeo con la tolerancia de validación del OCR.**
- **Afirmación** (§2.2.3–5): cuota redondeada por tipo y factura; tolerancia de ±0,01 € por tipo en facturas recibidas.
- **Riesgo:** las facturas **recibidas** las emiten terceros, y muchos programas redondean **por línea**. Con n líneas, la diferencia legítima entre Σ cuotas por línea y la cuota por tipo puede llegar a ≈0,005 × n €. Una tolerancia fija de 0,01 € enviaría a revisión facturas correctas de proveedores con muchas líneas (ruido para el usuario y peor calibración).
- **Propuesta (C2):**
  - Para **emitidas**, se mantiene la regla de Fiscal.
  - Para **recibidas**: tolerancia = max(0,01 €; 0,005 € × nº de líneas del tipo, si se conoce), que solo **avisa** y nunca corrige. Se guarda siempre el importe del documento, como ya dice Fiscal en el punto 4.
  - El valor de tolerancia lo valida Fiscal. Debe ser un parámetro de `TaxRule`, no una constante del módulo de OCR.

### A qa-fiabilidad

**O-ia-ocr-6. Un dataset sintético no sirve para decidir el proveedor de OCR.**
- **Afirmación** (`r1-qa-fiabilidad.md` §6 y §2.10): "dataset de evaluación sintético y versionado" y "tickets sintéticos (imágenes generadas) para el OCR".
- **Por qué es un error:** la dificultad real de los tickets españoles está en el papel térmico desvaído, los pliegues, las sombras, las fuentes de impresora matricial y los desgloses de IVA no estándar. Las imágenes generadas sobrestiman sistemáticamente la precisión y no detectan diferencias entre proveedores. La lección 081-03 pide evaluar "contra un benchmark establecido" representativo de la tarea.
- **Propuesta:** dos conjuntos.
  1. **Sintético**, para CI, pruebas de contrato, demo y casos adversariales de inyección. No contiene datos personales y puede ir en el repositorio público.
  2. **Real anonimizado** (200–300 documentos), fuera del repositorio. Se usa para la decisión de proveedor y la regresión nocturna. Requiere consentimiento y base jurídica (Legal).

  Solo el segundo vale para el umbral de aceptación.

**O-ia-ocr-7. Falta la puerta de calidad del OCR y su coste en CI.**
- **Hueco:** la tabla de capas (§2.1) y los gates (§2.9) no incluyen la evaluación de extracción.
- **Riesgo:** llamar al proveedor real en cada PR cuesta dinero, depende de la red y produce resultados no deterministas (pruebas inestables, R17).
- **Propuesta:**
  - **En PR:** contrato y validadores deterministas con respuestas **grabadas** del proveedor (*record/replay*, fixtures JSON versionados).
  - **Nocturno, y siempre que cambie la configuración del proveedor, el modelo, el prompt o los umbrales:** evaluación real sobre el dataset real. Bloquea el **release**, no el PR, igual que Stryker.
  - Métricas: precisión por campo, tasa de documentos completos sin error, errores con confianza alta (≤1 %) y coste/latencia P95.

**O-ia-ocr-8. Hay tres nombres para el mismo puerto y dos máquinas de estados distintas.**
- **Nombres del puerto:** QA usa `IOcrProvider`, Arquitectura `IDocumentDataExtractor` y yo `IDocumentExtractor`.
- **Estados:** QA define `PendingExtraction`; Arquitectura `Uploaded → Extracted → Reviewed`.
- **Propuesta:** adoptar `IDocumentDataExtractor` (nombre de negocio, lección 025/08) y una sola máquina de estados en `Expenses`: `Uploaded → Queued → Extracting → Extracted | ExtractionFailed → Confirmed | Discarded`. `ExtractionFailed` permite completar el gasto a mano (R12 de QA) y siempre se puede reintentar.

### A arquitectura-dotnet

**O-ia-ocr-9. La subida directa con URL prefirmada exige validación en el servidor antes de encolar.**
- **Contexto:** Frontend (§2.7) sube con PUT prefirmado y luego llama a `complete`. Arquitectura no define qué ocurre en `complete`.
- **Riesgo:** el servidor nunca ve el flujo de bytes. Si `complete` encola el OCR directamente, se envían a un tercero ficheros no validados: tipo real, tamaño, PDF con JavaScript, *polyglots*.
- **Propuesta:** el slice `CompleteUpload` hace todo lo siguiente antes de pasar a `Queued`:
  - lee la cabecera del objeto y valida los *magic bytes*, el tamaño y el número de páginas;
  - recalcula el SHA-256 en el servidor (el hash del cliente no es fiable);
  - ejecuta el escaneo antivirus (control 6 de Legal).

  Un fichero inválido pasa a `Rejected` y se borra del almacenamiento.

**O-ia-ocr-10. Ubicación del catálogo de tipos (C3).**
- **Afirmación** (§4): propone "un componente de dominio de `Taxation` expuesto vía `.Contracts` o en `SharedKernel`".
- **Postura:** debe estar en `Taxation` y exponerse por `.Contracts` (p. ej. `ITaxRulesQueries.GetValidRates(date, territory)` y `ValidateDocumentTaxLines(...)`). **Nunca en `SharedKernel`**, porque cambia por fecha y por norma y Arquitectura excluye las reglas fiscales del kernel en §2.1.
- **Consecuencias:**
  - El validador del OCR en `Expenses` consulta el contrato; no replica los tipos.
  - El archivo `FiscalRecords` *append-only* que pide Legal es otra cuestión (inmutabilidad de registros) y no debe mezclarse con el motor de reglas.

### A ux-gui

**O-ia-ocr-11. Un ticket puede llevar varios tipos de IVA; el wireframe solo contempla uno.**
- **Afirmación** (`r1-ux-gui.md` §2.5): "⚠ IVA — [ 21 % · 8,40 € ▾ ]".
- **Problema:** los tickets de supermercado y restauración mezclan 4 %, 10 % y 21 %. Con un único selector, el usuario fuerza un tipo y el IVA deducible queda mal (riesgo fiscal R1).
- **Propuesta:** componente `TaxLinesField` con N filas `{tipo, base, cuota}` y la comprobación "base + cuota = total" visible. Con un solo tipo se muestra plegado como ahora.

**O-ia-ocr-12. El aviso de duplicado por "proveedor + fecha + importe" dará muchos falsos positivos.**
- **Afirmación** (§2.6): "Detección de duplicado (mismo proveedor+fecha+importe): aviso".
- **Problema:** dos cafés o dos peajes iguales el mismo día son gastos distintos. Un aviso que se equivoca con frecuencia acostumbra al usuario a pulsar "Es otro" sin mirar.
- **Propuesta:** jerarquía de avisos:
  - **bloqueo** si el SHA-256 coincide;
  - **aviso fuerte** si coinciden NIF + número de documento (+ importe);
  - **aviso débil**, solo en la bandeja y no como modal, si coinciden hash perceptual o proveedor + fecha + importe sin número.

**O-ia-ocr-13. El zoom a la región del ticket condiciona el proveedor.**
- **Afirmación** (§2.5): "al tocar un campo ⚠ se hace zoom en la región de la imagen". El contrato pedido es `{value, confidence, boundingBox, source}`.
- **Implicación:** Azure DI devuelve polígonos y confianza por campo, que está bien documentado ([recibo v4](https://learn.microsoft.com/en-us/azure/ai-services/document-intelligence/concept-receipt)). Los LLM multimodales **no** dan coordenadas fiables ni una confianza calibrada (SUPUESTO).
- **Propuesta:** `boundingBox` y `confidence` son **opcionales** en el contrato. Si faltan, la UI degrada a "ver imagen completa" y la confianza se calcula solo con las validaciones deterministas. Hay que acordar que esta degradación es aceptable (es el criterio para que un LLM pueda ser primario).

**Acuerdo con UX (no hay conflicto):** su flujo "4 toques si todo es de alta confianza", con confirmación explícita y resaltado de lo dudoso, coincide con mi postura de R1 (siempre un toque de confirmación, nunca autoconfirmación). El modo "Varios" encaja con la cola asíncrona. Latencia esperada con Azure: unos segundos por documento (SUPUESTO, a medir en el benchmark). La pantalla "Leyendo el ticket…" con salida a la bandeja a los 3 s es el diseño correcto.

### A producto-benchmark

**O-ia-ocr-14. "Confirmar cuatro campos" contradice lo que Fiscal necesita.**
- **Afirmación** (`r1-producto-benchmark.md` §2.3): "confirmación de cuatro campos (fecha, proveedor/NIF, total, tipo de IVA)".
- **Contradicción:** Fiscal (O-ia-ocr-4) necesita también el NIF del destinatario, las bases y cuotas por tipo y la retención para estimar el 303 y decidir la deducibilidad.
- **Propuesta:** el usuario **ve** cuatro campos principales. El resto se extrae, se valida y solo aparece si hay duda (resaltado) o en "Más detalles". La carga cognitiva es la misma y el dato fiscal queda completo.

**O-ia-ocr-15. Las métricas de OCR de Producto y las mías miden cosas distintas y deben convivir.**
- **Afirmación** (§2.8): "OCR sin corrección ≥ 70 % por documento y ≥ 90 % por campo total".
- **Diferencia:**
  - Mi umbral (total ≥ 98 %) es **precisión técnica sobre el dataset etiquetado**: criterio de aceptación del proveedor.
  - El de Producto es **aceptación sin edición por usuarios reales**: métrica de experiencia, que incluye mala fotografía y correcciones por preferencia.
- **Propuesta:** se mantienen ambas con nombres distintos: `extraction_accuracy_<campo>` (QA, gate de release) y `ocr_accepted_without_edit` (Producto, observabilidad). Además, ≥ 90 % en el total como objetivo de producto es **demasiado bajo** para un dato fiscal: un 10 % de totales mal leídos que no se corrigen llegaría a la estimación de IVA.

**O-ia-ocr-16. Al presupuesto de E4 (45 h) le faltan el dataset y el benchmark.**
- **Hueco:** E4 cubre el adaptador, la cola y la UI de corrección, pero no:
  - etiquetar 200–300 documentos con doble revisión: unos 5–8 min por documento, 25–40 h (SUPUESTO);
  - el arnés de evaluación (≈10 h);
  - el segundo adaptador para el plan B de C4 (≈8 h).
- **Propuesta (C8):** sumar unas 45–60 h a E4, o reducir el dataset v1 a ~100 documentos para el corte del TFM (con un intervalo de confianza más amplio, declarado).

**O-ia-ocr-17. Demo pública con OCR real: coste y datos reales (C9).**
- **Afirmación** (§2.7.2): "OCR real con cuota baja o simulado".
- **Riesgo:** en un repositorio público con credenciales de demo publicadas, cualquiera puede subir tickets **reales con datos personales** (que acabarían en un encargado sin contrato con esa persona) y generar coste.
- **Propuesta:** en demo, `FakeDocumentDataExtractor` por defecto, con respuestas grabadas de los tickets sintéticos sembrados. El OCR real se activa solo bajo una bandera para la grabación del vídeo, con cuota diaria y un límite estricto de tamaño y frecuencia. Banner: "No subas documentos reales".

### A frontend-angular

**O-ia-ocr-18. El preprocesado en cliente es correcto, pero los parámetros deben fijarse con el benchmark y el servidor no debe darlo por hecho.**
- **Afirmación** (`r1-frontend-angular.md` §2.7): redimensionar a ~2.400 px y `canvas.toBlob('image/jpeg', 0.85)`.
- **Valoración:**
  - Es positivo para la privacidad, porque la recodificación elimina el EXIF y el GPS (cumple mi D7).
  - Azure exige texto ≥ 12 px de alto a 1024×768 ([recibo](https://learn.microsoft.com/en-us/azure/ai-services/document-intelligence/concept-receipt)), así que 2.400 px es suficiente. Una calidad de 0,85 sobre papel térmico desvaído puede perder caracteres (SUPUESTO).
- **Propuesta:**
  - La calidad y la resolución se miden en el benchmark (0,85 frente a 0,92) y se fijan con datos.
  - Los PDF no se recodifican.
  - El servidor mantiene su propia normalización para escritorio, HEIC y PDF y no supone que el cliente ya lo hizo.
  - Original frente a derivado: como el papel debe conservarse igualmente (Legal D2), basta con guardar el **derivado como evidencia de trabajo**. No hace falta guardar el original byte a byte salvo que Legal diga lo contrario.

---

## 2. Contradicciones detectadas entre informes

| # | Contradicción | Informes | Propuesta |
|---|---|---|---|
| X1 | Plazo VERI*FACTU para autónomos: Legal, Fiscal y Producto lo dan VERIFICADO (1/7/2027, RDL 15/2025); QA lo deja en [P]; en mi R1 hablé solo de "aplazado a 2027". | legal, fiscal, producto, qa, ia-ocr | Adoptar el VERIFICADO de Legal. El anuncio de octubre de 2028 no está en el BOE. |
| X2 | Ámbito territorial: Fiscal y Producto excluyen Canarias, Ceuta, Melilla y forales; Arquitectura lo deja PENDIENTE; mi R1 incluía IGIC/IPSI en el catálogo de validación. | fiscal, producto, arquitectura, ia-ocr | Solo territorio común. Ver §3. |
| X3 | Nombre del puerto OCR y estados del documento. | qa, arquitectura, ia-ocr | O-ia-ocr-8. |
| X4 | Campos que se confirman tras el OCR: 4 (Producto) frente al conjunto fiscal completo (Fiscal). | producto, fiscal, ux | O-ia-ocr-14. |
| X5 | Métrica de OCR: 70 %/90 % (Producto) frente a 98 % (IA). | producto, ia-ocr | O-ia-ocr-15. |
| X6 | Dataset sintético (QA) frente a dataset real anonimizado (IA). | qa, ia-ocr | O-ia-ocr-6. |
| X7 | Fórmula de "Disponible / Tu dinero real": UX usa saldo − IVA − IRPF; Producto usa cobrado − IVA repercutido pendiente + IVA soportado − IRPF − RETA (C5). | ux, producto | No es mi área; señalo que Producto suma el IVA soportado deducible, que **solo** debe incluirse si el gasto está confirmado (los extraídos sin confirmar no computan, D2 de mi R1). |
| X8 | Conservación: 6 años ampliables a 10 (Legal) frente a 4/6 (Fiscal) (C7). | legal, fiscal | Para mi área: imágenes y resultado confirmado, mismo plazo que el gasto. **Respuesta cruda del proveedor y trazas de IA: 90 días** (solo depuración y evaluación), sin datos en logs. |
| X9 | Original del ticket: Frontend comprime y pregunta si conservar el original; Legal dice que el papel debe conservarse sin homologación. | frontend, legal | O-ia-ocr-18: basta el derivado. |
| X10 | Mediador y cola (C6): Arquitectura usa handlers propios y outbox con `BackgroundService` y `SKIP LOCKED`; QA usa outbox + `BackgroundService`; mi R1 ofrecía Hangfire/Wolverine como alternativa. | arquitectura, qa, ia-ocr | Retiro la alternativa. Ver §3. |

---

## 3. Cambios en mi postura

1. **Catálogo de tipos solo para territorio común** (IVA 21/10/4/0 y exentas; recargo de equivalencia aceptado **solo para cuadrar la aritmética** de facturas recibidas y marcado como no deducible, según Fiscal §2.1). Si el OCR detecta IGIC o IPSI, el documento se marca "no soportado, revisar" en lugar de validarse. El catálogo vive en `Taxation` (O-ia-ocr-10).
2. **Cola de OCR:** retiro Hangfire/Wolverine. Los trabajos de extracción reutilizan **el mismo mecanismo** que el outbox de Arquitectura y QA (tabla de trabajos y `BackgroundService` con `SKIP LOCKED`). Un solo patrón que operar y probar.
3. **Nombre del puerto:** adopto `IDocumentDataExtractor` (Arquitectura).
4. **Fechas normativas:** adopto las VERIFICADAS por Legal (RDL 15/2025: 1/1/2027 para el IS y 1/7/2027 para autónomos; aplazamiento a octubre de 2028 solo anunciado).
5. **El QR gana peso con la opción (c) de C1.** Si el MVP registra facturas emitidas en otro sistema (por ejemplo, la app gratuita de la AEAT, que según Producto no exporta), el usuario subirá **PDF de sus propias facturas emitidas**. Esas facturas llevarán QR VERI*FACTU en cuanto entre la obligación. El mismo pipeline sirve para la épica 3a. Validación añadida: en una factura emitida, el `nif` del QR debe coincidir con el NIF del tenant.
6. **Nuevos campos de extracción:** `paymentMethod` y `recipientTaxId`, con la regla determinista de IVA deducible del 0 % si falta el NIF del titular (Fiscal).
7. **El QR nunca es obligatorio para aceptar un gasto:** Legal H13 verifica que una factura sin QR no impide la deducción.
8. **Minimización en dos niveles** (O-ia-ocr-1): imagen al extractor contratado; solo texto enmascarado al LLM de clasificación.
9. **Aviso de conservar el ticket en papel** como requisito de mi flujo (Legal D2).
10. Mantengo mi postura en: Azure como primario **provisional**, confirmación humana siempre, validación determinista fuera de la IA y tipos de cola en PostgreSQL.

### Mi posición en los conflictos del coordinador que me afectan

- **C1:** apoyo la opción (c). No afecta al OCR, y el pipeline de captura cubre también el registro de facturas emitidas en otro sistema (punto 5).
- **C2:** emitidas, como propone Fiscal; recibidas, tolerancia proporcional solo para avisar (O-ia-ocr-5).
- **C3:** catálogo y motor en `Taxation`, expuestos por `.Contracts`; `FiscalRecords` es un tema separado (O-ia-ocr-10).
- **C4:** basta con región UE + DPA + no entrenamiento + SCC de respaldo, **con** un plan B europeo probado en el benchmark (O-ia-ocr-2).
- **C6:** cola en PostgreSQL con el mismo mecanismo que el outbox, sin Hangfire ni Wolverine para el OCR.
- **C7:** respuestas crudas del proveedor 90 días; imagen y datos confirmados, según el plazo fiscal que se decida.
- **C8:** E4 necesita +45–60 h o un dataset reducido (O-ia-ocr-16).
- **C9:** extractor simulado por defecto en la demo (O-ia-ocr-17).

---

## 4. Decisiones que deben subir a aprobación humana

1. **C4: proveedor de extracción.** ¿Se acepta un proveedor de EE. UU. con región UE (Azure DI), con DPA, sin entrenamiento y con SCC de respaldo, o se exige un proveedor con sede en la UE? En los dos casos, el benchmark incluye ambos tipos.
2. **Dataset real de evaluación:** quién aporta los 200–300 tickets (o ~100 para el TFM), con qué consentimiento y dónde se guardan, fuera del repositorio público.
3. **Presupuesto de E4:** +45–60 h o dataset reducido.
4. **Política de la demo:** extractor simulado por defecto y OCR real solo bajo bandera y con cuota.
5. **Umbrales de aceptación del proveedor:** total ≥ 98 %, fecha ≥ 97 %, NIF ≥ 95 %, IVA por tipo ≥ 90 %, errores con confianza alta ≤ 1 %. Hay que acordarlos con QA y con el responsable.
6. **Conservación de las respuestas crudas del proveedor:** 90 días propuestos (C7).
7. **Contrato de campos y degradación sin `boundingBox`:** si se acepta, un LLM puede llegar a ser primario.
8. **EIPD antes de producción** (coincido con Legal R2). Debe incluir los subencargados de IA.
