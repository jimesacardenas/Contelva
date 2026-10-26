# 17 · Referencias verificadas
> Proyecto: **Contelva**. Fase: planificación (sin código). Fecha: 2026-10-23.
> Autor: fiscal (comité). Estado: **pendiente de aprobación humana**.
> Fuentes de planificación: decisiones vigentes y trazabilidad en `16-decisiones-arquitectonicas.md`; fuentes externas verificadas en `17-referencias-verificadas.md`.

Este documento recoge **todas** las URL y lecciones del máster citadas en las rondas R1 a R5 del debate: 204 URL distintas, extraídas automáticamente de los ficheros `r*.md`, más 6 fuentes oficiales nuevas añadidas en la verificación de esta redacción. Están deduplicadas y agrupadas por tema. No incluye las citas de los entregables 01–16, que se redactan en paralelo; sus autores deben citar desde aquí.

## Cómo leer las tablas

**Estado:**
- **VERIFICADO (R, fecha)**: el experto que la cita la consultó en la fuente indicada el 2026-10-23.
- **VERIFICADO (redacción, 2026-10-23)**: además se ha **vuelto a comprobar** con WebFetch o búsqueda en la fuente oficial (BOE, sede de la AEAT, EUR-Lex) durante esta redacción.
- **SECUNDARIA**: blog, prensa, consultora, foro o comparador. No sustituye a la fuente oficial y nunca basta para una regla fiscal o legal.
- **PENDIENTE**: no se pudo leer la fuente, o el dato que se le atribuye no consta en ella.

Los textos consolidados del BOE son informativos y no tienen valor jurídico oficial. Ninguna referencia de este documento implica afirmar que Contelva cumpla una norma.

**Citada por:**
- `Arq`: arquitectura-dotnet.
- `Fis`: fiscal.
- `Front`: frontend-angular.
- `IA`: ia-ocr.
- `Leg`: legal-seguridad.
- `Prod`: producto-benchmark.
- `QA`: qa-fiabilidad.
- `UX`: ux-gui.
- `AudFL`: r5-auditoria-fiscal-legal.
- `AudT`: r5-auditoria-tecnica.
- `Red`: nueva, añadida en esta redacción.
- R1 a R3: ronda en que se citó.

---

## 1. Normativa fiscal: IVA, IRPF, LGT, censo y modelos

| Título | URL | Qué respalda | Estado | Citada por |
|---|---|---|---|---|
| Ley 37/1992 del IVA (texto consolidado) | https://www.boe.es/buscar/act.php?id=BOE-A-1992-28740 | Ámbito territorial, localización de servicios (art. 69), inversión del sujeto pasivo (art. 84), deducción (art. 97). | **PENDIENTE** en esos artículos concretos. El consolidado HTML del BOE se corta hacia la mitad de la ley y el PDF consolidado no es legible con la herramienta. El devengo (art. 75) y las rectificaciones (art. 89) se han verificado por el manual de la AEAT (filas «Red» de esta tabla) | Fis R1 |
| Ley 35/2006 del IRPF (consolidada) | https://www.boe.es/buscar/act.php?id=BOE-A-2006-20764 | Art. 30.2.4ª: tope de 2.000 € en gastos de difícil justificación. Art. 30.2.5ª: seguro de enfermedad de 500 € por persona, suministros al 30 % de la parte afecta, manutención pagada por medios electrónicos. | VERIFICADO (Fis R1, 2026-10-23) | Fis R1 |
| RD 439/2007, Reglamento del IRPF (consolidado) | https://www.boe.es/buscar/act.php?id=BOE-A-2007-6820 | Art. 30: difícil justificación al **5 %** con tope de 2.000 €. Art. 95.1: retención del 15 %, o del 7 % en el inicio de actividad. Art. 100: alquiler al 19 %. Art. 109: regla del 70 %; en el inicio de actividad se mide **sobre el propio periodo** (109.5). Art. 110: 20 %, 4/3/2 % y minoración del 110.3.c. Art. 111: plazos. | VERIFICADO (redacción, 2026-10-23: arts. 30, 95, 100, 109.2 y 109.5, 110 y 111) | Fis R1 |
| Ley 58/2003 General Tributaria (consolidada) | https://www.boe.es/buscar/act.php?id=BOE-A-2003-23186 | Art. 29.2.j: los sistemas contables, de facturación o de gestión deben ser íntegros e inalterables. Art. 201 bis: sanciones. Art. 66 bis.2: 10 años para comprobar compensaciones o deducciones pendientes. Art. 68.1.c: interrupción de la prescripción. Arts. 66, 67 y 70: prescripción y conservación. | VERIFICADO (Leg R1; AudFL R5). Arts. 66 bis.2 y 68.1.c re-verificados (redacción, 2026-10-23). **Art. 70.3: PENDIENTE** (no leído) | Leg R1/R3, AudFL |
| RD 1619/2012, Reglamento de facturación (consolidado) | https://www.boe.es/buscar/act.php?id=BOE-A-2012-14696 | Art. 4: simplificada hasta 400 €, o 3.000 € en ciertos sectores. Art. 6.1.a: series y serie específica para rectificativas. Art. 7.2: simplificada cualificada (NIF del destinatario y cuota desglosada). Art. 10: **no regula el redondeo**. Art. 11: expedición, hasta el día 16 si el destinatario es empresario. Art. 12: cuota en euros. Art. 15: rectificativas en un plazo de 4 años. | VERIFICADO (Fis R1; QA R1) | Fis R1, QA R1, Leg R3 |
| Real Decreto de 22/08/1885, Código de Comercio (consolidado) | https://www.boe.es/buscar/act.php?id=BOE-A-1885-6627 | Art. 25.1: contabilidad del **empresario**. Art. 30.1: conservación durante 6 años **desde el último asiento**. | VERIFICADO (redacción, 2026-10-23). Que se aplique al profesional no mercantil: **PENDIENTE** (jurista) | Red |
| Orden HAC/1526/2024 (BOE-A-2025-410): supresión del modelo 037 | https://www.boe.es/boe/dias/2025/01/09/pdfs/BOE-A-2025-410.pdf | El 037 queda suprimido desde el 03/02/2025; todo pasa al 036. | VERIFICADO (Fis R1) | Fis R1 |
| Orden HAC/27/2026 (BOE-A-2026-1761) | https://www.boe.es/buscar/doc.php?id=BOE-A-2026-1761 | Modifica los modelos 303 y 390 y los libros de IVA (combustibles). Muestra que los formatos cambian cada año. | VERIFICADO (Fis R1) | Fis R1 |
| Directiva (UE) 2020/285 (franquicia de IVA) | https://eur-lex.europa.eu/eli/dir/2020/285/oj/spa | Régimen de franquicia. **No transpuesta en España** (no se encuentra norma en el BOE). | VERIFICADO (Fis R1: existe la directiva; la ausencia de transposición se comprobó buscando en el BOE) | Fis R1 |
| AEAT: tipos impositivos del IVA | https://sede.agenciatributaria.gob.es/Sede/iva/calculo-iva-repercutido-clientes/tipos-impositivos-iva.html | Tipos del 21, 10, 4 y 0 %. | VERIFICADO (Fis R1) | Fis R1/R2 |
| AEAT: tabla de tipos de IVA 2026 (PDF) | https://sede.agenciatributaria.gob.es/static_files/Sede/Tema/IVA/IVA_reperc/Tipos_IVA_2026_26_02_2026.pdf | Tipos de 2026 y rebajas temporales. | VERIFICADO (Fis R1). Fechas de fin de la rebaja: **PENDIENTE** (dos versiones de la AEAT no coinciden) | Fis R1 |
| AEAT: medidas del RDL 7/2026 | https://sede.agenciatributaria.gob.es/Sede/todas-noticias/2026/marzo/23/medidas-materia-tributacion.html | Rebaja temporal del 21 al 10 % (energía) hasta el 30/06/2026. | VERIFICADO (Fis R1) | Fis R1 |
| AEAT: folleto, actividades exentas | https://sede.agenciatributaria.gob.es/Sede/ayuda/manuales-videos-folletos/manuales-practicos/folleto-actividades-economicas/5-impuesto-sobre-valor-anadido/5_1-actividades-exentas-iva.html | Exenciones del art. 20 y que no dan derecho a deducir. | VERIFICADO (Fis R1) | Fis R1 |
| AEAT: manual de IVA 2025, exenciones médicas y sanitarias | https://sede.agenciatributaria.gob.es/Sede/ayuda/manuales-videos-folletos/manuales-practicos/manual-iva-2025/capitulo-03-entregas-realizadas-empresarios-profesionales/entregas-bienes-servic-realizadas-empresarios-profesionales/operaciones-exentas/exenciones-operaciones-interiores/exenciones-operaciones-medicas-sanitarias.html | Asistencia sanitaria exenta solo con finalidad terapéutica; quiénes cuentan como profesionales sanitarios. | VERIFICADO (Fis R1) | Fis R1 |
| AEAT: manual de IVA 2025, devengo en entregas y servicios | https://sede.agenciatributaria.gob.es/Sede/ayuda/manuales-videos-folletos/manuales-practicos/manual-iva-2025/capitulo-04-sujetos-pasivos-repercusion-impositivo/cuando-se-producen-operaciones-efectos-devengo/entregas-bienes-prestaciones-servicios-devengo.html | Un servicio devenga el IVA **cuando se presta**; los anticipos lo devengan al cobrarse; los servicios continuados de más de un año, a 31/12. La factura a un empresario puede expedirse hasta el día 15 del mes siguiente, pero el IVA se declara en el periodo de devengo. | VERIFICADO (redacción, 2026-10-23, por búsqueda acotada a la sede) | Red |
| AEAT: ¿en qué momento repercuto el IVA? | https://sede.agenciatributaria.gob.es/Sede/iva/calculo-iva-repercutido-clientes/que-momento-tengo-que-repercutir-iva.html | Igual que la fila anterior (preguntas frecuentes 2-6, 2-7 y 2-9). | VERIFICADO (redacción, 2026-10-23, por búsqueda acotada a la sede) | Red |
| AEAT: manual de IVA 2025, facturas de rectificación | https://sede.agenciatributaria.gob.es/Sede/ayuda/manuales-videos-folletos/manuales-practicos/manual-iva-2025/capitulo-10-obligac-formales-suj-registro/obligaciones-materia-facturacion/facturas-rectificacion.html | Imputación de las rectificaciones. Un aumento por error fundado de derecho o por modificación de la base va al periodo de la rectificación; los demás aumentos no. Una minoración puede imputarse en el periodo de la rectificación o en los siguientes durante un año. | VERIFICADO (redacción, 2026-10-23, por búsqueda acotada a la sede; contrastar con el art. 89.Cinco de la LIVA) | Red |
| AEAT: criterio de caja | https://sede.agenciatributaria.gob.es/Sede/iva/regimenes-tributacion-iva/criterio-caja.html | Requisitos: 2 M€ de volumen y 100.000 € de cobros en efectivo. | VERIFICADO (Fis R1) | Fis R1 |
| AEAT: criterio de caja, contenido del régimen | https://sede.agenciatributaria.gob.es/Sede/iva/regimenes-tributacion-iva/criterio-caja/contenido-regimen.html | Devengo al cobro o a 31/12 del año siguiente. El destinatario deduce en el **pago total o parcial**. | VERIFICADO (Fis R1/R3) | Fis R1/R3 |
| AEAT: instrucciones del 303 (2026) | https://sede.agenciatributaria.gob.es/Sede/todas-gestiones/impuestos-tasas/iva/modelo-303-iva-autoliquidacion_/instrucciones-2026.html | Plazos: 1–20 de abril, julio y octubre y 1–30 de enero. Casillas de criterio de caja, recargo, régimen simplificado y prorrata. No hay regla de redondeo. | VERIFICADO (Fis R1) | Fis R1/R2, UX R2 |
| AEAT: manual de IVA 2025, autoliquidación rectificativa del 303 | https://sede.agenciatributaria.gob.es/Sede/ayuda/manuales-videos-folletos/manuales-practicos/manual-iva-2025/capitulo-08-gestion-iva/modelo-303-autoliquidacion-rectificativa.html | Desde el 3T de 2024 (o septiembre de 2024 si es mensual), es la vía general para corregir el 303: Ley 13/2023, RD 117/2024 (art. 74 bis del RIVA) y Orden HAC/819/2024. En periodos anteriores siguen la complementaria y la solicitud de rectificación. | VERIFICADO (redacción, 2026-10-23). Cierra el pendiente de URL de D-03 bis | AudFL |
| AEAT: instrucciones del modelo 130 | https://sede.agenciatributaria.gob.es/Sede/impuestos-tasas/impuesto-sobre-renta-personas-fisicas/modelo-130-irpf______esionales-estimacion-directa-fraccionado_/instrucciones.html | Casillas 01–19. La 02 incluye la difícil justificación en la modalidad simplificada. La 05 suma los 07 positivos. La 06 son las retenciones **soportadas**. La 12 nunca es negativa. La 15 arrastra los 19 negativos. | VERIFICADO (Fis R3, 2026-10-23) | Fis R3, AudFL |
| AEAT: ayuda de la Renta 2025, difícil justificación | https://sede.agenciatributaria.gob.es/Sede/Ayuda/25Presentacion/100/7_4_2.html | 5 % con tope de 2.000 € en el ejercicio 2025. | VERIFICADO (Fis R1) | Fis R1 |
| AEAT: ayuda de la Renta 2023, difícil justificación | https://sede.agenciatributaria.gob.es/Sede/Ayuda/23Presentacion/100/7_4_2.html | Muestra el 7 %, que corresponde a una **campaña anterior**. | VERIFICADO (existe), pero **no aplica** a 2026 | AudFL |
| AEAT: ¿qué me puedo deducir? | https://sede.agenciatributaria.gob.es/Sede/iva/que-iva-soportado-puedo-deducir/que-puedo-deducir.html | Vehículos de turismo: presunción de afectación del 50 % para el IVA. | VERIFICADO (Fis R1) | Fis R1 |
| AEAT: identificación ROI, VIES y NIF-IVA | https://sede.agenciatributaria.gob.es/Sede/iva/iva-operaciones-comercio-exterior/identificacion-realizar-operaciones-otros-empresarios-ue.html | Alta en el ROI mediante el 036 para operar dentro de la UE. | VERIFICADO (Fis R1/R2) | Fis R1/R2 |
| AEAT: instrucciones del modelo 349 (PDF) | https://sede.agenciatributaria.gob.es/static_files/Sede/Procedimiento_ayuda/GI28/instr_mod_349.pdf | Operaciones intracomunitarias: clave «S» para servicios y periodicidad trimestral hasta 50.000 €. | VERIFICADO (Fis R1/R2) | Fis R1/R2 |
| AEAT: folleto, modelo 347 | https://sede.agenciatributaria.gob.es/Sede/ayuda/manuales-videos-folletos/manuales-practicos/folleto-actividades-economicas/8-declaraciones-informativas/8_2-declaracion-anual-operaciones-terceros-347.html | Umbral de 3.005,06 € con IVA incluido; se presenta en febrero. | VERIFICADO (Fis R1) | Fis R1 |
| AEAT: libro registro en soporte electrónico | https://sede.agenciatributaria.gob.es/Sede/iva/facturacion-registro/libros-registro-iva/libro-registro-soporte-electronico.html | Libros del IRPF (Orden HAC/773/2019) y su compatibilidad con los de IVA. | VERIFICADO (Fis R1). Diseño de registro: **PENDIENTE** | Fis R1 |
| AEAT: obligación de conservar las facturas | https://sede.agenciatributaria.gob.es/Sede/iva/facturacion-registro/facturacion-iva/obligacion-conservar-facturas.html | 4 años desde el fin del plazo de declaración; regularización más 4 años; conservación mercantil de 6 años. | VERIFICADO (Fis R1/R2; Leg R3) | Fis R1/R2, Leg R3 |
| AEAT: facturas rectificativas | https://sede.agenciatributaria.gob.es/Sede/iva/facturacion-registro/facturacion-iva/facturas-rectificativas.html | Plazo de 4 años y uso de la simplificada como rectificativa. | VERIFICADO (Fis R1) | Fis R1 |
| AEAT: noticia sobre la modificación de las declaraciones censales | https://sede.agenciatributaria.gob.es/Sede/todas-noticias/2025/enero/9/orden-ministerial-modificacion-declaraciones-censales.html | Supresión del 037. | VERIFICADO (Fis R1) | Fis R1 |
| TEAC, RG 2233/2022, de 26/11/2024 (resumen en Iberley) | https://www.iberley.es/resoluciones/resolucion-teac-00-02233-2022-00-00-26-11-2024-11672017 | Redondeo: lo fija cada Estado miembro. En ventas con precio IVA incluido, el redondeo es coherente sobre el total. **No es doctrina vinculante** (art. 239 LGT). | SECUNDARIA. Varias fuentes concordantes (Iberley, fiscal-impuestos.com, Conversoria); el texto íntegro de DYCTEA no se ha leído | Fis R1 |
| Bankinter: novedades de la Renta para autónomos | https://www.bankinter.com/blog/finanzas-personales/novedades-renta-autonomos | 5 % de difícil justificación en 2026 y 10 % en ciertas actividades de Ceuta. | SECUNDARIA. Coincide con el art. 30 del RIRPF vigente, re-verificado (5 %, sin disposición transitoria para 2026) | AudFL |
| Raíces genéricas: sede de la AEAT y BOE | https://sede.agenciatributaria.gob.es · https://www.boe.es | Citadas como «seguimiento» o «verificar en». No respaldan ninguna afirmación concreta. | No aplica | Fis R1, IA R1 |

## 2. Facturación y VERI*FACTU (RD 1007/2023)

| Título | URL | Qué respalda | Estado | Citada por |
|---|---|---|---|---|
| RD 1007/2023 (RRSIF, consolidado) | https://www.boe.es/buscar/act.php?id=BOE-A-2023-24840 | Ámbito: autónomos y productores (art. 3); requisitos (art. 8); hash y firma (art. 12); declaración responsable (art. 13); VERI*FACTU (art. 16). | VERIFICADO (Leg R1/R3) | Leg R1/R3 |
| Orden HAC/1177/2024 (especificaciones técnicas) | https://www.boe.es/buscar/act.php?id=BOE-A-2024-22138 · https://www.boe.es/diario_boe/txt.php?id=BOE-A-2024-22138 | Art. 20.1.b: leyenda «Factura verificable en la sede electrónica de la AEAT» o «VERI*FACTU». Art. 21: QR ISO/IEC 18004 de entre 30×30 y 40×40 mm, nivel M, con **NIF del emisor, serie y número, fecha e «importe total de la factura»**. Art. 13: huella. | VERIFICADO (redacción, 2026-10-23, arts. 13, 20 y 21). Anexo 2.3 (definición de los campos): **PENDIENTE**, porque son imágenes | Leg R1/R3, QA R1 |
| RDL 15/2025 (aplaza los plazos de VERI*FACTU) | https://www.boe.es/buscar/doc.php?id=BOE-A-2025-24446 · https://www.boe.es/buscar/act.php?id=BOE-A-2025-24446 | Contribuyentes del IS: antes del 01/01/2027. Resto, incluidos los autónomos: antes del 01/07/2027. Productores: 9 meses desde la orden ministerial. | VERIFICADO (Fis R1; Leg R1; AudFL) | Fis R1/R2/R3, Leg R1/R3, Prod R1, AudFL |
| Convalidación del RDL 15/2025 (BOE-A-2025-25695) | https://www.boe.es/diario_boe/txt.php?id=BOE-A-2025-25695 | Votación en el Congreso el **11/12/2025**; publicación en el BOE núm. 301 el **16/12/2025**. Resuelve la aparente contradicción entre Legal y Producto: las dos fechas son correctas. | VERIFICADO (redacción, 2026-10-23) | Prod R1 |
| Resolución de la AEAT de 18/12/2024 (representación) | https://www.boe.es/buscar/doc.php?id=BOE-A-2024-27600 | Documentos normalizados para remitir registros en representación de terceros. | VERIFICADO (Leg R1, solo que existe) | Leg R1 |
| AEAT: portal de VERI*FACTU | https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu.html | Punto de entrada; enlaza la nota de Hacienda del 05/10/2026. | VERIFICADO (Leg R1) | Leg R1 |
| AEAT: información técnica de VERI*FACTU | https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/informacion-tecnica.html | Esquemas, WSDL, validaciones, hash, QR y entorno de pruebas. | VERIFICADO (Leg R1). El documento de validaciones no se ha leído: **PENDIENTE** antes de la fase 2 | Leg R1 |
| AEAT: nota sobre la ampliación del plazo | https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/nota-informativa-ampliacion-plazo-adaptacion-facturacion.html | Fechas de 2027 vigentes (página actualizada el 13/10/2026). | VERIFICADO (Leg R1; Prod R1) | Leg R1, Prod R1 |
| AEAT FAQ: ámbitos de aplicación | https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/cuestiones-generales-ambitos-aplicacion.html | Contabilizar facturas importadas no está sujeto al RRSIF, pero sí al art. 29.2.j LGT. Una hoja de cálculo que genera libros sí es SIF. Una factura sin QR no impide deducir. | VERIFICADO (Leg R1/R3; AudFL). Es una FAQ, **no un criterio vinculante** | Leg R1/R3, Prod R2, AudFL |
| AEAT FAQ: conceptos y definiciones | https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/cuestiones-generales-conceptos-definiciones.html | Borradores y proformas antes de expedir; inalterabilidad una vez emitida. | VERIFICADO (Leg R1) | Leg R1 |
| AEAT FAQ: declaración responsable | https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/certificacion-sistemas-informaticos-declaracion-responsable.html | Una declaración por versión y por componente. | VERIFICADO (Leg R1) | Leg R1 |
| AEAT FAQ: huella o hash | https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/huella-hash.html | SHA-256 y encadenamiento. | VERIFICADO (Leg R1; QA R1) | Leg R1/R3, QA R1 |
| AEAT FAQ: trazabilidad | https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/caracteristicas-requisitos-sif-trazabilidad.html | Requisitos de trazabilidad del SIF. | VERIFICADO (Leg R2) | Leg R2/R3, QA R3 |
| AEAT FAQ: registros de facturación de alta | https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/registros-facturacion-alta.html | Las retenciones del IRPF **no forman parte** del registro; los suplidos son opcionales en el importe total, como no sujetos. | VERIFICADO (redacción, 2026-10-23). **Resuelve A-20 de AudFL** | Red |
| AEAT: aclaraciones a dudas de desarrolladores (PDF, 04/12/2025) | https://sede.agenciatributaria.gob.es/static_files/AEAT_Desarrolladores/EEDD/IVA/VERI-FACTU/FAQs-Desarrolladores.pdf | `ImporteTotal` = Σ bases (o importes no sujetos) + cuotas + recargo. Si no cuadra, se devuelve un **aviso, no un rechazo**. La retención no se incluye. | VERIFICADO (redacción, por extracto de búsqueda en la sede; PDF no leído completo) | Red |
| Hacienda: nota informativa de VERI*FACTU (05/10/2026) | https://www.hacienda.gob.es/sgt/gabsehacienda/nota-informativa-verifactu.pdf | Aplazamiento **previsto** a octubre de 2028. Es un anuncio, **no una norma**. | VERIFICADO (Leg R1/R3: el anuncio existe). En el BOE no consta a 23/10/2026 | Leg R1/R3 |
| AEAT: aplicación gratuita VERI*FACTU (noticia) | https://sede.agenciatributaria.gob.es/Sede/todas-noticias/2025/octubre/13/aplicacion-gratuita-facturacion-verifactu.html | Existe una aplicación gratuita de la AEAT. | VERIFICADO (Prod R1) | Prod R1 |
| AEAT: aplicación gratuita, acceso | https://sede.agenciatributaria.gob.es/Sede/ayuda/consultas-informaticas/presentacion-declaraciones-ayuda-tecnica/aplicacion-gratuita-verifactu-aeat/acceso-identificacion.html | No emite facturas simplificadas ni permite exportar. | VERIFICADO (Prod R1) | Prod R1 |
| AEAT: aplicación gratuita (ficha) | https://sede.agenciatributaria.gob.es/Sede/ayuda/consultas-informaticas/presentacion-declaraciones-ayuda-tecnica/aplicacion-gratuita-verifactu-aeat.html | «No es posible exportar registros» a otro SIF. | VERIFICADO (AudFL) | AudFL |
| Orden EHA/962/2007 (digitalización certificada) | https://www.boe.es/buscar/act.php?id=BOE-A-2007-7866 | Solo el software homologado permite prescindir del papel. | VERIFICADO (Leg R1) | Leg R1/R3, Front R3 |
| Resolución de la AEAT de 24/10/2007 (homologación) | https://www.boe.es/buscar/doc.php?id=BOE-A-2007-18911 | Procedimiento de homologación, que exige una auditoría independiente. | VERIFICADO (Leg R1) | Leg R1 |
| AEAT FAQ: homologación de software de digitalización | https://sede.agenciatributaria.gob.es/Sede/todas-gestiones/beneficios-fiscales-autorizaciones/facturacion-libros-registro/homologacion-software-digitalizacion-certificado-facturas_/preguntas-frecuentes.html | Captura con el móvil. | **PENDIENTE** (Leg R1 no pudo leerla) | Leg R1 |
| facturadirecta.com: aplazamiento a octubre de 2028 | https://www.facturadirecta.com/blog/verifactu-aplazamiento-octubre-2028/ | El aplazamiento no está publicado en el BOE. | SECUNDARIA | AudFL |
| veribai.com: calendario de VERI*FACTU | https://veribai.com/calendario-verifactu | Igual que la fila anterior. | SECUNDARIA | AudFL |
| fiskaly: retenciones y total del QR | https://workspace.fiskaly.com/countries/spain/faq/sign-es-verifactu-are-disbursements-and-withholdings-included-on-the-invoice-tot-21952002823708 | El total no descuenta la retención. | SECUNDARIA. **Confirmado** por la FAQ oficial de la AEAT (ver arriba) | AudFL |
| fiskaly: QR sin conexión | https://workspace.fiskaly.com/countries/spain/faq/sign-es-how-to-generate-the-offline-qr-code-for-verifactu-20463342249756/ | Parámetros del QR. | SECUNDARIA. Los campos están confirmados en el art. 21 de la Orden HAC/1177/2024 | IA R1 |
| fiscal-impuestos.com: QR VERI*FACTU | https://www.fiscal-impuestos.com/sistema-informatico-facturacion-VERI-FACTU-codigo-QR-factura-verificable-sede-electronica-AEAT | Parámetros del QR. | SECUNDARIA | IA R1 |
| NuGet: paquete VeriFactu 1.0.4 | https://www.nuget.org/packages/VeriFactu/1.0.4 | Formato del QR (librería de terceros). | SECUNDARIA | IA R1 |
| Vodafone: el QR en las facturas | https://www.vodafone.es/c/empresas/es/asesoramiento-digitalizacion-empresas-vhub/centro-de-conocimiento/codigo-qr-en-facturas/ | Aplazamiento de un año. | SECUNDARIA y desfasada (superada por el RDL 15/2025) | IA R1 |

## 3. Factura electrónica B2B y ViDA

| Título | URL | Qué respalda | Estado | Citada por |
|---|---|---|---|---|
| RD 238/2026 (reglamento de la factura electrónica B2B) | https://www.boe.es/buscar/doc.php?id=BOE-A-2026-7295 | Sintaxis UBL, CII, Facturae y EDIFACT. Volumen superior a 8 M€: **12 meses** después de la orden ministerial. Resto, autónomos incluidos: **24 meses**. Estados de la factura de las personas físicas con volumen ≤ 8 M€: voluntarios hasta **12 meses después** de su fecha, es decir, unos 36 meses desde la orden (DT 3.ª). Art. 10: pago efectivo completo y fecha efectiva de pago, comunicados en **4 días naturales, sin contar sábados, domingos ni festivos nacionales**. | VERIFICADO (redacción, 2026-10-23). Corrige «4 días hábiles» de Leg R1 | Leg R1/R3 |
| Orden HAC/1028/2026 (Solución Pública de Facturación Electrónica) | https://www.boe.es/buscar/doc.php?id=BOE-A-2026-20587 | En vigor desde el **06/10/2026**, fecha que inicia los cómputos del RD 238/2026. Resultado: 06/10/2027 (más de 8 M€), 06/10/2028 (autónomos) y estados de pago hacia el 06/10/2029 (cálculo). | VERIFICADO (redacción, 2026-10-23). Las fechas finales son un **cálculo** a partir de las dos normas, no un literal de la orden | Leg R1/R3 |
| AEAT: noticia sobre la SPFE | https://sede.agenciatributaria.gob.es/Sede/todas-noticias/2026/octubre/7/solucion-publica-facturacion-electronica.html | Calendario de la SPFE. | VERIFICADO (Leg R1) | Leg R1 |
| Directiva (UE) 2025/516 (ViDA) | https://eur-lex.europa.eu/eli/dir/2025/516/oj | Factura electrónica EN 16931 y notificación digital intracomunitaria (julio de 2030). | **PENDIENTE**: EUR-Lex devolvió una página vacía también en esta redacción (ELI y CELEX) | Leg R1 |
| elderecho.com; Cegid; beancount.io | https://elderecho.com/?p=477912 · https://www.cegid.com/ib/es/blog/que-son-estados-factura-electronica/ · https://beancount.io/es/blog/2026/08/31/spain-b2b-e-invoice-payment-status-receivables-deadline-guide | Estados de la factura y del pago. | SECUNDARIA. Superadas por la lectura del RD 238/2026 | AudT |

## 4. Protección de datos (RGPD, LOPDGDD, AEPD) e IA

| Título | URL | Qué respalda | Estado | Citada por |
|---|---|---|---|---|
| Reglamento (UE) 2016/679 (RGPD) | https://eur-lex.europa.eu/eli/reg/2016/679/oj | Art. 28: encargado del tratamiento (28.3.g: devolución y supresión al terminar). Art. 17.3.b. Arts. 33–35. Capítulo V. | VERIFICADO (Leg R1; AudFL, art. 28.3.g). Art. 17.3.b: SUPUESTO | Leg R1/R3, AudFL |
| LO 3/2018 (LOPDGDD) | https://www.boe.es/buscar/act.php?id=BOE-A-2018-16673 | Art. 32: el **responsable** está obligado a bloquear; los datos bloqueados solo están a disposición de jueces y administraciones durante la prescripción y después se destruyen. | VERIFICADO (redacción, 2026-10-23). Su aplicación a Contelva como **encargado** queda para el jurista (D-11 bis) | Leg R1/R3 |
| AEPD: listas del art. 35.4 (EIPD) | https://www.aepd.es/documento/listas-dpia-es-35-4.pdf | EIPD obligatoria en la práctica cuando concurren dos o más criterios. | VERIFICADO (Leg R1) | Leg R1/R3 |
| AEPD: guía de adecuación al RGPD de tratamientos con IA | https://www.aepd.es/guias/adecuacion-rgpd-ia.pdf | Tratamientos con IA. | VERIFICADO (IA R1) | IA R1 |
| AEPD: FAQ sobre cuándo hace falta una EIPD | https://www.aepd.es/preguntas-frecuentes/2-tus-obligaciones-como-responsable-del-tratamiento/10-evaluacion-de-impacto/FAQ-0226-en-que-supuestos-es-necesario-realizar-una-evaluacion-de-impacto | Igual que la fila anterior. | VERIFICADO (IA R1) | IA R1 |
| Reglamento (UE) 2024/1689 (Reglamento de IA) | https://eur-lex.europa.eu/eli/reg/2024/1689/oj | El OCR con revisión humana no es de alto riesgo. | SUPUESTO (Leg R1: calificación propia) | Leg R1/R3 |
| Microsoft: EU Data Boundary | https://learn.microsoft.com/privacy/eudb | Azure Document Intelligence dentro de la EUDB. | **PENDIENTE**: es una inferencia, porque el servicio no aparece en la lista (IA R2) | IA R2 |
| FKKS: el Tribunal General confirma el DPF | https://technologylaw.fkks.com/post/102l2zs/eu-general-court-upholds-eu-u-s-data-privacy-framework | Asunto Latombe desestimado el 03/09/2025. | SECUNDARIA | IA R2 |
| WilmerHale: el TJUE revisará el DPF | https://www.wilmerhale.com/en/insights/blogs/wilmerhale-privacy-and-cybersecurity-law/20251201-european-court-of-justice-to-review-challenge-to-eu-us-data-privacy-framework | Casación C-703/25 P pendiente. | SECUNDARIA | IA R2 |

## 5. Seguridad (OWASP y otros)

| Título | URL | Qué respalda | Estado | Citada por |
|---|---|---|---|---|
| OWASP Top 10:2025 | https://top10.owasp.org/2025 | Categorías A01–A10. | VERIFICADO (Leg R1) | Leg R1/R3 |
| OWASP ASVS 5.0.0 | https://asvs.owasp.org/ | Versión estable del 30/05/2025; nivel 2 como objetivo. | VERIFICADO (Leg R1) | Leg R1/R3 |
| RD 311/2022 (ENS) | https://www.boe.es/buscar/act.php?id=BOE-A-2022-7191 | No es obligatorio para Contelva; se usa como referencia. | SUPUESTO (Leg R1) | Leg R1 |
| IETF: borrador sobre OAuth en aplicaciones de navegador (-26) | https://www.ietf.org/archive/id/draft-ietf-oauth-browser-based-apps-26.html | El patrón BFF es «strongly recommended». Es un borrador, no un estándar. | VERIFICADO (Front R1) | Front R1/R2, Leg R3 |
| Microsoft Learn: antiforgery en ASP.NET Core 10 | https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0 | `UseAntiforgery()` solo valida endpoints con metadatos y métodos POST, PUT o PATCH. | VERIFICADO (AudT) | AudT |
| Duende BFF | https://duendesoftware.com/products/bff | Producto comercial; se descarta. | VERIFICADO (Arq R2) | Arq R2/R3 |
| OWASP ZAP: escaneo base | https://www.zaproxy.org/docs/docker/baseline-scan/ | Escaneo pasivo, apto para CI. | VERIFICADO (QA R1) | QA R1 |

## 6. Accesibilidad

| Título | URL | Qué respalda | Estado | Citada por |
|---|---|---|---|---|
| Ley 11/2023 (accesibilidad) | https://www.boe.es/buscar/act.php?id=BOE-A-2023-11022 | Art. 3.3: «Las microempresas que presten servicios estarán exentas». Art. 2.2: servicios **a consumidores** (comunicaciones, audiovisual, transporte, banca para consumidores, libros electrónicos, comercio electrónico, suministros, viajes, redes sociales). Un SaaS de gestión B2B no aparece en la lista. | VERIFICADO (redacción, 2026-10-23). El encaje exacto lo valora el jurista | Leg R1/R3, UX R1 |
| W3C: novedades de WCAG 2.2 | https://www.w3.org/WAI/standards-guidelines/wcag/new-in-22/ | Criterios nuevos de WCAG 2.2. | VERIFICADO (UX R1) | UX R1/R2 |
| Comisión Europea: EN 301 549 | https://digital-strategy.ec.europa.eu/en/policies/web-accessibility-directive-standards-and-harmonisation | Versión armonizada 3.2.1, basada en WCAG 2.1. | VERIFICADO (UX R1). La versión 4: PENDIENTE | UX R1 |

## 7. .NET, EF Core y PostgreSQL

| Título | URL | Qué respalda | Estado | Citada por |
|---|---|---|---|---|
| Política de soporte de .NET | https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core | .NET 10 LTS hasta el 14/11/2028; .NET 8 y 9 terminan el 10/11/2026. | VERIFICADO (Arq R1) | Arq R1/R3 |
| Novedades de EF Core / EF Core 10 | https://learn.microsoft.com/en-us/ef/core/what-is-new/ · https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-10.0/whatsnew | Filtros con nombre y complex types. | VERIFICADO (Arq R1) | Arq R1/R3 |
| Notas de versión de ASP.NET Core 10 | https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0 | Passkeys, validación en Minimal APIs y OpenAPI 3.1. | VERIFICADO (Arq R2) | Arq R2/R3 |
| EF Core: concurrencia | https://learn.microsoft.com/en-us/ef/core/saving/concurrency | Concurrencia optimista. | VERIFICADO (QA R1) | QA R1 |
| EF Core: transacciones | https://learn.microsoft.com/en-us/ef/core/saving/transactions | Compartir una transacción exige el mismo `DbConnection` y `DbTransaction`. | VERIFICADO (AudT) | AudT |
| .NET: resiliencia HTTP | https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience | Reintenta POST por defecto; `DisableForUnsafeHttpMethods`. | VERIFICADO (QA R1) | QA R1 |
| Npgsql: concurrencia | https://www.npgsql.org/efcore/modeling/concurrency.html | `xmin`; los errores 40001 y 40P01 se mapean desde la 11.0. | VERIFICADO (Arq R1; QA R1) | Arq R1/R3, QA R1 |
| Npgsql EF 10: notas de versión | https://www.npgsql.org/efcore/release-notes/10.0.html | UUIDv7 y PostgreSQL 18. | VERIFICADO (Arq R1) | Arq R1/R3 |
| Npgsql: parámetros de la cadena de conexión | https://www.npgsql.org/doc/connection-string-parameters.html | Reinicio del estado al devolver la conexión al pool. | VERIFICADO (AudT) | AudT |
| NuGet: Npgsql.EntityFrameworkCore.PostgreSQL | https://www.nuget.org/packages/Npgsql.EntityFrameworkCore.PostgreSQL | Versión 10.0.3. | VERIFICADO (Arq R1) | Arq R1/R3 |
| PostgreSQL: política de versiones | https://www.postgresql.org/support/versioning/ | PostgreSQL 18, con fin de soporte en 2030. | VERIFICADO (Arq R1) | Arq R1/R3 |
| PostgreSQL: funciones de secuencia | https://www.postgresql.org/docs/current/functions-sequence.html | Las secuencias no garantizan numeración sin huecos. | VERIFICADO (QA R1) | QA R1, Arq R2/R3, Leg R3 |
| PostgreSQL 18: seguridad a nivel de fila (RLS) | https://www.postgresql.org/docs/18/ddl-rowsecurity.html | RLS. | VERIFICADO (AudT) | AudT |
| PostgreSQL 18: bloqueos asesores | https://www.postgresql.org/docs/18/explicit-locking.html#ADVISORY-LOCKS | `pg_advisory_xact_lock`. | VERIFICADO (AudT) | AudT |
| PostgreSQL 18: `FOR UPDATE` y `SKIP LOCKED` | https://www.postgresql.org/docs/18/sql-select.html#SQL-FOR-UPDATE-SHARE | Cola de trabajos. | VERIFICADO (AudT) | AudT |
| Cambio de licencia de MediatR y AutoMapper | https://www.jimmybogard.com/automapper-and-mediatr-commercial-editions-launch-today/ | Licencia RPL más comercial. | VERIFICADO (Arq R1) | Arq R1/R3 |
| Mediator (GitHub) / NuGet | https://github.com/martinothamar/Mediator · https://www.nuget.org/packages/Mediator.SourceGenerator | Licencia MIT (confirmada en GitHub). | VERIFICADO (Arq R2). En NuGet constaba como PENDIENTE (Arq R1) | Arq R1/R2/R3 |
| NuGet: WolverineFx | https://www.nuget.org/packages/WolverineFx | Licencia MIT, versión 6.51.3. | VERIFICADO (Arq R1) | Arq R1 |
| Licencias de Hangfire | https://www.hangfire.io/licenses.html | LGPLv3 o comercial; se descarta. | VERIFICADO (Arq R2) | Arq R2/R3 |
| NuGet: TngTech.ArchUnitNET / NetArchTest.Rules | https://www.nuget.org/packages/TngTech.ArchUnitNET · https://www.nuget.org/packages/NetArchTest.Rules | ArchUnitNET está activo; NetArchTest no se actualiza desde 2021. | VERIFICADO (Arq R1) | Arq R1 |

## 8. Angular y frontend

| Título | URL | Qué respalda | Estado | Citada por |
|---|---|---|---|---|
| Angular: versiones y releases | https://angular.dev/reference/releases · https://angular.dev/reference/versions | Angular 22: soporte activo hasta 2027-06; TypeScript 6.0 y Node 22, 24 o 26. | VERIFICADO (Front R1) | Front R1/R3 |
| Angular: zoneless, testing, Signal Forms y Aria | https://angular.dev/guide/zoneless · https://angular.dev/guide/testing · https://angular.dev/guide/forms/signals/overview · https://angular.dev/guide/aria/overview | Zoneless por defecto, Vitest, Signal Forms estables y Angular Aria. | VERIFICADO (Front R1) | Front R1/R3 |
| Angular: seguridad y service workers | https://angular.dev/best-practices/security · https://angular.dev/ecosystem/service-workers | `autoCsp`; service worker con funcionalidad limitada. | VERIFICADO (Front R1) | Front R1/R2/R3 |
| Angular Material: theming | https://github.com/angular/components/blob/main/guides/theming.md | Tokens y `light-dark()`. | VERIFICADO (UX R1) | UX R1/R2/R3, Front R3 |
| Novedades de Angular 22 (ninja-squad, InfoQ) | https://blog.ninja-squad.com/2026/06/03/what-is-new-angular-22.0 · https://infoq.com/news/2026/08/angular-v22-released | Retira Node 20 y deprecia Webpack. | SECUNDARIA | Front R1/R3 |
| Karma (deprecado) | https://github.com/karma-runner/karma | Karma no admite nuevas funcionalidades. | VERIFICADO (Front R1) | Front R1/R3 |
| Orval | https://github.com/orval-labs/orval · https://orval.dev/docs/guides/angular | Cliente con `httpResource`; licencia MIT. | VERIFICADO (Front R1) | Front R1 |
| ng-openapi-gen | https://github.com/cyclosproject/ng-openapi-gen | Licencia MIT. | VERIFICADO (Front R1) | Front R1 |
| Sheriff | https://github.com/softarc-consulting/sheriff | Límites de módulo; ritmo de publicación (I-01). | VERIFICADO (Front R1) | Front R1 |
| Spartan/ui | https://github.com/spartan-ng/spartan · https://angularindepth.com/article/announcing-spartan-ui-1-0/ | Versión 1.0 con Tailwind 4. | VERIFICADO / SECUNDARIA | Front R1 |
| PrimeNG LTS | https://npmjs.com/package/primeng-lts | Modelo LTS de pago. | VERIFICADO (Front R1) | Front R1/R3 |
| Nx 23.1.0 | https://newreleases.io/project/npm/nx/release/23.1.0 | Soporte de Angular 22 llegó unas 6 semanas tarde. | SECUNDARIA (agregador de releases) | Front R1/R3 |
| Node.js: releases anteriores | https://nodejs.org/en/about/previous-releases | Node 24 LTS. | **PENDIENTE** (Front R1) | Front R1 |
| web.dev: Core Web Vitals | https://web.dev/articles/vitals | Umbrales: LCP ≤ 2,5 s, INP ≤ 200 ms, CLS ≤ 0,1. | VERIFICADO (Front R1) | Front R1/R3 |
| MDN: atributo `capture` | https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Attributes/capture | Disponibilidad limitada; no es Baseline. | VERIFICADO (UX R2) | UX R2, Front R3 |
| MDN: Intl.NumberFormat | https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Intl/NumberFormat/NumberFormat | `useGrouping: "always"`. | VERIFICADO (UX R2) | UX R2, Front R3 |

## 9. OCR, IA y banca abierta

| Título | URL | Qué respalda | Estado | Citada por |
|---|---|---|---|---|
| Azure Document Intelligence: recibos, idiomas y privacidad | https://learn.microsoft.com/en-us/azure/ai-services/document-intelligence/concept-receipt · https://learn.microsoft.com/en-us/azure/ai-services/document-intelligence/language-support/prebuilt · https://learn.microsoft.com/en-us/azure/foundry/responsible-ai/document-intelligence/data-privacy-security | Español admitido, campos de impuestos, confianza por campo y procesamiento en la región. | VERIFICADO (IA R1) | IA R1/R2/R3 |
| Azure Document Intelligence: precios | https://azure.microsoft.com/en-us/pricing/details/document-intelligence/ | Precio. | **PENDIENTE**: la página no muestra cifras | IA R1 |
| Microsoft Q&A: borrado de resultados | https://learn.microsoft.com/en-us/answers/questions/5650674/deleting-both-input-data-and-results-from-azure-do | Borrado en unas 24 h. | SECUNDARIA (foro) | IA R1 |
| ERPResearch: precios de Azure DI y de Mindee | https://erpresearch.com/erp-add-ons/ocr/azure-document-intelligence/pricing · https://erpresearch.com/erp-add-ons/ocr/mindee/pricing | Unos 10 USD por 1.000 páginas. | SECUNDARIA | IA R1, Prod R1 |
| Google Document AI: precios y regiones | https://cloud.google.com/document-ai/pricing · https://docs.cloud.google.com/document-ai/docs/regions?hl=en | 0,10 USD por documento; región `eu`. | VERIFICADO (IA R1). Idioma: PENDIENTE | IA R1 |
| Vertex AI: precios y residencia de datos | https://cloud.google.com/vertex-ai/generative-ai/pricing · https://cloud.google.com/vertex-ai/generative-ai/docs/learn/data-residency | Precio de Gemini Flash. | VERIFICADO con reservas (IA R1). Residencia: PENDIENTE | IA R1 |
| AWS Textract: precios y re:Post | https://aws.amazon.com/textract/pricing/ · https://repost.aws/questions/QUVeFLYhy8RFWKRH0H94fXVA/is-there-a-way-to-specify-language-while-detecting-text-in-aws-textract | Precio en EE. UU. e idiomas. | VERIFICADO (precio) / SECUNDARIA (idiomas) | IA R1 |
| Mistral OCR 3 / OCR 4 | https://docs.mistral.ai/models/model-cards/ocr-3-25-12 · https://aiweekly.co/alerts/mistral-launches-ocr-4-with-structured-output-and-self-hosting | OCR 3: 2 USD por 1.000 páginas. | VERIFICADO (OCR 3) / SECUNDARIA (OCR 4). Residencia: PENDIENTE | IA R1 |
| Mindee | https://mindee.com/fr/product/receipt-ocr-api · https://www.mindee.com/lp/read-receipts-with-our-cutting-edge-ocr-af539 | Precio por página. | SECUNDARIA (IA R1) / VERIFICADO en su página (Prod R1) | IA R1, Prod R1 |
| Veryfi, Klippa, Nanonets | https://veryfi.com/pricing · https://www.g2.com/products/klippa-dochorizon/pricing · https://nanonets.com/pricing | Precios. | SECUNDARIA | IA R1 |
| PaddleOCR PP-OCRv5 | https://www.paddleocr.ai/v3.1.1/version3.x/algorithm/PP-OCRv5/PP-OCRv5_multi_languages.html | OCR local multilingüe. | SECUNDARIA (licencia sin confirmar) | IA R1 |
| OpenAI: residencia de datos en Europa | https://openai.com/index/introducing-data-residency-in-europe/ | Región UE con retención cero. | VERIFICADO (IA R1). Endpoints incluidos: PENDIENTE | IA R1 |
| GoCardless Bank Account Data | https://gocardless.com/bank-account-data/announcement · https://dev.to/johnfrandsen/gocardless-bank-account-data-alternatives-what-to-use-when-signups-are-disabled-326d | El producto heredado se discontinuó; no admite nuevas altas. | VERIFICADO (anuncio) / SECUNDARIA (altas) | IA R1 |
| Open Banking Tracker (Tink, Salt Edge, Enable Banking) | https://openbankingtracker.com/api-aggregators/salt-edge/vs/tink · https://openbankingtracker.com/api-aggregators/enablebanking/vs/salt-edge | Comparativa de agregadores bancarios. | SECUNDARIA. Las licencias, PENDIENTES de comprobar en los registros del Banco de España o la EBA | IA R1 |
| TicketBAI: QR (efsta; Araba, anexo V) | https://docs.efsta.net/efr/ES/receipt-layout-ticketbai · https://web.araba.eus/documents/d/araba/anexo-v-1-pdf | Parámetros y CRC-8. | SECUNDARIA / normativa foral sin verificar (fuera de alcance) | IA R1 |

## 10. Pruebas y calidad

| Título | URL | Qué respalda | Estado | Citada por |
|---|---|---|---|---|
| Licencia de NBomber | http://nbomber.com/docs/getting-started/license/ | No es gratuito para uso en organizaciones. | VERIFICADO (QA R1) | QA R1 |
| devclass: licencia de FluentAssertions | https://devclass.com/development/2025/01/16/another-open-source-project-shifts-to-restrictive-license-fluent-assertions-following-xceed-partnership/1621343 | La versión 8 es comercial (la licencia también consta en el nuspec). | SECUNDARIA más nuspec | QA R1 |
| devclass: Moq y SponsorLink | https://devclass.com/2023/08/10/moq-testing-framework-under-fire-for-phone-home-sponsorlink-monetization/ | Precedente de riesgo en la cadena de suministro. | SECUNDARIA | QA R1 |

Las versiones de NuGet y npm que QA R1 tabula (xUnit v3, NSubstitute, Testcontainers, Stryker, Playwright, k6, etc.) se citan por nombre de paquete, sin URL. Constan como VERIFICADO por QA el 2026-10-23 (`r1-qa-fiabilidad.md` §1.1).

**Casos fiscales nuevos (IDs de `12-seguridad-y-pruebas.md` §6.2, todos en BORRADOR):**
- FIS-TC-42: el total del QR (1.210) no descuenta la retención y no se confunde con el líquido (1.060).
- FIS-TC-43: ISP recibida de la UE con afectación del 50 % → bloqueada con explicación hasta M2 (R-10).
- FIS-TC-44: devolución a un cliente (`refundToCustomer`) tras una rectificativa → saldo 0, sin gasto ficticio.
- FIS-TC-45: periodo de imputación de una rectificativa que aumenta o reduce el IVA.
- FIS-TC-46: `fiscalStartPeriod` en el alta → sin reservas de trimestres anteriores.
- FIS-TC-47: trimestres vencidos sin marcar → cierre automático y tarea "¿Presentaste…?"; los vencidos sin `TaxFiling` siguen sumando (R-06).
- FIS-TC-48: registro de la presentación por modelo (PT-51).
- FIS-TC-49: periodo vencido sin `TaxFiling` → sigue sumando como "Fuera de plazo – pendiente de registrar" hasta registrarla o indicar que no aplica (R-06).

## 11. Competidores y mercado

| Título | URL | Qué respalda | Estado | Citada por |
|---|---|---|---|---|
| Holded: precios, escáner, Capterra y Kimola | https://www.holded.com/es/precios · https://www.holded.com/es/escaner · https://www.capterra.es/software/153384/holded · https://kimola.com/reports/explore-in-depth-holded-software-reviews-make-informed-decisions-trustpilot-es-es-140924 | Precios, OCR con revisión humana y reseñas. | VERIFICADO (página oficial) / SECUNDARIA (reseñas) | Prod R1, UX R1 |
| Quipu | https://getquipu.com/es/ · https://getquipu.com/es/digitalizacion-facturas · https://getquipu.com/blog/mejores-apps-para-guardar-facturas/ | Precios, OCR y previsión de impuestos. | VERIFICADO (fuente del propio fabricante) | Prod R1, UX R1 |
| Declarando | https://declarando.es/precios · https://declarando.es/programa-contabilidad-autonomos · https://declarando.es/impuestos/declaraciones-trimestrales-autonomos | Precios y previsión en tiempo real. | VERIFICADO (afirmación comercial). Los plazos que cita (UX R1) están **superados** por las instrucciones oficiales del 303 y del 130 | Prod R1, UX R1 |
| Billin, Contasimple, Cuéntica, Anfix, TaxDown | https://www.billin.net/precios/ · https://www.contasimple.com/precios · https://www.guiadesoftware.com/software/contasimple · https://cuentica.com/precios/ · https://www.anfix.com/precios · https://taxdown.es/autonomos | Precios y exclusiones de segmento. | VERIFICADO (páginas oficiales) / SECUNDARIA (guía) | Prod R1, UX R1 |
| Sage (Softabase) y Txerpa (Trustpilot) | https://softabase.com/es/guides/mejor-programa-facturacion-verifactu · https://es.trustpilot.com/review/txerpa.com | Mención de competidores. | SECUNDARIA / PENDIENTE (precios) | Prod R1 |
| FreeAgent | https://www.freeagent.com/pricing/ · https://www.freeagent.com/features/dashboard/ · https://support.freeagent.com/hc/en-gb/articles/115001218610 · https://freeagent.com/blog/run-tasks-like-clockwork-with-the-tax-timeline | Tax Timeline y diferencia entre caja y beneficio. | VERIFICADO (UX R1; Prod R1) | Prod R1, UX R1 |
| Monzo Tax Pots | https://monzo.com/business-banking/features/tax-pots · https://community.monzo.com/t/tax-saving-pot/67884 | El apartado para impuestos no cuenta como disponible. | VERIFICADO / SECUNDARIA (comunidad) | UX R1 |
| Qonto | https://qonto.com/en/accounting/receipt-management · https://support-es.qonto.com/hc/en-us/articles/23950934885393 · https://support-es.qonto.com/hc/en-us/articles/23950917134609 | Captura de tickets y recordatorios agrupados. | VERIFICADO (UX R1) | UX R1 |
| QuickBooks, Wave y Lunch Money | https://quickbooks.intuit.com/community/taxes-8/estimation-for-quarterly-tax-payment-16466 · https://support.waveapps.com/hc/en-us/articles/360059848112 · https://www.retirebeforedad.com/lunch-money-review/ · https://petetheplanner.com/financial-app-review-lunch-money/ | Patrones y errores de UX. | VERIFICADO (comunidad o soporte) / SECUNDARIA (reseñas) | UX R1 |
| Afiliados al RETA (Bolsamanía / Europa Press) | https://www.bolsamania.com/noticias_amp/mercados/economiaparo--uatae-destaca-afiliacion-practicamente-intacta-de-los-autonomos-en-julio-pese-a-perder-103-afiliados--23181463.html | 3.472.357 afiliados en julio de 2026. | SECUNDARIA (cita un dato del Ministerio). Cifra oficial: PENDIENTE (seg-social.es) | Prod R1 |
| Infoautónomos: número de autónomos y nota de prensa de la ENA 2025 | https://www.infoautonomos.com/autonomos-espana-ley/cuantos-autonomos-espana-como-son · https://www.infoautonomos.com/club-cursos/wp-content/uploads/sites/2/2025/11/NOTA-DE-PRENSA-VI-ENA-2025.pdf | Perfil del autónomo y adopción de software. | SECUNDARIA (encuesta privada) | Prod R1 |
| Vozpópuli | https://www.vozpopuli.com/economia/el-numero-de-autonomos-con-trabajadores-en-nomina-sigue-en-caida-libre.html | 86,1 % de autónomos sin asalariados. | SECUNDARIA (fecha sin confirmar) | Prod R1 |
| Precios de gestorías (OIE, Invoo, Trustlocal) | https://www.oie.es/gestorias-online-para-autonomos · https://invoo.es/es/blog/analisis/gestorias-online-vs-presencial-autonomos-2026/ · https://trustlocal.es/coste/asesores-fiscales-coste/gestoria-para-autonomos-precios/ | Entre 25 y 80 € al mes. | SECUNDARIA (fuentes comerciales) | Prod R1 |
| Hetzner Cloud | https://www.hetzner.com/cloud/ | Coste de VPS en la UE. | VERIFICADO (Prod R1) | Prod R1 |

## 12. Lecciones del máster

Ruta base: `D:\DessarolloIA\md_docs\`. Todas existen en la base de conocimiento: se ha comprobado la ruta.

| Lección | Qué respalda en Contelva | Citada por |
|---|---|---|
| `018-analisis-de-requisitos/01-tipologias-de-requisitos.md`, `02-metodos-para-conseguir-requerimientos.md`, `03-documentacion-y-especificacion.md`, `06-conclusiones.md` | MoSCoW, criterios Dado-Cuando-Entonces, entrevistas y *shadowing* | Prod R1 |
| `021-buenas-practicas-y-principios-de-diseno/08-dry-kiss-yagni.md` | *Shared kernel* mínimo y YAGNI | Arq R1, Prod R2 |
| `025-introduccion-a-la-arquitectura-de-software/06-estilos-de-arquitectura-monolito-modular.md`, `08-…-hexagonal-ports-adapters.md`, `09-…-clean-architecture.md` | Monolito modular, nombres de puertos y ROI de la abstracción | Arq R1, IA R2, QA R3 |
| `026-aplicando-clean-architecture-con-typescript/03-estructura-de-carpetas-en-un-proyecto-clean.md` | Estructura mínima que escala | Arq R1 |
| `027-arquitecturas-distribuidas-y-comunicacion-entre/04-monolitos-modulares.md`, `10-introduccion-al-patron-outbox.md` | Extracción de módulos y outbox (fuera del MVP según I-01) | Arq R1 |
| `036-ia-responsable/02-privacidad-aspectos-legales-y-regulatorios-organizaciones-de.md` | Reglamento de IA, AESIA y explicabilidad | IA R1 |
| `045-diseno-visual-asistido-por-ia/01-introduccion-al-diseno-de-webs-apps.md` | Tokens, rejilla de 8, contraste y objetivos táctiles | UX R1 |
| `046-mvp-con-ia/01-que-es-un-mvp.md`, `04-conclusiones.md` | Recorte del MVP y riesgo de *feature creep* | Prod R1/R2, UX R1 |
| `052-revision-de-codigo-con-ia-usando-coderabbit/06-conclusiones-y-proximos-pasos.md` | El revisor IA comenta pero no aprueba | QA R1/R3 |
| `060-reglas-bases-de-conocimiento-y-documentacion/09-taller-practico-gestor-de-finanzas.md` | Antipatrón: dinero en `number`; el modelo de datos exige revisión humana | Fis R1 |
| `061-integracion-de-apis-y-plataformas-ia-populares/04-openai-generacion-de-imagenes-y-vision.md`, `12-uso-de-vercel-ai-sdk-para-unificar-multiples-proveedores.md` | Puerto multiproveedor y visión | IA R1 |
| `065-testing/02-setup-mapa-de-pruebas-front-vs-back.md`, `03-tdd-con-ia.md`, `04-integracion-front.md`, `05-e2e-asistido-por-ia.md` | Pirámide de pruebas, TDD con IA y E2E | QA R1/R2/R3, Front R1, Prod R3 |
| `067-metricas-coverage-y-complejidad/02-coverage-honesto-100-80.md`, `03-visibilidad-con-playwright.md`, `04-quality-gate-husky.md` | Cobertura por riesgo y *quality gates* | QA R1/R2/R3, Arq R3, Front R3 |
| `068-observabilidad-con-sentry/01-estrategia-testear-menos-vs-observar-mas.md`, `02-implementacion-de-sentry.md`, `03-errores-y-release-health.md` | Cuándo probar y cuándo observar; Sentry | QA R1/R3 |
| `071-usabilidad/01-heuristicas-rapidas-a11y.md`, `02-formularios-que-no-pegan.md`, `03-microcopy-con-ia.md`, `04-medir-sensacion-de-rapidez.md` | Accesibilidad, formularios, microcopy y rapidez percibida | UX R1/R2/R3, Prod R2/R3, IA R3, Front R1 |
| `080-langchain-con-python/01-que-es-rag.md` | RAG fuera del MVP; las reglas fiscales son código determinista | IA R1 |
| `081-llmops/02-introduccion-a-langsmith.md`, `03-que-son-las-evaluations.md` | Fijar versiones de modelo, evaluaciones y deriva | IA R1/R2/R3, QA R3 |
| `088-owasp-top-10-web-security-2025/01-broken-acces-control.md` | A01 | Leg R1 |
| `089-owasp-top-10-api-security-2023/01-api1-broken-object-level-authorization-bola.md` | BOLA | Leg R1 |
| `090-owasp-genai-llm-top-10-2026/01-introduccion.md` | Inyección de *prompt* indirecta y validación de salida | IA R1, Leg R1 |
| `091-metodologias-de-desarrollo-seguro/*` (en especial `04-herramientas-de-asistencia-snyk.md`) | SSDLC, DevSecOps y SCA | Leg R1 |
| `092-practicas-de-codificacion-segura/*` | Validación, autenticación y APIs | Leg R1 |
| `107-emprendimiento-y-freelancing/01-emprendimiento-y-freelancing.md` | Nicho estrecho y precio basado en valor | Prod R1 |
| `113-proyecto-final/01-proyecto-final.md` | Entregables del TFM | Prod R1 (y brief) |

---

## 13. Verificaciones de esta redacción (cambios de estado)

| Afirmación | Estado anterior | Resultado (2026-10-23) |
|---|---|---|
| Regla del 70 % en el inicio de actividad (A-29) | PLAUSIBLE | **VERIFICADO**. El art. 109.5 del RIRPF dice que, en el inicio de actividad, se tiene en cuenta el porcentaje «durante el período a que se refiere el pago fraccionado». |
| El total del QR o registro VERI*FACTU no resta la retención (A-20) | PLAUSIBLE / SECUNDARIA | **VERIFICADO** en las FAQ de la AEAT (registro de alta) y en la guía para desarrolladores: `ImporteTotal` = bases + cuotas + recargo. El validador de Contelva debe comparar el QR con `bases + cuotas`, no con el líquido. |
| Campos y tamaño del QR | SUPUESTO (Leg R1; IA R1) | **VERIFICADO**: arts. 20 y 21 de la Orden HAC/1177/2024. |
| Vía de corrección del 303 | Pendiente de URL (D-03 bis, punto 5) | **VERIFICADO**: autoliquidación rectificativa desde el 3T de 2024 (manual de IVA 2025). |
| Calendario de la factura electrónica y del estado de pago | PLAUSIBLE (r5) | **VERIFICADO por cálculo** a partir del RD 238/2026 y de la entrada en vigor de la Orden HAC/1028/2026 (06/10/2026): 06/10/2027, 06/10/2028 y unos 06/10/2029 (estados de las personas físicas). El plazo de comunicación es de 4 días naturales sin contar sábados, domingos ni festivos nacionales. |
| Devengo del IVA en servicios (A-09) | PLAUSIBLE | **VERIFICADO** (manual de IVA 2025): el IVA se devenga cuando se presta el servicio, aunque la factura se expida después (hasta el día 15 o 16 del mes siguiente). |
| Imputación de las rectificativas (A-21) | PLAUSIBLE | **VERIFICADO EN PARTE** (manual de IVA de la AEAT): los aumentos por error fundado de derecho o por modificación de la base van al periodo de la rectificación; los demás aumentos no. Las minoraciones pueden ir al periodo de la rectificación o al siguiente durante un año. El texto del art. 89.Cinco de la LIVA sigue PENDIENTE. |
| Fecha de convalidación del RDL 15/2025 | Contradicción entre Leg y Prod | **Resuelta**: votación el 11/12/2025 y publicación en el BOE el 16/12/2025. |
| Exención de microempresas en la Ley 11/2023 | Por resumen de búsqueda | **VERIFICADO** (arts. 2.2 y 3.3). |
| Art. 30 del Código de Comercio (6 años) | Citado sin URL | **VERIFICADO** (art. 30.1). Su aplicación a profesionales sigue PENDIENTE. |
| Art. 32 de la LOPDGDD (bloqueo) | SUPUESTO | **VERIFICADO**. |
| Difícil justificación en 2026 | PLAUSIBLE (A-27) | **VERIFICADO**: el texto vigente del art. 30 del RIRPF fija el 5 % con tope de 2.000 €, sin disposición transitoria para 2026. Hay fuentes secundarias concordantes y una excepción del 10 % en Ceuta. Sigue necesitando la confirmación del asesor. |
| Directiva ViDA (fechas) | PENDIENTE | **Sigue PENDIENTE** (EUR-Lex no devolvió contenido). |
| Arts. 75, 89 y 163 terdecies de la LIVA en el BOE | PENDIENTE | **Sigue PENDIENTE** en el texto literal. El contenido está verificado a través de los manuales y páginas de la AEAT. |

## 14. Afirmaciones pendientes de verificación

Incluye las PLAUSIBLES de `r5-resolucion-coordinador.md` §3 que no se han resuelto arriba.

| # | Afirmación | Dónde | Quién o cómo se resuelve | Bloquea |
|---|---|---|---|---|
| P-01 | La fecha de devengo por defecto en servicios. La AEAT sitúa el devengo en la prestación; queda por definir el valor por defecto del sistema (ver la observación 1). | D-05 bis, AudFL A-09 | **Resuelta por R-08:** fecha de la operación si consta; si no, la de expedición, con aviso | — |
| P-02 | IGIC e IPSI soportados como coste en el IRPF y no deducibles en el 303. | r3-fiscal §2.3, r5 §3 | Asesor | M2 |
| P-03 | Especificación técnica de VERI*FACTU: anexo 2.3 de la Orden HAC/1177/2024 y documento de validaciones (tolerancias de cuota). | r5 §3, O-legal-2 | Legal, antes de la fase 2 | Fase 2 |
| P-04 | Antiforgery automático en Minimal APIs. Microsoft Learn exige metadatos; falta confirmar el comportamiento con formularios y JSON. | r5 I-01 | **Resuelta por R-04:** filtro antiforgery explícito obligatorio | — |
| P-05 | Imputación de la retención en la casilla 06 del 130: al devengo o al cobro. Las instrucciones dicen «soportadas». | r3-fiscal TC-25b | Asesor | M2 |
| P-06 | IVA de los suministros de una vivienda parcialmente afecta (TC-11a o TC-11b). | r3-fiscal | Asesor | M2 |
| P-07 | Si se admiten tickets como justificante en el IRPF. | r3-fiscal | Asesor | M2 |
| P-08 | Que registrar facturas externas no convierta a Contelva en SIF de hecho. La FAQ de ámbitos no es vinculante. | D-01 bis, AudFL A-11 | Consulta escrita a la AEAT o al asesor | M2 |
| P-09 | Roles RGPD y conservación tras la baja (art. 28.3.g RGPD frente al art. 32 LOPDGDD). | D-11 bis, AudFL A-12 | Jurista | M2 |
| P-10 | Que el art. 30 del Código de Comercio alcance a profesionales no mercantiles. | O-legal-3 | Jurista o asesor | M2 (el suelo de N+7 lo cubre igualmente) |
| P-11 | Art. 70.3 LGT: aportar justificantes de compensaciones durante los 10 años. | r3-fiscal §2.9 | Lectura de la LGT | M2 |
| P-12 | Texto literal de la LIVA: art. 89.Cinco (rectificativas), art. 163 terdecies (pagos parciales en criterio de caja, AudFL A-16) y arts. 84 y 97. | Fis R1, AudFL | Lectura del BOE (a mano: la herramienta no extrae el consolidado) | M2 |
| P-13 | Fechas de fin de la rebaja temporal del IVA del RDL 7/2026 (dos versiones de la AEAT). | Fis R1 | Comprobar la tabla vigente en la sede | M2 (solo afecta a gastos de energía) |
| P-14 | Directiva (UE) 2025/516 (ViDA): fechas exactas. | Leg R1 | Lectura en EUR-Lex | Fase 2 |
| P-15 | Calendario del aplazamiento de VERI*FACTU a octubre de 2028: no consta en el BOE. | Leg P3, AudFL A-30 | Seguimiento semanal del BOE | Planificación de la fase 2 |
| P-16 | Números de casilla del 303 para la inversión del sujeto pasivo recibida. | r3-fiscal §2.1 | Instrucciones vigentes del 303 | M1 (texto del aviso) |
| P-17 | Si el modelo 130 admite también la autoliquidación rectificativa. Solo se ha verificado para el 303; D-03 bis lo generaliza. | D-03 bis, punto 5 | **Resuelta por R-09:** 130, complementaria o solicitud de rectificación; 115, PENDIENTE del asesor | — |
| P-18 | Validez actual del EU-US Data Privacy Framework (casación C-703/25 P). | IA R2 | Legal | M2 (proveedor de OCR) |
| P-19 | Residencia de datos en la UE de Mistral, Vertex y Azure DI (EUDB). | IA R1/R2 | IA y Legal | M2 |
| P-20 | Precios oficiales de Azure DI en una región de la UE. | IA R1 | Calculadora de Azure | Coste del MVP |
| P-21 | Cifra oficial de afiliados al RETA y porcentaje de autónomos con gestoría. | Prod R1 | seg-social.es, ENA completa | No bloquea |
| P-22 | Pagos parciales a proveedores en criterio de caja (deducción proporcional). | AudFL A-16 | Asesor y art. 163 terdecies | M2 |
| P-23 | Cobros parciales, abonos y devoluciones a clientes. | AudFL A-23 | Diseño (Arquitectura) más asesor | M1 (diseño) |
| P-24 | Versionado de las reglas por alcance (ejercicio, periodo o fecha de la operación) y prórrogas territoriales de plazos. | AudFL A-19 | Arquitectura y Fiscal | M1 (diseño) |
| P-25 | Restantes PLAUSIBLES técnicas de AudT: A-08, A-09, A-14, A-16, S-02, S-04 a S-07, K-01, K-02, E-02, P-01 y P-02. | r5-auditoria-tecnica | Spikes y pruebas (ver `12-seguridad-y-pruebas.md`) | Según cada hallazgo |

---

## Observaciones para el coordinador

1. **D-05 bis, fecha de devengo por defecto.** D-05 bis toma como valor por defecto de `accrualDate` la fecha de expedición. El manual de IVA 2025 de la AEAT (VERIFICADO hoy) dice que el IVA de un servicio se devenga **cuando se presta**, y que la factura a un empresario puede expedirse hasta el día 15 o 16 del mes siguiente, declarándose el IVA en el periodo de devengo.
   - Ejemplo: un servicio prestado el 28/09 y facturado el 10/10 asignaría el IVA al 4T cuando corresponde al 3T.
   - Propuesta: usar como valor por defecto `operationDate` cuando exista, y avisar si la expedición cae en el mes siguiente al cierre de un trimestre.
   - No lo corrijo en silencio: es una decisión del ADR-005. *→ Resuelta por R-08.*
2. **D-03 bis, punto 5.** La autoliquidación rectificativa como vía general está verificada para el **303**. D-03 bis la extiende a todos los modelos («reabrir un periodo»). Para el 130 y el 115 no está verificado (P-17). *→ Resuelta por R-09: corrección por modelo; el 115 sigue PENDIENTE del asesor.*
3. **A-20 resuelto.** El total del QR y del registro VERI*FACTU no descuenta la retención (VERIFICADO). El validador de documentos registrados (r3-fiscal §2.3) debe comparar el total del QR con `Σ bases + Σ cuotas`, no con el líquido. Afecta a `11-ia-ocr-automatizacion.md` y `12-seguridad-y-pruebas.md`.
4. **Legal R1, F2.** Decía «4 días **hábiles**». El RD 238/2026 dice 4 días **naturales**, sin contar sábados, domingos ni festivos nacionales. En la práctica el resultado es parecido, pero el texto de `04-investigacion-normativa.md` debe usar la redacción literal.
5. **Contradicción resuelta.** Las fechas de convalidación del RDL 15/2025 que daban Legal (11/12/2025) y Producto (16/12/2025) son las dos correctas: la primera es la votación y la segunda, la publicación.
