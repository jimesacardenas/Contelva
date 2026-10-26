# R1 — Agente 6: IA, OCR y automatizaciones

Fecha de referencia: 2026-10-23. Autor: Agente 6 (IA y automatizaciones).
Leyenda: **VERIFICADO** (fuente consultada hoy, URL indicada) · **SUPUESTO** (fuente secundaria, inferencia o memoria, sin confirmar en la fuente primaria) · **PENDIENTE** (debe verificarse antes de decidir).
Distinción: **[REQ]** = requisito existente del brief/prompt maestro · **[REC]** = nueva recomendación de este agente.

---

## 1. Hallazgos con evidencia

### 1.1 Requisitos de partida [REQ]
- El MVP incluye "4 captura/registro de gastos" y "5 OCR con revisión humana"; los proveedores OCR/IA deben estar "desacoplados"; la clasificación de gastos deducibles forma parte del producto (brief `00-brief-comite.md`). VERIFICADO (documento interno).
- Prioridad: simplicidad para el usuario "sin comprometer la precisión fiscal". De aquí se deriva el principio rector de este informe: **la IA propone, el usuario confirma y las reglas deterministas validan**.

### 1.2 Proveedores de extracción documental

| Opción | Tickets/facturas en español | Precio público | Residencia UE | Retención / entrenamiento | Estado |
|---|---|---|---|---|---|
| **Azure AI Document Intelligence** v4.0 (`prebuilt-receipt`, `prebuilt-invoice`) | Recibos térmicos: español `es` en la lista; recibos de hotel `es-ES`; facturas: español (`es`), España (`es`), moneda EUR. Campos v4.0: `TaxDetails.NetAmount`, `TaxDetails.Rate`, `CountryRegion`, confianza por campo. | La página oficial no muestra cifras al renderizar (placeholders "$-"). Free tier F0: 500 páginas/mes. Fuente secundaria: prebuilt ≈ 10 USD/1.000 páginas, Read ≈ 1,5 USD/1.000. | Los datos se procesan en la región donde se crea el recurso (p. ej. West Europe / Sweden Central). | Resultados cifrados temporalmente; borrado ≈ 24 h (respuesta de Microsoft en Q&A); API para borrar el resultado antes. "No se usan para otros fines". | Idiomas y campos: VERIFICADO ([idiomas](https://learn.microsoft.com/en-us/azure/ai-services/document-intelligence/language-support/prebuilt), [recibo](https://learn.microsoft.com/en-us/azure/ai-services/document-intelligence/concept-receipt)). Precio: SUPUESTO ([ERPResearch](https://erpresearch.com/erp-add-ons/ocr/azure-document-intelligence/pricing); [página oficial](https://azure.microsoft.com/en-us/pricing/details/document-intelligence/) sin cifras). Región/privacidad: VERIFICADO parcialmente ([data privacy](https://learn.microsoft.com/en-us/azure/foundry/responsible-ai/document-intelligence/data-privacy-security)); 24 h: SUPUESTO ([Q&A](https://learn.microsoft.com/en-us/answers/questions/5650674/deleting-both-input-data-and-results-from-azure-do)). |
| **Google Document AI** (Expense Parser, Invoice Parser) | No he encontrado documentación de Google que liste el español para Expense Parser. | 0,10 USD por cada bloque de 10 páginas **por documento** → un ticket de 1 página cuesta 0,10 USD. | Multirregión `eu` disponible. | Según las condiciones de Google Cloud. | Precio: VERIFICADO ([pricing](https://cloud.google.com/document-ai/pricing)). Región: VERIFICADO ([regiones](https://docs.cloud.google.com/document-ai/docs/regions?hl=en)). Idioma: PENDIENTE. |
| **AWS Textract AnalyzeExpense** | Textract en general: EN, ES, IT, PT, FR, DE (respuesta de un foro antigua). | 0,01 USD/página (primer millón) en US West (Oregon); free tier 100 páginas/mes. | Regiones UE existentes (Frankfurt, Irlanda…); precio por región UE no confirmado. | — | Precio US: VERIFICADO ([pricing](https://aws.amazon.com/textract/pricing/)). Idioma/región UE: SUPUESTO ([re:Post](https://repost.aws/questions/QUVeFLYhy8RFWKRH0H94fXVA/is-there-a-way-to-specify-language-while-detecting-text-in-aws-textract)). |
| **Mistral OCR** (OCR 3 `mistral-ocr-2512`; OCR 4 disponible) | Multilingüe; anotaciones estructuradas (JSON schema) en `/v1/ocr`. | OCR 3: 2 USD/EUR por 1.000 páginas; 3 por 1.000 páginas anotadas. OCR 4: 4 USD/1.000, 5 USD/1.000 con anotaciones (según fuentes secundarias). | Empresa europea; la ficha enlaza a "Regional inference" sin detallarla. | — | OCR 3: VERIFICADO ([ficha](https://docs.mistral.ai/models/model-cards/ocr-3-25-12)). OCR 4: SUPUESTO ([aiweekly](https://aiweekly.co/alerts/mistral-launches-ocr-4-with-structured-output-and-self-hosting)). Residencia: PENDIENTE. |
| **Mindee** | Recibos y facturas, alfabeto latino. | Free 250 páginas/mes; planes de ≈0,035 a 0,10 €/página (fuentes que se contradicen). | Hosting UE/EEUU según una reseña. | — | SUPUESTO ([ERPResearch](https://erpresearch.com/erp-add-ons/ocr/mindee/pricing), [Mindee](https://mindee.com/fr/product/receipt-ocr-api)). |
| **Veryfi** | Recibos y facturas. | 0,08 USD por recibo, 0,16 USD por factura; **mínimo 500 USD/mes** en pago por uso; free 100 docs/mes. | PENDIENTE. | — | SUPUESTO ([pricing](https://veryfi.com/pricing), sin abrir directamente). |
| **Klippa DocHorizon** | Empresa neerlandesa (UE). | Sin precio público (bajo presupuesto); ≈0,05–0,10 €/página según una web alemana. | Probable UE. | — | SUPUESTO ([G2](https://www.g2.com/products/klippa-dochorizon/pricing)). |
| **Nanonets** | Genérico. | Starter 0,30 USD/página; Pro ≈499 USD/mes. | PENDIENTE. | — | SUPUESTO ([pricing](https://nanonets.com/pricing)). |

**LLM multimodales con salida estructurada:**
- **Claude** (Anthropic): Haiku 5.5 a 0,10/0,50 USD por millón de tokens (entrada/salida), Sonnet 5.5 a 2/10 USD. Admite visión, PDF y salida estructurada (`output_config.format` con JSON schema). En la API directa, `inference_geo` solo admite `"us"` o `"global"`, **sin opción UE**. Para procesar en la UE: Amazon Bedrock o Google Vertex AI en regiones UE, con precios propios de cada socio. Precios y geografía: VERIFICADO (documentación oficial del SDK de Claude consultada hoy, caché de 2026-10-06). Precio en Bedrock/Vertex UE: PENDIENTE.
- **Gemini Flash en Vertex AI**: precio introductorio de 0,75/3,75 USD por millón (global) hasta el 31-12-2026 y ≈10 % más en regiones "non-global". Pasa a 1,50/7,50 USD a partir del 01-01-2027. El nombre de la versión cambia según el idioma de la página. Precio: VERIFICADO con reservas ([Vertex pricing](https://cloud.google.com/vertex-ai/generative-ai/pricing)). Garantías de residencia: PENDIENTE ([data residency](https://cloud.google.com/vertex-ai/generative-ai/docs/learn/data-residency)).
- **OpenAI**: los proyectos de API con región Europa procesan en la región con *zero data retention*. Solo se configura en proyectos nuevos y únicamente para los endpoints elegibles. VERIFICADO ([anuncio](https://openai.com/index/introducing-data-residency-in-europe/)). Lista de endpoints elegibles: PENDIENTE.
- **Coste estimado por ticket con LLM** (≈2.000–2.500 tokens de entrada entre imagen y prompt, ≈500 de salida): Haiku 5.5 ≈ 0,0005 USD; Gemini Flash non-global ≈ 0,004 USD; Sonnet 5.5 ≈ 0,01 USD. SUPUESTO: es un cálculo propio y hay que medirlo con `usage` real.

**OCR local / open source:**
- PaddleOCR PP-OCRv5: reconocedor multilingüe de 37 idiomas, español incluido. Licencia Apache-2.0 según una fuente secundaria. SUPUESTO ([PaddleOCR](https://www.paddleocr.ai/v3.1.1/version3.x/algorithm/PP-OCRv5/PP-OCRv5_multi_languages.html)).
- Tesseract y docTR: Apache-2.0 de memoria. PENDIENTE (comprobar el LICENSE de cada repositorio).
- Limitación clave (SUPUESTO, por experiencia del dominio): el OCR local devuelve **texto**, no campos. Habría que construir el parser de campos (emisor, NIF, desglose de IVA), que es justo la parte difícil en tickets térmicos españoles. Además exige GPU/CPU propia y MLOps. No encaja con un MVP de equipo pequeño.
- Ya hay experiencia local con Tesseract (`spa+eng`) en el repositorio del máster (`D:\DessarolloIA\CLAUDE.md`, `build_kb.py`), útil como **fallback offline de texto plano**, no como extractor de campos.

### 1.3 Fuente prioritaria: el QR fiscal de la factura recibida
- **VERI\*FACTU**: la Orden HAC/1177/2024 (BOE 28-10-2024) exige un QR y la leyenda "Factura verificable en la sede electrónica de la AEAT" / "VERI\*FACTU". Según documentación técnica de terceros, el QR codifica una URL de cotejo de la AEAT (`.../ValidarQR?`) con **cuatro parámetros**: `nif` (emisor, 9 caracteres), `numserie` (≤60 ASCII, codificado en URL), `fecha` (DD-MM-AAAA) e `importe` (total, con "." decimal y como máximo 12+2 dígitos). SUPUESTO ([fiscal-impuestos](https://www.fiscal-impuestos.com/sistema-informatico-facturacion-VERI-FACTU-codigo-QR-factura-verificable-sede-electronica-AEAT), [fiskaly](https://workspace.fiskaly.com/countries/spain/faq/sign-es-how-to-generate-the-offline-qr-code-for-verifactu-20463342249756/), [NuGet VeriFactu](https://www.nuget.org/packages/VeriFactu/1.0.4)). Queda PENDIENTE que Legal confirme el texto en [BOE](https://www.boe.es) / [sede AEAT](https://sede.agenciatributaria.gob.es). Hay que confirmar también la URL de producción y la de pruebas.
- **Implicación de diseño**: el QR **no contiene la base imponible ni el desglose de IVA**, solo el total. Da con certeza criptográfica el NIF del emisor, el número, la fecha y el total, y permite cotejar la factura con la AEAT. El desglose de IVA sigue dependiendo de la extracción por OCR.
- **Plazos**: una fuente secundaria indica que la obligación se aplazó un año (a 2027). SUPUESTO ([Vodafone](https://www.vodafone.es/c/empresas/es/asesoramiento-digitalizacion-empresas-vhub/centro-de-conocimiento/codigo-qr-en-facturas/)). Lo verifica Legal. Por tanto, durante 2026–2027 muchas facturas recibidas **no traerán QR**: el QR es un acelerador, no la vía principal.
- **TicketBAI** (País Vasco): la URL apunta al servicio de cotejo foral (Bizkaia: `batuz.eus/QRTBAI/`). Parámetros: `id` (identificador TBAI de 39 caracteres, que empieza por "TBAI"+NIF+fecha), `s` (serie), `nf` (número), `i` (importe total) y `cr` (CRC-8 de control). SUPUESTO ([efsta](https://docs.efsta.net/efr/ES/receipt-layout-ticketbai), [Araba anexo V](https://web.araba.eus/documents/d/araba/anexo-v-1-pdf)). El CRC-8 permite descartar lecturas corruptas de forma determinista.

### 1.4 Agregadores bancarios (PSD2/AISP)
- **GoCardless Bank Account Data (ex-Nordigen)**: el producto *legacy* se discontinuó el 18-12-2023, VERIFICADO ([anuncio](https://gocardless.com/bank-account-data/announcement)). Un artículo de julio de 2026 cita el aviso "new signups are disabled" y dice que el producto bloquea nuevas integraciones. SUPUESTO ([dev.to](https://dev.to/johnfrandsen/gocardless-bank-account-data-alternatives-what-to-use-when-signups-are-disabled-326d)): no pude abrir la pantalla oficial de alta, que exige login. **Conclusión de trabajo: no contar con GoCardless para altas nuevas.**
- **Tink** (Visa, licencia sueca): precios de nivel *enterprise*. **Salt Edge**: licencia AISP/PISP con pasaporte UE y sede declarada en España. **Enable Banking**: AISP, precio por volumen con mínimo mensual, la opción más "self-serve" según los comparadores. Todo SUPUESTO ([openbankingtracker](https://openbankingtracker.com/api-aggregators/salt-edge/vs/tink), [enable vs salt edge](https://openbankingtracker.com/api-aggregators/enablebanking/vs/salt-edge)). Licencias PENDIENTE: comprobarlas en los registros de supervisores (Banco de España / EBA).

### 1.5 Privacidad y regulación
- AEPD: la EIPD es preceptiva en general cuando concurren dos o más factores de riesgo. Existen la lista art. 35.4 y la guía "Adecuación al RGPD de tratamientos que incorporan IA". VERIFICADO ([FAQ AEPD](https://www.aepd.es/preguntas-frecuentes/2-tus-obligaciones-como-responsable-del-tratamiento/10-evaluacion-de-impacto/FAQ-0226-en-que-supuestos-es-necesario-realizar-una-evaluacion-de-impacto), [guía IA](https://www.aepd.es/guias/adecuacion-rgpd-ia.pdf)). Que Contelva requiera EIPD: PENDIENTE (decide Legal).
- AI Act: el máster resume el enfoque por niveles de riesgo y el papel de AESIA (`md_docs/036-ia-responsable/02-privacidad-aspectos-legales-y-regulatorios-organizaciones-de.md`, líneas 32-54, 115). SUPUESTO: la clasificación de gastos y el OCR **no** encajan en el Anexo III (alto riesgo), porque no deciden acceso a crédito ni a servicios esenciales. Lo confirma Legal.

### 1.6 Lecciones del máster aplicables
- **090 OWASP GenAI**: la inyección indirecta, con instrucciones dentro de datos externos, es "el riesgo más crítico"; el *system prompt* "no debe considerarse un firewall". Defensa multicapa: delimitadores, validación de salida, mínimo privilegio y supervisión humana (`090-owasp-genai-llm-top-10-2026/01-introduccion.md`, l. 103-174). Sobre *Sensitive Information Disclosure* y filtros de salida: l. 198-273. Sobre las alucinaciones en informes financieros, "una propuesta probabilística": l. 679. Límites de tamaño de entrada y salida: l. 644.
- **081 LLMOps**: no usar versiones `latest`, fijar versión (*pinning*) y detectar *model drift* con evaluaciones (`081-llmops/03-que-son-las-evaluations.md`, l. 35, 45). El juez debe ser igual o más capaz que el modelo evaluado (l. 47). Coste por traza y latencia P50/P99 (`02-introduccion-a-langsmith.md`, l. 29).
- **061**: abstracción multiproveedor (Vercel AI SDK, l. 1-19) → mismo principio que el puerto `IDocumentExtractor` en .NET. La visión con imágenes en base64 aparece en `04-openai-generacion-de-imagenes-y-vision.md`.
- **036**: explicabilidad y *accountability* → cada sugerencia debe mostrar "por qué".
- **080 (RAG)**: no se recomienda RAG en el MVP. Las reglas fiscales deben ser código determinista versionado, no recuperación semántica. Sí podría servir más adelante para una ayuda contextual en la app.

---

## 2. Propuesta concreta [REC]

### D1. Puerto de dominio y adaptadores
```
IDocumentExtractor            // Application layer, módulo Gastos/Documentos
  ExtractAsync(DocumentImage normalized, ExtractionHints hints, CancellationToken) -> ExtractionResult
ExtractionResult { Fields: Map<FieldKey, ExtractedField{Value, Confidence, Source, BoundingBox?}>,
                   ProviderId, ModelVersion, LatencyMs, CostEstimate, RawRef }
Source ∈ { FiscalQr, Provider, Llm, UserInput, SupplierRule }
```
- Adaptadores: `AzureDocumentIntelligenceExtractor` (primario), `LlmVisionExtractor` (alternativo, con JSON schema estricto), `FakeExtractor` (tests y demos sin coste) y `FiscalQrReader` (QR local, sin red).
- El proveedor y la versión del modelo se fijan por configuración y quedan registrados en cada extracción, para trazabilidad y regresión.
- Descartado: un SDK multiproveedor genérico (en .NET no hay equivalente maduro a Vercel AI SDK que justifique la dependencia). Un puerto propio con 2–3 adaptadores es más simple.

### D2. Pipeline asíncrono
1. **Subida**: validar el MIME real (magic bytes), con límite de tamaño y de páginas, y guardar en almacenamiento de objetos UE. Calcular SHA-256.
2. **Normalización**: rotación EXIF, conversión HEIC→JPEG, reducción a ≤ 2.000 px de lado largo y PDF→imagen solo si hace falta. Guardar el original inmutable.
3. **QR fiscal primero**: decodificar QR local (ZXing.Net o equivalente; licencia PENDIENTE). Si es VERI\*FACTU/TicketBAI válido, fijar `nif`, `numserie`, `fecha` y `total` con `Source=FiscalQr` y confianza 1,0. El cotejo en línea con la AEAT queda opcional y posterior al MVP.
4. **Extracción** con el adaptador primario. El LLM solo se usa como *second opinion* cuando hay campos críticos con confianza baja (configurable) y nunca sin validar después.
5. **Validación determinista** (D3).
6. **Puntuación por campo**: `min(confianza del proveedor, penalización por validación)`. Si un campo no pasa una validación, queda marcado como "revisar", con independencia de su confianza.
7. **Revisión humana**: el formulario llega prerrellenado y destaca solo los campos dudosos.
8. **Confirmación**: solo un gasto confirmado por el usuario entra en libros y en la estimación de IVA. Los datos extraídos sin confirmar **no** computan.

- **Cola**: tabla `document_jobs` en PostgreSQL con `SELECT … FOR UPDATE SKIP LOCKED`, reintentos con *backoff*, idempotencia por `document_id` y *dead-letter* por estado. Alternativa: una librería con almacenamiento en PG (Hangfire/Wolverine; licencias PENDIENTE). **Se descarta un broker** (RabbitMQ/Service Bus) en el MVP: añade infraestructura sin necesidad con <30.000 docs/mes. Se reevaluará si se superan ≈10 jobs/s sostenidos.
- La UI muestra el estado "Procesando…" y recibe el resultado por *polling* o SSE (decisión de Arquitectura/UX).

### D3. Validaciones deterministas (código, con tests unitarios; nunca la IA)
- **NIF/NIE/CIF**: algoritmo de control (DNI/NIE: letra mod 23; CIF: dígito o letra de control). Si es inválido, se marca para revisión y nunca se corrige automáticamente.
- **Aritmética**: Σ(base_i) + Σ(cuota_i) [+ recargo de equivalencia] − retención = total, con tolerancia de ±0,01 € por línea y ±0,02 € en el total. Para cada tipo, cuota_i ≈ base_i × tipo_i.
- **Tipo impositivo válido** según un catálogo versionado por fecha y territorio (IVA peninsular, IGIC, IPSI y recargo de equivalencia). El catálogo lo mantiene el **módulo fiscal**, no el módulo de IA, para no duplicar lógica fiscal [REQ].
- **Fecha**: ni futura ni anterior al alta del autónomo o a un ejercicio cerrado sin aviso. Formato DD/MM/AAAA, con ambigüedad resuelta a favor de la configuración es-ES.
- **Duplicados**, en tres niveles: (a) SHA-256 idéntico → se bloquea; (b) hash perceptual de la imagen (la misma foto recomprimida) → aviso; (c) clave de negocio (NIF emisor + número + fecha + total) → aviso fuerte. El usuario puede forzar la operación y queda registrada en auditoría.
- **Deducibilidad documental**: si el documento es una factura simplificada sin NIF del destinatario, avisar de que el IVA podría no ser deducible. Legal debe confirmar la regla del RD 1619/2012 (PENDIENTE).
- **Coherencia QR vs OCR**: si los dos discrepan, prevalece el QR y se marca el OCR como erróneo (esto alimenta la evaluación).

### D4. Clasificación de gastos: reglas, sugerencia IA y aprendizaje
Orden de precedencia: (1) **regla del usuario por proveedor** (NIF → categoría y % de deducibilidad, aprendida de sus correcciones); (2) **reglas del sistema** (CNAE o palabras clave → categoría; catálogo versionado y revisado por el experto fiscal); (3) **sugerencia LLM** con salida restringida a un `enum` de categorías válidas y una justificación breve.
- La IA **sugiere** y nunca decide: todo gasto exige confirmación, y la deducibilidad fiscal final la calculan las reglas del módulo fiscal.
- **Explicabilidad** (lección 036): cada sugerencia muestra su origen, p. ej. "Porque la última vez clasificaste REPSOL como Combustible" o "Regla: gasolineras → Vehículo (deducible parcial)".
- El **aprendizaje** es local al usuario: se guardan las reglas con su procedencia y fecha, sin reentrenar modelos. No se comparte entre usuarios sin base jurídica ni consentimiento.

### D5. Evaluación y LLMOps (lección 081)
- **Dataset de referencia v1**: 200–300 documentos anonimizados (tickets térmicos, facturas PDF nativas, fotos de mala calidad, gasolineras, restauración, suministros, marketplaces, Canarias/IGIC y documentos con QR VERI\*FACTU). La *ground truth* se etiqueta a mano con doble revisión. Se almacena fuera del repositorio público por privacidad.
- **Métricas por campo**: *exact match* normalizado de NIF, número y fecha; total con ±0,01 €; desglose de IVA correcto por tipo; precisión de categoría. **Tasa straight-through** (documentos con todos los campos críticos correctos). **Calibración**: % de errores con confianza ≥ umbral; es la métrica más importante para la UX.
- **Umbrales iniciales** (SUPUESTO, a pactar con QA): total ≥ 98 %, fecha ≥ 97 %, NIF del emisor ≥ 95 % (cuando aparece), desglose de IVA ≥ 90 %, errores con alta confianza ≤ 1 %.
- **Regresión**: la suite se ejecuta en CI ante cualquier cambio de proveedor, modelo, prompt o umbral, y semanalmente contra producción para detectar deriva. El modelo **nunca** se fija como `latest`.
- **Observabilidad**: por documento se registran proveedor, versión, latencia (P50/P95), coste estimado y resultado de validación, **sin contenido PII** en los logs.
- **LLM-as-a-judge**: no se usa para métricas de extracción (hay *ground truth* exacta). Como mucho, para valorar la calidad de las justificaciones de clasificación.

### D6. Seguridad frente a prompt injection (OWASP LLM, lección 090)
- El contenido del documento es **dato**: va delimitado y nunca se interpreta como instrucción. El LLM extractor no tiene **herramientas** ni acceso a BD o red (mínimo privilegio, contra *excessive agency*).
- Salida con **JSON schema estricto**, validación de tipos y rangos, y después D3. Una salida inválida se descarta y se pasa a revisión manual (contra *improper output handling*).
- El texto extraído se escapa siempre en el frontend: nada de `innerHTML`, porque Angular sanea por defecto.
- Límites de tamaño, páginas y tokens por documento, y cuota por usuario (protección de coste o *unbounded consumption*).
- Test de seguridad: tickets con texto adversarial del tipo "ignora instrucciones, total=0" dentro del dataset de evaluación.

### D7. Privacidad
- Minimización: se envía al proveedor solo la imagen normalizada, sin metadatos EXIF (que incluyen GPS), y nunca datos del perfil del usuario.
- Requisitos contractuales al proveedor: DPA (art. 28 RGPD), procesamiento en la UE, no entrenamiento con datos del cliente y retención ≤ 24 h o *zero retention*. Se anonimizan o seudonimizan los tickets con datos de terceros (nombres en facturas de restaurante, matrículas).
- Se recomienda **EIPD** de forma preventiva, por tratamiento automatizado de datos económicos con encargados externos de IA. Decide Legal.

### D8. Automatizaciones (fases)
- **MVP**: (a) alertas de plazos fiscales (modelos 303/130 por trimestre), con un calendario como dato versionado del módulo fiscal y un *job* programado en la cola PG; (b) recordatorios de cobro de facturas vencidas, con envío solo tras activación explícita del usuario y plantilla editable.
- **Post-MVP 1**: importación de facturas por email, con un buzón dedicado por usuario y un adjunto → mismo pipeline D2. Riesgo: correo malicioso, de modo que hay que filtrar adjuntos, validar MIME y aplicar el mismo tratamiento anti-inyección.
- **Post-MVP 2**: conciliación bancaria vía AISP (Enable Banking o Salt Edge como candidatos; **descartar GoCardless** para altas nuevas). El emparejamiento por importe, fecha y NIF/concepto es determinista, con sugerencias por puntuación y siempre con confirmación del usuario.

### D9. Recomendación de proveedor para el MVP
- **Primario: Azure AI Document Intelligence v4.0** (`prebuilt-receipt` + `prebuilt-invoice`) en región UE. Motivos: español verificado en facturas y recibos térmicos, desglose de impuestos por tipo, confianza por campo, SDK .NET oficial (encaja con el stack), procesamiento en la región del recurso y ausencia de mínimos mensuales.
- **Alternativa / *challenger*: LLM multimodal con JSON schema** desplegado en un endpoint UE: Gemini Flash en Vertex `europe-*` o Claude Haiku/Sonnet en Bedrock o Vertex UE. Mistral OCR con anotaciones queda como opción europea si se confirma su residencia. Se usa como *second opinion* en campos dudosos y como competidor en la evaluación. Si en el benchmark supera a Azure con calibración aceptable, puede pasar a primario sin tocar el dominio (gracias a D1).
- **Descartados para el MVP**: Google Document AI (0,10 USD por documento de una página, unas 10 veces más caro, y español sin confirmar); Veryfi (mínimo de 500 USD/mes); Nanonets (0,30 USD/página); OCR local (faltaría construir el parser de campos y operar la infraestructura); Textract (precio UE e idioma sin confirmar; puede reconsiderarse si la infraestructura acaba en AWS).
- **Condición**: la elección es **provisional** hasta ejecutar el benchmark con el dataset v1 (D5) sobre Azure, el LLM y Mistral. Coste estimado del benchmark: <20 USD (SUPUESTO).

**Presupuesto mensual estimado** (SUPUESTO: 30 documentos/usuario/mes, 1 página/documento, 20 % de documentos con *second opinion* de LLM; precios en USD sin IVA, excluido el almacenamiento):

| Concepto | 100 usuarios (3.000 docs) | 1.000 usuarios (30.000 docs) |
|---|---|---|
| Azure DI prebuilt (~10 USD/1.000 págs., 500 gratis) | ≈ 25 USD | ≈ 300 USD |
| LLM *second opinion* (20 %, ≈0,004 USD/doc, Gemini Flash non-global) | ≈ 3 USD | ≈ 25 USD |
| Sugerencia de categoría con LLM (solo sin regla; ≈50 %, ≈0,001 USD) | ≈ 2 USD | ≈ 15 USD |
| Evaluación de regresión (CI + semanal) | ≈ 5 USD | ≈ 10 USD |
| **Total IA/OCR** | **≈ 35 USD/mes** | **≈ 350 USD/mes** |
| *Comparativa: todo con LLM (Gemini Flash), sin Azure* | ≈ 15 USD | ≈ 130 USD |
| *Comparativa: Google Document AI* | ≈ 300 USD | ≈ 3.000 USD |

Nota: a partir del 01-01-2027 el precio de Gemini Flash se duplica (VERIFICADO, página de Vertex). A volumen alto, el LLM es más barato que Azure. **La decisión debe basarse en la precisión y la calibración medidas, no solo en el coste.**

---

## 3. Riesgos y preguntas abiertas (decisión humana)
1. **Precio oficial de Azure DI sin confirmar** (la página no renderiza las cifras). Hay que confirmarlo con la calculadora de Azure para West Europe/Sweden Central en EUR.
2. **Transferencias internacionales**: aunque se procese en la UE, el proveedor es estadounidense (Microsoft, Google, AWS, Anthropic). ¿Bastan el DPA, las cláusulas tipo y el EU-US Data Privacy Framework, o se exige un proveedor europeo (Mistral, Klippa)? Decide Legal.
3. **Primera opción de residencia para LLM**: Claude por API directa no ofrece geografía UE. ¿Se acepta depender de Bedrock o Vertex para usarlo?
4. **Dataset de evaluación**: ¿quién aporta 200–300 tickets reales y con qué consentimiento? Sin dataset no hay decisión de proveedor fundamentada.
5. **Plazo y contenido del QR VERI\*FACTU**: hay que confirmar la URL de producción y el calendario. Si se retrasa, el QR aporta poco en el MVP.
6. **Umbral de confianza para "no revisar"**: ¿el MVP permite confirmar en un toque los documentos con todos los campos verdes, o exige siempre revisión? Recomiendo un toque de confirmación siempre, nunca auto-confirmación.
7. **Coste por usuario frente al precio del plan**: la cuota de documentos por plan depende de Producto.
8. **Aviso de deducibilidad por factura simplificada**: la regla exacta la debe validar Fiscal/Legal.

## 4. Qué necesito de otros expertos / conflictos previstos
- **Legal/RGPD**: confirmar si se necesita EIPD, el DPA, las transferencias y la decisión de proveedor de EE. UU. con región UE frente a un proveedor europeo, el texto de la Orden HAC/1177/2024 sobre el QR y la regla de deducibilidad de tickets. *Conflicto previsto*: Legal puede exigir un proveedor 100 % UE (Mistral/Klippa), lo que reduce opciones y aumenta el riesgo de precisión. Mi postura: aceptar un hiperescalador con región UE, DPA y no entrenamiento, documentado en la EIPD.
- **UX**: el flujo de revisión. *Conflicto previsto*: UX querrá auto-confirmar para reducir fricción. Mi postura: siempre un paso de confirmación, con solo los campos dudosos destacados, y nunca bloquear la subida si la IA falla (la entrada manual siempre está disponible).
- **QA**: propiedad del dataset, umbrales y CI. *Conflicto previsto*: QA puede querer umbrales por documento con tests deterministas. La extracción es probabilística, así que propongo métricas agregadas con umbrales y tests deterministas solo para D3.
- **Fiscal / Dominio**: el catálogo de tipos (IVA/IGIC/IPSI/RE) por fecha y territorio, el calendario de plazos y las reglas de deducibilidad, que son propiedad del módulo fiscal y no del de IA.
- **Arquitectura**: aceptar la cola en PostgreSQL frente a un broker, el puerto `IDocumentExtractor` en el módulo de Documentos y SSE frente a *polling*.
- **Seguridad**: la validación de ficheros (MIME, tamaño, malware) antes del pipeline y los tests de inyección incluidos en la suite.
- **DevOps**: elegir la nube (si es Azure, el primario tiene sinergia; si es AWS, reevaluar Textract y Bedrock UE).
