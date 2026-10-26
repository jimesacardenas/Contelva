# R1 — Agente 5: Legislación y seguridad

Fecha de referencia: 2026-10-23. Ámbito: VERI*FACTU / RRSIF, factura electrónica B2B, ViDA, RGPD/LOPDGDD, digitalización certificada, accesibilidad, controles de seguridad del MVP.

Convención: **VERIFICADO** = leído hoy en la fuente oficial citada; **SUPUESTO** = conocimiento previo o fuente secundaria no contrastada hoy en fuente oficial; **PENDIENTE** = requiere confirmación (normativa no publicada, consulta vinculante o asesoría).

Aviso: este informe no es asesoramiento jurídico. Ninguna afirmación de este documento equivale a declarar que Contelva "cumple". El cumplimiento solo podrá afirmarse con pruebas ejecutadas y, para emitir facturas, con una declaración responsable firmada.

---

## 1. Hallazgos con evidencia

### 1.1 Base legal de los sistemas informáticos de facturación (SIF)

| # | Hallazgo | Estado | Fuente |
|---|---|---|---|
| H1 | El art. 29.2.j LGT obliga a **productores, comercializadores y usuarios** a que los sistemas que den soporte a procesos contables, de facturación o de gestión garanticen integridad, conservación, accesibilidad, legibilidad, trazabilidad e inalterabilidad. Lo introdujo la Ley 11/2021 (antifraude). | VERIFICADO | https://www.boe.es/buscar/act.php?id=BOE-A-2003-23186 |
| H2 | Art. 201 bis LGT: producir o comercializar un SIF que no cumpla, o que permita alterar registros, se sanciona con **150.000 € fijos por ejercicio con ventas y por cada tipo de sistema**. Comercializarlo sin certificar: 1.000 € por sistema. Para el **usuario** que tenga un sistema no certificado o alterado: 50.000 € por ejercicio. | VERIFICADO | misma URL (art. 201 bis) |
| H3 | RD 1007/2023 (RRSIF). Ámbito subjetivo: contribuyentes del IS, contribuyentes del IRPF con actividad económica (**autónomos**), IRNR con establecimiento permanente y entidades en atribución de rentas (art. 3.1). Se aplica también a **productores y comercializadores** (art. 3.2). Quedan **excluidos** quienes llevan libros por el SII (art. 3.3). | VERIFICADO | https://www.boe.es/buscar/act.php?id=BOE-A-2023-24840 |
| H4 | Requisitos (art. 8): los seis principios; una corrección o anulación siempre se hace con un **registro adicional posterior** (nunca se modifica el original); los registros van **encadenados** y fechados; debe existir un procedimiento de **exportación** a almacenamiento externo legible; debe existir un **registro de eventos**; el acceso a la información tributaria debe estar disociado de la información confidencial no patrimonial. | VERIFICADO | RRSIF arts. 8–11 |
| H5 | Art. 12: huella o *hash* y **firma electrónica** de los registros de alta y de anulación. Art. 16.3: los sistemas VERI*FACTU **no tienen que firmar**; les basta el *hash*. Art. 16.2: se presume que **cumplen por diseño** el art. 8. Art. 16.5: quien empieza a remitir a VERI*FACTU tiene que seguir haciéndolo al menos hasta el **fin del año natural**. | VERIFICADO | RRSIF arts. 12 y 16 |
| H6 | Art. 13: el productor certifica cada SIF mediante una **declaración responsable**, visible en el propio sistema **en cada versión**. La FAQ de la AEAT confirma que cualquier versión, por pequeña que sea, necesita su propia declaración. Si el sistema tiene varios componentes de empresas distintas, hay **una declaración por cada componente** que afecte al cumplimiento. | VERIFICADO | RRSIF art. 13; FAQ AEAT "Certificación…declaración responsable" (actualizadas a 21/10/2026): https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/certificacion-sistemas-informaticos-declaracion-responsable.html |
| H7 | Algoritmo de huella: **SHA-256 para todos los tipos de registro**, "por el momento". Un SIF NO VERI*FACTU debe comprobar el encadenamiento del registro anterior cada vez que genera uno nuevo y ofrecer la verificación de huellas. Un SIF VERI*FACTU no está obligado a hacerlo ni a generar registros de evento. | VERIFICADO | FAQ "Huella o hash": https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/huella-hash.html |
| H8 | Orden HAC/1177/2024 (especificaciones técnicas): registros en XML UTF-8, firma según ETSI EN 319 132 (XAdES), QR de entre 30x30 y 40x40 mm, leyenda "VERI*FACTU" o "Factura verificable en la sede electrónica de la AEAT". Publicada en el BOE de 28/10/2024, con corrección de errores BOE-A-2024-23180. | VERIFICADO (publicación y título); detalle técnico **SUPUESTO** (resumen de búsqueda, sin leer el articulado) | https://www.boe.es/buscar/act.php?id=BOE-A-2024-22138 |
| H9 | Información técnica de la AEAT: portal de pruebas externas, WSDL, esquemas, documento de validaciones, algoritmo de *hash*, especificación de firma, QR y servicio de cotejo, **ejemplos de declaración responsable** y FAQ para desarrolladores (04/12/2025). | VERIFICADO | https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/informacion-tecnica.html |
| H10 | Un SIF puede remitir los registros en nombre de terceros mediante representación. Existen documentos normalizados aprobados por Resolución de la AEAT de 18/12/2024. | VERIFICADO (existencia de la resolución) | https://www.boe.es/buscar/doc.php?id=BOE-A-2024-27600 |
| H11 | Pueden existir **borradores o proformas** antes de expedir. Cuando la factura se emite (QR incorporado y registro de alta generado), sus datos ya **no pueden alterarse**. | VERIFICADO | FAQ "Conceptos y definiciones": https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/cuestiones-generales-conceptos-definiciones.html |
| H12 | **Clave para el alcance de Contelva.** El RRSIF solo se aplica a los sistemas **que se usan para expedir facturas**. Una hoja de cálculo que solo expide e imprime facturas no es SIF; **sí lo es** si además procesa esa información para generar libros registro de IVA o IRPF, contabilidad o cualquier otro resultado tributario. Las aplicaciones que **contabilizan facturas importadas** de otro sistema quedan sujetas al mandato genérico del art. 29.2.j (los seis principios), pero **no al RRSIF**. | VERIFICADO | FAQ "Ámbitos de aplicación": https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/cuestiones-generales-ambitos-aplicacion.html |
| H13 | Una factura sin QR no impide deducir el IVA soportado si se cumplen los requisitos sustantivos. | VERIFICADO | misma FAQ |

### 1.2 Plazos vigentes a 2026-10-23 (punto crítico)

| # | Hallazgo | Estado | Fuente |
|---|---|---|---|
| P1 | El RDL 15/2025 (BOE 03/12/2025, en vigor desde el 04/12/2025 y convalidado el 11/12/2025) modificó la DF 4.ª del RRSIF. Contribuyentes del IS: **antes del 1/1/2027**. Resto de obligados, incluidos los **autónomos**: **antes del 1/7/2027**. | VERIFICADO | https://www.boe.es/buscar/act.php?id=BOE-A-2025-24446 ; nota de la AEAT (página actualizada el 13/10/2026): https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/nota-informativa-ampliacion-plazo-adaptacion-facturacion.html |
| P2 | **Productores y comercializadores**: deben ofrecer productos adaptados en un máximo de 9 meses desde la entrada en vigor de la Orden HAC/1177/2024, es decir, desde el **29/07/2025**. **Esa obligación ya es exigible.** Cualquier SIF que Contelva comercialice hoy debe cumplir desde su primera versión. | VERIFICADO (texto del RDL 15/2025); la fecha 29/07/2025 se obtiene por cálculo (BOE 28/10/2024 + entrada en vigor + 9 meses) y es **SUPUESTO** coherente con fuentes secundarias | ídem |
| P3 | **Novedad del 05/10/2026.** Comunicación del Ministerio de Hacienda: está **previsto aplazar** las obligaciones pendientes del RD 1007/2023 **hasta octubre de 2028**, para que coincidan con la factura electrónica obligatoria de las empresas con facturación ≤ 8 M€. Después se abordará una "convergencia de ámbitos y **ciertos aspectos técnicos**" con la factura electrónica y con ViDA. Se mantendrán "en términos sustancialmente equivalentes" los seis principios. | VERIFICADO (es un anuncio) | https://www.hacienda.gob.es/sgt/gabsehacienda/nota-informativa-verifactu.pdf (enlazado desde https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu.html) |
| P4 | A 23/10/2026 **no hay norma en el BOE** que formalice el aplazamiento a 2028. Las fechas **jurídicamente vigentes siguen siendo el 1/1/2027 y el 1/7/2027**. La propia nota de la AEAT, actualizada el 13/10/2026, sigue mostrando 2027. | VERIFICADO (no consta en la sede; búsqueda sin resultados en el BOE) / **PENDIENTE** de seguimiento semanal | ídem |

### 1.3 Factura electrónica B2B (Ley 18/2022 "Crea y Crece")

| # | Hallazgo | Estado | Fuente |
|---|---|---|---|
| F1 | **RD 238/2026, de 25 de marzo** (BOE 31/03/2026): reglamento del art. 2 bis de la Ley 56/2007. Sintaxis admitidas: **UBL, CII, Facturae, EDIFACT**; Peppol BIS válido entre plataformas privadas; **UBL** es la sintaxis de la **Solución Pública de Facturación Electrónica (SPFE)** de la AEAT. Las plataformas privadas deben remitir una **copia fiel en UBL** a la SPFE. | VERIFICADO | https://www.boe.es/buscar/doc.php?id=BOE-A-2026-7295 |
| F2 | Estados de la factura (art. 10): aceptación o rechazo comercial y **pago efectivo completo**, que deben comunicarse en un máximo de **4 días hábiles**. Art. 12: es obligatorio comunicar a la SPFE el pago completo o el rechazo. Si no hay rechazo, la factura se presume aceptada. | VERIFICADO | ídem |
| F3 | **Orden HAC/1028/2026, de 2 de octubre** (BOE 05/10/2026, en vigor desde el 06/10/2026), que regula la SPFE e inicia el cómputo de plazos. **06/10/2027**: obligación para empresas con volumen > 8 M€. **06/10/2028**: obligación de emitir y recibir para **el resto, incluidos los autónomos**. **06/10/2029**: obligación de comunicar estados y pagos para las personas físicas. Acceso con certificado electrónico; Cl@ve solo para el formulario. Se admite la actuación mediante representación. El campo del QR VERI*FACTU forma parte del modelo semántico. | VERIFICADO | https://www.boe.es/buscar/doc.php?id=BOE-A-2026-20587 ; https://sede.agenciatributaria.gob.es/Sede/todas-noticias/2026/octubre/7/solucion-publica-facturacion-electronica.html |
| F4 | La AEAT ofrecerá una aplicación o formulario **gratuito** para emitir facturas electrónicas y comunicar estados (art. 11 del RD 238/2026). También existe una aplicación gratuita de facturación VERI*FACTU. | VERIFICADO | RD 238/2026; página de VERI*FACTU de la AEAT |
| F5 | Directiva (UE) 2025/516 (ViDA), de 11/03/2025, publicada en el DOUE el 25/03/2025: factura electrónica estructurada conforme a **EN 16931** y reporte digital casi inmediato para operaciones intracomunitarias. La fecha clave citada es el **1/7/2030**. España tramita su transposición por fases. | Publicación **VERIFICADO** por fuentes concordantes; fechas concretas **PENDIENTE** de lectura en EUR-Lex (CELEX 32025L0516), cuya página no se pudo cargar hoy | https://eur-lex.europa.eu/eli/dir/2025/516/oj |
| F6 | Facturae/FACe: solo para facturar a las **Administraciones Públicas** (Ley 25/2013). Queda fuera del MVP. | SUPUESTO (lo menciona la FAQ de la AEAT) | FAQ AEAT "Conceptos" |

### 1.4 Digitalización certificada de tickets

| # | Hallazgo | Estado | Fuente |
|---|---|---|---|
| D1 | Orden EHA/962/2007: solo la **digitalización certificada** con **software homologado por la AEAT** permite "prescindir de los originales en papel". La homologación la solicita el desarrollador y requiere normas técnicas, protocolos de seguridad y un **informe de una entidad de auditoría informática independiente**. El procedimiento está regulado por la Resolución de la AEAT de 24/10/2007. | VERIFICADO | https://www.boe.es/buscar/act.php?id=BOE-A-2007-7866 ; https://www.boe.es/buscar/doc.php?id=BOE-A-2007-18911 |
| D2 | **Conclusión.** Si la captura de Contelva **no** está homologada, el autónomo **no puede destruir el ticket en papel**. La foto con OCR es una copia de trabajo, no un sustituto legal. Homologar exige una auditoría externa y un expediente ante la AEAT, algo incompatible con el plazo y el presupuesto del MVP. **Contelva no debe homologarse en el MVP** y la interfaz debe advertir que se conserve el original. | Conclusión propia sobre VERIFICADO | — |
| D3 | La AEAT mantiene una FAQ y una lista de software homologado. No se ha podido leer hoy la FAQ concreta sobre captura con el móvil. | PENDIENTE | https://sede.agenciatributaria.gob.es/Sede/todas-gestiones/beneficios-fiscales-autorizaciones/facturacion-libros-registro/homologacion-software-digitalizacion-certificado-facturas_/preguntas-frecuentes.html |

### 1.5 Protección de datos

| # | Hallazgo | Estado | Fuente |
|---|---|---|---|
| R1 | El RRSIF exige expresamente cumplir el RGPD y la LOPDGDD (art. 7.a) y permite usar un mismo sistema para varios obligados si sus registros están **diferenciados** (multi-tenant). | VERIFICADO | RRSIF art. 7 |
| R2 | Lista de la AEPD del art. 35.4: hace falta una EIPD "en la mayoría de los casos" en que se cumplen **dos o más** criterios. En Contelva concurren el criterio 4 (datos que permiten conocer la **situación financiera**), el criterio 10 (**nuevas tecnologías**: OCR y LLM) y probablemente el 8 (combinación de fuentes, como la integración bancaria futura). Por tanto, **la EIPD es obligatoria en la práctica**. | VERIFICADO (lista) / conclusión propia | https://www.aepd.es/documento/listas-dpia-es-35-4.pdf |
| R3 | Roles. Contelva es **responsable** de los datos de la cuenta del autónomo (alta, facturación del servicio, soporte y seguridad). Es **encargado** (art. 28 RGPD) de los datos que el autónomo introduce para su actividad: clientes y proveedores que son personas físicas, facturas, tickets y movimientos. Hace falta un **contrato de encargo** con las cláusulas del art. 28.3 y un **listado de subencargados** (hosting, OCR, LLM, correo). | SUPUESTO (calificación jurídica estándar; validar con DPO) | RGPD art. 28: https://eur-lex.europa.eu/eli/reg/2016/679/oj |
| R4 | Conservación frente a supresión. La prescripción es de 4 años (art. 66 LGT). Las obligaciones formales de conservación duran mientras no prescriba el derecho a liquidar (art. 70.1). Comprobar bases o deducciones pendientes de compensar prescribe a los **10 años** (art. 66 bis.2). El art. 17.3.b RGPD exceptúa la supresión cuando hay una obligación legal. El art. 32 LOPDGDD exige **bloquear** los datos en lugar de borrarlos. | VERIFICADO (LGT) / SUPUESTO (RGPD 17.3.b y art. 32 LOPDGDD, no releídos hoy) | LGT (URL de H1); LOPDGDD: https://www.boe.es/buscar/act.php?id=BOE-A-2018-16673 |
| R5 | Transferencias internacionales: un proveedor de OCR o LLM fuera del EEE exige una base del capítulo V del RGPD (decisión de adecuación, como el EU-US Data Privacy Framework si el proveedor está certificado, o cláusulas contractuales tipo con evaluación de impacto de la transferencia). La validez actual del DPF no se ha comprobado hoy. | PENDIENTE | https://eur-lex.europa.eu/eli/reg/2016/679/oj |
| R6 | Brechas de seguridad: notificación a la AEPD en un máximo de **72 h** (art. 33). Como encargado, Contelva debe avisar al autónomo "sin dilación indebida". | SUPUESTO (texto conocido, no releído hoy) | RGPD arts. 33–34 |

### 1.6 Seguridad y accesibilidad

| # | Hallazgo | Estado | Fuente |
|---|---|---|---|
| S1 | OWASP Top 10:2025: A01 Broken Access Control, A02 Security Misconfiguration, A03 Software Supply Chain Failures, A04 Cryptographic Failures, A05 Injection, A06 Insecure Design, A07 Authentication Failures, A08 Software or Data Integrity Failures, A09 Security Logging and Alerting Failures, A10 Mishandling of Exceptional Conditions. | VERIFICADO | https://top10.owasp.org/2025 ; máster `D:\DessarolloIA\md_docs\088-owasp-top-10-web-security-2025\01-broken-acces-control.md` |
| S2 | OWASP ASVS **5.0.0** (30/05/2025) es la versión estable. | VERIFICADO | https://asvs.owasp.org/ |
| S3 | OWASP API Security Top 10 2023 (API1 BOLA) y GenAI/LLM Top 10. | VERIFICADO (lecciones del máster) | `089-owasp-top-10-api-security-2023/01-api1-broken-object-level-authorization-bola.md`; `090-owasp-genai-llm-top-10-2026/01-introduccion.md`; `092-practicas-de-codificacion-segura/*`; `091-metodologias-de-desarrollo-seguro/*` |
| S4 | El ENS (RD 311/2022) se aplica al sector público y a sus proveedores. Contelva no presta servicios a ninguna Administración, así que **no le aplica**. Se toma como referencia, junto con la ISO/IEC 27001, sin certificarse. | SUPUESTO | https://www.boe.es/buscar/act.php?id=BOE-A-2022-7191 |
| S5 | Ley 11/2023 (accesibilidad de productos y servicios, transposición de la Directiva 2019/882): las **microempresas que prestan servicios están exentas** (art. 3.3). Además, el comercio electrónico B2C es el servicio afectado típico, y un SaaS de gestión B2B para autónomos no encaja claramente en los servicios del anexo. **No aplica como obligación**, pero se recomienda WCAG 2.2 AA como objetivo de calidad. La aplicabilidad exacta al SaaS sigue PENDIENTE. | VERIFICADO (exención, vía resumen de búsqueda en boe.es) / PENDIENTE (encaje exacto) | https://www.boe.es/buscar/act.php?id=BOE-A-2023-11022 |
| S6 | Reglamento de IA (UE) 2024/1689: OCR y clasificación de gastos con revisión humana **no** son alto riesgo. Si hay chat con LLM, se aplican las obligaciones de transparencia. | SUPUESTO | https://eur-lex.europa.eu/eli/reg/2024/1689/oj |

---

## 2. Propuesta para el área

### 2.1 DECISIÓN CRÍTICA: estrategia de facturación del MVP (requiere aprobación humana)

| Opción | Qué implica | Coste y plazo estimado | Riesgo legal | Encaje con la normativa futura |
|---|---|---|---|---|
| **(a) VERI*FACTU desde el día 1** | Registros de alta y anulación en XML, *hash* SHA-256 encadenado por NIF emisor, QR y leyenda, cliente SOAP para los servicios web de la AEAT con certificado (propio en representación o del usuario), gestión de errores, reintentos y subsanaciones, control de flujo, portal de pruebas, declaración responsable por versión, remisión obligatoria hasta fin de año. | Alto: 6–10 semanas solo para este módulo, más un certificado cualificado y apoderamientos. | **Alto** mientras no esté probado: Contelva pasa a ser productor (150.000 €/año por tipo de sistema). Si la integración funciona, el riesgo de manipulación es menor (presunción de cumplimiento, art. 16.2). | Las especificaciones técnicas **pueden cambiar** por la convergencia anunciada el 05/10/2026 (P3). Riesgo de retrabajo. |
| **(b) NO VERI*FACTU** | Todo lo anterior salvo la remisión, más **firma XAdES de cada registro**, registro de eventos, verificación de la cadena en cada alta, exportación y acceso para inspección. | Más alto que (a): custodia de claves de firma, registro de eventos y autoverificación. | **El más alto**: sin presunción de cumplimiento y con toda la carga probatoria sobre Contelva. | Igual que (a). |
| **(c) MVP sin emisión legal de facturas** | Contelva **no expide** facturas. Permite: 1) registrar facturas emitidas en otro SIF (manual, importando PDF o UBL, u OCR); 2) generar **proformas o presupuestos** marcados de forma visible como "NO ES FACTURA", sin numeración de serie de facturas y sin QR. Libros, IVA estimado y tesorería se calculan con lo registrado. | Bajo. | **Bajo** respecto al RRSIF (H12: no expide, así que no es SIF). Sigue sujeto al art. 29.2.j genérico (seis principios) por ser software de gestión contable, lo que exige registros inmutables y auditoría igualmente. | Total. La evolución a (a) o (d) queda abierta sin retrabajo si el modelo de datos ya está preparado. |
| **(d) Proveedor externo certificado vía API** | Contelva compone la factura y un proveedor ya certificado genera el registro, el *hash*, el QR y la remisión. | Medio: integración de 2–4 semanas, cuota por factura y dependencia del proveedor. | **Medio**: según la FAQ (H6), hace falta **una declaración por componente que afecte al cumplimiento**, así que Contelva seguiría necesitando la suya para su parte (inmutabilidad de lo enviado, numeración, no edición posterior). Riesgo de proveedor (continuidad, RGPD, subencargo). | Buena: el proveedor absorbe los cambios técnicos de la convergencia. |

**Recomendación: (c) para el MVP, con la arquitectura preparada para (a) y con (d) como alternativa de contingencia.** Justificación:

1. **Plazo y prudencia legal.** Los autónomos no están obligados a usar un SIF adaptado hasta el 1/7/2027, y probablemente hasta octubre de 2028 (P1, P3). En cambio, **la obligación del productor ya está en vigor** (P2). Lanzar una emisión a medio probar expone a Contelva a la sanción de 150.000 €. Con (c) se aporta valor (gastos, OCR, IVA, tesorería) sin esa exposición.
2. **Inestabilidad técnica anunciada.** Hacienda ha anunciado cambios técnicos para converger con la factura electrónica (P3). Implementar hoy el XML de Orden HAC/1177/2024 tiene un riesgo real de retrabajo.
3. **Factura electrónica 2028.** Desde el 06/10/2028 el autónomo tendrá que **emitir y recibir** factura electrónica estructurada (F3). El módulo de emisión debe diseñarse una sola vez, para VERI*FACTU (o su sucesor convergente) y para UBL/SPFE a la vez.
4. **Entre (a) y (b), cuando toque emitir: (a).** VERI*FACTU elimina la firma de registros, el registro de eventos y la autoverificación (H5, H7), y la AEAT se convierte en el custodio que da fe (inalterabilidad por diseño). Para un SaaS pequeño es la opción menos arriesgada.
5. **(d) solo** si Producto exige emitir facturas legales antes de que Contelva tenga probada su propia remisión. Elegir un proveedor con declaración responsable publicada, servidores en el EEE, DPA según el art. 28 y salida de datos garantizada.

**Condiciones obligatorias de (c)** (si alguna no se cumple, el producto pasa a ser un SIF):
- No generar ningún documento titulado "Factura" ni con numeración de serie que el usuario pueda entregar a su cliente. Proformas: marca de agua y pie "Documento sin validez como factura".
- Las facturas registradas de otro sistema conservan su número y fecha de origen y guardan como prueba el PDF o XML importado.
- Texto legal en la aplicación: "Contelva no emite facturas en esta versión. Use un sistema de facturación adaptado (por ejemplo, la aplicación gratuita de la AEAT)".
- **PENDIENTE**: confirmar mediante **consulta escrita a la AEAT** (o a un asesor) que "registrar facturas expedidas en otro SIF y calcular libros e IVA a partir de ellas" no convierte a Contelva en SIF. H12 lo apoya, pero se trata de una FAQ y no de un criterio vinculante.

### 2.2 Diseño preparatorio para la fase 2 (emisión) — requisitos para Arquitectura

- Entidad `InvoiceRecord` (registro de facturación) **separada** de `Invoice` (documento comercial). Registros de alta y anulación **solo de inserción**, encadenados por `IssuerTaxId` (NIF emisor), con `PreviousHash`, `Hash` (SHA-256 según el algoritmo de la AEAT) y `GeneratedAt` con zona horaria.
- Numeración y encadenamiento **serializados por emisor** (bloqueo pesimista o secuencia por *tenant*). Prohibido generar números de factura en paralelo sin control.
- Correcciones solo mediante factura **rectificativa** y registro de **anulación**. Nunca `UPDATE`/`DELETE` sobre registros. Permisos de BD: el rol de la aplicación no tiene `UPDATE`/`DELETE` en esas tablas (o hay *triggers* que lo rechazan).
- Modelo semántico alineado con **EN 16931** para serializar a UBL sin pérdida (F1, F5).
- Puerto `IFiscalReportingGateway` con adaptadores `VerifactuAeatAdapter` y `ExternalProviderAdapter`. El dominio no conoce el transporte.
- Gestión del certificado: Contelva como **representante** (H10), con el certificado en un HSM o KMS. Nunca se guarda el certificado del usuario en la BD.

### 2.3 Factura electrónica B2B y ViDA

- MVP: **fuera de alcance** como emisión. **Sí** se recomienda **importar facturas recibidas en UBL/Facturae**: es un dato estructurado mejor que el OCR y es la vía de recepción a partir de 2028.
- Roadmap 2027–2028: emitir vía SPFE (gratuita, UBL y certificado o representación) o mediante una plataforma privada. **Descartado** que Contelva sea "plataforma privada de intercambio" (arts. 6, 8, 9 y 13 del RD 238/2026: interconexión, copia fiel, requisitos de operador), porque supone una carga desproporcionada.
- Estados de factura y comunicación de pagos: obligatorios para personas físicas desde el 06/10/2029. El módulo de cobros y pagos del MVP debe guardar ya la **fecha efectiva de pago** según la definición del art. 10 del RD 238/2026.

### 2.4 RGPD

- **EIPD obligatoria antes de producción** (R2). Debe cubrir el OCR o LLM, los datos financieros y la futura integración bancaria.
- Registro de actividades de tratamiento (art. 30), tanto como responsable como encargado.
- Contrato de encargo (art. 28) aceptado en el alta. Lista pública de subencargados y aviso previo de cambios.
- Proveedores de IA: **región EEE**, sin retención o con retención mínima, **sin uso para entrenamiento**, con DPA firmado. Si no existe esa opción, OCR local o en la UE. Prohibido enviar al LLM el DNI completo o el IBAN cuando no sea necesario (minimizar y enmascarar).
- Política de conservación: datos fiscales conservados **6 años por defecto** desde el devengo (margen sobre los 4 de la LGT y alineado con el Código de Comercio, cuya aplicación al autónomo es **PENDIENTE**), ampliables a 10 años para bases y deducciones pendientes. Al baja de la cuenta: **exportación completa** (formato legible, como exige el art. 8.2.c del RRSIF), **bloqueo** y no borrado inmediato, y purga al terminar el plazo.
- Brechas: procedimiento de 72 h y aviso a los clientes responsables.

### 2.5 Alternativas descartadas

- **Homologar la digitalización certificada en el MVP**: descartada por exigir auditoría externa y expediente ante la AEAT (D1).
- **ENS o ISO 27001 certificados**: no exigibles. Se usan como referencia de controles.
- **Blockchain para la inmutabilidad**: innecesaria. La cadena de *hash* del RRSIF más el almacenamiento WORM bastan.
- **(b) NO VERI*FACTU**: mayor carga y mayor riesgo que (a), sin ventaja para un SaaS.

---

## 3. Tabla requisito legal → fuente → módulo → evidencia

| Requisito | Fuente | Módulo afectado | Prueba o evidencia necesaria |
|---|---|---|---|
| No expedir facturas en el MVP (fuera del RRSIF) | RRSIF art. 1; FAQ de ámbitos (H12) | Facturación (proformas) | Prueba E2E: ningún documento generado contiene "Factura" sin marca de agua ni numeración de serie. Revisión legal de las plantillas. Consulta a la AEAT archivada. |
| Integridad e inalterabilidad de los datos contables | LGT 29.2.j | Facturas registradas, gastos, libros | Tests de integración: `UPDATE`/`DELETE` sobre registros cerrados fallan. Rol de BD sin privilegios. Auditoría de cambios con valor anterior y posterior. |
| Trazabilidad | LGT 29.2.j; RRSIF 8.2.b (fase 2) | Auditoría | Registro de auditoría *append-only* con *hash* encadenado. Test que detecta una manipulación (modificar una fila rompe la verificación). |
| Conservación, accesibilidad y legibilidad (4–10 años) | LGT 66, 66 bis, 70; RRSIF 8.2.c | Documentos (almacenamiento de objetos), exportaciones | *Bucket* con *object lock* o retención. Test de restauración trimestral. Exportación CSV/JSON/PDF de libros verificada. |
| Registros de alta y anulación, SHA-256 encadenado (fase 2) | RRSIF 9–12; FAQ de *hash* | Facturación (fase 2) | Vectores de prueba oficiales de la AEAT para la huella. Tests de encadenamiento con concurrencia. Validación contra el portal de pruebas externas. |
| QR y leyenda VERI*FACTU (fase 2) | Orden HAC/1177/2024 art. 21 | Generación de PDF | Test del tamaño del QR (30–40 mm) y de la URL de cotejo validada en el entorno de pruebas. |
| Declaración responsable por versión (fase 2) | RRSIF art. 13 | Release / *About* | Declaración versionada en el repositorio, visible en la interfaz y con su versión vinculada al *tag* de *release*. |
| Remisión segura a la AEAT con representación (fase 2) | RRSIF 16; Res. AEAT 18/12/2024 | Integración fiscal | Certificado en KMS. Apoderamiento registrado por cliente. Pruebas en el entorno de preproducción de la AEAT. |
| Fecha efectiva de pago | RD 238/2026 art. 10 | Cobros y pagos | Test de dominio: la fecha de pago es la de cargo o abono real, no la de anticipo. |
| Modelo EN 16931 o UBL (preparación) | RD 238/2026; ViDA | Modelo de dominio de facturas | Test de *mapping* a UBL validado con el esquema oficial (fase 2). |
| Original en papel de los tickets | Orden EHA/962/2007 | OCR y gastos | Aviso en la interfaz al subir una foto. Texto en los términos de uso. Test de la presencia del aviso. |
| EIPD | RGPD 35; lista AEPD 35.4 | Transversal | Documento de EIPD aprobado antes del despliegue en producción. |
| Contrato de encargo y subencargados | RGPD 28 | Alta y términos | Aceptación registrada con versión y fecha. Página de subencargados. |
| Transferencias internacionales | RGPD cap. V | IA / OCR | Inventario de proveedores con región y base de transferencia. Test de configuración (*endpoint* en la UE). |
| Minimización en IA | RGPD 5.1.c, 25 | IA / OCR | Test de que el *prompt* enviado no contiene campos excluidos. Revisión de los registros. |
| Derecho de supresión frente a conservación | RGPD 17.3.b; LOPDGDD 32 | Cuentas | Test: la baja provoca bloqueo y exportación, la purga ocurre al vencer el plazo, y existe el *job* de purga con su registro. |
| Notificación de brechas en 72 h | RGPD 33 | Operaciones | *Runbook* de incidentes y simulacro documentado. |
| Accesibilidad (voluntaria) | Ley 11/2023 art. 3.3 (exención) | Frontend | Auditoría axe o Lighthouse con WCAG 2.2 AA en CI. |

---

## 4. Controles de seguridad mínimos del MVP

Nivel objetivo: **OWASP ASVS 5.0 nivel 2** (los datos financieros y fiscales lo justifican; el nivel 3 sería desproporcionado para el MVP). Fuentes: S1–S3 y lecciones `086`–`094` del máster.

1. **Autorización por *tenant* en cada consulta** (A01 y API1 BOLA): filtro global por `TenantId` en EF Core, más tests negativos que intentan acceder a recursos de otro *tenant* en cada *endpoint*. Identificadores no secuenciales en la API.
2. **Autenticación**: OIDC con proveedor gestionado o ASP.NET Identity. **MFA obligatoria** (TOTP o *passkeys*). Bloqueo progresivo de intentos. Contraseñas hasheadas con un algoritmo moderno (lo da el *framework*). Sesiones cortas con *refresh token* rotado.
3. **Cifrado**: TLS 1.2 o superior con HSTS. Cifrado en reposo de la BD y del almacenamiento de objetos. Cifrado a nivel de campo para IBAN y NIF de terceros si se exponen en exportaciones.
4. **Secretos**: *vault* o KMS. Nada en el repositorio. Escaneo de secretos en CI (*gitleaks* o equivalente). Rotación documentada.
5. **Auditoría inmutable**: tabla `AuditLog` de solo inserción con *hash* encadenado (quién, qué, cuándo, valor anterior y posterior, IP), más exportación diaria a almacenamiento WORM. Alertas ante acciones sensibles (A09).
6. **Documentos**: almacenamiento de objetos privado, URL prefirmadas de corta duración, validación de tipo MIME y tamaño, **escaneo antivirus**, eliminación de EXIF y geolocalización de las fotos, nombres de fichero no derivados de la entrada del usuario.
7. **Copias de seguridad**: PITR de PostgreSQL más copias diarias cifradas en otra región del EEE, retención alineada con los plazos fiscales y *object lock* en modo *governance* (permite la purga legal tras el plazo; el modo *compliance* entra en conflicto con la supresión). **Restauración probada** cada trimestre.
8. **Cadena de suministro** (A03): *lockfiles*, Dependabot o Renovate, SCA (por ejemplo, Snyk, visto en `091/04`), SBOM, revisión de licencias, imágenes base firmadas o mínimas.
9. **Entrada y salida**: validación en el servidor (FluentValidation o equivalente), consultas parametrizadas, CSP estricta en Angular y sin `innerHTML` sin sanear. Errores sin datos internos (A10, ProblemDetails).
10. **LLM y OCR** (GenAI Top 10): el texto del ticket se trata como **no confiable** (inyección de *prompt* indirecta), con salida estructurada validada por esquema, sin herramientas ni acciones autónomas, siempre con **revisión humana** antes de contabilizar y con límite de coste y de frecuencia por *tenant*.
11. **Rate limiting** y protección frente a abusos en la API. Cabeceras de seguridad. CORS restringido.
12. **SAST y DAST en CI** (CodeQL o Semgrep, más ZAP *baseline*), y gate de *merge* con tests de autorización.
13. **Separación de entornos**: datos sintéticos fuera de producción. Prohibido copiar datos reales a desarrollo.

---

## 5. Riesgos y preguntas abiertas (decisión humana)

1. **[CRÍTICA] ¿Se aprueba la opción (c) para el MVP?** Si Producto exige emitir facturas legales en el MVP, la alternativa es la (d), no la (a).
2. **[CRÍTICA] Consulta a la AEAT o a un asesor fiscal** sobre si el registro de facturas externas con generación de libros convierte a Contelva en SIF (PENDIENTE de H12).
3. Seguimiento del **aplazamiento a octubre de 2028**: hasta que se publique en el BOE, se planifica con el 1/7/2027 como fecha legal.
4. ¿Contelva actuará como **representante** del autónomo ante la AEAT (fase 2)? Implica certificado propio, apoderamientos y responsabilidad.
5. Elección del proveedor de OCR o LLM condicionada a la residencia de datos en el EEE (PENDIENTE: DPF y opciones de cada proveedor).
6. Plazo de conservación por defecto (6 años propuesto): necesita validación de un asesor.
7. Riesgo de que el usuario confunda una proforma con una factura: mitigarlo con diseño y textos legales.
8. Riesgo regulatorio: la Orden HAC/1177/2024 podría reformarse tras la convergencia, lo que exige vigilancia normativa trimestral (recomendación: *job* de revisión en el roadmap).

---

## 6. Necesidades y conflictos previstos con otros expertos

- **Producto**: conflicto por **plazo y alcance**. El prompt maestro sitúa la facturación como prioridad 3. Mi propuesta la reduce a registro y proformas en el MVP. Necesito que Producto acepte que "emitir facturas" sea una fase posterior o que financie la opción (d).
- **Arquitectura**: conflicto por **inmutabilidad**. Hacen falta tablas de solo inserción, privilegios de BD restringidos, serialización por emisor para la numeración y la cadena de *hash*, sin borrado lógico ni físico en registros cerrados, y un modelo EN 16931. Esto choca con el CRUD simple de EF Core y con las *vertical slices* que editan entidades libremente. Pido un *bounded context* `FiscalRecords` con reglas propias y tests de arquitectura que lo protejan.
- **IA/OCR**: conflicto por **privacidad**. Exijo región EEE, sin entrenamiento, minimización y tratamiento del OCR como entrada no confiable. Puede limitar la elección del modelo y elevar el coste. Además, el ticket simplificado no siempre permite deducir el IVA (coordinar con Fiscal), y el OCR no sustituye al papel sin homologación.
- **Fiscal**: necesito las reglas de deducibilidad y los plazos de conservación por tipo de documento para la política de retención.
- **DevOps/QA**: WORM o *object lock*, pruebas de restauración, SAST, DAST y SCA en CI, y gestión de secretos.
- **UX**: avisos legales visibles (proforma, conservar el ticket, MFA) sin romper la simplicidad.
