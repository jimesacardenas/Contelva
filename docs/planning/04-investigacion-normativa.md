# 04 · Investigación normativa

> Proyecto: **Contelva**. Fase: planificación (sin código). Fecha: 2026-10-23.
> Autor: legal-seguridad (comité). La parte fiscal procede de `r3-fiscal.md` con las correcciones de R5 y debe revisarla el agente fiscal. Estado: **pendiente de aprobación humana**.
> Fuentes de planificación: decisiones vigentes y trazabilidad en `16-decisiones-arquitectonicas.md`; fuentes externas verificadas en `17-referencias-verificadas.md`.

> **Nota de vigencia (2026-10-23):** tras las enmiendas E-01..E-08 (final de `16-decisiones-arquitectonicas.md`), `Treasury` se integra en `Invoicing` (6 módulos), el antivirus y el ADR de KMS pasan a M2, la demo usa solo la cuenta de solo lectura (sin tenant efímero) y el motor fiscal va primero. Donde este documento diga otra cosa, prevalece `16`.


**Aviso.** Este documento no es asesoramiento jurídico ni fiscal y **no afirma que Contelva cumpla ninguna norma**. Recoge las obligaciones identificadas, cómo se proponen abordar y qué prueba lo demostraría. Afirmar el cumplimiento exige pruebas ejecutadas, la revisión de un asesor colegiado y de un jurista y, en su caso, la consulta escrita a la AEAT ([HUMANA]).

**Marcas.**
- Origen: **[PM]** prompt maestro, **[TFM]** documento del Trabajo Final, **[REC]** recomendación del comité, **[HUMANA]** requiere aprobación.
- Evidencia: **VERIFICADO** (fuente oficial consultada el 2026-10-23 o en R1–R5, con URL), **SUPUESTO** (criterio conocido o fuente secundaria), **PENDIENTE** (falta fuente primaria o decisión de un asesor), **PLAUSIBLE** (hallazgo de R5 que aún no está validado).
- Hitos: **M1** = demo TFM con datos sintéticos; **M2** = puerta de producción con datos reales; **F2** = fase 2 (emisión de facturas).

---

## 0. Resumen ejecutivo

1. **Contelva no expide facturas en el MVP** (opción (c), ADR-001, [HUMANA]). Así queda fuera del Reglamento de sistemas informáticos de facturación (RRSIF, RD 1007/2023), según la FAQ oficial de la AEAT. **El riesgo no desaparece**: los arts. 29.2.j y 201 bis LGT alcanzan también al software que da soporte a procesos **contables o de gestión**. La sanción al productor es de 150.000 € por ejercicio con ventas y por tipo de sistema. Desde M1 se exigen inalterabilidad, trazabilidad y un NIF por tenant.
2. **Plazos jurídicamente vigentes de VERI*FACTU:** 1/1/2027 (Impuesto sobre Sociedades) y **1/7/2027 (autónomos)**. La obligación del productor de software es exigible desde el 29/07/2025. El aplazamiento a **octubre de 2028** es solo un **anuncio** de Hacienda (05/10/2026) **sin norma en el BOE**. Ningún texto del producto debe darlo por hecho.
3. **Factura electrónica B2B:** los autónomos deberán **emitir y recibir** factura electrónica estructurada desde el **06/10/2028** y comunicar estados y pagos desde, aproximadamente, el **06/10/2029** (fechas calculadas a partir del RD 238/2026 y de la entrada en vigor de la Orden HAC/1028/2026). Esto obliga a planificar la emisión para el 1S de 2028 y a importar UBL tras el MVP.
4. **Fiscalidad:** perfil cerrado de M1 (persona física, territorio común, IVA general con devengo, IRPF en estimación directa). Las estimaciones del 303 y del 130 usan **lo declarado** en los periodos cerrados (`TaxFiling`, ADR-003) y nunca lo recalculan en silencio. Desde el 3T de 2024, la vía general para corregir el 303 es la **autoliquidación rectificativa**.
5. **Tickets:** sin software homologado por la AEAT, el **papel sigue siendo el justificante**. Contelva no se homologa y lo avisa en la interfaz.
6. **Protección de datos:** la EIPD es obligatoria en la práctica. Los roles RGPD y la conservación tras la baja (art. 28.3.g RGPD) requieren un jurista antes de M2 (ADR-011).

---

## 1. Calendario normativo

| Fecha | Hito | Norma | Estado |
|---|---|---|---|
| 29/07/2025 | Los productores de SIF deben ofrecer productos adaptados (9 meses desde la Orden HAC/1177/2024) | RD 1007/2023, DF 4.ª, en la redacción del RDL 15/2025 | VERIFICADO (texto); la fecha es un cálculo coherente con fuentes secundarias |
| 06/10/2026 | Entra en vigor la Orden HAC/1028/2026 y empieza el cómputo de la factura electrónica | https://www.boe.es/buscar/doc.php?id=BOE-A-2026-20587 | VERIFICADO |
| 01/01/2027 | SIF adaptados para contribuyentes del Impuesto sobre Sociedades | RDL 15/2025: https://www.boe.es/buscar/act.php?id=BOE-A-2025-24446 | VERIFICADO |
| **01/07/2027** | **SIF adaptados para el resto, incluidos los autónomos** | Ídem | VERIFICADO |
| 06/10/2027 | Factura electrónica obligatoria para volumen > 8 M€ | Orden HAC/1028/2026; AEAT: https://sede.agenciatributaria.gob.es/Sede/todas-noticias/2026/octubre/7/solucion-publica-facturacion-electronica.html | VERIFICADO |
| octubre de 2028 | **Aplazamiento previsto** de las obligaciones del RRSIF | Nota de Hacienda del 05/10/2026: https://www.hacienda.gob.es/sgt/gabsehacienda/nota-informativa-verifactu.pdf | **Anuncio sin BOE** a 23/10/2026 |
| **06/10/2028** | Emitir, remitir y recibir factura electrónica: resto de empresarios y profesionales (autónomos) | Orden HAC/1028/2026 | VERIFICADO |
| **≈06/10/2029** | Comunicar estados y pagos: personas físicas y entidades en atribución de rentas | Orden HAC/1028/2026; RD 238/2026, DT 3.ª | VERIFICADO por cálculo (12 meses después de la obligación de 24 meses; la orden no fija la fecha literalmente) |
| 01/07/2030 | Reporte digital y factura electrónica intracomunitaria (ViDA) | Directiva (UE) 2025/516: https://eur-lex.europa.eu/eli/dir/2025/516/oj | PENDIENTE (EUR-Lex no cargó; fuentes secundarias) |

[REC] Revisión normativa **trimestral** como tarea fija del backlog (`13-mvp-backlog.md`). El siguiente punto de control es comprobar el BOE **antes del 01/01/2027**.

---

## 2. Reglamento de facturación (RD 1619/2012)

Fuente: https://www.boe.es/buscar/act.php?id=BOE-A-2012-14696 (VERIFICADO salvo indicación).

| Tema | Regla | Estado | Consecuencia para Contelva |
|---|---|---|---|
| Factura simplificada | Hasta 400 € con IVA, o hasta 3.000 € en las actividades del art. 4.2 | VERIFICADO | Aviso si una simplificada registrada supera el límite (TC-20) |
| Simplificada «cualificada» (art. 7.2) | Si el destinatario empresario lo pide, debe constar su NIF y domicilio y la cuota desglosada | VERIFICADO | Ticket sin NIF del titular o sin cuota desglosada → **IVA deducible 0 %** con aviso (ADR-012). Base de la deducción: art. 97 LIVA (SUPUESTO) |
| Plazo de expedición (art. 11) | En el momento de la operación; si el destinatario es empresario, antes del día 16 del mes siguiente | VERIFICADO | El devengo puede caer en un trimestre anterior a la fecha de expedición (ver §6.1, `accrualDate`) |
| Moneda (art. 12) | Cualquier divisa, pero la cuota en euros | VERIFICADO | M1 solo en EUR (bloqueo) |
| Rectificativas (art. 15) | En cuanto se conozca la causa y dentro de los 4 años desde el devengo; **por diferencias** o **por sustitución**; en serie específica (art. 6.1.a) | VERIFICADO | Contelva registra rectificativas externas con `correctionMethod` y la referencia a la original (ADR-005, §9) |
| Redondeo | El reglamento no fija método (el art. 10 trata de la integridad de la factura electrónica) | VERIFICADO | Simulaciones con redondeo por tipo y factura (`AwayFromZero`). Criterio del TEAC RG 2233/2022: SUPUESTO. En documentos de terceros se guarda **lo impreso** |
| Conservación | Ver §10 | — | — |

**Facturas emitidas registradas (opción (c)).** Son una **copia de datos** de un documento expedido en otro sistema: número y fecha de origen, importes tal como aparecen y el adjunto con su SHA-256. Las reglas de corrección están en §9.3 (ADR-003). [REC]

---

## 3. Sistemas informáticos de facturación y VERI*FACTU

### 3.1 Base legal

| # | Hallazgo | Estado | Fuente |
|---|---|---|---|
| S1 | **Art. 29.2.j LGT** (introducido por la Ley 11/2021): obliga a productores, comercializadores y usuarios de programas que soporten procesos **contables, de facturación o de gestión** a garantizar integridad, conservación, accesibilidad, legibilidad, trazabilidad e inalterabilidad, «sin interpolaciones, omisiones o alteraciones de las que no quede la debida anotación». | VERIFICADO | https://www.boe.es/buscar/act.php?id=BOE-A-2003-23186 |
| S2 | **Art. 201 bis LGT, apartado 1:** es infracción fabricar o comercializar esos programas cuando: a) permitan llevar contabilidades distintas; b) permitan no reflejar transacciones; c) permitan registrar transacciones distintas de las anotadas; d) permitan alterar transacciones ya registradas incumpliendo la normativa; e) no garanticen los seis principios del art. 29.2.j; f) no se certifiquen cuando sea obligatorio. Sanción: **150.000 € por ejercicio con ventas y por tipo de sistema**; 1.000 € por sistema en la letra f. | VERIFICADO | Ídem |
| S3 | **Art. 201 bis, apartado 2 (usuario):** tener un sistema no certificado, estando obligado, o alterado: 50.000 € por ejercicio. | VERIFICADO | Ídem |
| S4 | **RRSIF (RD 1007/2023).** Se aplica a contribuyentes del IS, del IRPF con actividad económica, del IRNR con establecimiento permanente y a entidades en atribución de rentas (art. 3.1), y a **productores y comercializadores** (art. 3.2). Excluye a quienes llevan libros por el **SII** (art. 3.3). Modificado por el RD 254/2025 y el RDL 15/2025. | VERIFICADO | https://www.boe.es/buscar/act.php?id=BOE-A-2023-24840 |
| S5 | **Especificaciones técnicas:** Orden HAC/1177/2024 (BOE 28/10/2024; corrección de errores BOE-A-2024-23180). XML UTF-8, firma ETSI EN 319 132 (XAdES), QR de 30–40 mm, leyenda «VERI*FACTU». | VERIFICADO (publicación); detalle SUPUESTO (no se leyó el articulado) | https://www.boe.es/buscar/act.php?id=BOE-A-2024-22138 |
| S6 | **Representación:** documentos normalizados para remitir registros en nombre de terceros. | VERIFICADO | Resolución de la AEAT de 18/12/2024: https://www.boe.es/buscar/doc.php?id=BOE-A-2024-27600 |

### 3.2 Requisitos del RRSIF (de aplicación en F2)

- **Seis principios** (art. 8). Una corrección o anulación se hace con un **registro adicional**, nunca modificando el original. Los registros van encadenados y fechados. Debe haber exportación legible y **registro de eventos**, y el acceso a la información tributaria debe estar disociado de la información confidencial no patrimonial.
- **Registros de alta y anulación** (arts. 9–11) con **huella SHA-256** (por ahora, para todos los tipos de registro), firmados electrónicamente (art. 12).
- **Una sola cadena por obligado tributario y SIF**, que mezcla altas y anulaciones en orden de generación. No hay una cadena por serie (VERIFICADO, FAQ «Trazabilidad»: https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/caracteristicas-requisitos-sif-trazabilidad.html).
- **Declaración responsable** del productor, visible en el sistema **en cada versión**. Si hay varios componentes de empresas distintas, hace falta una declaración por cada componente que afecte al cumplimiento (art. 13; FAQ de certificación: https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/certificacion-sistemas-informaticos-declaracion-responsable.html). VERIFICADO.
- **Borradores o proformas** permitidos. Una vez emitida la factura (QR y registro de alta), sus datos no se pueden alterar. VERIFICADO, FAQ de conceptos.
- **Información técnica:** portal de pruebas, WSDL, esquemas, validaciones, algoritmo de *hash*, QR y ejemplos de declaración responsable (https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/informacion-tecnica.html). VERIFICADO.

### 3.3 Modalidades

| | VERI*FACTU (art. 16) | NO VERI*FACTU |
|---|---|---|
| Remisión a la AEAT | Inmediata y continua de todos los registros | No |
| Firma de los registros | **No obligatoria**; basta el *hash* (art. 16.3) | Obligatoria (XAdES) |
| Registro de eventos y autoverificación de la cadena | No obligatorios (FAQ de *hash*) | Obligatorios |
| Presunción de cumplimiento | Sí, «por diseño» (art. 16.2) | No |
| Permanencia | Hasta el fin del año natural del primer envío (art. 16.5) | — |
| QR y leyenda | QR más «VERI*FACTU» | QR |

FAQ de *hash*: https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/huella-hash.html (VERIFICADO).

### 3.4 Posición de Contelva: opción (c) «solo registro» (ADR-001, D-01 bis) [HUMANA · crítica]

**Fundamento.** La FAQ de la AEAT dice que el RRSIF se aplica **solo** a los sistemas «que se utilicen para expedir facturas». VERIFICADO: https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/cuestiones-generales-ambitos-aplicacion.html
- Las aplicaciones que **contabilizan facturas importadas de un sistema VERI*FACTU** quedan sujetas al mandato genérico del art. 29.2.j, pero no al RRSIF. VERIFICADO, FAQ «Sistemas VERI*FACTU»: https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/sistemas-verifactu.html
- Una hoja de cálculo que expide facturas **y además** genera libros registro con esos datos **sí es SIF** (FAQ de ámbitos).

**Riesgo residual. La opción (c) reduce el riesgo, pero no lo elimina (D-01 bis):**
1. Los apartados 1.a–e del art. 201 bis siguen aplicando, porque Contelva da soporte a procesos contables y de gestión. Lo que desaparece es el RRSIF y la letra f (certificación).
2. **SIF de hecho** (PLAUSIBLE, A-11): si el usuario teclea la factura en Contelva **antes** de expedirla y después la copia o imprime para el cliente, Contelva actúa como componente central de un SIF.
3. La FAQ trata de forma expresa las facturas importadas de **sistemas VERI*FACTU**, pero no las expedidas a mano o en papel. Es una fuente oficial, pero **no vinculante**.

**Condiciones obligatorias desde M1 [REC]:**

| # | Condición | Vector del art. 201 bis que mitiga |
|---|---|---|
| C1 | Nunca generar un PDF ni una vista con formato de factura. La interfaz nunca muestra «Emitir». Sin proformas (ADR-002) | Expedición de hecho |
| C2 | El número de factura es libre: Contelva nunca lo sugiere ni lo autoincrementa | Expedición de hecho |
| C3 | Registrar una factura emitida exige **adjuntar el documento externo** o **declarar el sistema de origen** («factura en papel o manual»), con `issueDate ≤ hoy` | Expedición de hecho |
| C4 | Inalterabilidad: el rol de la aplicación sin `UPDATE`/`DELETE` en tablas fiscales y un trigger sin excepciones (ADR-010) | 1.d, 1.e |
| C5 | Trazabilidad: revisiones de solo inserción y auditoría encadenada | 1.b, 1.d |
| C6 | **Un NIF = un tenant activo** (verificación en el alta) | 1.a (contabilidades distintas) |
| C7 | Borradores de más de 30 días visibles en la bandeja; la exportación de libros incluye un anexo de «registros no confirmados» | 1.b |
| C8 | Sin borrado de documentos confirmados dentro de su plazo de conservación | 1.b, 1.e |
| C9 | Aviso visible: «Contelva no expide facturas. Usa un sistema de facturación adaptado (por ejemplo, la aplicación gratuita de la AEAT)» | Información |

**Consulta escrita** (AEAT o asesor colegiado), [HUMANA]. Se envía en paralelo y **bloquea M2, no M1**. Debe preguntar **literalmente**:
- si registrar facturas expedidas en otro sistema, incluidas las expedidas a mano o en papel, y generar libros registro y estimaciones a partir de ellas convierte a Contelva en SIF;
- qué alcance tiene el art. 201 bis.1.a–e para este tipo de software;
- si el criterio «ejercicio con ventas» limita la exposición mientras Contelva sea gratuito o un TFM (PLAUSIBLE).

**Alternativas descartadas:**

| Opción | Motivo del descarte |
|---|---|
| (a) Emitir con VERI*FACTU desde M1 | Coste de 6–10 semanas; exposición como productor; especificaciones que pueden cambiar por la convergencia anunciada |
| (b) Emitir NO VERI*FACTU | Mayor carga: firma, registro de eventos y autoverificación, sin presunción de cumplimiento |
| (c) con proformas | Riesgo de confusión y de copia literal (ADR-002) |
| (d) Proveedor certificado externo | Seguiría exigiendo declaración responsable por los componentes propios; dependencia y subencargo. Es la **contingencia de F2** |

**F2, emisión convergente en el 1S de 2028 [REC]:** VERI*FACTU, o su sucesor si se publica el aplazamiento, más UBL a la SPFE o a una plataforma.
- `BillingRecord` como agregado de `Invoicing` con `INSERT` y `SELECT` como únicos permisos.
- Numeración con contador en fila `UPDATE … RETURNING`, **no** `SEQUENCE`, porque `nextval` no se revierte (https://www.postgresql.org/docs/current/functions-sequence.html).
- Envíos en una tabla aparte de solo inserción. Contelva como representante, con el certificado en KMS.
- Antes de F2 hay que leer el documento de validaciones de la AEAT: sus tolerancias prevalecen sobre las del motor (PENDIENTE).

---

## 4. Factura electrónica B2B

| # | Hallazgo | Estado | Fuente |
|---|---|---|---|
| E1 | **RD 238/2026, de 25 de marzo** (BOE 31/03/2026), que desarrolla el art. 2 bis de la Ley 56/2007 (Ley 18/2022 «Crea y Crece»). Obligación de emitir y recibir factura electrónica entre empresarios y profesionales, por plataformas privadas o por la solución pública. | VERIFICADO | https://www.boe.es/buscar/doc.php?id=BOE-A-2026-7295 |
| E2 | Sintaxis admitidas: **UBL, CII, Facturae, EDIFACT**; Peppol BIS entre plataformas; EN 16931. La SPFE usa **UBL**. Las plataformas privadas remiten a la SPFE una **copia fiel en UBL**. | VERIFICADO | Ídem |
| E3 | **Estados** (art. 10): aceptación o rechazo y **pago efectivo completo**, que deben comunicarse en un máximo de 4 días naturales, sin contar sábados, domingos ni festivos nacionales (arts. 10.3 y 12.3). La fecha de pago es la del cobro real; un mecanismo de anticipo no cuenta. Art. 12: es obligatorio comunicar a la SPFE el pago o el rechazo. | VERIFICADO | Ídem |
| E4 | **Orden HAC/1028/2026** (BOE 05/10/2026, en vigor el 06/10/2026). Plazos, calculados a partir de su entrada en vigor y de las DT 2.ª y 3.ª y la DF 4.ª del RD 238/2026 (la orden no los enumera): 06/10/2027 (> 8 M€, a los 12 meses), **06/10/2028** (resto, incluidos autónomos, a los 24 meses) y **≈06/10/2029** (estados y pago de personas físicas, 12 meses después). Acceso con certificado; Cl@ve solo en el formulario; se admite representación. | VERIFICADO | https://www.boe.es/buscar/doc.php?id=BOE-A-2026-20587 |
| E5 | La AEAT ofrecerá una aplicación o formulario **gratuito** para emitir y comunicar estados (RD 238/2026, art. 11). | VERIFICADO | Ídem |
| E6 | **ViDA** (Directiva (UE) 2025/516, DOUE 25/03/2025): factura estructurada EN 16931 y reporte digital intracomunitario. | Publicación VERIFICADA por fuentes concordantes; fechas PENDIENTES | https://eur-lex.europa.eu/eli/dir/2025/516/oj |
| E7 | **Facturae y FACe** solo para facturar a las Administraciones Públicas (Ley 25/2013). | SUPUESTO | Fuera de alcance |

**Consecuencias de diseño [REC]:**
- M1 nombra los campos con el vocabulario **EN 16931** (BT-xx), sin implementar el modelo completo (ADR-008).
- `Treasury` guarda `paymentDate` como **fecha efectiva** del cobro (art. 10 del RD 238/2026).
- Tras el MVP: **importación UBL y Facturae** de facturas recibidas (prioridad alta).
- Se descarta que Contelva sea «plataforma privada de intercambio» (RD 238/2026, arts. 6, 8, 9 y 13: interconexión y copia fiel), por carga desproporcionada.
- PENDIENTE: la página oficial de la app gratuita VERI*FACTU dice que «no es posible exportar registros» a otro sistema (https://sede.agenciatributaria.gob.es/Sede/ayuda/consultas-informaticas/presentacion-declaraciones-ayuda-tecnica/aplicacion-gratuita-verifactu-aeat.html). No consta que permita descargar el PDF de cada factura, lo que condiciona el flujo «subir PDF».

---

## 5. IVA

Ámbito: LIVA (https://www.boe.es/buscar/act.php?id=BOE-A-1992-28740) y la sede de la AEAT. Parte fiscal tomada de `r3-fiscal.md`, pendiente de revisión por el agente fiscal y de firma por un asesor colegiado.

### 5.1 Régimen general y tipos

| Tema | Regla | Estado | Fuente |
|---|---|---|---|
| Tipos | 21 / 10 / 4 / 0 %. Rebaja temporal del RDL 7/2026 (energía y combustibles al 10 % hasta el 30/06/2026, condicionada al IPC; la AEAT publica dos tablas con fechas distintas) | VERIFICADO (tipos); PENDIENTE (si la rebaja sigue vigente) | https://sede.agenciatributaria.gob.es/Sede/iva/calculo-iva-repercutido-clientes/tipos-impositivos-iva.html |
| Modelo 303 | Del 1 al 20 de abril, julio y octubre; del 1 al 30 de enero. No contiene reglas de redondeo | VERIFICADO | https://sede.agenciatributaria.gob.es/Sede/todas-gestiones/impuestos-tasas/iva/modelo-303-iva-autoliquidacion_/instrucciones-2026.html |
| Formatos | La Orden HAC/27/2026 modifica el 303, el 390 y los libros: los diseños cambian casi cada año | VERIFICADO | https://www.boe.es/buscar/doc.php?id=BOE-A-2026-1761 |
| Vehículo de turismo | Se presume una afectación del 50 % para deducir el IVA | VERIFICADO | https://sede.agenciatributaria.gob.es/Sede/iva/que-iva-soportado-puedo-deducir/que-puedo-deducir.html |
| Devengo | Con la operación; en servicios, **cuando se prestan**, aunque la factura se expida después (hasta el día 15 o 16 del mes siguiente si el destinatario es empresario); el IVA se declara en el periodo de devengo. Los anticipos lo devengan al cobrarse; los servicios continuados de más de un año, a 31/12 (art. 75 LIVA) | VERIFICADO (manual de IVA 2025 de la AEAT; el texto literal del art. 75 sigue PENDIENTE) | https://sede.agenciatributaria.gob.es/Sede/ayuda/manuales-videos-folletos/manuales-practicos/manual-iva-2025/capitulo-04-sujetos-pasivos-repercusion-impositivo/cuando-se-producen-operaciones-efectos-devengo/entregas-bienes-prestaciones-servicios-devengo.html |
| Franquicia de pequeñas empresas (Directiva 2020/285) | **No transpuesta** en España | VERIFICADO (ausencia en el BOE) | https://eur-lex.europa.eu/eli/dir/2020/285/oj/spa |
| SII | Obligatorio para el REDEME y grandes empresas; voluntario para el autónomo típico. Quien lo lleva queda **fuera del RRSIF** | SUPUESTO (umbral) / VERIFICADO (exclusión, art. 3.3 RRSIF) | — |

### 5.2 Regímenes y supuestos especiales en el perfil de M1 (ADR-004) [HUMANA]

| Supuesto | Tratamiento en M1 | Estado y fuente |
|---|---|---|
| **Proveedor en criterio de caja** (RECC) | Deducción **proporcional a lo pagado** en cada pago, con fecha límite el 31/12 del año siguiente si no se paga | VERIFICADO (régimen): https://sede.agenciatributaria.gob.es/Sede/iva/regimenes-tributacion-iva/criterio-caja/contenido-regimen.html ; PLAUSIBLE (pagos parciales, A-16; LIVA art. 163 terdecies) |
| **Inversión del sujeto pasivo recibida** (servicios de la UE sin IVA) | Se autoliquida y se deduce × `deductiblePct`. **Solo es neutra si el gasto es 100 % deducible** (A-22). Aviso de las obligaciones de ROI y del modelo 349 | SUPUESTO (LIVA arts. 69 y 84); números de casilla PENDIENTES |
| Inversión del sujeto pasivo de proveedores **no UE** (SaaS de EE. UU.) | **Sin resolver en R5.** Ver Observaciones | PLAUSIBLE (A-22) |
| Ticket sin NIF del titular | IVA deducible 0 %; en el IRPF se admite por defecto si está afecto (PENDIENTE del asesor) | VERIFICADO (art. 7.2 RD 1619/2012) |
| IGIC, IPSI o recargo de equivalencia en documentos recibidos | No deducibles en el 303; coste en el IRPF | SUPUESTO / PLAUSIBLE |

**Fuera de M1, con bloqueo en el alta («aún no» / «no»):**
- actividad exenta (art. 20 LIVA) y prorrata (VERIFICADO: https://sede.agenciatributaria.gob.es/Sede/ayuda/manuales-videos-folletos/manuales-practicos/manual-iva-2025/capitulo-03-entregas-realizadas-empresarios-profesionales/entregas-bienes-servic-realizadas-empresarios-profesionales/operaciones-exentas/exenciones-operaciones-interiores/exenciones-operaciones-medicas-sanitarias.html);
- módulos y régimen simplificado; recargo de equivalencia; REAGP;
- criterio de caja como emisor; emisión intracomunitaria y OSS (ROI, VIES, 349: https://sede.agenciatributaria.gob.es/Sede/iva/iva-operaciones-comercio-exterior/identificacion-realizar-operaciones-otros-empresarios-ue.html);
- bienes de inversión y amortizaciones; moneda extranjera;
- Canarias, Ceuta, Melilla y territorios forales; empleados; sociedades.

**Alternativa descartada:** incluir actividades exentas. Exige juzgar el encaje de la exención, implica riesgo de prorrata y unos 15 casos de prueba adicionales. Es la primera ampliación tras M2.

### 5.3 Estimación del 303 [REC]

```
devengado(T) = Σ cuotas IVA de facturas registradas vigentes con accrualDate ∈ T
               (rectificativa por diferencias: con su signo; por sustitución: sustituye a la original)
             + cuotas de inversión del sujeto pasivo recibida con fecha ∈ T
deducible(T) = Σ cuota × deductiblePct de documentos recibidos CONFIRMADOS con taxKind = IVA en T
               (RECC del proveedor: proporcional a lo pagado en T)
             + inversión del sujeto pasivo × deductiblePct
R303(T)      = devengado − deducible − compensación declarada del periodo anterior (TaxFiling)
```

- `accrualDate = operationDate ?? issueDate`, con aviso si la diferencia cruza un trimestre, o si la expedición cae en el mes siguiente al cierre de un trimestre y no hay `operationDate`. El criterio general (servicios: devengo en la prestación) está VERIFICADO en el manual de IVA 2025 (§5.1). Los servicios continuados o sin fecha de operación quedan PENDIENTES del asesor. Esto prevalece sobre la redacción de D-05 bis (expedición por defecto); ver la observación en `17-referencias-verificadas.md`.
- Resultado negativo en el 4T: el usuario indica «devolución» o «compensación»; solo la compensación se arrastra.
- Un documento extraído por OCR y **sin confirmar** no computa.

---

## 6. IRPF de profesionales (estimación directa)

### 6.1 Modalidades y pagos fraccionados

| Tema | Regla | Estado | Fuente |
|---|---|---|---|
| ED simplificada: gastos de difícil justificación | 5 % del rendimiento neto previo, con tope de 2.000 €. El art. 30 del RIRPF vigente (consultado el 2026-10-23) fija el 5 % sin disposición transitoria para 2026; el 7 % que aparece en la ayuda de la AEAT de la campaña 2023 corresponde a ejercicios anteriores (A-27). Confirmación de 2026 pendiente del asesor. Incompatible con la reducción del art. 32.2.3.º LIRPF | VERIFICADO (2025 y texto vigente) / PENDIENTE (confirmación del asesor para 2026) | https://sede.agenciatributaria.gob.es/Sede/Ayuda/25Presentacion/100/7_4_2.html ; RIRPF art. 30 (https://www.boe.es/buscar/act.php?id=BOE-A-2007-6820) |
| Modelo 130 | 20 % del rendimiento neto acumulado, por casillas (§6.2) | VERIFICADO | Instrucciones del 130: https://sede.agenciatributaria.gob.es/Sede/impuestos-tasas/impuesto-sobre-renta-personas-fisicas/modelo-130-irpf______esionales-estimacion-directa-fraccionado_/instrucciones.html |
| Minoración (casilla 13) | 100 / 75 / 50 / 25 € por trimestre si el rendimiento neto del año anterior es ≤ 9.000 / 10.000 / 11.000 / 12.000 €. **Si no hubo actividad el año anterior, el rendimiento se considera 0 y la minoración es de 100 €** | VERIFICADO (RIRPF art. 110; instrucciones del 130, A-15) | Ídem |
| Exención del 130 | No obligado si al menos el 70 % de los ingresos del año anterior tuvo retención (RIRPF art. 109.2). En el inicio de actividad se tiene en cuenta el porcentaje «durante el período a que se refiere el pago fraccionado» (art. 109.5) | VERIFICADO (incluido A-29, consultado el 2026-10-23) | Ídem |
| Plazos del 130 | Del 1 al 20 de abril, julio y octubre; del 1 al 30 de enero (RIRPF art. 111) | VERIFICADO | Ídem |
| Estimación objetiva (131) | Fuera de M1 | VERIFICADO (existencia) | — |

**Bloqueos adicionales en el alta (A-28):**
- deducción por vivienda habitual (casilla 16, DT 18.ª LIRPF);
- **criterio de cobros y pagos** del IRPF (RIRPF art. 7.2).

En ambos casos el motor calcularía en silencio con un modelo que no corresponde.

### 6.2 Estimación del 130 por casillas [REC]

```
c01 ingresos (bases sin IVA) del 1/1 al fin de T
c02 gastos deducibles (base + IVA no deducible) [+ difícil justificación en ED simplificada]
c03 = c01 − c02 ; c04 = max(0, c03) × 20 %
c05 = Σ c07 POSITIVOS DECLARADOS de trimestres anteriores (TaxFiling, no recálculo)
c06 retenciones soportadas acumuladas (imputación al devengo o al cobro: PENDIENTE del asesor)
c07 = c04 − c05 − c06 ; c12 = max(0, c07) ; c13 minoración ; c14 = c12 − c13
c15 = aplicación de c19 negativos anteriores ; c19 = c14 − c15 ; pago = max(0, c19)
```

- La casilla 05 usa lo **consignado** en las declaraciones anteriores (instrucciones oficiales; A-01, CRÍTICA, ADR-003).
- **Colchón para la Renta** (opcional, 20/25/30 %; es la única reserva de IRPF para quien no está obligado al 130). Se calcula **por ejercicio** y se mantiene hasta que el usuario registra el modelo 100 de ese ejercicio (junio de N+1). No se reinicia el 1 de enero (A-05).
- Los casos fiscales completos (TC-01…TC-41, corregidos en R5; el TC-30 pasa a 4.900 / 4.950) están en `12-seguridad-y-pruebas.md`. Todos son **borrador** hasta que los firme un asesor colegiado [HUMANA].

---

## 7. Gastos deducibles

Requisitos generales en el IRPF: vínculo con la actividad, imputación al periodo, justificación con factura completa a nombre del titular y anotación en los libros (LIRPF arts. 28–30, https://www.boe.es/buscar/act.php?id=BOE-A-2006-20764; libros: Orden HAC/773/2019). SUPUESTO.

**Principio [REC]:** Contelva **propone** una categoría y un porcentaje y el usuario **confirma**. Nunca decide por su cuenta. Estados posibles: `deducible`, `parcial(%)`, `no_deducible`, `pendiente_revision`.

| Categoría | IVA por defecto | IRPF por defecto | Estado |
|---|---|---|---|
| Factura completa, gasto 100 % afecto | 100 % | 100 % | SUPUESTO |
| Ticket sin NIF del titular | 0 % | 100 % si está justificado y afecto | VERIFICADO (IVA) / PENDIENTE (IRPF, asesor) |
| Vehículo de turismo | 50 % | 0 % (en el IRPF la afectación debe ser exclusiva), editable | VERIFICADO (IVA) / SUPUESTO (IRPF) |
| Suministros de la vivienda afecta | PENDIENTE (criterio de la DGT); por defecto 0 % y a revisar | 30 % × % de superficie afecta (LIRPF art. 30.2.5.ª.b) | VERIFICADO (IRPF) |
| Manutención propia | 100 % con factura completa | Solo en hostelería, **pagada por medios electrónicos** y dentro de los límites de dietas (RIRPF art. 9) | VERIFICADO (requisitos) / SUPUESTO (importes) |
| Seguro de enfermedad | Exento | Hasta 500 € por persona y año; 1.500 € con discapacidad (LIRPF art. 30.2.5.ª.a) | VERIFICADO |
| Cuota RETA | No aplica | 100 % | SUPUESTO |
| Teléfono de uso mixto | % configurable (50 %, «revisar») | Igual | SUPUESTO |

---

## 8. Retenciones

| Tema | Regla | Estado | Fuente |
|---|---|---|---|
| Actividades profesionales | **15 %**; **7 %** en el año de inicio y los dos siguientes, si no hubo actividad profesional el año anterior y se comunica al pagador | VERIFICADO | RIRPF art. 95.1 |
| Cliente particular | No retiene | SUPUESTO | RIRPF art. 76 |
| Alquiler de local | 19 % sobre el total pagado sin IVA; modelos 115 y 180. En M1 se registra y se reserva, pero no se genera el modelo | VERIFICADO (19 %) | RIRPF art. 100 |
| Imputación en el 130 (c06) | Al devengo o al cobro | **PENDIENTE** (asesor) | — |
| QR VERI*FACTU | Su «importe total» **no descuenta la retención**. Se usa `qrTotal` ≠ `payableTotal` | VERIFICADO (A-20). Las retenciones «no forman parte formalmente del registro de facturación»; `ImporteTotal` = bases + cuotas + recargo | FAQ de la AEAT, registros de alta: https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/registros-facturacion-alta.html |

---

## 9. Rectificación

### 9.1 Facturas rectificativas (registradas, externas)

- Métodos **por diferencias** y **por sustitución** (RD 1619/2012, art. 15, VERIFICADO).
- Contelva guarda `correctionMethod` y `correctsInvoiceId`, y calcula el efecto neto como el **último estado vigente** de la cadena (A-03, ADR-005). Una rectificativa por sustitución que no referencia a la original se rechaza.
- **Periodo de imputación** (art. 89.Cinco LIVA; A-21; VERIFICADO EN PARTE por el manual de IVA de la AEAT, el texto literal del artículo sigue PENDIENTE):
  - Si la rectificativa **aumenta** las cuotas por un error fundado de derecho o por una modificación de la base (art. 80), la diferencia va al periodo en que se rectifica.
  - Si las aumenta por **otras causas**, corresponde al periodo de devengo original, con aviso de diferencias y autoliquidación rectificativa.
  - Si las **reduce**, puede imputarse en el periodo de la rectificación o en los siguientes, hasta un año.
  - El motor necesita `correctionReason` para distinguir los casos.
- **Devoluciones** al cliente o del proveedor: movimientos `refundToCustomer` y `refundFromSupplier` en `Treasury`, vinculados a la rectificativa (A-23).

### 9.2 Autoliquidaciones

| Modelo | Vía de corrección | Estado | Fuente |
|---|---|---|---|
| **303** | Desde el **3T de 2024** (o septiembre de 2024 en liquidación mensual), la vía general es la **autoliquidación rectificativa** (art. 120.3 y 4 LGT en la redacción de la Ley 13/2023; art. 74 bis RIVA, introducido por el RD 117/2024; modelo aprobado por la Orden HAC/819/2024). Los periodos anteriores siguen el sistema previo (complementaria o solicitud de rectificación) | **VERIFICADO** | https://sede.agenciatributaria.gob.es/Sede/ayuda/manuales-videos-folletos/manuales-practicos/manual-iva-2025/capitulo-08-gestion-iva/modelo-303-autoliquidacion-rectificativa.html |
| **130** | **Complementaria** si sale un importe mayor; en otro caso, **solicitud de rectificación** (arts. 120.3 y 221.4 LGT). Las instrucciones vigentes del 130 no mencionan la autoliquidación rectificativa | VERIFICADO (instrucciones del 130, consultadas el 2026-10-23) | Instrucciones del 130 (URL de §6.1) |
| **115** | Sin confirmar. La interfaz **no nombra** la vía de corrección del 115 hasta que la confirme el asesor (R-09) | **PENDIENTE** [HUMANA · asesor] | — |

Los textos de la interfaz deben ir **por modelo** y figurar en el glosario. «Complementaria» para el 303 es un término desactualizado (A-14).

### 9.3 Cierre de periodos y lo declarado (ADR-003, D-03 bis) [HUMANA]

1. **`TaxFiling`**: por modelo (303, 130, 115) y periodo, guarda las casillas **declaradas**, la fecha y el origen. Es inmutable; una corrección es otra `TaxFiling` vinculada, con la vía propia de cada modelo (§9.2, R-09).
2. El motor usa **lo declarado** para las casillas que remiten a periodos anteriores. Si el recálculo difiere, muestra un **aviso de diferencias** con la vía de corrección **por modelo** (R-09): en el 303, «Puede que necesites una autoliquidación rectificativa»; en el 130, complementaria si resulta más a ingresar o solicitud de rectificación en otro caso; en el 115, sin nombrar la vía hasta que la confirme el asesor. Nunca reescribe el pasado.
3. **Cierre automático** por modelo al vencer el plazo, o antes si el usuario registra la presentación.
4. En un periodo bloqueado: los documentos nuevos o corregidos son *ajustes posteriores*. Las correcciones de transcripción solo caben mientras el periodo está abierto, como **revisión nueva con motivo**. Después, solo rectificativa o anulación registrada.
5. Sin desbloqueo en el MVP. `fiscalStartPeriod` en el alta: los periodos anteriores son solo de consulta (A-17).
6. Base legal de la técnica: el art. 29.2.j LGT admite la corrección **anotada**, no la sobrescritura.

---

## 10. Conservación documental (ADR-011, D-11 bis) [HUMANA · jurista]

| Fuente | Regla | Estado |
|---|---|---|
| LGT art. 66 | Prescripción de 4 años | VERIFICADO (https://www.boe.es/buscar/act.php?id=BOE-A-2003-23186) |
| LGT art. 67 | El plazo se cuenta desde el **fin del plazo de declaración** | VERIFICADO |
| LGT art. 70 | Las obligaciones formales duran mientras no prescriba el derecho a liquidar | VERIFICADO |
| LGT art. 66 bis.2 | 10 años para comprobar bases o deducciones pendientes de compensar | VERIFICADO |
| Código de Comercio art. 30 | 6 años desde el último asiento (empresarios). **Su aplicación al profesional no mercantil es dudosa** | VERIFICADO (art. 30.1: https://www.boe.es/buscar/act.php?id=BOE-A-1885-6627) / PENDIENTE (alcance) |
| AEAT | Conservación de facturas; bienes de inversión: regularización + 4 años | VERIFICADO: https://sede.agenciatributaria.gob.es/Sede/iva/facturacion-registro/facturacion-iva/obligacion-conservar-facturas.html |

**Fórmula única (A-26) [REC]:**

`retainUntil = max(31/12/(N+7); fin de regularización + 4 años; 31/12/(N+11) si el ejercicio generó compensaciones, rendimientos negativos o deducciones pendientes)`, más un **`legalHold`** manual que suspende la purga.

**Reglas [REC]:**
- **Durante el contrato:** una supresión RGPD solicitada antes de `retainUntil` provoca **bloqueo**, no borrado (art. 17.3.b RGPD; art. 32 LOPDGDD: https://www.boe.es/buscar/act.php?id=BOE-A-2018-16673, SUPUESTO en el detalle).
- **Al darse de baja** (D-11 bis): la obligación de conservar es **del autónomo**. Contelva entrega una **exportación completa y legible**, mantiene los datos un periodo de gracia configurable y después **los devuelve y suprime** (art. 28.3.g RGPD), salvo que una norma obligue a Contelva a conservarlos. Alternativa a validar: «archivo fiscal» como servicio, con instrucción expresa y duración (A-12). **Revisión por un jurista antes de M2.**
- **Purga técnica:** rol de BD `contelva_purge` separado; el trigger solo admite su `DELETE` si `retain_until < now()` y no hay `legalHold`.
- La IP y los datos de red de la auditoría van **fuera** de la cadena *hash*, con caducidad de 12 meses.

---

## 11. Digitalización de tickets

| # | Hallazgo | Estado | Fuente |
|---|---|---|---|
| D1 | La **digitalización certificada** con software **homologado por la AEAT** permite «prescindir de los originales en papel». La homologación la solicita el desarrollador y requiere normas técnicas, protocolos de seguridad y un **informe de auditoría informática independiente**. Solo para empresas establecidas o residentes en España. | VERIFICADO | Orden EHA/962/2007: https://www.boe.es/buscar/act.php?id=BOE-A-2007-7866 ; Resolución de 24/10/2007: https://www.boe.es/buscar/doc.php?id=BOE-A-2007-18911 |
| D2 | **Conclusión:** sin homologación, el autónomo **no puede destruir el ticket**; la foto es una copia de trabajo. | Conclusión sobre VERIFICADO | — |
| D3 | FAQ de la AEAT sobre homologación y captura móvil | PENDIENTE (no leída) | https://sede.agenciatributaria.gob.es/Sede/todas-gestiones/beneficios-fiscales-autorizaciones/facturacion-libros-registro/homologacion-software-digitalizacion-certificado-facturas_/preguntas-frecuentes.html |

**Decisiones (ADR-012) [REC]:**
- **Sin homologación** en el MVP: se reevalúa si hay demanda.
- Se sube el **original sin compresión** (máximo 15 MB) a través de la API, con validación por *magic bytes*, límite de píxeles y antivirus **en M2** (E-03). Se guarda el original cifrado y de acceso restringido y un derivado sin EXIF para el OCR. El SHA-256 se calcula en el servidor.
- **Aviso** de conservar el papel: una explicación en el primer uso y después la línea fija «Guarda el ticket en papel: la foto es una copia», más los términos de uso.
- **Afirmaciones prohibidas:** «tira tus tickets», «digitaliza y olvídate del papel» (§14).

---

## 12. Protección de datos (RGPD y LOPDGDD)

### 12.1 Roles y base jurídica [HUMANA · jurista]

| Datos | Rol de Contelva | Base | Estado |
|---|---|---|---|
| Cuenta, facturación del servicio, soporte, seguridad | Responsable | Contrato (art. 6.1.b) e interés legítimo para la seguridad | SUPUESTO |
| Datos fiscales **propios del autónomo** (persona física: ingresos, gastos, impuestos) | **Responsable** (revisado en R5, A-12) | Contrato, con política de conservación publicada | PLAUSIBLE (requiere jurista) |
| Datos de **clientes y proveedores personas físicas** que introduce el autónomo | **Encargado** (art. 28), con contrato de encargo y lista de subencargados | Instrucciones del responsable (el autónomo) | SUPUESTO |

El RRSIF exige además expresamente cumplir el RGPD y la LOPDGDD (RRSIF art. 7.a, VERIFICADO).

### 12.2 Evaluación de impacto (EIPD)

- **Obligatoria en la práctica:** concurren el criterio 4 de la lista de la AEPD (datos que permiten conocer la **situación financiera**) y el criterio 10 (**nuevas tecnologías**: OCR y LLM). Probablemente también el 8 (combinación de fuentes, con la banca en el futuro). La AEPD indica que con dos o más criterios hace falta EIPD «en la mayoría de los casos». VERIFICADO: https://www.aepd.es/documento/listas-dpia-es-35-4.pdf
- Contenido mínimo: OCR y LLM, transferencias, conservación (incluidas las respuestas crudas del proveedor, con propuesta de 90 días), telemetría en el navegador y dataset de evaluación. **Bloquea M2.**

### 12.3 Encargados y transferencias internacionales

- **Un solo extractor OCR** en producción (ADR-012), en **región UE**, con DPA (art. 28), **sin entrenamiento** y con borrado del resultado tras la extracción.
- Base del capítulo V: **EU-US Data Privacy Framework** si el proveedor está certificado, más **cláusulas contractuales tipo** como respaldo y evaluación del riesgo de la transferencia en la EIPD.
  - El Tribunal General desestimó el recurso Latombe (03/09/2025), pero hay casación pendiente ante el TJUE (**C-703/25 P**). SUPUESTO por fuentes secundarias; PENDIENTE en curia.europa.eu.
  - La inclusión de Azure Document Intelligence en el EU Data Boundary es PENDIENTE.
- El benchmark incluye **obligatoriamente** un proveedor con sede en la UE, y la conmutación queda documentada.
- La API directa de un LLM sin región UE **no es aceptable** como proveedor de producción.

### 12.4 Minimización y otros principios

- **Minimización en dos pasos** (art. 5.1.c y art. 25):
  1. la extracción solo envía la imagen derivada, sin EXIF ni datos del perfil;
  2. el LLM de texto recibe campos estructurados con IBAN, tarjeta, nombres de personas y NIF del destinatario enmascarados.
- **Dataset de evaluación:** tickets propios del equipo con consentimiento documentado, facturas de personas jurídicas y tickets sintéticos. Almacenamiento privado en la UE con borrado programado. Prohibido reutilizar datos de producción sin consentimiento específico.
- **Auditoría** con referencias seudónimas (IDs, nombres de campo y *hash* con sal), sin valores personales en claro.
- **Brechas:** notificación a la AEPD en 72 h (art. 33) y aviso al responsable sin dilación indebida (SUPUESTO; *runbook* en M2).
- **Datos reales:** nunca fuera de producción; la demo usa solo una cuenta de solo lectura con datos sintéticos, restaurada cada noche (ADR-014, E-03).

### 12.5 Comunicaciones electrónicas y cookies (LSSI)

- Solo la cookie de sesión, que es **estrictamente necesaria**.
- La analítica o el RUM con cookies o identificadores requiere consentimiento (art. 22.2 LSSI, SUPUESTO). Esto se decide en la EIPD (conflicto trasladado en R4).
- Las comunicaciones comerciales van desactivadas por defecto (art. 21 LSSI, SUPUESTO).
- Los correos de plazos fiscales son comunicaciones del servicio. Los recordatorios de cobro los envía el usuario desde su propio correo (`mailto:`).
- Información general del prestador (art. 10 LSSI) antes de M2.

### 12.6 Reglamento de IA

La extracción y la clasificación de gastos con revisión humana **no** son de alto riesgo (Anexo III). Aplican la explicabilidad de las sugerencias, la alfabetización en IA del art. 4 y la transparencia si se añade un asistente conversacional. SUPUESTO: https://eur-lex.europa.eu/eli/reg/2024/1689/oj

---

## 13. Accesibilidad legal

- **Ley 11/2023** (transpone la Directiva (UE) 2019/882, aplicable desde el 28/06/2025): las **microempresas que prestan servicios están exentas** (art. 3.3). Además, el ámbito de la ley son ciertos servicios **a consumidores**, y un SaaS B2B para autónomos no encaja claramente en el anexo. VERIFICADO (exención, vía resumen de búsqueda en boe.es: https://www.boe.es/buscar/act.php?id=BOE-A-2023-11022) / PENDIENTE (encaje exacto).
- **Conclusión:** no consta como obligación. Se adopta **WCAG 2.2 AA como objetivo voluntario** (ADR-015), con axe en CI. Hay que reevaluarlo si Contelva deja de ser microempresa o pasa a ofrecer servicios a consumidores.
- **ENS** (RD 311/2022): solo para el sector público y sus proveedores; **no aplica** (SUPUESTO). ENS e ISO/IEC 27001 se usan como referencia sin certificarse.

---

## 14. Comunicación del producto: afirmaciones prohibidas

Base: Ley 3/1991 de Competencia Desleal (arts. 5 y 7) y Código Civil (arts. 1101 y 1102). SUPUESTO, R5 §3.

**Prohibido en la interfaz, la documentación, el README del TFM y el marketing:**
- «Cumple VERI*FACTU», «homologado», «certificado por Hacienda», «software verificado».
- «Libros oficiales», «listo para presentar», «presenta tus impuestos», «sin errores».
- «Tira tus tickets», «digitaliza y olvídate del papel».
- «Evita sanciones», «garantizado», «tu gestor ya no hace falta».
- Cualquier cifra «a pagar» o «disponible» sin la palabra «estimado» (y sin la fecha del saldo, si lo hay).
- Dar por hecho el aplazamiento de VERI*FACTU a 2028.

**Antes de M2:**
- aviso legal y condiciones con limitación de responsabilidad por estimaciones (no cubre la negligencia grave);
- seguro de responsabilidad civil profesional y de ciberriesgo;
- registro de la versión de reglas aplicada en cada estimación.

---

## 15. Tabla final: requisito legal → fuente → módulo → prueba/evidencia → hito

| # | Requisito | Fuente (URL) | Módulo | Prueba / evidencia | Hito |
|---|---|---|---|---|---|
| L1 | No expedir facturas: sin PDF ni vista de factura, sin «Emitir», sin proformas, número libre | FAQ de ámbitos AEAT: https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/cuestiones-generales-ambitos-aplicacion.html | `Invoicing` | Test de contrato: ningún endpoint ni plantilla genera serie o número propios, el título «Factura» o un PDF de factura. E2E sin «Emitir» | M1 |
| L2 | Registro de factura emitida con adjunto o sistema de origen declarado, y `issueDate ≤ hoy` | D-01 bis; FAQ «Sistemas VERI*FACTU»: https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/sistemas-verifactu.html | `Invoicing` | Test de validación: sin adjunto ni origen → 422; fecha futura → 422 | M1 |
| L3 | Consulta escrita sobre SIF de hecho y art. 201 bis | LGT art. 201 bis: https://www.boe.es/buscar/act.php?id=BOE-A-2003-23186 | Producto / legal | Consulta y respuesta archivadas | M2 |
| L4 | Inalterabilidad y trazabilidad (art. 29.2.j; art. 201 bis.1.d–e) | LGT (URL de L3) | `Invoicing`, `Expenses`, `Treasury`, auditoría | SQL directo con el rol de la aplicación → `42501`; revisiones con motivo; verificador de la cadena de auditoría | M1 |
| L5 | Un NIF = un tenant activo (art. 201 bis.1.a) | LGT (URL de L3) | `Accounts` | Test: alta de un segundo tenant con un NIF activo → rechazo | M1 |
| L6 | Borradores visibles y anexo de no confirmados en la exportación (art. 201 bis.1.b) | LGT (URL de L3) | `Invoicing`, `Expenses`, `Taxation` | Test: un borrador de más de 30 días aparece en la bandeja; la exportación incluye el anexo | M1 |
| L7 | Cierre automático por modelo; `TaxFiling` inmutable; aviso de diferencias; sin reescritura del pasado | Instrucciones del 130: https://sede.agenciatributaria.gob.es/Sede/impuestos-tasas/impuesto-sobre-renta-personas-fisicas/modelo-130-irpf______esionales-estimacion-directa-fraccionado_/instrucciones.html ; LGT 29.2.j | `Taxation` | TC-35/36/37 (registro tardío y compensación declarada); periodo vencido sin marcar → revisión 409; prueba concurrente con `pg_advisory_xact_lock` | M1 |
| L8 | Textos de corrección por modelo (autoliquidación rectificativa del 303) | Manual de IVA 2025: https://sede.agenciatributaria.gob.es/Sede/ayuda/manuales-videos-folletos/manuales-practicos/manual-iva-2025/capitulo-08-gestion-iva/modelo-303-autoliquidacion-rectificativa.html | Frontend, `Taxation` | Revisión del glosario por Fiscal; test de texto en el aviso de diferencias | M1 |
| L9 | Rectificativas por diferencias y por sustitución; devoluciones | RD 1619/2012 art. 15: https://www.boe.es/buscar/act.php?id=BOE-A-2012-14696 | `Invoicing`, `Treasury` | TC-13 y TC-13S, rectificativa sobre rectificativa, pruebas de propiedad de las devoluciones | M1 |
| L10 | Duplicados de facturas emitidas registradas (número normalizado, NIF emisor y ejercicio) | D-12 bis; RD 1619/2012 art. 6 | `Invoicing` | Test: «1/2026» y «2026-001» del mismo emisor → bloqueo con salida «es otra factura» | M1 |
| L11 | Perfil fiscal cerrado: bloqueo de los perfiles no soportados (incluidas la casilla 16 y el criterio de cobros y pagos) | LIVA; RIRPF: https://www.boe.es/buscar/act.php?id=BOE-A-2007-6820 | `Accounts` | TC-19 ampliado; E2E de alta bloqueada | M1 |
| L12 | Motor 303 y 130 con reglas versionadas por `scope` y `sourceUrl`; cambios solo por PR con caso *golden* | Instrucciones del 303 y del 130 (URLs de §5.1 y §6.1) | `Taxation` | Batería TC firmada por un asesor colegiado; job «fiscal-change-without-case» | M1 (borrador) / M2 (firmada) |
| L13 | Ticket sin NIF o sin cuota desglosada → IVA deducible 0 % | RD 1619/2012 art. 7.2 | `Taxation`, `Expenses` | TC-07 | M1 |
| L14 | Fecha efectiva de pago | RD 238/2026 art. 10: https://www.boe.es/buscar/doc.php?id=BOE-A-2026-7295 | `Treasury` | Test: `paymentDate` es la fecha real; un anticipo no cuenta como pago | M1 |
| L15 | Vocabulario EN 16931 | RD 238/2026; Orden HAC/1028/2026: https://www.boe.es/buscar/doc.php?id=BOE-A-2026-20587 | `Invoicing`, `Expenses` | Mapa BT-xx revisado | M1 |
| L16 | Conservación con `retainUntil` y `legalHold`; bloqueo ante supresión | LGT 66, 66 bis, 67 y 70; AEAT: https://sede.agenciatributaria.gob.es/Sede/iva/facturacion-registro/facturacion-iva/obligacion-conservar-facturas.html | `BuildingBlocks`, documentos | Casos límite de la fórmula; la purga respeta `legalHold`; el rol `contelva_purge` es el único con `DELETE` | M1 (cálculo) / M2 (purga) |
| L17 | Baja: exportación completa, periodo de gracia, devolución y supresión | RGPD art. 28.3.g: https://eur-lex.europa.eu/eli/reg/2016/679/oj | `Accounts` | E2E de la exportación (ZIP con manifiesto SHA-256); dictamen del jurista | M2 |
| L18 | Papel como justificante; sin homologación; aviso en la interfaz | Orden EHA/962/2007: https://www.boe.es/buscar/act.php?id=BOE-A-2007-7866 | `Expenses` (UI) | E2E de presencia del aviso; texto en los términos de uso | M1 |
| L19 | Original fiel y derivado sin EXIF; antivirus | Ídem (valor probatorio, SUPUESTO); RGPD art. 32 | `Expenses`, almacenamiento | Test SHA-256 original = subido; derivado sin EXIF; EICAR → rechazo | M1 |
| L20 | EIPD | RGPD art. 35; lista de la AEPD: https://www.aepd.es/documento/listas-dpia-es-35-4.pdf | Transversal | EIPD aprobada | M2 |
| L21 | Roles RGPD, contrato de encargo y lista de subencargados | RGPD art. 28 (URL de L17) | `Accounts` | Dictamen del jurista; aceptación con versión y fecha; página de subencargados | M2 |
| L22 | Transferencias internacionales | RGPD cap. V (URL de L17) | `Expenses` (OCR) | Inventario de proveedores con región, base y evaluación de riesgo; test de *endpoint* en la UE | M2 |
| L23 | Minimización en IA en dos pasos | RGPD arts. 5.1.c y 25 | `Expenses` (IA) | Test: el *prompt* del paso 2 no contiene campos excluidos; la imagen va sin EXIF | M1 |
| L24 | Seguridad del tratamiento: aislamiento de tenant y RLS antes de tener datos reales | RGPD art. 32; OWASP Top 10:2025: https://top10.owasp.org/2025 ; ASVS 5.0: https://asvs.owasp.org/ | Transversal | Tests BOLA por endpoint (M1); RLS (M1 si pasa el spike, obligatoria en M2, ADR-009); gates de CI | M1 / M2 |
| L25 | Brechas en 72 h | RGPD arts. 33–34 | Operaciones | *Runbook* y simulacro | M2 |
| L26 | Cookies y comunicaciones comerciales | LSSI arts. 21 y 22.2 (SUPUESTO) | Frontend, `Notifications` | Test: sin cookies no esenciales sin consentimiento; comunicaciones comerciales desactivadas por defecto | M1 |
| L27 | Aviso legal (LSSI art. 10), limitación de responsabilidad y seguros | LSSI; Código Civil arts. 1101–1102 (SUPUESTO) | Producto | Documentos publicados; pólizas | M2 |
| L28 | Afirmaciones prohibidas | Ley 3/1991 (SUPUESTO); R5 §3 | Frontend, README | Lista de denegación de textos revisada en PR; revisión del README | M1 |
| L29 | Accesibilidad voluntaria | Ley 11/2023 art. 3.3: https://www.boe.es/buscar/act.php?id=BOE-A-2023-11022 | Frontend | axe sin violaciones *serious* ni *critical*; WCAG 2.2 AA | M1 |
| L30 | Vigilancia normativa (plazos de VERI*FACTU y factura electrónica) | RDL 15/2025: https://www.boe.es/buscar/act.php?id=BOE-A-2025-24446 ; nota de Hacienda del 05/10/2026 | Producto | Acta trimestral; control del BOE antes del 01/01/2027 | Continuo |
| L31 | Registro VERI*FACTU: SHA-256 en una cadena por obligado, QR y declaración responsable por versión | RRSIF: https://www.boe.es/buscar/act.php?id=BOE-A-2023-24840 ; Orden HAC/1177/2024: https://www.boe.es/buscar/act.php?id=BOE-A-2024-22138 ; FAQ de *hash* y trazabilidad (§3.2) | `Invoicing` (F2) | Vectores oficiales; prueba concurrente de la cadena; portal de pruebas de la AEAT; declaración versionada con el *tag* de la release | F2 |
| L32 | Factura electrónica: emisión y recepción en UBL; estados y pago | RD 238/2026; Orden HAC/1028/2026 | `Invoicing`, `Treasury` (F2) | Validación del esquema UBL; pruebas con la SPFE | F2 |

---

## 16. Decisiones legales críticas para aprobación humana (priorizadas)

1. **[CRÍTICA] ADR-001: opción (c) «solo registro»**, con las condiciones C1–C9 de §3.4. Sin emisión ni proformas en el MVP; emisión convergente en el 1S de 2028, con la opción (d) como contingencia.
2. **[CRÍTICA] Consulta escrita** (AEAT o asesor colegiado) con las preguntas literales de §3.4. Se envía ya y bloquea M2.
3. **[CRÍTICA] Jurista antes de M2:** roles RGPD (§12.1), conservación tras la baja y art. 28.3.g (§10, ADR-011).
4. **Asesor fiscal colegiado** que firme la batería de casos y resuelva:
   - la imputación de la retención en el 130;
   - el IVA de los suministros de la vivienda;
   - los tickets en el IRPF;
   - el porcentaje de difícil justificación de 2026;
   - el criterio de devengo en servicios continuados o sin fecha de operación (la regla general, devengo en la prestación, está verificada);
   - el redondeo.

   Presupuesto estimado de 1.500–5.000 € (SUPUESTO de Producto).
5. **ADR-003:** cierre automático por modelo, `TaxFiling` y política de corrección.
6. **ADR-004:** perfil fiscal de M1 y sus bloqueos, incluida la inversión del sujeto pasivo de proveedores no UE (ver Observaciones).
7. **ADR-012:** proveedor de OCR (hiperescalador con región UE, DPA, DPF más cláusulas tipo, frente a un proveedor europeo) y origen del dataset de evaluación.
8. **ADR-009:** nunca datos reales sin RLS.
9. **Objetivo del proyecto:** si habrá producción con datos reales (activa M2: EIPD, contrato de encargo, aviso legal, seguros y ASVS L2).

---

## 17. Observaciones para el coordinador

1. **D-01 bis es correcto, y mi R1 lo subestimó.** En R1 (H2) cité el art. 201 bis como si solo afectara a los SIF, cuando su texto dice «procesos contables, de facturación o de gestión». Corregido en §3.1 y §3.4.
2. **A-11 de R5 es parcialmente inexacto.** La FAQ de **ámbitos** no trata expresamente el software de solo registro, pero la FAQ **«Sistemas VERI*FACTU»** sí trata las «aplicaciones que contabilizan las facturas importadas de un sistema VERI*FACTU» y las sujeta solo al art. 29.2.j (URL en L2). El hueco real son las facturas expedidas **a mano o en papel**. Recomiendo citar esa FAQ en ADR-001 y en `17-referencias-verificadas.md`.
3. **D-11 bis y A-12:** D-11 bis apoya la supresión al darse de baja en el art. 28.3.g, que solo rige si Contelva es **encargado**. Para los datos fiscales propios del autónomo, R5 (A-12) propone que Contelva sea **responsable**. En ese caso la base sería la limitación del plazo de conservación (art. 5.1.e) y el art. 17, no el art. 28.3.g. El resultado práctico es el mismo (devolver y suprimir), pero el ADR debe recoger los dos fundamentos.
4. **D-04 sin «bis»:** el texto «efecto neutro en 303» de la inversión del sujeto pasivo recibida quedó corregido en R5 (A-22: solo es neutro si el gasto es 100 % deducible), pero r5-resolucion no lo recoge, ni decide sobre los proveedores **no UE** (SaaS de EE. UU. en USD). Además, el recorte de R5 §4 proponía **bloquear** la inversión del sujeto pasivo, el RECC del proveedor y el 115 en M1, y la resolución no se pronuncia. Hace falta una decisión explícita en ADR-004. *→ Resuelta por R-10: en M1-mínimo se bloquea toda la ISP recibida; en M1 completo solo proveedores UE con gasto 100 % afecto; lo parcial y los proveedores no UE, bloqueados con explicación hasta M2.*
5. **Coherencia de la fórmula de conservación:** se usa la de `r3-fiscal.md` §2.9 (suelo N+7 y ampliación a 31/12 de N+11), que coincide con D-11 y D-11 bis. El «N+6» de mi R3 queda superado.

---

## Revisión fiscal (2026-10-23)

Revisión del agente fiscal sobre la parte fiscal del documento. Solo se corrigen errores factuales o incoherencias con `r3-fiscal.md`, `r5-resolucion-coordinador.md` y `17-referencias-verificadas.md`. No se ha tocado el estilo ni la parte legal.

| # | Sección | Cambio | Evidencia |
|---|---|---|---|
| 1 | §0 punto 3; §1 (fila de 2029); §4 E4 | Las fechas de 2027, 2028 y 2029 pasan a figurar como **calculadas** a partir de la entrada en vigor de la Orden HAC/1028/2026 (06/10/2026) y de las DT 2.ª y 3.ª y la DF 4.ª del RD 238/2026. La orden no las enumera. La de 2029 se marca como aproximada. | Lectura de BOE-A-2026-20587 y BOE-A-2026-7295 (ver `17`, §3) |
| 2 | §4 E3 | «4 días hábiles» pasa a «4 días naturales, sin contar sábados, domingos ni festivos nacionales» (arts. 10.3 y 12.3 del RD 238/2026). | BOE-A-2026-7295 |
| 3 | §5.1, devengo | Pasa de PLAUSIBLE a **VERIFICADO**: en servicios, el IVA se devenga cuando se presta el servicio y se declara en ese periodo aunque la factura se expida en el mes siguiente. El texto literal del art. 75 sigue PENDIENTE. | Manual de IVA 2025 de la AEAT |
| 4 | §5.3, `accrualDate` | Se mantiene `operationDate ?? issueDate`, con aviso cuando no hay `operationDate` y la expedición cae en el mes siguiente al cierre de un trimestre. Se deja constancia de que prevalece sobre D-05 bis, que toma la expedición por defecto. | Igual que la fila 3; observación 1 de `17` |
| 5 | §6.1, difícil justificación | Se sustituye «2026: fuentes contradictorias». El art. 30 del RIRPF vigente fija el 5 % sin disposición transitoria para 2026; el 7 % es de campañas anteriores. Queda pendiente la confirmación del asesor. | BOE-A-2007-6820 (consultado hoy) |
| 6 | §6.1, exención del 130 | A-29 pasa de PLAUSIBLE a **VERIFICADO**: en el inicio de actividad se mide el porcentaje del propio periodo (art. 109.5 del RIRPF). | BOE-A-2007-6820 |
| 7 | §8, QR VERI*FACTU | A-20 pasa de PLAUSIBLE a **VERIFICADO**: la retención no forma parte del registro, y `ImporteTotal` = bases + cuotas + recargo. Se sustituye la fuente secundaria por la FAQ oficial. | FAQ de la AEAT, registros de alta |
| 8 | §9.1, imputación de rectificativas | Se precisa A-21: los aumentos por error fundado de derecho o por modificación de la base van al periodo de la rectificación; los demás aumentos, al periodo original; las minoraciones, al periodo de la rectificación o a los siguientes durante un año. Se añade `correctionReason`. | Manual de IVA de la AEAT (VERIFICADO EN PARTE; el art. 89.Cinco literal sigue PENDIENTE) |
| 9 | §9.2, modelo 130 | Se re-verifica que el 130 se corrige con complementaria o solicitud de rectificación (arts. 120.3 y 221.4 LGT) y que **no** consta la autoliquidación rectificativa. Por tanto, el aviso de diferencias de §9.3 («autoliquidación rectificativa») solo vale para el 303 y debe redactarse **por modelo**. | Instrucciones del 130 (consultadas hoy) |
| 10 | §10, Código de Comercio | La fuente pasa de la «página de la AEAT» al propio art. 30.1 en el BOE. | BOE-A-1885-6627 |
| 11 | §16, decisiones | «Criterio de devengo en servicios» se acota a los servicios continuados o sin fecha de operación, porque la regla general ya está verificada. | Igual que la fila 3 |

**Sin cambio, pero señalado:**
- §5.2, proveedores **no UE** (SaaS de EE. UU.): como criterio fiscal, el servicio B2B se localiza en España (art. 69 LIVA) y el destinatario empresario es sujeto pasivo por inversión (art. 84.Uno.2.º). Por tanto, la mecánica de la estimación sería la misma que con los de la UE, pero **sin ROI ni 349**. Es SUPUESTO, porque esos artículos no se han leído hoy en el BOE. La decisión de incluirlo en M1 corresponde a ADR-004 (observación 4 de Legal).
- §6.1, minoración: las instrucciones del 130 confirman que, sin actividad el año anterior, «se considerará que la cuantía de los rendimientos netos del ejercicio anterior son cero». Los 100 € son la consecuencia de aplicar la tabla.
- §12 y la parte legal no se han revisado. Detalle menor: el art. 32 de la LOPDGDD, marcado como SUPUESTO en §10, quedó VERIFICADO en `17` (lo decide Legal).
