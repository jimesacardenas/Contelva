# R2 — Agente 4: Fiscalidad española — crítica cruzada

Fecha de referencia: 2026-10-23. He leído los 7 informes r1 de los demás expertos completos, salvo `r1-frontend-angular.md`, del que solo he revisado los apartados de importes, fechas, sesión y documentos.
Marcas: **VERIFICADO** (fuente oficial, consultada hoy o en R1 con URL), **SUPUESTO**, **PENDIENTE**.

---

## 1. Objeciones dirigidas

### A producto-benchmark

**O-fiscal-1. La fórmula de «Tu dinero real» puede sumar dinero que no existe.**
- Afirmación criticada (`r1-producto-benchmark.md` §2.3.1): «saldo cobrado − IVA repercutido pendiente + IVA soportado deducible − pago fraccionado IRPF estimado − cuota RETA del periodo».
- Por qué es un error:
  - Si el IVA soportado supera al repercutido, la fórmula **suma** la diferencia al disponible. Pero un resultado negativo del 303 en los trimestres 1 a 3 solo se puede compensar en periodos posteriores; no se devuelve en efectivo. Solo en el 4T puede pedirse la devolución, y llega meses después. Fuente: instrucciones del modelo 303, https://sede.agenciatributaria.gob.es/Sede/todas-gestiones/impuestos-tasas/iva/modelo-303-iva-autoliquidacion_/instrucciones-2026.html.
  - «IVA repercutido pendiente» es ambiguo. Con criterio de devengo, el IVA de una factura emitida se debe **aunque la factura no se haya cobrado**. La reserva tiene que incluirlo, aunque eso deje el disponible en negativo.
  - Restar la «cuota RETA del periodo» resta dos veces si ya se registró como pago, porque entonces ya está descontada del saldo.
- Propuesta: la fórmula de C5 (§2), que toma `max(0, …)` en la reserva de IVA, no suma créditos fiscales y trata la RETA como un «próximo pago» solo si aún no se ha cargado.

**O-fiscal-2. «Admitir 10 % y 4 % solo si Fiscal lo valida» mezcla emisión y recepción.**
- Afirmación criticada (`r1-producto-benchmark.md` §2.1): el MVP admitiría 10 % y 4 % solo si Fiscal lo valida.
- Por qué es un error: los tipos 21, 10, 4 y 0 están vigentes (VERIFICADO en R1: https://sede.agenciatributaria.gob.es/Sede/iva/calculo-iva-repercutido-clientes/tipos-impositivos-iva.html). En los **gastos** son imprescindibles: restauración y transporte van al 10 %, y algunos libros al 4 %. Limitar el catálogo rompe el registro de gastos.
- Propuesta: catálogo completo (21/10/4/0, exento y no sujeto) para documentos recibidos. Para ingresos, el usuario elige el tipo, con 21 % por defecto.

**O-fiscal-3. Hueco en la exclusión de lo intracomunitario: los servicios recibidos de empresas de la UE.**
- Afirmación criticada (`r1-producto-benchmark.md` §2.1, y mi propio R1): «Operaciones intracomunitarias… fuera».
- Por qué es un riesgo: el perfil P1 (diseñadora o desarrollador) compra casi siempre servicios a proveedores de la UE (publicidad, software o nube facturados desde Irlanda y similares). Muchas de esas facturas llegan **sin IVA, con inversión del sujeto pasivo**. Si se bloquean, el producto no sirve para el segmento. Si se tratan como gasto sin IVA, el 303 queda incompleto, porque esa cuota se autoliquida y se deduce, y además hace falta el NIF-IVA (alta en el ROI) y el modelo 349. Fuentes: ROI y NIF-IVA, VERIFICADO en https://sede.agenciatributaria.gob.es/Sede/iva/iva-operaciones-comercio-exterior/identificacion-realizar-operaciones-otros-empresarios-ue.html; modelo 349, VERIFICADO en https://sede.agenciatributaria.gob.es/static_files/Sede/Procedimiento_ayuda/GI28/instr_mod_349.pdf; mecánica de autoliquidación, SUPUESTO (LIVA art. 84).
- Propuesta: soporte **mínimo** en el MVP, solo como receptor:
  - Marcar el documento como `reverseChargeReceived`.
  - En la estimación del 303, sumar la misma cuota a «devengado» y a «deducible». El efecto es neutro con deducción plena, así que la cifra no cambia.
  - Mostrar un aviso con la obligación formal (casillas del 303, 349, ROI). Los números de casilla quedan PENDIENTES de verificar en el formulario vigente.
  - **La emisión de facturas a clientes de la UE sigue fuera.**

**O-fiscal-4. La métrica «≤ 1 % o ≤ 5 € frente al modelo presentado» necesita una referencia clara.**
- Afirmación criticada: §2.8.
- Por qué es un riesgo: el modelo que presenta la gestoría puede incluir ajustes que Contelva no conoce (prorrata, regularizaciones, deducciones trasladadas a otro periodo). Esas diferencias contarían como error del producto.
- Propuesta: medir solo sobre trimestres en los que el usuario confirme que no hubo ajustes ajenos, y registrar el motivo de cada desviación.

### A legal-seguridad

**O-fiscal-5. Conservación de «6 años desde el devengo»: el punto de partida es incorrecto y faltan ampliaciones.**
- Afirmación criticada (`r1-legal-seguridad.md` §2.4).
- Por qué es un error:
  - La prescripción de 4 años empieza a contar **al terminar el plazo de presentación de la declaración**, no en el devengo. Fuente VERIFICADA: https://sede.agenciatributaria.gob.es/Sede/iva/facturacion-registro/facturacion-iva/obligacion-conservar-facturas.html.
  - El art. 30 del Código de Comercio cuenta los 6 años **desde el último asiento** de los libros, que es en la práctica el cierre del ejercicio.
  - Ejemplo: un gasto del 15/01/N, contado desde el devengo, se podría purgar el 15/01/N+6, antes de que acaben los 6 años contados desde el cierre del ejercicio N (31/12/N+6).
  - Ampliaciones necesarias:
    - Bienes de inversión: periodo de regularización más 4 años (VERIFICADO en la misma página).
    - Ejercicios con IVA «a compensar» o rendimientos negativos pendientes: la Administración puede comprobarlos durante **10 años** (LGT art. 66 bis, VERIFICADO por Legal). La obligación de aportar los justificantes en ese caso (LGT art. 70.3) es SUPUESTO.
    - Interrupciones de la prescripción (requerimientos, inspecciones).
- Propuesta: `retainUntil` calculado por documento como `max(31/12 del año N+6; regularización + 4; fin de los 10 años si el periodo generó compensaciones o deducciones pendientes)`, más una marca manual de **bloqueo legal** (`legalHold`) que suspende la purga. Es más preciso que «6 años ampliables a 10» y no obliga a guardar todo 10 años.

**O-fiscal-6. Opción (c): faltan condiciones fiscales para que el registro externo sea fiable.**
- Afirmación criticada: §2.1, condiciones de la opción (c).
- Por qué es un riesgo: si se registran facturas emitidas en otro sistema y el usuario puede **editarlas** libremente, los libros y el 303 dejan de cuadrar con la factura real. Esto choca con el art. 29.2.j LGT que cita la propia Legal (H1).
- Propuesta:
  - Una factura emitida registrada es una **copia de datos**: se guardan sus importes tal como aparecen en el documento (sin recalcularlos), el número de origen y el adjunto.
  - Sus correcciones solo entran como **rectificativa registrada**, igualmente externa.
  - Editarla solo es posible con motivo y auditoría, y nunca después de que el trimestre esté marcado como «presentado».

**O-fiscal-7. Aclaración sobre H12 (conformidad, con matiz).**
- Afirmación: H12 dice que contabilizar facturas importadas no está sujeto al RRSIF. Lo comparto (VERIFICADO por Legal).
- El riesgo restante: una proforma generada en Contelva que el usuario copia literalmente en otra herramienta para expedirla.
- Propuesta: la proforma no debe tener el formato de una factura completa (sin campo de serie y número, y con la mención «Documento sin validez como factura»). Además, Contelva no debe ofrecer «convertir proforma en factura» mientras no exista la emisión.

### A arquitectura-dotnet

**O-fiscal-8. La invariante del agregado `Expense` está incompleta.**
- Afirmación criticada (`r1-arquitectura-dotnet.md` §2.2): «Totales coherentes (base + cuotas = total)».
- Por qué es un error: una factura recibida de un profesional lleva retención (`total = Σbases + Σcuotas − retención`). Además, puede tener partes exentas o no sujetas, o IGIC si viene de Canarias, y el IGIC no es deducible en el 303.
- Propuesta: `total = Σ(base_i) + Σ(cuota_i) − retención`, con la tolerancia de C2 (§2). La deducibilidad del IVA por línea depende del tipo de impuesto: IVA es deducible según las reglas; IGIC e IPSI no son deducibles en el 303 y pasan a ser mayor coste en el IRPF (SUPUESTO).

**O-fiscal-9. Invoicing, `InvoiceSeries` y `BillingRecord` en el MVP contradicen la opción (c).**
- Afirmación criticada: §2.1 y §2.8.
- Por qué es un riesgo: se construirían numeración, encadenamiento y triggers para una emisión que no estará en el MVP. Es coste muerto que choca con C8.
- Propuesta: en el MVP, `Invoicing` se queda en «ingresos registrados + proformas». Numeración y `BillingRecord` pasan a la fase 2. Sí se mantienen desde el inicio la inmutabilidad de lo registrado y la auditoría.

### A qa-fiabilidad

**O-fiscal-10. El redondeo ya no debe quedar «a decidir por normativa».**
- Afirmación criticada (`r1-qa-fiabilidad.md` §2.3): «half-away-from-zero o banker's según decida normativa [P]».
- Propuesta: **mitades hacia arriba en valor absoluto (half-away-from-zero), nunca banker's.** Prueba de referencia: TC-05b de R1, donde 0,50 × 21 % debe dar 0,11.
- Motivo: el RD 1619/2012 no fija un método (VERIFICADO en R1), y la práctica administrativa es el redondeo aritmético (TEAC 2233/2022, SUPUESTO por fuente secundaria). Con banker's, 0,105 € pasaría a 0,10 €, lo que se aparta de la práctica administrativa.

**O-fiscal-11. Los journeys E2E y los riesgos R2, R3 y R7 asumen emisión.**
- Afirmación criticada: §2.1 (journey «emitir factura») y riesgos R2, R3 y R7.
- Propuesta: con la opción (c), cambiar el journey por «registrar factura emitida externamente → cobro → IVA estimado». Los riesgos de numeración y de cadena *hash* pasan a la fase 2. Las 27 pruebas de R1 se reetiquetan: las de emisión (TC-01 a TC-05b, TC-13, TC-20, TC-22) se convierten en pruebas de **proforma o de validación de documentos registrados**.
- Sobre los casos «expert-approved» (§2.4): de acuerdo. **Mis 27 casos de R1 deben entrar como `draft`** hasta que los firme un asesor colegiado.

### A ia-ocr

**O-fiscal-12. La tolerancia aritmética no encaja con el redondeo por tipo.**
- Afirmación criticada (`r1-ia-ocr.md` D3): «±0,01 € por línea y ±0,02 € en el total».
- Por qué es un error: los emisores externos redondean unos por línea y otros por total. Con n líneas, la diferencia legítima entre los dos métodos puede llegar a unos n × 0,005 €. Con 3 líneas de 0,07 € al 21 %, la diferencia ya es de 0,01 € (TC-05 de R1). Una tolerancia fija produciría falsos «revisar» en tickets largos.
- Propuesta: por cada tipo, `|cuota − round(base × tipo)| ≤ max(0,01; 0,005 × nº de líneas de ese tipo)`. En el total, `|total − (Σbases + Σcuotas − retención)| ≤ 0,01`.

**O-fiscal-13. El catálogo «IVA, IGIC, IPSI y RE» como tipos válidos necesita semántica fiscal.**
- Afirmación criticada: D3.
- Por qué es un riesgo: si el IGIC o el IPSI se registran como «tipo válido», el motor podría deducirlos como IVA. El recargo de equivalencia que soporta un minorista tampoco es deducible.
- Propuesta: cada entrada del catálogo lleva `taxKind ∈ {IVA, IGIC, IPSI, RE}` y `deductibleInVat303` (verdadero solo para IVA). Así el OCR los reconoce sin contaminar la estimación del IVA. Coincido con IA en que el catálogo lo mantiene el módulo fiscal.

**O-fiscal-14. La regla «fecha anterior al alta» no debe bloquear.**
- Afirmación criticada: D3 (fecha ni anterior al alta del autónomo).
- Por qué es un error: el IVA soportado antes del inicio de la actividad puede ser deducible (LIVA art. 111, SUPUESTO).
- Propuesta: un aviso que pida confirmar que el gasto está vinculado a la actividad, sin bloquear.

**O-fiscal-15. La regla de los tickets se puede cerrar ya.**
- Afirmación: D3 («podría no ser deducible»).
- Respuesta: el art. 7.2 del RD 1619/2012 está VERIFICADO en R1. Si falta el NIF del destinatario o la cuota desglosada, el IVA **no es deducible** y la deducción por defecto es 0 %, no un simple «podría». El ticket sigue sirviendo como justificante del gasto en el IRPF, aunque eso queda PENDIENTE de criterio del asesor.

### A ux-gui

**O-fiscal-16. «IVA que cobraste en tus facturas» es incorrecto con criterio de devengo.**
- Afirmación criticada (`r1-ux-gui.md` §2.5, pantalla «IVA del trimestre»).
- Por qué es un error: el IVA de una factura emitida se declara en el trimestre de devengo aunque no se haya cobrado. Solo con criterio de caja depende del cobro (VERIFICADO en R1, página de criterio de caja de la AEAT). El texto llevaría al usuario a creer que lo no cobrado no tributa.
- Propuesta: «IVA de tus facturas de este trimestre (aunque no las hayas cobrado)».

**O-fiscal-17. «Falta tu % de IRPF» no aplica al modelo 130.**
- Afirmación criticada: §2.5, bandeja de tareas.
- Por qué es un error: el 130 tiene una fórmula reglada del 20 % (RIRPF art. 110, VERIFICADO). Un porcentaje elegido por el usuario solo tiene sentido para la **reserva** de quien no está obligado al 130, es decir, quien tuvo al menos el 70 % de sus ingresos con retención (art. 109, VERIFICADO).
- Propuesta: pedir ese porcentaje solo en ese caso, y llamarlo «% a apartar para la Renta».

**O-fiscal-18. Retenciones en «Te deben» y en «Recibirás».**
- Afirmación: §2.6 y el *wireframe* de nueva factura.
- Respuesta: es correcto mostrar el líquido (total menos retención) como importe a cobrar.
- Falta explicar que **la retención no se pierde**: es un pago a cuenta que se descuenta en el 130 y en la Renta. Sin esa explicación, el usuario percibe un descuadre.

**O-fiscal-19. El onboarding pide «serie de facturas» y hay un flujo de emisión.**
- Afirmación criticada: §2.3 y §2.5.
- Por qué es un riesgo: contradice la opción (c).
- Propuesta: el paso 3 del onboarding pasa a ser «¿con qué programa facturas?» (dato informativo para la importación). El *wireframe* de nueva factura se convierte en «Registrar factura emitida» (base, tipo de IVA, retención, número y fecha de origen, adjunto) y en «Proforma».

### A frontend-angular

**O-fiscal-20. Conservación del original del ticket (pregunta de Frontend, §2.6 de su informe).**
- Respuesta: sí, hay que **conservar el original tal como se subió (byte a byte)** y, aparte, el derivado normalizado para el OCR.
- Motivo: sin digitalización certificada, el justificante legal sigue siendo el papel (Legal D1/D2), y la copia digital es la evidencia de trabajo. Comprimir el original destruye esa evidencia sin ahorrar nada relevante.
- Coincide con IA D2 («guardar el original inmutable»).

---

## 2. Posición sobre los conflictos del coordinador

**C1. ¿El MVP emite facturas? → Apoyo la opción (c).**
- Motivos:
  - La obligación del productor de software ya es exigible (Legal P2).
  - El anuncio de aplazamiento a octubre de 2028 **no está en el BOE**, así que jurídicamente rigen el 01/07/2027 para autónomos y el plazo del productor ya vencido (VERIFICADO: https://www.boe.es/buscar/doc.php?id=BOE-A-2025-24446).
  - La opción (c) no pierde valor fiscal: el 303 y el 130 se calculan igual a partir de las facturas registradas.
- Condiciones fiscales añadidas: O-fiscal-6 y O-fiscal-7.
- Registrar facturas emitidas en otro sistema **no** convierte a Contelva en SIF según la FAQ de la AEAT (Legal H12). Al ser una FAQ y no un criterio vinculante, mantengo la **consulta escrita** como decisión humana.

**C2. Redondeo → mantengo mi postura, con un ajuste.**
- Mitades hacia arriba en valor absoluto (half-away-from-zero).
- Cuota por tipo y por documento.
- Con la opción (c), esta regla solo afecta a las **proformas** y a la **validación** de documentos registrados, porque los importes de las facturas reales se guardan tal como vienen. La tolerancia queda como en O-fiscal-12.

**C3. ¿Dónde vive el motor de reglas fiscales?**
- `Taxation` es el **único** dueño de:
  - el catálogo `TaxRule` (vigencia por fecha y URL de la fuente), con tipos, `taxKind`, deducibilidad, porcentajes de retención, topes y plazos;
  - las funciones puras de cálculo por documento (que se exponen en `.Contracts` para que `Expenses`, `Invoicing` y el endpoint de previsualización no dupliquen lógica);
  - los agregados 303 y 130, y las reservas.
- El `FiscalRecords` *append-only* de Legal es otra cosa: es **custodia de registros**, no reglas. En el MVP basta con la inmutabilidad de los documentos registrados más la auditoría encadenada en `BuildingBlocks`. Un módulo `FiscalRecords` propio solo tiene sentido en la fase 2, con la emisión.
- Coincido con Arquitectura en que el cálculo por línea no debe vivir en `SharedKernel` como regla fiscal. `SharedKernel` solo aporta `Money` y la función de redondeo.

**C5. «Disponible para ti».**
```
saldoBase   = saldo declarado por el usuario en la fecha D + cobros registrados − pagos registrados desde D
              (si no lo declara: modo "Cobrado neto del trimestre", con su propia etiqueta)
reservaIVA  = Σ trimestres no presentados (incluido el actual) de max(0, resultado303Estimado)
              (incluye el IVA de facturas emitidas no cobradas; no suma resultados negativos)
reservaIRPF = obligado130 ? Σ pago130Estimado de trimestres no presentados
                          : max(0, pctRenta × RN_acum − retencionesSoportadas_acum)
retPendientes = retenciones practicadas no ingresadas (p. ej. alquiler del local, 115)
disponible  = saldoBase − reservaIVA − reservaIRPF − retPendientes   (puede ser negativo, y se muestra)
```
- La cuota RETA **no se resta** si ya está registrada como pago. Se muestra aparte como «próximo pago».
- Todas las cifras llevan la etiqueta «Estimación».

**C7. Retención de datos.** Propongo la fórmula por documento de O-fiscal-5, con `legalHold`. Respecto al RGPD: los datos fiscales se **bloquean**, no se suprimen, hasta `retainUntil`, como dice Legal (art. 17.3.b RGPD y art. 32 LOPDGDD).

**C8. Estimación de horas.**
- E7 (70 h probables) es realista solo con la opción (c) y el segmento acotado.
- Hay que añadir unas 15–25 h por:
  - el catálogo versionado;
  - la inversión del sujeto pasivo recibida (O-fiscal-3);
  - la conversión de los 27 casos a fixtures;
  - una o dos iteraciones con el asesor.
- El coste externo de 1.500–5.000 € que estima Producto para la revisión fiscal y legal es **imprescindible** para pasar de la demo a producción.

**C4, C6, C9 y C10:** no son de mi área. Solo una observación sobre C4: el proveedor de OCR no debe decidir la deducibilidad, que se decide con reglas de `Taxation`.

---

## 3. Contradicciones detectadas entre informes

1. Las secciones de UX (§2.3/2.5), QA (journey E2E y R2/R3/R7) y Arquitectura (`InvoiceSeries` y `BillingRecord` en el MVP) asumen emisión de facturas. Legal y Producto proponen no emitir (opción c).
2. **Tolerancias:** IA propone ±0,01 € por línea y ±0,02 € en el total; Fiscal propuso ±0,01 € por tipo en R1; Arquitectura y QA dejan la decisión a Fiscal. La resolución está en O-fiscal-12.
3. **Catálogo:** IA incluye IGIC, IPSI y RE como válidos; Producto y Fiscal los excluyen. Se resuelve distinguiendo «reconocer» de «deducir» (O-fiscal-13).
4. **«Dinero real»:** Producto lo calcula con la RETA y sumando IVA soportado; UX lo calcula como «saldo − IVA − IRPF». Se unifica en C5.
5. **Conservación:** Legal propone 6 años desde el devengo, ampliables a 10; Fiscal en R1 hablaba de 4 y 6 años; QA lo deja a normativa. Se unifica en O-fiscal-5.
6. **Fecha de convalidación del RDL 15/2025:** Legal dice el 11/12/2025 y Producto el 16/12/2025 (BOE-A-2025-25695). Probablemente una es la fecha de la votación y otra la de publicación. No afecta a ninguna decisión.
7. **Original del ticket:** Frontend plantea comprimirlo; IA y Legal piden guardar el original inmutable (O-fiscal-20).
8. **Actividades exentas:** Producto las excluye del MVP; mi R1 admitía la actividad 100 % exenta. Ver §4.

---

## 4. Cambios en mi propia postura

1. **C1:** paso de «decisión abierta» a **apoyar la opción (c)**, con las condiciones de O-fiscal-6 y O-fiscal-7.
2. **Actividad exenta (art. 20):** acepto la exclusión de Producto en el MVP. Un profesional totalmente exento no presenta 303 y su interfaz sería distinta, y el encaje de la exención (sanitaria o educativa) exige un juicio que el producto no debe hacer. TC-18 pasa a ser una prueba de bloqueo.
3. **Intracomunitarias:** corrijo mi R1. **La inversión del sujeto pasivo recibida debe tener soporte mínimo en el MVP** (O-fiscal-3), porque sin ella el segmento P1 no funciona. La emisión a clientes de la UE sigue en la fase 2.
4. **Redondeo:** su importancia baja con la opción (c), porque solo afecta a proformas y validación. Añado una tolerancia que crece con el número de líneas.
5. **Conservación:** sustituyo «4 y 6 años» por la fórmula por documento de O-fiscal-5.
6. **Retenciones practicadas (111 y 115):** en el MVP solo se registran como dato del gasto y se incluyen en la reserva. No se generan esos modelos.

---

## 5. Decisiones que deben subir a aprobación humana

1. **Opción (c)** sin emisión en el MVP, y envío de una **consulta escrita a la AEAT** (o dictamen de un asesor) sobre si registrar facturas externas convierte a Contelva en SIF.
2. **Segmento fiscal del MVP:** las exclusiones de Producto más el soporte mínimo de la inversión del sujeto pasivo recibida.
3. **Contratar un asesor fiscal colegiado** que firme los casos `expert-approved`. Sin esa firma no hay paso a producción con datos reales (coincido con QA).
4. **Redondeo y tolerancias** (C2 y O-fiscal-12): confirmación del asesor.
5. **Fórmula de «Disponible para ti»** (C5) y si se pide el saldo manual.
6. **Método de reserva IRPF** para quien no está obligado al 130: porcentaje configurable y valor por defecto (propongo 20 %).
7. **Política de conservación** por documento con `legalHold` (O-fiscal-5).
8. **Criterios pendientes del asesor:**
   - IVA de los suministros de una vivienda parcialmente afecta;
   - si se admiten tickets en el IRPF;
   - porcentaje de gastos de difícil justificación en 2026 y si se usa en el 130.
9. **No presentar modelos** ante la AEAT: solo borradores y exportación.
