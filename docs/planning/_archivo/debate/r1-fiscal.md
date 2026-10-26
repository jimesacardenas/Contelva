# R1 — Agente 4: Fiscalidad española (autónomos)

Fecha de referencia: 2026-10-23. Ámbito: IVA, IRPF, modelos tributarios, facturación (contenido fiscal) y libros registro, para una persona física en territorio común (península y Baleares).

Leyenda: **VERIFICADO** = comprobado hoy en la fuente oficial citada. **SUPUESTO** = criterio conocido y coherente con la normativa, pero no releído hoy en la fuente primaria. **PENDIENTE** = requiere verificación adicional o la decisión de un asesor fiscal colegiado antes de codificarlo.

Advertencia transversal: ninguna cifra de este informe es asesoramiento fiscal. El producto debe presentar todas las cifras como **estimaciones** y no debe afirmar que una declaración es correcta.

---

## 1. Hallazgos con evidencia

### 1.1 IVA

| # | Hallazgo | Estado | Fuente |
|---|---|---|---|
| F-IVA-01 | Tipos vigentes: general 21 %, reducidos 10 % y 4 %, y 0 % en operaciones concretas. El Real Decreto-ley 7/2026 aplicó una rebaja temporal (21 % → 10 %) a electricidad, gas, pellets, leña y combustibles hasta el 30/06/2026, condicionada a la evolución del IPC. La propia AEAT publica dos versiones de la tabla con fechas de fin distintas. | VERIFICADO (tipos ordinarios). PENDIENTE (si la rebaja ha terminado a fecha de hoy) | https://sede.agenciatributaria.gob.es/Sede/iva/calculo-iva-repercutido-clientes/tipos-impositivos-iva.html · https://sede.agenciatributaria.gob.es/static_files/Sede/Tema/IVA/IVA_reperc/Tipos_IVA_2026_26_02_2026.pdf · https://sede.agenciatributaria.gob.es/Sede/todas-noticias/2026/marzo/23/medidas-materia-tributacion.html |
| F-IVA-02 | Exenciones del art. 20 de la LIVA relevantes para profesionales: asistencia sanitaria a personas físicas prestada por profesionales médicos o sanitarios (la cirugía estética sin fin terapéutico no está exenta, y acupuntores, naturópatas y masoterapeutas no se consideran sanitarios), y clases particulares impartidas por personas físicas sobre materias de los planes de estudio. Estas exenciones **no dan derecho a deducir** el IVA soportado. | VERIFICADO | https://sede.agenciatributaria.gob.es/Sede/ayuda/manuales-videos-folletos/manuales-practicos/manual-iva-2025/capitulo-03-entregas-realizadas-empresarios-profesionales/entregas-bienes-servic-realizadas-empresarios-profesionales/operaciones-exentas/exenciones-operaciones-interiores/exenciones-operaciones-medicas-sanitarias.html · https://sede.agenciatributaria.gob.es/Sede/ayuda/manuales-videos-folletos/manuales-practicos/folleto-actividades-economicas/5-impuesto-sobre-valor-anadido/5_1-actividades-exentas-iva.html |
| F-IVA-03 | Régimen especial del criterio de caja (RECC): pueden acogerse quienes tuvieron un volumen de operaciones de 2.000.000 € o menos el año anterior, y quedan excluidos quienes cobren en efectivo más de 100.000 € de un mismo destinatario. El IVA se devenga al cobrarse la factura o, si no se cobra, el 31/12 del año siguiente al de la operación. El cliente, aunque no esté acogido al régimen, **solo puede deducir cuando paga** (o el 31/12 del año siguiente) y debe anotar en su libro las fechas, los importes y el medio de pago. | VERIFICADO | https://sede.agenciatributaria.gob.es/Sede/iva/regimenes-tributacion-iva/criterio-caja.html · https://sede.agenciatributaria.gob.es/Sede/iva/regimenes-tributacion-iva/criterio-caja/contenido-regimen.html |
| F-IVA-04 | Modelo 303: se presenta del 1 al 20 de abril, julio y octubre, y del 1 al 30 de enero para el 4T. Tiene casillas propias para criterio de caja, recargo de equivalencia, régimen simplificado y prorrata. Las instrucciones no contienen ninguna regla general de redondeo. | VERIFICADO | https://sede.agenciatributaria.gob.es/Sede/todas-gestiones/impuestos-tasas/iva/modelo-303-iva-autoliquidacion_/instrucciones-2026.html |
| F-IVA-05 | La Orden HAC/27/2026 (BOE 26/01/2026) modifica los modelos 303 y 390 y las especificaciones de los libros registro de IVA. El cambio se refiere a combustibles que salen de depósito fiscal y no afecta al perfil típico de autónomo. Indica que **los formatos cambian casi cada año**. | VERIFICADO | https://www.boe.es/buscar/doc.php?id=BOE-A-2026-1761 |
| F-IVA-06 | Franquicia de IVA para pequeñas empresas (Directiva (UE) 2020/285, que debía aplicarse desde el 01/01/2025): **España no la ha transpuesto**. No hay ninguna ley publicada en el BOE. Solo constan un anteproyecto y una proposición no de ley, según fuentes secundarias. | VERIFICADO (la directiva y la ausencia de norma en las búsquedas en el BOE). PENDIENTE (seguimiento) | https://eur-lex.europa.eu/eli/dir/2020/285/oj/spa · seguimiento en https://www.boe.es |
| F-IVA-07 | Operaciones intracomunitarias: para obtener el NIF-IVA hay que darse de alta en el ROI mediante el modelo 036. El modelo 349 recoge las entregas y los servicios intracomunitarios (los servicios con la clave «S») y es trimestral si no se superan 50.000 € por trimestre. | VERIFICADO | https://sede.agenciatributaria.gob.es/Sede/iva/iva-operaciones-comercio-exterior/identificacion-realizar-operaciones-otros-empresarios-ue.html · https://sede.agenciatributaria.gob.es/static_files/Sede/Procedimiento_ayuda/GI28/instr_mod_349.pdf |
| F-IVA-08 | Servicios B2B prestados a un empresario de la UE: no están sujetos en España (regla general de localización del art. 69 LIVA), los autoliquida el cliente (inversión del sujeto pasivo) y la factura debe incluir la mención correspondiente. | SUPUESTO | LIVA art. 69 y 84: https://www.boe.es/buscar/act.php?id=BOE-A-1992-28740 |
| F-IVA-09 | Vehículos de turismo: se presume una afectación del 50 % para deducir el IVA, salvo que se pruebe otra. Se presume el 100 % en vehículos mixtos de mercancías, de transporte de viajeros, de autoescuela, de representantes comerciales, etc. | VERIFICADO | https://sede.agenciatributaria.gob.es/Sede/iva/que-iva-soportado-puedo-deducir/que-puedo-deducir.html |
| F-IVA-10 | Recargo de equivalencia (comerciantes minoristas personas físicas): el proveedor repercute un recargo (5,2 %, 1,4 %, 1,75 % o 0,5 %, que aparecen en las casillas del 303) y el minorista no presenta 303 por esa actividad. | VERIFICADO (los tipos, a través de las casillas del 303). SUPUESTO (la mecánica completa) | página de instrucciones del 303 (F-IVA-04) |
| F-IVA-11 | Prorrata: si se realizan a la vez operaciones exentas y operaciones con derecho a deducción, el IVA soportado solo se deduce en el porcentaje de prorrata (casillas 500-524 y regularización en la casilla 44). | VERIFICADO (existencia y casillas) | página de instrucciones del 303 |
| F-IVA-12 | Canarias (IGIC), Ceuta y Melilla (IPSI) quedan fuera del ámbito territorial de la LIVA. | SUPUESTO | LIVA art. 3 (BOE-A-1992-28740) |
| F-IVA-13 | SII: obligatorio para inscritos en el REDEME, grandes empresas (volumen superior a 6.010.121,04 €) y grupos de IVA. Para un autónomo típico solo es voluntario. | SUPUESTO | https://sede.agenciatributaria.gob.es (Suministro Inmediato de Información) |

### 1.2 Facturación (contenido fiscal; los requisitos técnicos de VERI*FACTU corresponden a Legal)

| # | Hallazgo | Estado | Fuente |
|---|---|---|---|
| F-FAC-01 | Se puede emitir factura simplificada hasta 400 € con IVA, y hasta 3.000 € en las actividades del art. 4.2 (comercio minorista, hostelería, transporte de personas, etc.). No se permite en determinadas entregas intracomunitarias. | VERIFICADO | RD 1619/2012, art. 4: https://www.boe.es/buscar/act.php?id=BOE-A-2012-14696 |
| F-FAC-02 | Factura simplificada «cualificada» (art. 7.2): si el destinatario es empresario y lo pide, deben constar su NIF y su domicilio, y la cuota de IVA desglosada. Un ticket sin esos datos **no permite deducir el IVA** (el art. 97 LIVA exige factura como justificante). | VERIFICADO (art. 7.2). SUPUESTO (art. 97 LIVA) | RD 1619/2012, art. 7.2 (misma URL) |
| F-FAC-03 | Plazo de expedición: en el momento de la operación. Si el destinatario es empresario, antes del día 16 del mes siguiente al devengo. | VERIFICADO | RD 1619/2012, art. 11 |
| F-FAC-04 | Facturas rectificativas: deben emitirse en cuanto se conozca la causa, y siempre que no hayan pasado 4 años desde el devengo. Se puede usar factura simplificada como rectificativa. | VERIFICADO | RD 1619/2012, arts. 15.3 y 4.1.b · https://sede.agenciatributaria.gob.es/Sede/iva/facturacion-registro/facturacion-iva/facturas-rectificativas.html |
| F-FAC-05 | Moneda: los importes pueden expresarse en cualquier divisa, pero la **cuota de IVA debe figurar en euros**. | VERIFICADO | RD 1619/2012, art. 12 |
| F-FAC-06 | **El art. 10 del RD 1619/2012 no regula el redondeo** (trata de la autenticidad y la integridad de la factura electrónica). Ningún artículo del Reglamento fija un método de redondeo. | VERIFICADO | RD 1619/2012, art. 10 |
| F-FAC-07 | Criterio administrativo sobre redondeo: según los resúmenes de doctrina, la resolución del TEAC RG 2233/2022 (26/11/2024) acepta el redondeo aritmético al céntimo más próximo y sostiene que, en ventas con precio IVA incluido, se redondea **sobre el total de la operación (ticket), no por unidad**. El TJUE (C-484/06) deja el método en manos de cada Estado. | SUPUESTO (no he leído el texto íntegro del TEAC). PENDIENTE (leer la resolución en DYCTEA) | https://www.iberley.es/resoluciones/resolucion-teac-00-02233-2022-00-00-26-11-2024-11672017 (fuente secundaria) |
| F-FAC-08 | Conservación: 4 años como mínimo (prescripción de la LGT, contados desde que termina el plazo de la declaración). En bienes de inversión, el periodo de regularización más 4 años. El art. 30 del Código de Comercio exige 6 años para libros y justificantes de empresarios, y la AEAT advierte de que ese plazo no coincide con el fiscal. | VERIFICADO | https://sede.agenciatributaria.gob.es/Sede/iva/facturacion-registro/facturacion-iva/obligacion-conservar-facturas.html |
| F-FAC-09 | VERI*FACTU (RD-ley 15/2025, BOE 03/12/2025): los contribuyentes del Impuesto sobre Sociedades deben estar adaptados antes del 01/01/2027, y **el resto (autónomos) antes del 01/07/2027**. Los productores de software tienen 9 meses desde la entrada en vigor de la orden ministerial, plazo que según fuentes secundarias ya venció el 29/07/2025. | VERIFICADO (las fechas de los obligados). PENDIENTE (el plazo de los productores; es tarea de Legal) | https://www.boe.es/buscar/doc.php?id=BOE-A-2025-24446 |

### 1.3 IRPF del autónomo (estimación directa)

| # | Hallazgo | Estado | Fuente |
|---|---|---|---|
| F-IRPF-01 | Retención en facturas de actividades profesionales: 15 %. Baja al **7 % en el año de inicio y en los dos siguientes**, siempre que no se haya ejercido actividad profesional el año anterior y que se **comunique al pagador**. | VERIFICADO | RIRPF art. 95.1: https://www.boe.es/buscar/act.php?id=BOE-A-2007-6820 |
| F-IRPF-02 | Solo retienen los pagadores obligados (empresarios y profesionales en su actividad, entidades). Un **cliente particular no retiene**. | SUPUESTO | RIRPF art. 76 (misma URL) |
| F-IRPF-03 | Retención sobre alquiler de inmuebles urbanos: 19 % sobre todo lo que se paga al arrendador, sin IVA. Se declara en los modelos 115 y 180. | VERIFICADO | RIRPF art. 100 |
| F-IRPF-04 | Pago fraccionado del modelo 130 en estimación directa: **20 % del rendimiento neto acumulado desde el 1 de enero**, menos las retenciones e ingresos a cuenta y los pagos fraccionados anteriores. Si el rendimiento neto del año anterior fue de 12.000 € o menos, se resta además una minoración trimestral de 100 € (hasta 9.000 €), 75 € (hasta 10.000 €), 50 € (hasta 11.000 €) o 25 € (hasta 12.000 €). En estimación objetiva (modelo 131) el pago es del 4 %, 3 % o 2 %. | VERIFICADO | RIRPF art. 110 |
| F-IRPF-05 | No están obligados al 130 los profesionales a los que se retuvo **al menos el 70 % de los ingresos** del año anterior. | VERIFICADO | RIRPF art. 109 |
| F-IRPF-06 | Plazos del 130: del 1 al 20 de abril, julio y octubre, y del 1 al 30 de enero. | VERIFICADO | RIRPF art. 111 |
| F-IRPF-07 | Estimación directa simplificada: las provisiones y los gastos de difícil justificación son el **5 % del rendimiento neto (sin contar este concepto), con un máximo de 2.000 €** en el ejercicio 2025. No se aplican si se usa la reducción del art. 26.1 del RIRPF (autónomos económicamente dependientes). El 7 % se aplicó en ejercicios anteriores por normas temporales. **El porcentaje de 2026 no lo he confirmado.** | VERIFICADO (2025 y el texto vigente del art. 30 RIRPF). PENDIENTE (2026) | https://sede.agenciatributaria.gob.es/Sede/Ayuda/25Presentacion/100/7_4_2.html · RIRPF art. 30 · LIRPF art. 30.2.4ª |
| F-IRPF-08 | Suministros de la vivienda habitual parcialmente afecta: deducible el **30 % × la proporción de metros cuadrados afectos**, salvo que se pruebe otro porcentaje. | VERIFICADO | LIRPF art. 30.2.5ª.b: https://www.boe.es/buscar/act.php?id=BOE-A-2006-20764 |
| F-IRPF-09 | Manutención propia: deducible si se consume en establecimientos de restauración u hostelería, se paga **por medios electrónicos** y no supera los límites reglamentarios de las dietas. | VERIFICADO (requisitos). SUPUESTO (importes: 26,67 €/día en España y 48,08 € en el extranjero sin pernocta; 53,34 € y 91,35 € con pernocta, según el art. 9 RIRPF) | LIRPF art. 30.2.5ª.c · RIRPF art. 9 |
| F-IRPF-10 | Seguro de enfermedad: hasta 500 € al año por persona (contribuyente, cónyuge e hijos menores de 25 años que convivan) y 1.500 € en caso de discapacidad. | VERIFICADO | LIRPF art. 30.2.5ª.a |
| F-IRPF-11 | La cuota de autónomos (RETA) es un gasto deducible del rendimiento de la actividad. | SUPUESTO | Manual práctico de Renta de la AEAT (capítulo de actividades económicas) |
| F-IRPF-12 | Requisitos generales de un gasto deducible: estar vinculado a la actividad, imputarse en el periodo correcto, justificarse (factura completa a nombre del titular) y anotarse en los libros. | SUPUESTO | LIRPF art. 28-30 · Orden HAC/773/2019 |
| F-IRPF-13 | Libros registro del IRPF (Orden HAC/773/2019, vigente desde 2020): deben incluir el NIF de la contraparte y pueden servir también como libros de IVA (art. 12) si cumplen el art. 62.3 del RIVA. La AEAT publica un formato de referencia. | VERIFICADO (fuentes secundarias coincidentes y página de la AEAT). PENDIENTE (diseño de registro concreto) | https://sede.agenciatributaria.gob.es/Sede/iva/facturacion-registro/libros-registro-iva/libro-registro-soporte-electronico.html |
| F-IRPF-14 | Módulos: los límites de 250.000 € se prorrogan para 2026 (RDL 16/2025, según la nota del texto consolidado de la LIRPF). El anteproyecto para transponer la directiva menciona además el fin de los módulos. | SUPUESTO (las fuentes son secundarias) | DT 32ª LIRPF (BOE-A-2006-20764) |

### 1.4 Modelos y censo

| Modelo | Uso | Periodo | Estado |
|---|---|---|---|
| 303 / 390 | IVA trimestral / resumen anual (el 390 se presenta en enero) | 1-20 abr/jul/oct; 1-30 ene | VERIFICADO (303); SUPUESTO (exenciones de presentar el 390) |
| 130 / 131 | Pago fraccionado IRPF en estimación directa / en estimación objetiva | mismos plazos | VERIFICADO |
| 111 / 190 | Retenciones a trabajadores y profesionales / resumen anual (enero) | trimestral si no hay gran empresa | SUPUESTO |
| 115 / 180 | Retenciones por alquiler / resumen anual (enero) | trimestral | SUPUESTO (plazos); VERIFICADO (19 %) |
| 347 | Operaciones con un tercero que superen **3.005,06 € con IVA** en el año (en valor absoluto). Se presenta en febrero. No lo presentan quienes ya informan a través del SII. | anual | VERIFICADO: https://sede.agenciatributaria.gob.es/Sede/ayuda/manuales-videos-folletos/manuales-practicos/folleto-actividades-economicas/8-declaraciones-informativas/8_2-declaracion-anual-operaciones-terceros-347.html |
| 349 | Operaciones intracomunitarias | trimestral (≤ 50.000 €) | VERIFICADO |
| 100 | Renta anual | abril-junio | SUPUESTO |
| 036 | Alta, modificación y baja censal. **El modelo 037 está suprimido desde el 03/02/2025** (Orden HAC/1526/2024). | — | VERIFICADO: https://www.boe.es/boe/dias/2025/01/09/pdfs/BOE-A-2025-410.pdf · https://sede.agenciatributaria.gob.es/Sede/todas-noticias/2025/enero/9/orden-ministerial-modificacion-declaraciones-censales.html |

### 1.5 Lección del máster

`D:\DessarolloIA\md_docs\060-reglas-bases-de-conocimiento-y-documentacion\09-taller-practico-gestor-de-finanzas.md` no contiene reglas fiscales españolas. Su `lib/money.ts` convierte los importes a `number` de coma flotante (`decimalToNumber`, `addAmounts`). **Es un antipatrón para Contelva**: las pruebas TC-05 y TC-06 de la sección 5 fallarían con coma flotante. Sí aporta una idea útil: el modelo de datos es lo que tiene menor margen de error y exige revisión humana. (VERIFICADO, lectura local.)

---

## 2. Propuesta para el área fiscal

### 2.1 Perfil fiscal soportado en el MVP (decisión)

**Dentro del MVP:** persona física con domicilio fiscal en territorio común, en **IVA régimen general** con criterio de devengo, en **IRPF estimación directa (normal o simplificada)**, con actividad profesional o empresarial de servicios, y operaciones nacionales a tipos 21, 10, 4 y 0 o exentas por el art. 20 (solo si toda su actividad está exenta, sin prorrata).

**Fuera del MVP. El sistema detecta el caso en la configuración, lo bloquea o avisa, y nunca calcula en silencio:**

| Caso | Motivo | Tratamiento en el MVP |
|---|---|---|
| Módulos (131) y régimen simplificado de IVA | Cálculo por índices, posible desaparición (F-IRPF-14) | Bloqueo en el alta con el mensaje «perfil no soportado» |
| Recargo de equivalencia | El minorista no presenta 303, y el cálculo del lado proveedor añade complejidad | Bloqueo para el titular. El sistema registra el recargo que aparece en facturas recibidas como importe no deducible (Fase 2) |
| REAGP (agricultura) | Compensaciones y retenciones del 1-2 % | Bloqueo |
| Prorrata (actividad mixta exenta y no exenta) | Regularización anual | Aviso y bloqueo de la estimación de IVA |
| Criterio de caja (RECC) como emisor | Devengo al cobro | Fase 2. **El modelo de datos debe separar ya `issueDate`, `accrualDate` y los cobros** |
| Facturas recibidas de proveedores en RECC | La deducción se difiere al pago (F-IVA-03) | MVP mínimo: marca `supplierCashBasis` y la deducción se fecha en el pago. Coste bajo y evita errores |
| Operaciones intracomunitarias (ROI, VIES, 349) y servicios B2B a la UE | Inversión del sujeto pasivo, mención obligatoria, 349 | **Fase 2 con prioridad alta** (es frecuente entre freelancers tecnológicos). Conflicto previsto con Producto |
| Ventas a distancia y OSS/IOSS | Fuera del perfil de servicios profesionales | Fuera |
| Bienes de inversión y amortizaciones | Tablas de amortización y regularización del IVA durante 5 o 10 años | Fase 2. En el MVP se registra el gasto como «pendiente de amortizar», sin deducción en el IRPF |
| Moneda extranjera | Cuota en euros obligatoria (F-FAC-05) y tipo de cambio | Fuera: emisión y registro solo en EUR |
| Canarias, Ceuta y Melilla; País Vasco y Navarra (forales) | Otro impuesto u otra normativa | Fuera, con bloqueo por domicilio fiscal |
| Franquicia de IVA | No está transpuesta (F-IVA-06) | No se implementa. **El tipo de régimen se modela como un valor enumerado ampliable** |
| Trabajadores por cuenta ajena (111 de nómina) | Nóminas | Fuera. Sí se registran las retenciones del 111 a profesionales y del 115 por alquiler |

### 2.2 Reglas de cálculo y de dinero (decisiones)

1. **Aritmética decimal** en todas las capas: `decimal` en .NET, `numeric(18,2)` para importes y `numeric(18,6)` para precios unitarios o cantidades en PostgreSQL. En Angular, solo cadenas o una librería decimal. Nunca `number` o `double` para el dinero. Si un cálculo depende de la coma flotante, la prueba falla.
2. **Redondeo:** al céntimo, **redondeando las mitades hacia arriba en valor absoluto** (`MidpointRounding.AwayFromZero`). No se usa el redondeo bancario. Es SUPUESTO por la práctica administrativa (F-FAC-07). PENDIENTE: asesor y Legal deben confirmarlo junto con las tolerancias de validación de VERI*FACTU.
3. **Granularidad (decisión propuesta):**
   - `lineBase = round(qty × unitPrice − discount)` por línea.
   - `taxBase[rate] = Σ lineBase` agrupando por tipo.
   - `taxAmount[rate] = round(taxBase[rate] × rate)`: **se redondea una vez por tipo y por factura, no por línea**. Esto es coherente con el criterio del TEAC de redondear sobre el total y con el desglose por tipo que exige el art. 6 del RD 1619/2012.
   - Retención: `round(Σ bases sujetas × withholdingRate)`.
   - `total = Σ bases + Σ cuotas − retención`.
4. **Precio con IVA incluido (tickets y gastos capturados por OCR):** `base = round(gross / (1 + rate))` y `taxAmount = gross − base`. Así se cuadra el total del documento, que es lo que exige la conciliación. Si hay varios tipos, se toman las bases y cuotas desglosadas en el ticket y **nunca se recalculan**: se guarda lo que figura en el documento y, si el recálculo difiere más de 0,01 € por tipo, se avisa.
5. **Datos del documento frente a datos calculados:** en facturas recibidas se guardan los importes del documento y se valida su coherencia (base × tipo ≈ cuota, con tolerancia de ±0,01 € por tipo). Si no son coherentes, la factura queda en «revisión».
6. **Facturas emitidas inmutables:** se corrigen solo mediante rectificativa (por sustitución o por diferencias, art. 15). Nunca con una edición. Es requisito existente en el brief y también exigencia de VERI*FACTU.
7. **Motor de reglas fiscales versionado por fecha:** tabla `TaxRule(code, validFrom, validTo, value, sourceUrl)` para tipos de IVA, porcentajes de retención, % de gastos de difícil justificación, topes (2.000 €, 500 €, dietas, 3.005,06 €), etc. Las reglas temporales (como el RDL 7/2026) y los porcentajes que cambian de un ejercicio a otro (5 % / 7 %) se gestionan sin desplegar código. Cada regla tiene una prueba asociada.

### 2.3 Deducibilidad de gastos (decisión de producto fiscal)

El producto **no decide** si un gasto es deducible: **propone** una categoría con un porcentaje de afectación predeterminado y una explicación, y el usuario confirma. Estados del gasto: `deducible`, `parcial(%)`, `no_deducible`, `pendiente_revision`.

| Categoría | IVA deducible por defecto | IRPF deducible por defecto | Estado |
|---|---|---|---|
| Factura completa de un gasto 100 % afecto | 100 % | 100 % | SUPUESTO |
| Ticket simplificado sin NIF del destinatario | 0 % | 100 % (si está justificado y afecto) | VERIFICADO (IVA, F-FAC-02); PENDIENTE (aceptación de tickets en el IRPF; criterio del asesor) |
| Vehículo de turismo (compra, combustible, reparaciones) | 50 % | 0 % por defecto (en el IRPF la afectación debe ser exclusiva) y editable | VERIFICADO (IVA); SUPUESTO (IRPF) |
| Suministros de la vivienda (luz, agua, internet) | **PENDIENTE** (criterio de la DGT sobre el IVA en la vivienda) | 30 % × % de superficie afecta | VERIFICADO (IRPF) |
| Teléfono móvil de uso mixto | % configurable (por defecto 50 %, marcado como «revisar») | igual | SUPUESTO |
| Manutención | 100 % si hay factura completa | dentro de los límites de las dietas y si se pagó con medios electrónicos | VERIFICADO (requisitos) |
| Cuota RETA | no aplica (no lleva IVA) | 100 % | SUPUESTO |
| Seguro de enfermedad | exento de IVA | hasta 500 € por persona y año | VERIFICADO |

### 2.4 Fórmulas de estimación (para el módulo Impuestos/Tesorería)

Todas se muestran con la etiqueta «Estimación orientativa. No sustituye a la autoliquidación ni a un asesor».

**A. IVA estimado del trimestre T (303, régimen general):**

```
ivaDevengado(T) = Σ taxAmount de facturas emitidas con accrualDate ∈ T (incluye rectificativas con signo)
ivaDeducible(T) = Σ (taxAmount × deductiblePct) de facturas recibidas válidas para deducir,
                  con fecha de registro contable ∈ T (y, si supplierCashBasis, fecha de pago ∈ T)
ISP(T)          = cuota autoliquidada en inversión del sujeto pasivo, que se suma a devengado y a deducible
                  (efecto neto 0; Fase 2)
resultado(T)    = ivaDevengado − ivaDeducible − compensacionPendienteDePeriodosAnteriores
si resultado < 0: en 1T-3T queda "a compensar"; en 4T, "a compensar o devolver" (elección del usuario)
```

Límites: no tiene en cuenta prorrata, bienes de inversión ni regularizaciones. Solo se deduce el IVA de documentos con estado `deducible` o `parcial`. Que el IVA pueda deducirse en un trimestre posterior (dentro de 4 años) es una opción del usuario, y el valor por defecto es el trimestre de registro.

**B. Pago fraccionado 130 estimado (estimación directa):**

```
RN_acum(T) = Σ ingresos (base sin IVA) desde el 1/1 hasta el fin de T
           − Σ gastos deducibles en el IRPF (base + IVA no deducible) en el mismo periodo
           − [solo en ED simplificada] provisión de gastos de difícil justificación prorrateada:
             min(pct(ejercicio) × RN_previo_acum, 2.000 € × T/4)     ← PENDIENTE: validar su uso en el 130
pago(T)    = max(0, 20 % × RN_acum(T)
                    − retencionesSoportadas_acum(T)
                    − Σ pagos(T') de trimestres anteriores con resultado positivo
                    − minoracion(RN_anioAnterior) × T)
minoracion = 100 € si RN ≤ 9.000; 75 € si ≤ 10.000; 50 € si ≤ 11.000; 25 € si ≤ 12.000; 0 € en otro caso
si ≥ 70 % de los ingresos del año anterior tuvieron retención → "no obligado al 130" (art. 109)
```

Límites: excluye la deducción por vivienda del art. 110.3.d y los rendimientos de otras fuentes.

**C. Reserva recomendada (tesorería):**

```
reservaIVA  = max(0, resultado(T_actual)) + IVA de facturas emitidas pendientes de cobro (prudencia)
reservaIRPF = obligado130 ? pago(T_actual) estimado
                          : max(0, tasaReservaIRPF × RN_acum − retencionesSoportadas_acum)
tasaReservaIRPF: configurable por el usuario, 20 % por defecto (SUPUESTO; el tipo marginal real depende de la Renta)
reservaTotal = reservaIVA + reservaIRPF + retenciones practicadas pendientes de ingresar (111/115)
```

Es una **recomendación de tesorería**, no una cuota tributaria. Hay que explicar que la Renta anual (modelo 100) puede salir a pagar por encima de lo reservado.

---

## 3. Riesgos y preguntas abiertas (necesitan decisión humana o de un asesor)

1. **R1 (alto):** que el usuario confíe en la estimación como si fuera la cifra oficial. Mitigación: avisos, explicación del cálculo («¿de dónde sale esta cifra?») y nunca la palabra «a pagar» sin el calificativo «estimado».
2. **R2:** las reglas cambian todos los años (5 % / 7 %, tipos temporales, formatos de libros y de modelos). Mitigación: el motor de reglas versionado y una revisión normativa trimestral como tarea del backlog.
3. **P1 (PENDIENTE):** porcentaje de gastos de difícil justificación en 2026, y si se puede usar en el 130.
4. **P2 (PENDIENTE):** criterio de la DGT sobre el IVA de los suministros de una vivienda parcialmente afecta.
5. **P3 (PENDIENTE):** método de redondeo y tolerancias que aceptan los servicios de VERI*FACTU (con Legal).
6. **P4 (decisión de producto):** ¿entran en el MVP los servicios B2B a la UE? Recomiendo la Fase 2 inmediata, no el MVP.
7. **P5:** ¿se presentan los modelos? Recomiendo que **no**: solo borradores con las casillas principales y exportación. La presentación telemática implica certificados, apoderamientos y responsabilidad legal.
8. **P6:** ¿se valida el NIF de clientes y proveedores? Recomiendo validar el algoritmo de NIF/NIE/CIF en el MVP, y el servicio de la AEAT y VIES más adelante.
9. **R3:** al deducir el IVA de un ticket leído por OCR sin NIF del destinatario se produce una deducción indebida. Mitigación: el OCR nunca marca un documento como `deducible` para el IVA si no detecta el NIF del titular y la cuota desglosada.
10. **R4:** que se pierda la trazabilidad entre la cifra estimada y los documentos que la generan. Cada estimación debe poder desglosarse hasta cada factura.

---

## 4. Qué necesito de otros expertos y conflictos previstos

- **Producto/UX:** conflicto por simplicidad. Querrán ocultar regímenes, porcentajes de afectación y estados de revisión. Mi posición: un asistente de alta que detecte perfiles no soportados es innegociable, y lo mismo el aviso de «estimado». Sí acepto valores por defecto inteligentes y lenguaje llano. También es probable que pidan facturar a clientes de la UE desde el MVP (ver P4).
- **Legal/Cumplimiento:** VERI*FACTU (registro de facturación encadenado, QR, inmutabilidad, declaración responsable del productor). Hay que decidir si la facturación del MVP es «sistema VERI*FACTU» o se limita a **registrar facturas emitidas con otra herramienta** hasta certificar el cumplimiento. Mi recomendación fiscal: rectificativas e inmutabilidad desde el primer día, sea cual sea la opción.
- **Arquitectura/Datos:** módulo `Taxation` como **única** fuente de lógica fiscal (es regla del brief: no duplicar), consumido por Facturación, Gastos y Tesorería. `decimal` en todas partes. Fechas separadas (`issueDate`, `operationDate`, `accrualDate`, `registrationDate`, `paymentDate`). Reglas versionadas.
- **IA/OCR:** los campos mínimos a extraer son NIF del emisor, NIF del destinatario, número, fecha, bases y cuotas por tipo, retención y total. El documento queda en `pendiente_revision` hasta que lo confirme una persona.
- **QA:** convertir la sección 5 en pruebas parametrizadas, y añadir pruebas de propiedad (`total == Σ bases + Σ cuotas − retención`).

---

## 5. Tabla de trazabilidad: regla → fuente → módulo → prueba

| Regla | Fuente | Módulo | Prueba |
|---|---|---|---|
| Tipos IVA 21/10/4/0 y vigencias | AEAT tipos IVA 2026 | Taxation (reglas) | TC-01, TC-04, regla por fecha |
| Exención art. 20 sin deducción | Manual IVA 2025 AEAT | Taxation, Facturación | TC-18 |
| Retención 15 % / 7 % | RIRPF art. 95.1 | Facturación, Taxation | TC-01, TC-02 |
| Sin retención a particular | RIRPF art. 76 | Facturación | TC-03 |
| Redondeo por tipo y factura, mitades hacia arriba | TEAC 2233/2022 (SUPUESTO) | Taxation (Money) | TC-05, TC-05b |
| Precio con IVA incluido | Decisión propia + TEAC | Gastos/OCR | TC-06 |
| Ticket sin NIF: IVA no deducible | RD 1619/2012 art. 7.2 | Gastos | TC-07 |
| Vehículo 50 % IVA | AEAT «¿Qué me puedo deducir?» | Gastos | TC-07 |
| 303: compensación de cuotas negativas | Instrucciones 303 | Taxation | TC-08 |
| 130: 20 % acumulado, retenciones y pagos previos | RIRPF art. 110 | Taxation | TC-09 |
| Minoración del 130 | RIRPF art. 110.3.c | Taxation | TC-09b |
| No obligado al 130 (≥ 70 %) | RIRPF art. 109 | Taxation | TC-10 |
| Suministros 30 % × superficie afecta | LIRPF art. 30.2.5ª.b | Gastos | TC-11 |
| RETA deducible | Manual Renta | Gastos | TC-12 |
| Rectificativa por diferencias | RD 1619/2012 art. 15 | Facturación | TC-13 |
| Umbral del 347 | Folleto AEAT 347 | Informes | TC-14 |
| Seguro de enfermedad ≤ 500 € | LIRPF art. 30.2.5ª.a | Gastos | TC-15 |
| Difícil justificación 5 % hasta 2.000 € | AEAT Renta 2025 · RIRPF art. 30 | Taxation | TC-16 |
| Límite de factura simplificada 400 € | RD 1619/2012 art. 4 | Facturación/Gastos | TC-20 |
| Criterio de caja del proveedor (deducción al pagar) | AEAT RECC | Gastos, Taxation | TC-21 |
| Cuota en EUR | RD 1619/2012 art. 12 | Facturación | TC-22 |
| Perfiles no soportados bloqueados | Decisión de alcance | Configuración | TC-19 |
| Conservación de 4 y 6 años | AEAT conservación | Documentos/Auditoría | TC-23 |

---

## 6. Casos de prueba fiscales de referencia (para QA)

Convención: importes en EUR, redondeo al céntimo con las mitades hacia arriba en valor absoluto, IVA calculado por tipo y por factura.

| ID | Entrada | Resultado esperado |
|---|---|---|
| TC-01 | Factura profesional a una empresa: base 1.000,00, IVA 21 %, retención 15 % | Cuota 210,00; retención 150,00; total 1.060,00 |
| TC-02 | Igual que TC-01, con un autónomo en el segundo año desde su alta, sin actividad el año anterior y que comunicó el 7 % | Retención 70,00; total 1.140,00. En el cuarto año, la regla vuelve al 15 % |
| TC-03 | Base 1.000,00 a un cliente particular | Retención 0,00; total 1.210,00. El sistema impide aplicar retención a un cliente particular |
| TC-04 | Línea A con base 100,00 al 21 % y línea B con base 50,00 al 10 % | Cuotas 21,00 y 5,00; total 176,00; dos desgloses por tipo |
| TC-05 | Tres líneas de 0,07 al 21 % | Base 0,21; cuota **0,04** (por tipo; con redondeo por línea saldría 0,03); total 0,25 |
| TC-05b | Una línea de 0,50 al 21 % (0,105) | Cuota **0,11** (el redondeo bancario o la coma flotante darían 0,10, que es un fallo) |
| TC-06 | Ticket de 10,00 con IVA incluido al 21 % | Base 8,26; cuota 1,74; base + cuota = 10,00 |
| TC-07 | 3T: emitidas con base 10.000,00 al 21 %; recibida con factura completa de base 1.000,00 al 21 %; ticket sin NIF con base 50,00 y cuota 10,50; combustible de turismo con base 100,00 y cuota 21,00 | Devengado 2.100,00; deducible 210,00 + 0 + 10,50 = 220,50; resultado estimado del 303: **1.879,50** |
| TC-08 | 1T: devengado 210,00 y deducible 500,00. 2T: devengado 1.000,00 y deducible 100,00 | 1T: −290,00 a compensar. 2T: 900,00 − 290,00 = **610,00** |
| TC-09 | ED. 1T: ingresos 10.000, gastos 4.000, retenciones 600 (sobre 4.000 facturados con retención del 15 %). 2T acumulado: ingresos 22.000, gastos 9.000, retenciones acumuladas 1.500. RN del año anterior de 30.000 | 130 del 1T: 20 % × 6.000 − 600 = **600,00**. 130 del 2T: 20 % × 13.000 − 1.500 − 600 = **500,00** |
| TC-09b | 1T con RN de 2.000 sin retenciones; RN del año anterior de 8.500 | 400 − 100 (minoración) = **300,00** |
| TC-09c | 1T con RN de 3.000 y retenciones de 900 | max(0, 600 − 900) = **0,00** (no da cifra negativa a ingresar) |
| TC-10 | Año anterior: el 80 % de los ingresos tuvo retención | Estado «no obligado al 130». La reserva IRPF usa la tasa configurable |
| TC-11 | Luz con base 100,00 y cuota 21,00; vivienda con un 20 % de superficie afecta | Gasto IRPF deducible: 30 % × 20 % = 6 % → **6,00**. IVA: PENDIENTE (P2); por defecto 0 y marcado para revisión |
| TC-12 | Cuota RETA de 300,00 al mes en un trimestre | Gasto deducible de 900,00; IVA 0 |
| TC-13 | Factura de base 1.000, IVA 21 % y retención 15 %. Rectificativa por diferencias con base −200 | Cuota −42,00; retención −30,00; total −212,00. La factura original no cambia; la rectificativa la referencia |
| TC-14 | Proveedor con 3.005,06 al año (IVA incluido) / proveedor con 3.005,07 | No aparece en el 347 / sí aparece en el 347 |
| TC-15 | Seguro de enfermedad del titular de 600,00 al año | Deducible **500,00** |
| TC-16 | ED simplificada 2025, RN previo de 30.000 / de 50.000 | 1.500,00 / **2.000,00** (tope) |
| TC-17 | Servicio B2B a la UE en el MVP | El sistema bloquea la emisión con el mensaje «operación intracomunitaria no soportada» (Fase 2) |
| TC-18 | Servicio sanitario exento, base 100,00 | IVA 0,00; mención de la exención por el art. 20.Uno.3º; el IVA soportado no se deduce y la estimación del 303 es 0 |
| TC-19 | Alta con régimen de módulos, recargo de equivalencia, domicilio en Canarias o actividad con prorrata | Bloqueo con el mensaje «perfil no soportado» y sin estimaciones |
| TC-20 | Factura simplificada de 450,00 con IVA para un servicio profesional | Error: supera el límite de 400 € |
| TC-21 | Factura recibida de un proveedor en RECC en el 1T, pagada en el 2T; cuota 21,00 | Deducible en el 2T, no en el 1T |
| TC-22 | Intento de emitir una factura en USD | Bloqueado en el MVP (solo EUR) |
| TC-23 | Intento de borrar una factura emitida, o un documento del ejercicio N cuando aún no han pasado 6 años | Se rechaza; solo se permite anular mediante rectificativa o archivar |
| TC-24 | Una regla de tipo con `validTo` de 30/06/2026 (electricidad al 10 %) frente a una operación del 15/07/2026 | Se aplica el 21 % |

---

## 7. Distinción requisito existente / nueva recomendación

- **Requisito existente (brief):** IVA estimado con reglas validadas, no duplicar la lógica fiscal, no modificar facturas emitidas de forma no conforme, y cambios de reglas siempre acompañados de pruebas.
- **Nueva recomendación (este informe):** perfil fiscal acotado con bloqueo de los perfiles no soportados, motor de reglas versionado por fecha y con la URL de su fuente, redondeo por tipo y factura, `decimal` obligatorio, marca de proveedor en criterio de caja, estado `pendiente_revision` para todo lo que venga del OCR, y borradores de modelos sin presentación telemática.
