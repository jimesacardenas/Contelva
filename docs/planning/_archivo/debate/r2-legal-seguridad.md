# R2 — Agente 5: Legislación y seguridad (crítica cruzada)

Fecha: 2026-10-23. Uso los mismos marcadores que en R1: VERIFICADO, SUPUESTO y PENDIENTE. Para no repetir URL, las fuentes de R1 se citan por su código (por ejemplo "H12 de R1" remite a `r1-legal-seguridad.md` §1.1).

Fuentes nuevas consultadas hoy en esta ronda:
- FAQ AEAT "Trazabilidad" (actualizadas a 21/10/2026): https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/caracteristicas-requisitos-sif-trazabilidad.html

---

## 1. Objeciones dirigidas

### A fiscal

**O-legal-1. Los casos de prueba de emisión no encajan con la opción (c).**
- Afirmación criticada: TC-01 a TC-05b, TC-13, TC-17, TC-20 y TC-22 de `r1-fiscal.md` §6 se formulan como "emitir factura".
- Problema: si se aprueba la opción (c), Contelva no expide facturas. Esos cálculos pasan a ser:
  1. la validación de coherencia de facturas registradas que se emitieron en otro sistema (se guardan los importes del documento, como el propio Fiscal propone en §2.2.5);
  2. el cálculo de proformas;
  3. la fase 2.
- Propuesta: duplicar la batería. TC-xx-REG valida facturas registradas con tolerancia de ±0,01 € por tipo. TC-xx-EMI se marca `phase: 2` y queda informativo. El caso TC-13 de rectificativa emitida pasa a "registrar una rectificativa externa que referencia a la original".

**O-legal-2. Redondeo (C2).** Coincido en que el RD 1619/2012 no fija ningún método (F-FAC-06, VERIFICADO por Fiscal). Postura legal:
- En el MVP con opción (c), el redondeo solo afecta a proformas y estimaciones, porque en lo registrado manda el documento. Acepto la regla "por tipo y por factura, mitades hacia arriba" (`AwayFromZero`).
- Antes de la fase 2 hay que leer el "Documento de validaciones y errores" de VERI*FACTU (enlazado en H9 de R1). Si la AEAT rechaza descuadres entre base × tipo y cuota con otra tolerancia, esa tolerancia manda. PENDIENTE.

**O-legal-3. Conservación: el plazo se cuenta mal (también en mi R1) y el Código de Comercio no aplica igual a todos.**
- `r1-fiscal.md` F-FAC-08 y TC-23 hablan de "4 años" y "6 años" sin fijar desde cuándo se cuentan.
- Mi R1 decía "6 años desde el devengo", y eso es un error. La prescripción del art. 66 LGT se cuenta desde que termina el plazo de declaración (art. 67 LGT). El art. 70.1 ata la conservación a ese plazo. El art. 66 bis.2 lleva a 10 años la comprobación de bases o deducciones pendientes (VERIFICADO, LGT, URL de H1 de R1).
- El art. 30 del Código de Comercio (6 años) obliga a los **empresarios**. Que alcance a un **profesional** no mercantil es dudoso. PENDIENTE de asesor.
- Propuesta para C7 (sección 3).

**O-legal-4. Faltan dos hitos que condicionan la estrategia.** El informe de Fiscal no recoge:
- el anuncio de Hacienda del 05/10/2026 (aplazar VERI*FACTU a octubre de 2028; P3 de R1);
- la Orden HAC/1028/2026: los autónomos deberán **emitir y recibir** factura electrónica estructurada desde el 06/10/2028 y comunicar estados y pagos desde el 06/10/2029 (F3 de R1, VERIFICADO).

Esto afecta a F-FAC-09 y al modelo de datos de cobros, que debe guardar la **fecha efectiva de pago** tal como la define el art. 10 del RD 238/2026. Fiscal también deja el plazo del productor como PENDIENTE: ya está VERIFICADO en el texto del RDL 15/2025 (P2 de R1), con 9 meses desde la orden ministerial.

### A arquitectura-dotnet

**O-legal-5. El trigger de inmutabilidad no debe tener excepciones en las tablas fiscales.**
- Afirmación: "trigger … rechaza UPDATE/DELETE sobre filas issued … salvo columnas técnicas permitidas" (`r1-arquitectura-dotnet.md` §2.8).
- Problema: cualquier columna mutable dentro de un registro de facturación es una vía de "ocultación o modificación" que el art. 8.2.a RRSIF considera alteración (VERIFICADO, H4 de R1).
- Propuesta:
  - `billing_records`, las facturas emitidas en fase 2 y `audit_log` sin excepción alguna. El rol de la aplicación solo tiene `INSERT` y `SELECT`.
  - El estado de envío a la AEAT va en una tabla aparte, `billing_record_submissions`, de solo inserción, con un intento por fila.
  - Las columnas técnicas, si se necesitan, van en otra tabla.

**O-legal-6. La auditoría con diff JSON choca con la minimización.**
- Afirmación: `audit.audit_log` con "diff JSON" (§2.8, que lo deja PENDIENTE para Legal).
- Respuesta: el art. 5.1.c RGPD exige minimización (SUPUESTO, texto conocido). Propuesta:
  - El diff completo solo para entidades fiscales (facturas registradas, gastos y su clasificación). Se conserva con el mismo plazo que el documento fiscal.
  - Para contactos personas físicas sin documentos fiscales asociados, diff con los campos **nombrados pero sin valores**, para que la supresión del contacto sea real.
  - Nada de payloads con datos personales en `outbox` o `inbox` más allá de 30 días (purga ya prevista; hay que fijar el plazo).

**O-legal-7. La RLS no puede quedar como opcional.**
- Afirmación: "si [el spike de RLS] resulta frágil … quedarse solo con filtros de EF" (§3.3).
- Problema: una fuga entre tenants es una brecha de datos personales y financieros, notificable en 72 h (art. 33 RGPD, R6 de R1) y además A01:2025, la primera categoría de OWASP (S1 de R1, VERIFICADO).
- Propuesta: RLS obligatoria en las tablas con datos personales o fiscales. Si el spike falla, el control compensatorio mínimo es un test negativo de acceso cruzado por endpoint (BOLA, máster `089-.../01-api1-...md`) más el test de arquitectura que exige el filtro. Esto sería una decisión humana documentada en un ADR, no una degradación silenciosa.

**O-legal-8. Numeración en la opción (c).**
- Problema: con (c), `InvoiceSeries` y `IssueInvoice` no deben generar números de factura. Si Contelva asigna la numeración correlativa que el usuario entrega a su cliente, está expidiendo factura y pasa a ser SIF (H12 de R1, VERIFICADO).
- Propuesta para el MVP:
  - Las facturas registradas guardan el número externo como texto, con unicidad `(tenant_id, issuer_series_number)`.
  - Las proformas usan un contador separado con prefijo `PRO-` y nunca la palabra "Factura".
  - El diseño de `InvoiceSeries` queda listo, detrás de un *feature flag* para la fase 2.

**O-legal-9. Acceso de gestorías a varios tenants.** No es solo una cuestión técnica. La gestoría es un tercero autorizado por el autónomo (que es el responsable). Hace falta:
- una autorización expresa revocable;
- auditoría de cada acceso;
- cobertura en el contrato de encargo.

Propuesta: fuera del MVP.

### A producto-benchmark

**O-legal-10. El argumento "no emitir porque la AEAT ofrece una app gratuita" tiene fecha de caducidad.**
- Afirmación: "el valor diferencial de Contelva no puede ser emitir facturas" (`r1-producto-benchmark.md` §1.2).
- Es válido para el MVP. Pero desde el 06/10/2028 todo autónomo tendrá que **recibir** facturas electrónicas estructuradas (F3 de R1).
- Propuesta: añadir al roadmap la "recepción de facturas electrónicas UBL/Facturae" con prioridad alta en 2027–2028. Reduce la dependencia del OCR para facturas B2B y convierte una obligación en ventaja.

**O-legal-11. El modo demo no debe generar "facturas", ni siquiera con marca de agua.**
- Afirmación: "Cualquier 'factura' generada lleva una marca de agua 'SIN VALIDEZ'" (§2.7.2) y pregunta (e).
- Problema:
  - Una demo pública que produce documentos con aspecto de factura es software puesto a disposición que "soporta procesos de facturación" (art. 29.2.j LGT).
  - La marca de agua se elimina con facilidad, lo que crea un riesgo de abuso y de reputación.
  - El art. 201 bis.1 sanciona la producción y la comercialización. Aunque una demo gratuita difícilmente es "comercialización" (SUPUESTO), el riesgo no compensa.
- Propuesta: en la demo, solo proformas "NO ES FACTURA". Ninguna conexión con el entorno de pruebas de la AEAT desde la demo pública, porque exigiría custodiar un certificado en infraestructura expuesta.

**O-legal-12. A los costes de cumplimiento les faltan partidas.** Los 1.500–5.000 € (§2.5) deben incluir de forma explícita:
- la **EIPD** (R2 de R1: obligatoria en la práctica);
- la redacción del contrato de encargo y de la política de privacidad;
- la **consulta escrita a la AEAT o a un asesor** sobre el alcance del RRSIF (decisión crítica 2 de R1).

**O-legal-13. Diferencia de fechas sin contradicción.** Producto dice "convalidado BOE 16/12/2025" y yo escribí "11/12/2025". Ambas cosas son correctas: la resolución de convalidación es del 11/12/2025 y se publicó en el BOE el 16/12/2025 (BOE-A-2025-25695). Corrijo la redacción de mi R1.

### A ia-ocr

**O-legal-14. El dataset con 200–300 tickets reales necesita base jurídica.**
- Afirmación: "Dataset de referencia v1: 200–300 documentos anonimizados" (`r1-ia-ocr.md` D5) y riesgo 4, "¿quién aporta los tickets?".
- Problema: los tickets contienen datos de terceros (nombres en facturas, NIF de profesionales, matrículas, últimos dígitos de tarjeta). "Anonimizados" no es realista en imágenes sin un proceso definido, y la seudonimización sigue siendo dato personal.
- Propuesta:
  1. Tickets propios del equipo con consentimiento documentado.
  2. Facturas de empresas (personas jurídicas, sin datos personales).
  3. Tickets sintéticos.
  4. Almacenamiento privado en la UE, fuera del repositorio público, con un plazo de borrado.
  5. El uso queda cubierto por la EIPD.
  6. Prohibido reutilizar en el dataset los tickets de usuarios de producción sin consentimiento separado y específico.

**O-legal-15. C4: es suficiente una región UE con DPA, sin exigir un proveedor europeo, con condiciones.** El RGPD no exige que el proveedor tenga sede en la UE. Exige un encargo conforme al art. 28 y, si hay acceso desde fuera del EEE, una base del capítulo V. Para aceptar un hiperescalador de EE. UU. con región UE:
- DPA firmado con no entrenamiento y retención mínima (para Azure DI, borrado del resultado por API tras extraerlo; los "≈24 h" de IA están marcados como SUPUESTO y deben confirmarse en el contrato);
- certificación del proveedor en el EU-US Data Privacy Framework o cláusulas contractuales tipo, más una evaluación del riesgo de la transferencia documentada en la EIPD (PENDIENTE de verificar el estado del DPF y de cada proveedor);
- minimización: imagen sin EXIF y sin datos del perfil (ya en D7).

Sobre la API directa de Claude, que según IA no tiene geografía UE: no es aceptable como proveedor primario. Solo cabría a través de Bedrock o Vertex con región UE.

**O-legal-16. Los recordatorios de cobro implican tratar datos de terceros.** D8(b) envía correos a clientes del autónomo. Contelva actuaría como encargado enviando en nombre del responsable, lo que debe figurar en el contrato de encargo. Para el MVP es más simple que el usuario envíe la plantilla desde su propio correo (`mailto:` o copiar). Coincido con la opción que plantea UX en su pregunta 5.

**O-legal-17. Reglamento de IA.** Coincido en que la clasificación de gastos y el OCR no son alto riesgo (S6 de R1, SUPUESTO). Añado:
- la obligación de alfabetización en IA del art. 4 para quien despliega IA (SUPUESTO; verificar su vigencia en EUR-Lex);
- la transparencia si en el futuro hay asistente conversacional;
- la explicación del origen de cada sugerencia (D4), que ayuda en ambos casos.

### A qa-fiabilidad

**O-legal-18. Error factual: la cadena de *hash* no es por serie.**
- Afirmación: "bloqueo del 'último registro' por obligado/serie" (`r1-qa-fiabilidad.md` §2.5).
- Corrección: según la AEAT, "un SIF tiene una **única cadena** de RF (por cada obligado tributario …) en la que se encadenan ambos tipos de RF (alta y anulación) indistintamente" (VERIFICADO, FAQ "Trazabilidad").
- Por tanto: una cadena por `IssuerTaxId` y SIF, sin separar por serie ni por tipo de registro. La propiedad PBT 7 y el test concurrente deben usar ese alcance.

**O-legal-19. Las excepciones del trigger contradicen a Arquitectura.**
- Afirmación: el trigger rechaza cambios en facturas `Issued` "salvo en las columnas de estado de cobro y envío" (§2.6).
- Problema: Arquitectura modela el cobro como proyección y no muta la factura. Ver O-legal-5: el cobro va en `Treasury` y el envío en tabla aparte.

**O-legal-20. El *journey* E2E de emisión contradice la opción (c).** "alta → emitir factura → cobrar" (§2.1) debe pasar a "alta → registrar factura emitida → cobrar → ver IVA estimado". La emisión queda como E2E de fase 2.

**O-legal-21. Hay que concretar el modo del *object lock*.** "object lock/WORM durante el plazo de conservación" (§2.6) necesita dos precisiones:
- modo *governance*, porque permite la purga legal al vencer el plazo y la supresión ordenada; el modo *compliance* puede hacer imposible cumplir el RGPD;
- la capacidad de saltarse el bloqueo, en una cuenta separada con MFA y alertas.

**O-legal-22. Sentry.** Sentry es un proveedor de EE. UU., así que se aplica lo dicho en O-legal-15. Coincido con `sendDefaultPii=false` y con el *replay* desactivado. Si no se confirma una región UE con DPA (PENDIENTE), GlitchTip autoalojado en la UE, que QA ya propone como alternativa.

**Coincidencias que refuerzo:** el test canario de NIF/IBAN en logs, la prohibición de usar datos reales fuera de producción, y que sin un asesor colegiado que firme los casos `expert-approved` no hay producción real. Añado que tampoco hay declaración responsable posible sin esas pruebas.

### A frontend-angular

**O-legal-23. Conservar el original del ticket, no solo el derivado.**
- Afirmación: "se redimensiona a ~2400 px … canvas.toBlob(...0.85)" en el cliente antes de subir (`r1-frontend-angular.md` §2.7), dejando el original como PENDIENTE para normativa.
- Respuesta: sin digitalización certificada, el original legal sigue siendo el **papel** (D1 y D2 de R1, VERIFICADO). Aun así, el valor probatorio de la copia digital mejora si se conserva el fichero tal como lo entrega el dispositivo, con su SHA-256.
- Propuesta:
  - subir el **original** (límite de unos 15 MB) y generar el derivado para OCR **en el servidor**;
  - el *hash* de duplicados se calcula sobre el original, no sobre el derivado, lo que también evita la ambigüedad con IA y QA (sección 2, contradicción 10);
  - la interfaz nunca afirma que la foto sustituye al ticket.

**O-legal-24. Cola offline en IndexedDB.** Guarda en el dispositivo imágenes con datos personales y financieros sin cifrar. Requisitos mínimos:
- borrado al cerrar sesión y tras subir con éxito;
- caducidad de 7 días;
- aviso en la política de privacidad.

Aceptable para el MVP.

**O-legal-25. Telemetría y cookies.** El *beacon* de `web-vitals` o RUM y Sentry en el navegador son analítica. La cookie de sesión del BFF está exenta de consentimiento por ser estrictamente necesaria. La analítica que use cookies o identificadores requiere consentimiento según el art. 22.2 LSSI y la guía de cookies de la AEPD (SUPUESTO; no releído hoy). Propuesta: RUM sin cookies ni identificadores persistentes, agregado y sin datos personales, o un banner de consentimiento.

**C10 (BFF, cookie HttpOnly y MFA): compatible y lo apoyo.**
- La MFA se resuelve en el flujo de login del BFF: un proveedor OIDC con TOTP o *passkeys*, o ASP.NET Identity con TOTP.
- Propongo *step-up* (volver a autenticarse) para acciones sensibles: exportar todos los datos, cambiar el email o la MFA, dar de baja la cuenta y, en fase 2, autorizar la representación ante la AEAT.
- `SameSite=Lax` para la cookie de sesión, que es compatible con el *callback* OIDC, junto con *antiforgery*.
- Sesión: inactividad de 30 minutos y máximo absoluto de 12 horas (rango de ASVS L2, SUPUESTO). Aviso previo a la expiración y autoguardado de borradores, para conciliarlo con WCAG 2.2.1 (petición de UX).

### A ux-gui

**O-legal-26. El mapa de pantallas da por hecho que se emiten facturas.**
- Afirmación: "Nueva factura (wizard corto) → Vista previa → Emitir" [MVP-3], la acción rápida "+ Factura", la tarea T3 "Emitir factura" y el mensaje "Factura F-2026-0013 emitida. [Enviar]" (`r1-ux-gui.md` §2).
- Problema: contradice la opción (c) que proponen Producto y Legal.
- Propuesta para el MVP:
  - "+ Registrar factura emitida" (manual, PDF o UBL) y "+ Presupuesto/proforma";
  - estados de la factura registrada: `registrada · pendiente · vencida · cobrada · rectificada`;
  - el diseño de "Emitir", con su diálogo de irreversibilidad, que es correcto, se guarda para la fase 2.

**O-legal-27. Accesibilidad: coincido.** UX concluye lo mismo que yo (S5 de R1): exención de las microempresas de servicios (art. 3.3 de la Ley 11/2023), además de un encaje dudoso de un SaaS B2B en el anexo. WCAG 2.2 AA queda como objetivo voluntario. Si Contelva deja de ser microempresa, hay que reevaluar el encaje en el anexo (PENDIENTE).

**O-legal-28. Notificaciones.** Los avisos P1–P3 son comunicaciones del servicio. P4 "novedades" es comunicación comercial: exige consentimiento o la excepción del art. 21.2 LSSI con opción de baja en cada envío (SUPUESTO). Propuesta: P4 desactivado por defecto.

**Coincidencia:** autenticación accesible (WCAG 3.3.8): permitir pegar contraseñas y usar gestores, TOTP con código copiable y *passkeys*. Es compatible con la MFA obligatoria.

---

## 2. Contradicciones detectadas entre informes

| # | Contradicción | Informes | Mi propuesta |
|---|---|---|---|
| 1 | Emisión en el MVP: Producto y Legal proponen (c); UX diseña "Emitir" en MVP-3; QA y Frontend tienen E2E de emisión; Fiscal escribe casos de emisión; Arquitectura tiene `IssueInvoice` como *slice* central | producto, legal / ux, qa, frontend, fiscal, arquitectura | Cerrar C1 y propagar la decisión (O-legal-1, 8, 20, 26) |
| 2 | Cobro: proyección sin mutar la factura (Arquitectura) frente a columnas mutables en la factura emitida (QA) | arquitectura / qa | Proyección y tabla aparte (O-legal-5, 19) |
| 3 | Alcance de la cadena de *hash*: por emisor (Legal, Arquitectura) frente a "obligado/serie" (QA) | qa | Una sola cadena por obligado y SIF (VERIFICADO, O-legal-18) |
| 4 | Contador de numeración: `invoice_series FOR UPDATE` (Arquitectura) frente a `invoice_number_counters UPDATE…RETURNING` (QA) | arquitectura / qa | Son equivalentes. Elegir uno en un ADR (fase 2) |
| 5 | Precisión numérica: `numeric(18,2)`/`(18,6)` (Fiscal), `(19,2)`/`(19,4)` (Arquitectura), `(18,2)`/`(9,4)` (QA) | fiscal / arquitectura / qa | Decidir en un ADR. Sin impacto legal mientras la cuota se exprese al céntimo en EUR (F-FAC-05) |
| 6 | Catálogo de tipos: IA lo quiere con IGIC e IPSI; Fiscal y Producto excluyen Canarias, Ceuta y Melilla como domicilio | ia / fiscal, producto | Excluir esos domicilios no quita que un usuario peninsular **reciba** facturas con IGIC. Fiscal debe definir cómo se trata el IGIC soportado (no deducible en el 303, SUPUESTO) |
| 7 | Tolerancia de coherencia: ±0,01 € por línea y ±0,02 € en total (IA) frente a ±0,01 € por tipo (Fiscal) | ia / fiscal | Prevalece Fiscal (único dueño de la regla fiscal, requisito del brief) |
| 8 | Fórmula de "disponible": Producto incluye RETA e IVA soportado; UX usa saldo − IVA − IRPF | producto / ux | C5, decisión humana. Desde Legal: cualquier versión con la etiqueta "estimación" y su desglose |
| 9 | Plazo de conservación: 4 o 6 años (Fiscal), 6 años ampliables a 10 (Legal R1), "lo fija normativa" (QA) | fiscal / legal / qa | Propuesta única en la sección 3 |
| 10 | Qué es el "original" del ticket: comprimido en cliente (Frontend), "original inmutable tras normalizar" en servidor (IA), SHA-256 en la subida (QA) | frontend / ia / qa | El fichero tal cual llega del dispositivo, con su *hash* (O-legal-23) |
| 11 | Facturas simplificadas: Fiscal pone el IVA deducible a 0 % si falta el NIF del destinatario; IA solo "avisa de que podría no ser deducible" | fiscal / ia | Prevalece Fiscal (0 % por defecto, editable con aviso) |

---

## 3. Cambios en mi propia postura

1. **C3. Acepto que no haya un *bounded context* `FiscalRecords` separado.** El argumento de Arquitectura convence: el registro nace de forma atómica con la emisión y separarlo introduce consistencia eventual en un punto legalmente sensible. Lo sustituyo por las condiciones de O-legal-5: tablas de solo inserción, rol de BD sin `UPDATE`/`DELETE` y tests de arquitectura. El motor de reglas y el catálogo de tipos viven **solo en `Taxation`**, versionados por fecha y con la URL de su fuente, y se exponen como función pura vía `.Contracts` (coincido con Fiscal y con Producto).
2. **C7. Corrijo el inicio del cómputo.** Nueva propuesta para validar con asesor:
   - los documentos y registros del ejercicio N se conservan, como mínimo, **hasta el 31/12 de N+7**, lo que cubre los 4 años de prescripción desde el fin del plazo de la Renta con margen, y los 6 años mercantiles;
   - los registros vinculados a bases o deducciones pendientes, o a bienes de inversión, quedan con retención extendida hasta 4 años después de su última aplicación, con un límite de 10 años (art. 66 bis.2);
   - las solicitudes de supresión durante ese periodo **bloquean** el dato y no lo borran (art. 32 LOPDGDD);
   - los datos sin relevancia fiscal (marketing, preferencias, contactos sin documentos) se suprimen con normalidad.
3. **C4.** Hago explícito lo que en R1 quedaba implícito: no exijo un proveedor europeo. Basta una región UE con las condiciones de O-legal-15.
4. **C9. La MFA obligatoria no se aplica a la cuenta demo publicada en el README.** Esa cuenta (exigencia del TFM) solo tiene acceso a su tenant sintético, se reinicia cada noche y no puede usar exportaciones masivas. Además, la demo debe:
   - avisar de no subir datos reales;
   - purgar cada noche lo subido;
   - usar un OCR simulado o con cuota mínima.
   Así se reducen mis 13 controles a un **mínimo para la demo** (controles 1, 3, 4, 6, 9, 11 y 12 de R1 §4) y un **gate de producción** con todos los controles, la EIPD y la revisión externa. Esto atiende C8.
5. **Ticket original.** Añado como requisito conservar el fichero original tal cual llega del dispositivo (O-legal-23). En R1 no lo había especificado.
6. **Opción (d).** Mantengo (c) para el MVP. Rebajo el atractivo de (d): incluso con un proveedor externo, Contelva necesita su propia declaración responsable por los componentes que afecten al cumplimiento (H6 de R1).

---

## 4. Pronunciamiento sobre los conflictos del coordinador

- **C1.** Mantengo la opción (c).
  - **¿Registrar facturas emitidas en otro sistema convierte a Contelva en SIF?** Según la FAQ oficial de la AEAT, **no**: el RRSIF se aplica a sistemas "que se utilicen para expedir facturas". Las aplicaciones que contabilizan facturas importadas solo están sujetas al art. 29.2.j genérico (H12 de R1, VERIFICADO).
  - **Pasaría a serlo si** Contelva asigna la numeración que se entrega al cliente, genera el documento que se entrega como factura o imprime o envía la factura.
  - Es una FAQ, no un criterio vinculante: se mantiene la **consulta escrita a la AEAT o a un asesor**.
  - El aplazamiento a octubre de 2028 **no está en el BOE**. Se planifica con el 1/7/2027 y la obligación del productor ya vigente.
- **C2.** Ver O-legal-2.
- **C3.** Ver la sección 3.1.
- **C4.** Ver O-legal-15.
- **C5.** No es una cuestión legal. Requisito legal: la etiqueta "estimación", la fecha del cálculo y el desglose. Si se pide el saldo manual, es un dato financiero más dentro de la EIPD. La cuota RETA es un gasto real e incluirla no tiene riesgo legal.
- **C6.** Solo la licencia: MIT o Apache (Wolverine es MIT, VERIFICADO por Arquitectura) o código propio. Evitar componentes con licencia comercial o recíproca en tiempo de ejecución (Hangfire Pro, MediatR ≥13). La licencia del generador `Mediator` sigue PENDIENTE.
- **C7.** Ver la sección 3.2.
- **C8.** Son compatibles si los controles se dividen en "mínimo demo" y "gate de producción" (sección 3.4). En la estimación de Producto, E10 (70 h) cubre el mínimo demo. El gate de producción (EIPD, revisión externa, ASVS L2 completo) es una partida aparte, previa a tener usuarios reales.
- **C9.** Ver la sección 3.4 y O-legal-11.
- **C10.** Compatible (ver el apartado C10 bajo "A frontend-angular").

---

## 5. Decisiones que deben subir a aprobación humana

1. **[CRÍTICA] Aprobar la opción (c)** (sin emisión legal en el MVP) y propagarla a UX, QA, Frontend, Fiscal y Arquitectura.
2. **[CRÍTICA] Encargar la consulta escrita** (AEAT o asesor) sobre el alcance del RRSIF para el registro de facturas externas.
3. **Objetivo del proyecto** (TFM, producto comercial o ambos), porque decide si existe el gate de producción (EIPD, contrato de encargo, revisión legal).
4. **Política de conservación** (sección 3.2), con validación del asesor sobre el art. 30 del Código de Comercio y los profesionales.
5. **Proveedor de OCR/LLM** con las condiciones de O-legal-15 (DPF o cláusulas tipo, más evaluación del riesgo de la transferencia).
6. **Origen del dataset de evaluación del OCR** (O-legal-14).
7. **RLS obligatoria** frente a control compensatorio si el spike falla (O-legal-7).
8. **Demo**: sin facturas, cuenta demo sin MFA, purga nocturna (O-legal-11 y sección 3.4).
9. **Envío de correos a terceros** desde Contelva frente a plantilla que el usuario envía desde su correo (O-legal-16).
10. **Roadmap 2027–2028**: recepción de factura electrónica (UBL) y elección entre VERI*FACTU propio y proveedor certificado cuando se publique el nuevo calendario.
