# R3 — Agente 5: Legislación y seguridad (defensa y revisión)

Fecha: 2026-10-23. Marcas: **VERIFICADO** (fuente oficial leída hoy o en R1/R2, con URL), **SUPUESTO**, **PENDIENTE**. Las URL de R1 se repiten en la tabla final (§2.9) para que este documento sea autocontenido.

---

## 1. Respuesta a las objeciones recibidas

| ID | Autor | Veredicto | Justificación con evidencia | Cambio aplicado |
|---|---|---|---|---|
| O-arquitectura-dotnet-5 | Arquitectura | ACEPTADA (ya cedida en R2) | El registro de alta debe nacer en la misma transacción que la emisión. Separarlo exige una transacción entre módulos o consistencia eventual, y esta última es incompatible con la inalterabilidad (RRSIF art. 8.2.a). | Sin `FiscalRecords` en el MVP. En la fase 2, `BillingRecord` es un agregado de `Invoicing` con `GRANT INSERT, SELECT` y una regla ArchUnitNET de construcción exclusiva. |
| O-arquitectura-dotnet-6 | Arquitectura | ACEPTADA | Error de redacción mío. `nextval` no se revierte al abortar, así que una secuencia no garantiza ausencia de huecos (https://www.postgresql.org/docs/current/functions-sequence.html, VERIFICADO por QA). | Se retira "secuencia" de los requisitos. Contador en fila con `UPDATE … RETURNING` en la misma transacción, más `UNIQUE` (fase 2). |
| O-arquitectura-dotnet-7 | Arquitectura | ACEPTADA | Una cadena continua o global no admite la purga y además serializa todas las escrituras. La IP es un dato personal. | Cadena de auditoría segmentada por tenant y ejercicio, con ancla del segmento anterior y "lápida" al purgar. IP conservada 12 meses (SUPUESTO razonable para logs de seguridad; validar en la EIPD). |
| O-arquitectura-dotnet-8 | Arquitectura | ACEPTADA | Implementar EN 16931 completo sin emisión es YAGNI. Nombrar los campos con los términos BT-xx cuesta poco y evita retrabajo de cara al 06/10/2028 (Orden HAC/1028/2026). | Vocabulario EN 16931 en el modelo. Mapeo UBL y validación de esquema en la fase 2. Importación UBL de facturas recibidas como *Should*. |
| O-arquitectura-dotnet-9 | Arquitectura | ACEPTADA | Si se elimina el EXIF, el fichero deja de ser el original. La copia fiel tiene valor probatorio, aunque el original legal siga siendo el papel (Orden EHA/962/2007). | Se guardan dos objetos: `original/` (tal cual, cifrado, acceso restringido, nunca enviado a terceros) y `derived/` (sin EXIF, para OCR y visualización). El SHA-256 de referencia lo calcula el servidor. |
| O-fiscal-5 | Fiscal | ACEPTADA | La prescripción se cuenta desde el fin del plazo de declaración (https://sede.agenciatributaria.gob.es/Sede/iva/facturacion-registro/facturacion-iva/obligacion-conservar-facturas.html; LGT arts. 66, 67 y 70). El Código de Comercio cuenta los 6 años desde el último asiento. Mi "N+7" era margen sin base; la fórmula por documento es más precisa. | `retainUntil` por documento = máx(31/12 de N+6; fin de la regularización + 4 años; 10 años si el periodo generó bases o deducciones pendientes, art. 66 bis.2), más un `legalHold` manual (requerimientos, inspecciones, litigios). |
| O-fiscal-6 | Fiscal | ACEPTADA PARCIAL | El art. 29.2.j LGT prohíbe alteraciones "de las que no quede la debida anotación en los sistemas mismos" (VERIFICADO, LGT). Una corrección **anotada** es legal. El riesgo real es sobrescribir, no corregir. | Ver §2.3: versiones de solo inserción, con motivo, mientras el periodo esté abierto. Tras marcarlo como "presentado", solo rectificativas registradas o ajustes. |
| O-fiscal-7 | Fiscal | ACEPTADA | Una proforma copiada literalmente a otra herramienta es un riesgo. | Las proformas salen del MVP (ver O-producto-benchmark-5). |
| O-frontend-angular-9 | Frontend | ACEPTADA | Con BFF no hay *refresh token* en el navegador; el borrador IETF lo desaconseja (https://www.ietf.org/archive/id/draft-ietf-oauth-browser-based-apps-26.html, VERIFICADO por Frontend). Mi formulación era incorrecta. | Pasa a "sesión de servidor con cookie `HttpOnly; Secure; SameSite=Lax`, rotación del identificador al iniciar sesión, 30 min de inactividad y 12 h absolutas, *step-up* en acciones sensibles". |
| O-frontend-angular-10 | Frontend | ACEPTADA | La subida directa obliga a montar una cuarentena antes del escaneo y la validación, y abre `connect-src`. | Subida multipart a través de la API (máximo 15 MB). URL prefirmadas solo para descargas. |
| O-frontend-angular-11 | Frontend | ACEPTADA | El aviso modal en cada captura genera fatiga. El requisito legal es informar de forma efectiva, no repetir un modal (el aviso no está regulado; SUPUESTO). | Explicación en el primer uso y línea fija "Guarda el ticket en papel: la foto es una copia" en captura y confirmación, más términos de uso. Test E2E de presencia. |
| O-ia-ocr-1 | IA | ACEPTADA | No se puede enmascarar una imagen antes de hacer OCR. | La minimización se divide en dos pasos: (1) la extracción envía solo la imagen derivada, sin EXIF ni perfil, al encargado contratado; (2) el LLM de texto recibe campos estructurados con IBAN, tarjeta, nombres de personas y NIF del destinatario enmascarados. El test se aplica al paso 2. |
| O-ia-ocr-2 | IA | ACEPTADA PARCIAL | El DPF tiene una casación pendiente ante el TJUE (C-703/25 P, SUPUESTO por fuentes secundarias, PENDIENTE en curia.europa.eu), así que un plan B es prudente. Pero tener el adaptador europeo **implementado** en el MVP choca con O-arquitectura-dotnet-20 (un solo proveedor) y no lo exige el RGPD. | El benchmark incluye obligatoriamente un proveedor con sede en la UE. Como plan B se documenta la conmutación (puerto ya existente). Las cláusulas contractuales tipo quedan como respaldo contractual. El adaptador europeo se implementa solo si gana el benchmark o si cae el DPF. |
| O-ia-ocr-3 | IA | ACEPTADA | Hueco real en los flujos de UX y Producto. | Igual que O-frontend-angular-11. |
| O-producto-benchmark-5 | Producto | ACEPTADA | Las proformas reintroducen el riesgo de confusión y de copia (mi propio riesgo 7 de R1, O-fiscal-7, O-ux-gui-10) sin servir a ningún *job* del segmento. | Sin proformas ni presupuestos en el MVP. La opción (c) queda reducida a **solo registro**. |
| O-producto-benchmark-6 | Producto | ACEPTADA | La demo con datos sintéticos no necesita los controles de producción. Lo había anticipado en R2 §3.4. | Dos niveles: M1 (demo TFM) y M2 (puerta de producción). Ver §2.6. |
| O-producto-benchmark-7 | Producto | ACEPTADA | H12 es una fuente oficial que apoya la opción (c). La consulta reduce un riesgo residual, pero su plazo no lo controla el proyecto. | La consulta escrita se envía en paralelo y **bloquea solo M2**, no M1. |
| O-producto-benchmark-8 | Producto | ACEPTADA | Coincide con mi O-legal-10. | Hito en el primer semestre de 2028: emisión convergente (VERI*FACTU o su sucesor, más UBL o SPFE), con decisión entre desarrollo propio y opción (d). |
| O-qa-16 | QA | ACEPTADA PARCIAL | La auditoría con referencias seudónimas resuelve el conflicto. El *crypto-shredding* solo hace falta si se guardan valores personales en la auditoría, y con la seudonimización ya no se guardan. | La auditoría guarda IDs, nombres de campo y *hash* con sal de los valores, sin valores personales en claro. Sin *crypto-shredding* en el MVP. Se reconsidera si algún caso exige guardar valores. Test: tras purgar a un interesado, la cadena sigue verificando y no hay datos recuperables. |
| O-qa-17 | QA | ACEPTADA | Mejora la prueba de la opción (c). | Tests de contrato: ningún endpoint ni plantilla genera serie y número propios ni el título "Factura"; las facturas registradas confirmadas no se pueden actualizar (`REVOKE` más trigger, `42501`); los libros solo usan registros confirmados. |
| O-qa-18 | QA | ACEPTADA | Exigencia del TFM (usuario y contraseña publicados). | MFA obligatoria en M2. La cuenta demo de M1 no tiene MFA (excepción documentada en el README). Los E2E usan una semilla TOTP de prueba sembrada. |
| O-qa-19 | QA | ACEPTADA | Más frecuencia sin coste extra relevante. | Restauración automatizada mensual, simulacro manual trimestral con RTO/RPO medidos y test EICAR del antivirus. |
| O-ux-gui-9 | UX | ACEPTADA | Igual que O-frontend-angular-11. | Igual. |
| O-ux-gui-10 | UX | ACEPTADA | Sin proformas y con un flujo "Registrar factura emitida" que reutiliza PDF, QR y OCR. Además evita la entrada redundante (WCAG 3.3.7). | Flujo de 5 toques. PENDIENTE: comprobar que la app gratuita de la AEAT permite descargar el PDF de cada factura. |
| O-ux-gui-11 | UX | ACEPTADA | Igual que O-frontend-angular-9. *Passkeys* primero y `autocomplete="one-time-code"` (WCAG 3.3.8). | Reformulado. |
| O-ux-gui-12 | UX | ACEPTADA | Concreta el art. 10 del RD 238/2026. | "¿Qué día recibiste el dinero?" → campo `paymentDate` (fecha efectiva). |

---

## 2. Propuesta consolidada del área (versión final R3)

### 2.1 Marco normativo vigente a 2026-10-23

- **Sistemas informáticos de facturación (SIF).** Base: art. 29.2.j y art. 201 bis LGT, RD 1007/2023 (RRSIF, modificado por el RD 254/2025 y el RDL 15/2025) y Orden HAC/1177/2024.
  - Plazos de los usuarios: 1/1/2027 (Impuesto sobre Sociedades) y **1/7/2027 (autónomos)**. VERIFICADO.
  - Obligación del **productor** de software: exigible desde el 29/07/2025. VERIFICADO.
  - Aplazamiento a **octubre de 2028**: solo anunciado por Hacienda el 05/10/2026; **no está en el BOE**.
  - Sanciones: 150.000 € por ejercicio y por tipo de sistema al productor; 50.000 € al usuario que tenga un sistema no certificado. VERIFICADO.
- **Factura electrónica B2B.** RD 238/2026 y Orden HAC/1028/2026.
  - Autónomos: emitir y recibir desde el **06/10/2028**; comunicar estados y pago desde el **06/10/2029**. VERIFICADO.
  - Sintaxis UBL (con CII, Facturae y EDIFACT admitidas). La AEAT ofrece una solución pública gratuita (SPFE).
- **ViDA** (Directiva (UE) 2025/516): EN 16931 y reporte digital intracomunitario. Fechas concretas PENDIENTES en EUR-Lex.
- **Protección de datos.** RGPD y LOPDGDD. EIPD obligatoria en la práctica: concurren el criterio 4 (situación financiera) y el criterio 10 (nuevas tecnologías) de la lista de la AEPD. VERIFICADO.
- **Digitalización de tickets.** Solo el software homologado por la AEAT permite prescindir del papel (Orden EHA/962/2007). VERIFICADO.
- **Accesibilidad.** Las microempresas que prestan servicios están exentas (art. 3.3 de la Ley 11/2023). WCAG 2.2 AA queda como objetivo voluntario.
- **ENS:** no aplica, porque Contelva no presta servicios al sector público. SUPUESTO.

### 2.2 DECISIÓN CRÍTICA: estrategia de facturación

**Recomendación: opción (c) reducida a "solo registro".** Contelva **no expide** facturas ni genera proformas en el MVP.

- Las facturas emitidas en otro sistema entran de tres formas: subida del PDF o UBL (lectura del QR VERI*FACTU si lo trae, más OCR), importación CSV o entrada manual.
- Base: el RRSIF solo se aplica a los sistemas "que se utilicen para expedir facturas". Las aplicaciones que contabilizan facturas importadas quedan sujetas al mandato genérico del art. 29.2.j (FAQ oficial, H12). VERIFICADO.
- Riesgo residual: la FAQ no es un criterio vinculante. Se envía una **consulta escrita** (AEAT o asesor) en paralelo, que bloquea M2.

Contelva pasaría a ser SIF (**línea roja**) si:
- asigna la serie o el número que se entrega al cliente;
- genera, imprime o envía un documento que hace de factura;
- ofrece "convertir en factura".

**Alternativas descartadas:**

| Opción | Motivo del descarte |
|---|---|
| (a) VERI*FACTU desde el día 1 | Coste alto (6–10 semanas) y exposición del productor (150.000 €). Las especificaciones técnicas pueden cambiar por la convergencia anunciada. Se reserva para la fase 2. |
| (b) NO VERI*FACTU | Mayor carga que (a): firma XAdES por registro, registro de eventos y autoverificación, sin la presunción de cumplimiento del art. 16.2. |
| (d) Proveedor certificado externo | Contelva seguiría necesitando declaración responsable por sus componentes (FAQ de certificación), además de la dependencia y el subencargo. Es la alternativa para 2028 si no se desarrolla la emisión propia. |
| (c) con proformas | Las proformas reintroducen la confusión con facturas y la copia literal (O-producto-benchmark-5, O-fiscal-7, O-ux-gui-10). |

**Fase 2 (2028):** emisión convergente diseñada una sola vez:
- registro de alta y anulación con SHA-256 encadenado, con **una sola cadena por obligado tributario y SIF**, que mezcla altas y anulaciones (VERIFICADO, FAQ de Trazabilidad);
- QR, remisión VERI*FACTU con Contelva como representante, y UBL o SPFE;
- `BillingRecord` dentro de `Invoicing` con `INSERT` y `SELECT` como únicos permisos, y envíos en una tabla aparte de solo inserción.

### 2.3 Integridad de las facturas registradas (art. 29.2.j)

- Estados: `draft` (borrador de transcripción, editable) → `confirmed`.
- Una factura confirmada es **inmutable en su fila**. El rol de la aplicación no tiene `UPDATE`/`DELETE` y hay un trigger sin excepciones (QA O-qa-4).
- Mientras el trimestre esté abierto, un error de transcripción se corrige creando una **nueva versión** que referencia a la anterior, con motivo, usuario y fecha. La versión anterior se conserva y es consultable. Esto cumple la "debida anotación" del art. 29.2.j.
- Cuando el usuario marca el trimestre como "presentado", solo caben **rectificativas registradas** (externas) o **ajustes** en un periodo abierto.
- Cobros, pagos y estados viven en `Treasury`, nunca en la fila de la factura.
- Se guardan los importes del documento, sin recalcularlos. La coherencia se valida con ±0,01 € por tipo (regla de Fiscal).

### 2.4 Documentos y tickets

- Se sube el **original sin compresión** a través de la API (máximo 15 MB).
- Antes de aceptarlo: validación por *magic bytes* y antivirus (test EICAR).
- Se guardan dos objetos:
  - `original/`: cifrado, acceso restringido, nunca enviado a terceros ni servido salvo descarga explícita;
  - `derived/`: sin EXIF, para OCR y visualización.
- SHA-256 del original calculado en el servidor, que sirve de referencia para los duplicados.
- Aviso de conservar el papel: explicación en el primer uso y línea fija en captura y confirmación.
- **Sin homologación de digitalización certificada.** Exige un informe de auditoría informática independiente y un expediente ante la AEAT. Queda descartada para el MVP y se reevalúa si hay demanda.

### 2.5 Protección de datos

- **Roles.** Contelva es responsable de los datos de la cuenta y encargado (art. 28) de los datos de la actividad del autónomo. El contrato de encargo se acepta en el alta e incluye una lista pública de subencargados.
- **Base jurídica.** Ejecución del contrato para la cuenta. Para lo demás, las instrucciones del responsable, que es el autónomo.
- **EIPD** antes de M2. Cubre OCR y LLM, datos financieros, transferencias y retención.
- **Proveedores de IA:**
  - un solo extractor en producción, en región UE, con DPA, sin entrenamiento y con borrado del resultado tras la extracción;
  - base de transferencia: DPF si el proveedor está certificado, más cláusulas contractuales tipo como respaldo, con evaluación del riesgo en la EIPD;
  - el benchmark incluye un proveedor con sede en la UE, y la conmutación queda documentada;
  - la API directa de un LLM sin región UE no es aceptable como proveedor primario.
- **Minimización en dos pasos** (O-ia-ocr-1).
- **Dataset de evaluación:** tickets propios del equipo con consentimiento documentado, facturas de personas jurídicas y tickets sintéticos. Almacenamiento privado en la UE con borrado programado. Prohibido reutilizar datos de usuarios de producción sin consentimiento específico. Las respuestas crudas del proveedor y las trazas de IA se conservan 90 días (propuesta de IA, aceptada).
- **Conservación y supresión:**
  - `retainUntil` por documento (O-fiscal-5) más `legalHold`;
  - una supresión solicitada antes de `retainUntil` provoca **bloqueo** (art. 17.3.b RGPD y art. 32 LOPDGDD), no borrado;
  - al vencer, purga por segmentos;
  - los datos sin relevancia fiscal se suprimen con normalidad;
  - la baja de la cuenta implica exportación completa y estado `Blocked` del tenant.
- **Auditoría:** seudónima y encadenada por tenant y ejercicio (§1). IP conservada 12 meses.
- **Brechas:** *runbook* de 72 h y aviso al responsable sin dilación indebida.
- **Comunicaciones:**
  - sin *push* en el MVP;
  - los correos de plazos fiscales son comunicaciones del servicio;
  - los recordatorios de cobro los envía el usuario desde su propio correo;
  - las comunicaciones comerciales van desactivadas por defecto (art. 21 LSSI, SUPUESTO).
- **Cookies y analítica:** solo la cookie de sesión, que es estrictamente necesaria. RUM sin cookies ni identificadores, o banner de consentimiento (art. 22.2 LSSI, SUPUESTO).
- **Cola offline en IndexedDB:** se borra al cerrar sesión y tras subir, con caducidad de 7 días.

### 2.6 Seguridad: controles por hito

Referencias: OWASP Top 10:2025, ASVS 5.0.0, API Top 10 2023, GenAI/LLM Top 10 y lecciones 086–094 del máster.

| Control | M1 demo TFM | M2 puerta de producción |
|---|---|---|
| Aislamiento de tenant: filtro EF con nombre, asignación automática de `tenant_id` y test negativo BOLA por endpoint | ✔ | ✔ |
| **RLS en PostgreSQL** (rol de la aplicación sin `BYPASSRLS`) | — (se acepta por los datos sintéticos) | ✔ obligatoria |
| Autenticación con ASP.NET Core Identity y cookie de mismo origen; *rate limit* de login | ✔ | ✔ |
| MFA (*passkeys* primero, TOTP) y *step-up* en acciones sensibles (exportar todo, cambiar email o MFA, baja, representación AEAT en fase 2) | Opcional; cuenta demo sin MFA | ✔ obligatoria |
| Sesión: 30 min de inactividad y 12 h absolutas, aviso previo y autoguardado | ✔ | ✔ |
| TLS y HSTS; cifrado en reposo de la BD y los objetos | ✔ | ✔ |
| Secretos en *vault* o variables del entorno, escaneo de secretos en CI | ✔ | ✔ y KMS |
| Subida a través de la API, *magic bytes*, tamaño, antivirus, original y derivado | ✔ (el antivirus puede ser ClamAV local) | ✔ |
| CSP (`autoCsp`), Trusted Types, sin `bypassSecurityTrust*`, salida de OCR o LLM tratada como no confiable | ✔ | ✔ |
| Salida estructurada validada con esquema, sin herramientas en el LLM, revisión humana obligatoria, cuotas por tenant | ✔ (OCR simulado por defecto) | ✔ |
| Inmutabilidad: `REVOKE` y trigger en facturas confirmadas y en la auditoría | ✔ | ✔ |
| Auditoría seudónima encadenada | ✔ | ✔ y exportación WORM en modo *governance*, con cuenta separada y MFA |
| Copias: PITR, copias cifradas en otra región del EEE, restauración mensual automatizada y simulacro trimestral | Copia básica | ✔ |
| Supply chain: Dependabot, NuGetAudit, `npm audit`, denylist de licencias, SBOM | ✔ | ✔ |
| SAST (CodeQL) en PR y ZAP baseline nocturno | ✔ | ✔ y DAST autenticado antes de release |
| Logs sin datos personales (test canario de NIF e IBAN); Sentry con `sendDefaultPii=false` en región UE o GlitchTip autoalojado | ✔ | ✔ |
| Separación física de entornos; prohibidos los datos reales fuera de producción; purga nocturna de la demo | ✔ | ✔ |
| EIPD, contrato de encargo, política de privacidad, consulta escrita, casos fiscales firmados por un asesor colegiado | — | ✔ requisito de puerta |

Nivel objetivo en M2: **ASVS 5.0 nivel 2**. Alternativa descartada: el nivel 3, desproporcionado para el tamaño del producto. ENS e ISO 27001 se usan como referencia, sin certificarse.

### 2.7 Demo pública (M1)

- Infraestructura separada y datos sintéticos.
- Banner fijo: "Datos ficticios. Sin validez fiscal".
- Aviso de no subir datos reales y purga nocturna de todo lo subido.
- OCR simulado por defecto.
- Ningún flujo de emisión ni proformas, y ninguna conexión con la AEAT (tampoco con su entorno de pruebas).
- Credenciales de demo solo válidas en el tenant demo.

### 2.8 Roadmap normativo

| Cuándo | Qué |
|---|---|
| Revisión trimestral | Vigilancia normativa: BOE, sede AEAT y FAQ de VERI*FACTU. Es una tarea fija del backlog. |
| Tras el MVP | Importación UBL y Facturae de facturas recibidas. |
| 1S 2028 | Emisión convergente con decisión entre desarrollo propio y opción (d). |
| 06/10/2028 | Factura electrónica obligatoria para autónomos. |
| 06/10/2029 | Comunicación de estados y pago para personas físicas. |

### 2.9 Tabla final: requisito legal → fuente → módulo → prueba/evidencia

| # | Requisito | Fuente (URL) | Módulo | Prueba / evidencia | Hito |
|---|---|---|---|---|---|
| L1 | No expedir facturas (Contelva fuera del RRSIF) | RRSIF art. 1 y FAQ de ámbitos: https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/cuestiones-generales-ambitos-aplicacion.html | Invoicing (registro) | Test de contrato: ningún endpoint ni plantilla genera serie o número propios ni el título "Factura". E2E. Consulta escrita archivada. | M1 (test) / M2 (consulta) |
| L2 | Integridad y trazabilidad de los datos contables ("debida anotación") | LGT art. 29.2.j: https://www.boe.es/buscar/act.php?id=BOE-A-2003-23186 | Invoicing, Expenses, Treasury | SQL directo con el rol de la aplicación → `42501`. Versionado con motivo. Libros calculados solo con registros confirmados. | M1 |
| L3 | Corrección tras "presentado" solo por rectificativa o ajuste | LGT 29.2.j; RD 1619/2012 art. 15: https://www.boe.es/buscar/act.php?id=BOE-A-2012-14696 | Invoicing, Taxation | Test: con el periodo presentado, una edición → 409; una rectificativa sí se registra. | M1 |
| L4 | Conservación por documento con `retainUntil` y `legalHold` | LGT arts. 66, 66 bis, 67 y 70 (URL de L2); AEAT: https://sede.agenciatributaria.gob.es/Sede/iva/facturacion-registro/facturacion-iva/obligacion-conservar-facturas.html | Documentos, BuildingBlocks (purga) | Tests de la fórmula con casos límite (N+6, regularización, 10 años). La purga no toca nada con `legalHold`. | M1 (cálculo) / M2 (purga real) |
| L5 | Exportación completa legible | RRSIF art. 8.2.c como referencia de buena práctica: https://www.boe.es/buscar/act.php?id=BOE-A-2023-24840 ; RGPD art. 20 | Taxation (exportaciones), Accounts | E2E: ZIP con CSV de libros, justificantes y manifiesto con SHA-256 verificable. | M1 |
| L6 | Original de los tickets en papel; sin homologación | Orden EHA/962/2007: https://www.boe.es/buscar/act.php?id=BOE-A-2007-7866 | Expenses (UI) | E2E de presencia del aviso. Texto en los términos de uso. | M1 |
| L7 | Copia fiel del justificante | Ídem (valor probatorio, SUPUESTO) | Expenses, almacenamiento | Test: el SHA-256 del original guardado coincide con el subido; el derivado no tiene EXIF. | M1 |
| L8 | Fecha efectiva de pago | RD 238/2026 art. 10: https://www.boe.es/buscar/doc.php?id=BOE-A-2026-7295 | Treasury | Test de dominio: `paymentDate` es la fecha real de cobro; un anticipo no cuenta como pago. | M1 |
| L9 | Vocabulario EN 16931 (preparación para 2028) | RD 238/2026; Orden HAC/1028/2026: https://www.boe.es/buscar/doc.php?id=BOE-A-2026-20587 | Invoicing, Expenses | Revisión: mapa BT-xx en la configuración de EF. | M1 |
| L10 | Registro VERI*FACTU: SHA-256 en una cadena por obligado, QR y declaración responsable por versión | RRSIF arts. 8–16; FAQ de *hash*: https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/huella-hash.html ; FAQ de trazabilidad: https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/caracteristicas-requisitos-sif-trazabilidad.html ; Orden HAC/1177/2024: https://www.boe.es/buscar/act.php?id=BOE-A-2024-22138 | Invoicing (fase 2) | Vectores oficiales de *hash*. Test concurrente de la cadena. Portal de pruebas de la AEAT. Declaración responsable versionada con el *tag* de la release. | Fase 2 |
| L11 | Plazos vigentes y vigilancia normativa | RDL 15/2025: https://www.boe.es/buscar/act.php?id=BOE-A-2025-24446 ; anuncio del 05/10/2026: https://www.hacienda.gob.es/sgt/gabsehacienda/nota-informativa-verifactu.pdf | Producto/backlog | Tarea trimestral con acta. | Continuo |
| L12 | EIPD | RGPD art. 35; lista de la AEPD: https://www.aepd.es/documento/listas-dpia-es-35-4.pdf | Transversal | Documento de EIPD aprobado. | M2 |
| L13 | Contrato de encargo y lista de subencargados | RGPD art. 28: https://eur-lex.europa.eu/eli/reg/2016/679/oj | Accounts (alta) | Aceptación registrada con versión y fecha. Página de subencargados. | M2 |
| L14 | Transferencias internacionales | RGPD cap. V (URL de L13) | Expenses (OCR) | Inventario de proveedores con región, base de transferencia y evaluación de riesgo. Test de configuración: *endpoint* en la UE. | M2 |
| L15 | Minimización en IA (dos pasos) | RGPD arts. 5.1.c y 25 | Expenses (OCR/IA) | Test: el *prompt* del paso 2 no contiene IBAN, tarjeta, nombres de personas ni NIF del destinatario. El paso 1 envía la imagen sin EXIF. | M1 |
| L16 | Supresión frente a conservación | RGPD art. 17.3.b; LOPDGDD art. 32: https://www.boe.es/buscar/act.php?id=BOE-A-2018-16673 | Accounts, BuildingBlocks | Test: la supresión produce bloqueo; tras la purga, la cadena de auditoría sigue verificando y los datos no son recuperables. | M2 |
| L17 | Seguridad del tratamiento | RGPD art. 32; OWASP Top 10:2025: https://top10.owasp.org/2025 ; ASVS 5.0: https://asvs.owasp.org/ | Transversal | Controles de §2.6. Gates de CI (CodeQL, ZAP, NuGetAudit). BOLA por endpoint. RLS en M2. | M1 / M2 |
| L18 | Brechas en 72 h | RGPD arts. 33–34 | Operaciones | *Runbook* y simulacro documentado. | M2 |
| L19 | Cookies y comunicaciones comerciales | LSSI arts. 21 y 22.2 (SUPUESTO) | Frontend, Notifications | Test: sin cookies no esenciales sin consentimiento; comunicaciones comerciales desactivadas por defecto. | M1 |
| L20 | Accesibilidad (voluntaria) | Ley 11/2023 art. 3.3: https://www.boe.es/buscar/act.php?id=BOE-A-2023-11022 | Frontend | axe sin violaciones *serious* ni *critical* en CI. WCAG 2.2 AA. | M1 |
| L21 | Reglamento de IA: no alto riesgo; explicabilidad; alfabetización | Reglamento (UE) 2024/1689: https://eur-lex.europa.eu/eli/reg/2024/1689/oj (SUPUESTO) | Expenses (IA) | Cada sugerencia muestra su origen. Nota de evaluación de riesgo en la EIPD. | M2 |

---

## 3. Puntos aún en conflicto (para la Ronda 4)

| # | Conflicto | Partes | Mi postura final | Criterio para decidir en R4 |
|---|---|---|---|---|
| K1 | Corrección de facturas registradas: edición con auditoría (Arquitectura) frente a solo rectificativa (Fiscal) | arquitectura, fiscal | Intermedia (§2.3): versiones de solo inserción mientras el periodo está abierto; tras "presentado", solo rectificativa o ajuste. Una sobrescritura en la fila nunca. | Cumplimiento del art. 29.2.j (anotación), corrección financiera (cuadre con el 303 presentado) y simplicidad de uso |
| K2 | RLS en M1 o en M2 | arquitectura, legal | **Cedo a M2**, con condiciones: M1 solo con datos sintéticos, purga nocturna, aviso de no subir datos reales y tests BOLA obligatorios. Sin RLS no hay datos reales. | Riesgo residual con datos sintéticos frente a coste en E0 |
| K3 | Adaptador OCR europeo implementado en el MVP (IA) frente a un solo proveedor (Arquitectura) | ia-ocr, arquitectura | Proveedor europeo obligatorio en el benchmark; implementación solo si gana o si cae el DPF | Coste frente a probabilidad e impacto de que caiga el DPF (resolución del TJUE en C-703/25 P) |
| K4 | MFA en la cuenta demo: desactivada o semilla TOTP publicada | qa, legal | Indiferente para Legal. Prefiero desactivarla (más simple y no expone una semilla). | Facilidad de evaluación del TFM |
| K5 | Perfil fiscal del MVP (exentas, ED normal, inversión del sujeto pasivo recibida) | fiscal, producto | Sin objeción legal. Lo decide Fiscal. Condición: los perfiles no soportados se **bloquean**, nunca se calculan en silencio. | Corrección fiscal |
| K6 | Conservación de la IP (12 meses) y de las trazas de IA (90 días) | legal, ia, arquitectura | Propuesta en §2.5 | Validación en la EIPD |

---

## 4. Decisiones para aprobación humana (área legal y seguridad, priorizadas)

1. **[CRÍTICA] Opción (c) "solo registro"**: sin emisión ni proformas en el MVP. La emisión llega en la fase 2 (1S 2028).
2. **[CRÍTICA] Consulta escrita** (AEAT o asesor) sobre el alcance del RRSIF: enviar ya y que bloquee M2.
3. **Objetivo del proyecto y M2**: ¿se pasará a producción con datos reales? Si es así, presupuestar EIPD, contrato de encargo, revisión legal y fiscal externa (1.500–5.000 €, SUPUESTO de Producto) y ASVS L2.
4. **Proveedor de OCR**: aceptar un hiperescalador de EE. UU. con región UE, DPA, sin entrenamiento y con DPF más cláusulas tipo, con un proveedor europeo en el benchmark. O exigir un proveedor europeo.
5. **Política de conservación por documento** (`retainUntil` y `legalHold`), con validación del asesor sobre el art. 30 del Código de Comercio y los profesionales.
6. **RLS en M2** (cesión aceptada) en lugar de M1.
7. **Corrección de facturas registradas** según K1.
8. **Origen del dataset de evaluación del OCR** y su consentimiento.
9. **Demo**: cuenta sin MFA, sin emisión, sin AEAT y con purga nocturna.
