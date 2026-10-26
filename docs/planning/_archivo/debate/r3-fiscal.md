# R3 — Agente 4: Fiscalidad española — defensa, revisión y propuesta consolidada

Fecha de referencia: 2026-10-23.
Marcas: **VERIFICADO** (fuente oficial con URL), **SUPUESTO**, **PENDIENTE**.
Esta versión **sustituye** a `r1-fiscal.md` y `r2-fiscal.md` como base para los entregables. La sección 2 es autocontenida.

---

## 1. Respuesta a las objeciones recibidas

| ID | Autor | Veredicto | Justificación con evidencia | Cambio aplicado |
|---|---|---|---|---|
| O-producto-benchmark-1 / O-qa-10 / O-ux-gui-1 | Producto, QA, UX | **ACEPTADA** | Es correcto. Con criterio de devengo, `resultado(T)` ya contiene el IVA de las facturas emitidas en T, se hayan cobrado o no (fórmula A de R1). Sumar «IVA de facturas pendientes de cobro» lo contaba dos veces. Las facturas de trimestres **ya presentados** que siguen sin cobrar tampoco deben reservarse: su IVA ya se pagó con el 303 de ese trimestre, y ese pago ya restó del saldo. | Nueva fórmula única (§2.6), invariante I1 y casos TC-25 a TC-34. Mi R2 ya había eliminado el sumando. Aquí queda explicado y probado. |
| O-qa-8 | QA | **ACEPTADA** | TC-11 contradecía la fórmula B: si el IVA no se deduce, forma parte del gasto en el IRPF. 6 % × (100 + 21) = **7,26**, no 6,00. | TC-11a (por defecto: IVA no deducible → IRPF 7,26) y TC-11b (si el asesor admite deducir el IVA en la misma proporción: IVA 1,26 e IRPF 6,00). Ambos en `draft`. |
| O-qa-9 | QA | **ACEPTADA** | Con importes que coinciden, el test aprobaría una implementación que asigna mal la deducción. Es un antipatrón de diseño de casos. | TC-07: el ticket pasa a base 45,00 y cuota 9,45. El resultado sigue en 1.879,50, pero un error de asignación da 1.880,55 y deducir ambos da 1.870,05. Regla para todos los casos golden: ningún importe parcial se repite entre conceptos distintos. |
| O-qa-11 | QA | **ACEPTADA** | Ya he leído las instrucciones oficiales del 130 (VERIFICADO: https://sede.agenciatributaria.gob.es/Sede/impuestos-tasas/impuesto-sobre-renta-personas-fisicas/modelo-130-irpf______esionales-estimacion-directa-fraccionado_/instrucciones.html). La casilla 05 suma los **07 positivos** de trimestres anteriores (no los pagos ya minorados) y excluye los negativos. La casilla 12 se pone a 0 si sale negativa. La 13 es la minoración trimestral. La 15 arrastra los resultados negativos de la 19. He comprobado a mano que mi fórmula compacta de R1 coincide en los casos límite pedidos (TC-09d y TC-09e), pero se implementa **por casillas**. | §2.5 reescrito por casillas, más TC-09d y TC-09e. |
| O-qa-12 | QA | **ACEPTADA** | Hace falta una única precisión para no tener tres esquemas. | ADR: importes `numeric(18,2)`, precio unitario y cantidad `numeric(18,6)`, tipos y porcentajes `numeric(7,4)`. Los intermedios se calculan en `decimal` sin redondear hasta el punto definido. |
| O-qa-13 / O-ia-ocr-5 / O-arquitectura-dotnet-2 | QA, IA, Arquitectura | **ACEPTADA** | Hay dos caminos: `CalculatedTaxBreakdown` (calcula la cuota por tipo) y `DocumentTaxBreakdown` (guarda lo impreso y lo valida). La tolerancia es un parámetro de `TaxRule` y hay un solo validador en `Taxation`. | §2.3: `DocumentArithmeticValidator`, con tolerancia por tipo `max(0,01; 0,005 × n.º de líneas)` y en el total `0,01`. Solo avisa; nunca corrige. |
| O-qa-14 | QA | **ACEPTADA** | Ningún caso tiene firma de un asesor colegiado. | Todos los casos quedan en `status: draft` y no autorizan producción (puerta M2). |
| O-qa-15 / O-arquitectura-dotnet-4 / O-ux-gui-2 / O-producto-benchmark-3 (parte de exentas) | QA, Arquitectura, UX, Producto | **ACEPTADA PARCIAL** | Estimación directa normal: **la incluyo**. El 130 es idéntico y solo desaparece el 5 % de gastos de difícil justificación (coste casi nulo, 2–3 casos). Actividad 100 % exenta: **la mantengo fuera de M1**, contra la postura de R2 de Producto. Motivos: (1) la exención depende de la actividad concreta y no del deseo del usuario: la asistencia sanitaria exige finalidad terapéutica y las clases particulares, materias de planes de estudio (VERIFICADO, manual de IVA 2025 de la AEAT, URL en R1 F-IVA-02). Un profesional con una parte no exenta cae en la prorrata, que está fuera de alcance. (2) Exige una variante de la interfaz sin 303, con IVA soportado como coste en el IRPF y menciones de exención, lo que añade unos 15 casos según QA. | Perfil cerrado en §2.1. La actividad exenta queda como **primera ampliación** después de M1, con su batería de casos. |
| O-producto-benchmark-2 / O-arquitectura-dotnet-1 | Producto, Arquitectura | **ACEPTADA** | «Sin desplegar código» y «cada regla con su prueba» eran incompatibles. Una tabla editable en producción además debilita la trazabilidad (art. 29.2.j LGT, VERIFICADO por Legal). | Las reglas son datos versionados en el repositorio (`Taxation/Rules/<año>/*.json`, con `validFrom`, `validTo` y `sourceUrl`). Se cargan por migración o *seed* y se cambian solo por PR, con caso golden y aprobación humana. Sin edición en caliente. |
| O-producto-benchmark-3 (115) | Producto | **ACEPTADA PARCIAL** | No se genera el 115 ni el 180 en el MVP. Pero si el usuario ya registró una factura de alquiler **con** retención, ese dinero ya está en su caja y es de Hacienda. No reservarlo inflaría el «Disponible». El coste es una sola suma. | §2.6: `retencionesPracticadasPendientes` = suma del campo «retención» de los documentos recibidos en trimestres no presentados, con el aviso «obligación del modelo 115 que Contelva aún no prepara». |
| O-producto-benchmark-4 | Producto | **ACEPTADA PARCIAL** | Es cierto que el 20 % puede quedarse corto en la Renta si los ingresos son altos. Pero fijar un porcentaje más alto **por defecto** sería asesoramiento. Elegir es del usuario. | Opción `colchonRenta` en el onboarding con tres valores (20 %, 25 % o 30 % sobre el rendimiento neto acumulado; SUPUESTO, a validar por Producto y el asesor), con el texto «la Renta puede salir a pagar». Para quien no está obligado al 130 es la única reserva del IRPF. Fórmula en §2.6. |
| O-arquitectura-dotnet-3 | Arquitectura | **ACEPTADA** | «Consumido por» tenía que concretarse sin ciclos. | Los módulos llaman a `Taxation.Contracts` (calculadora pura, catálogo, validador, `ComputeReserves`). `Taxation` recibe *integration events*. `Treasury` compone el «Disponible». |
| O-ia-ocr-4 | IA | **ACEPTADA** | Sin el método de pago no se puede aplicar F-IRPF-09 (manutención pagada por medios electrónicos). | Contrato de campos en §2.8, con `paymentMethod`, `taxKind` por línea y la mención de inversión del sujeto pasivo. `documentKind` lo decide `Taxation` con reglas, nunca el LLM. |
| O-legal-1 | Legal | **ACEPTADA** | Con la opción (c) no hay emisión. | Batería dividida: `-REG` (validación de registradas), `-SIM` (simulación de cálculo) y `-EMI` (`phase: 2`, informativa). TC-13 pasa a ser una rectificativa externa registrada. Ver §2.10. |
| O-legal-2 | Legal | **ACEPTADA** | Antes de la fase 2 hay que leer el documento de validaciones de VERI*FACTU. Si exige otra tolerancia, prevalece. | Queda como requisito de entrada de la fase 2. |
| O-legal-3 | Legal | **ACEPTADA PARCIAL (convergencia)** | Coincidimos en el punto de partida. Que el art. 30 del Código de Comercio alcance a un profesional no mercantil es dudoso (PENDIENTE). Acepto como suelo único el **31/12 de N+7** de Legal: es más simple y cubre los 4 años de la LGT (por ejemplo, la Renta del año N prescribe hacia el 30/06 de N+5), el plazo mercantil y las interrupciones habituales. Mantengo las ampliaciones por documento, que el suelo fijo no cubre. | §2.9: `retainUntil = max(31/12/(N+7); fin de la regularización + 4 años; 31/12/(N+11) si el ejercicio generó compensaciones o deducciones pendientes)` + `legalHold`. |
| O-legal-4 | Legal | **ACEPTADA** | Faltaban hitos que condicionan el modelo de datos. | §2.11: Orden HAC/1028/2026 (emisión y recepción de factura electrónica desde el 06/10/2028 y estados desde el 06/10/2029, VERIFICADO por Legal), anuncio del 05/10/2026 (no publicado en el BOE) y plazo del productor (RDL 15/2025). Los cobros guardan la **fecha efectiva de pago**. |
| O-ux-gui-3 | UX | **ACEPTADA** | Hace falta un glosario compartido. | §2.12: glosario revisado por Fiscal. |

---

## 2. Propuesta consolidada del área fiscal (versión final de R3)

### 2.1 Perfil fiscal soportado en M1

**Dentro:**
- Persona física con domicilio fiscal en territorio común.
- IVA en régimen general con criterio de devengo.
- IRPF en estimación directa normal o simplificada.
- Ingresos de operaciones nacionales gravadas, registrados desde otro sistema.
- Documentos recibidos a cualquier tipo (21, 10, 4 o 0 %, exento o no sujeto).

**Dentro con soporte mínimo:**
- **Inversión del sujeto pasivo recibida** (servicios de empresas de la UE facturados sin IVA). La cuota se autoliquida y se deduce en la misma cuantía, así que el efecto en la estimación del 303 es neutro. Se avisa de las obligaciones de ROI, casillas del 303 y modelo 349. Los números de casilla quedan PENDIENTES de verificar en el formulario vigente.
- **Proveedor en criterio de caja** (`supplierCashBasis`): el IVA se deduce en la fecha de pago. VERIFICADO: https://sede.agenciatributaria.gob.es/Sede/iva/regimenes-tributacion-iva/criterio-caja/contenido-regimen.html
- **Retenciones practicadas** (alquiler o profesionales): se registran y se reservan, sin generar los modelos.

**Fuera, con bloqueo explícito en el onboarding:**
- módulos;
- recargo de equivalencia;
- REAGP;
- prorrata;
- actividad exenta, total o parcial;
- criterio de caja como emisor;
- emisión a clientes de la UE y OSS;
- moneda extranjera;
- Canarias, Ceuta, Melilla y territorios forales;
- trabajadores por cuenta ajena;
- bienes de inversión con amortización (se registran como «pendiente de amortizar»);
- franquicia de IVA (no transpuesta).

**Alternativa descartada:** el perfil amplio de R2 de Producto, con exentas. Motivo: §1, fila de O-qa-15.

### 2.2 Dinero, precisión y redondeo

- Siempre `decimal`, con la precisión del ADR de §1 (O-qa-12). Los importes viajan como cadena decimal y las fechas fiscales como `YYYY-MM-DD`.
- **`CalculatedTaxBreakdown`** (simulaciones y fase 2):
  - base de línea = `round(qty × unitPrice − discount, 2)`;
  - cuota por tipo = `round(Σ bases del tipo × tipo, 2)`, redondeando las mitades hacia arriba en valor absoluto (`MidpointRounding.AwayFromZero`);
  - retención = `round(Σ bases sujetas × %, 2)`.
  - Base normativa: el RD 1619/2012 no fija método (VERIFICADO); práctica administrativa según el TEAC 2233/2022 (SUPUESTO).
- **`DocumentTaxBreakdown`** (registradas y recibidas): se guarda lo impreso **sin recalcular**.
- **Precio con IVA incluido** (ticket sin desglose): `base = round(bruto / (1 + tipo), 2)` y `cuota = bruto − base`.
- **Proformas:** no hay en M1. Apoyo la postura de Producto y UX: no tienen efecto fiscal y son una fuente de confusión que Legal ya reconoce como riesgo. Las reglas de cálculo solo se usan en simulaciones.

### 2.3 Validación de documentos (un solo validador, en `Taxation`)

- Por cada tipo: `|cuota − round(base × tipo)| ≤ max(0,01; 0,005 × n.º de líneas del tipo)`. Si no se conoce el número de líneas, n = 1.
- Total: `|total − (Σbases + Σcuotas − retención)| ≤ 0,01`.
- Si falla, el estado de coherencia pasa a `review`. **Nunca se corrige** el importe.
- `taxKind ∈ {IVA, IGIC, IPSI, RE}`. Solo el IVA es deducible en el 303. IGIC, IPSI y RE son coste en el IRPF (SUPUESTO).
- `documentKind` (`ticket`, `simplified`, `qualifiedSimplified`, `full`) lo decide una regla:
  - Sin NIF del titular como destinatario, o sin cuota desglosada → **IVA deducible 0 %**. Base: RD 1619/2012 art. 7.2 (VERIFICADO) y LIVA art. 97 (SUPUESTO).
  - Aplicarlo al IRPF queda PENDIENTE del asesor; por defecto, el ticket sí se admite como gasto si está afecto.
- Una fecha anterior al alta solo genera un aviso, no un bloqueo, porque el IVA previo al inicio de la actividad puede ser deducible (LIVA art. 111, SUPUESTO).

### 2.4 Estimación del 303 (régimen general)

```
devengado(T)  = Σ cuotas IVA de facturas registradas con accrualDate ∈ T (las rectificativas con su signo)
              + cuotas de inversión del sujeto pasivo recibida con fecha ∈ T
deducible(T)  = Σ cuota × deductiblePct de los documentos recibidos CONFIRMADOS con taxKind = IVA,
                registrados en T (si supplierCashBasis: con fecha de pago ∈ T)
              + las mismas cuotas de inversión del sujeto pasivo × deductiblePct
R303(T)       = devengado − deducible − compensaciónPendiente(T−1)
compensaciónPendiente(T) = max(0, −R303(T))  → se arrastra a T+1; en el 4T, el usuario elige compensar o pedir devolución
```

- Un documento extraído por OCR pero **sin confirmar no computa**.
- Plazos: 1–20 de abril, julio y octubre, y 1–30 de enero (VERIFICADO, instrucciones del 303 de 2026).

### 2.5 Estimación del 130, por casillas oficiales (VERIFICADO, instrucciones del modelo 130)

```
c01 = ingresos íntegros (bases sin IVA) del 1/1 al fin de T
c02 = gastos deducibles (base + IVA no deducible) del 1/1 al fin de T
      + [ED simplificada] min(pct_año × max(0, c01 − gastosSinProvision), 2.000)   ← la casilla 02 la incluye (VERIFICADO); pct 2025 = 5 %; pct 2026 PENDIENTE
c03 = c01 − c02
c04 = max(0, c03) × 20 %
c05 = Σ c07 POSITIVOS de los trimestres anteriores del ejercicio (sin casilla 16, que está fuera de alcance)
c06 = retenciones soportadas del 1/1 al fin de T
c07 = c04 − c05 − c06            (puede ser negativa)
c12 = max(0, c07)
c13 = minoración art. 110.3.c según el rendimiento neto del año anterior (100 / 75 / 50 / 25 € por trimestre si ≤ 9.000 / 10.000 / 11.000 / 12.000)
c14 = c12 − c13                  (puede ser negativa)
c15 = si c14 > 0: min(c14, Σ c19 negativos anteriores aún no aplicados)
c19 = c14 − c15                  (si es negativa, se arrastra; el pago es max(0, c19))
No obligado si ≥ 70 % de los ingresos del año anterior tuvieron retención (RIRPF art. 109, VERIFICADO).
```

- **Imputación de la retención (c06), PENDIENTE del asesor.** Por defecto, la retención se imputa con la factura en su fecha de devengo, igual que en el libro de ingresos que importa el Pre130 de la AEAT (SUPUESTO). Alternativa prudente: imputarla al cobrarse. Ver TC-25b.

### 2.6 Reservas y «Disponible para ti»: FÓRMULA ÚNICA

Dueño del cálculo: `Taxation.ComputeReserves(tenant, fecha)`. `Treasury` compone la cifra en un único endpoint. Ningún otro módulo ni el frontend la recalculan.

```
noPresentados   = trimestres con fecha de fin ≤ fecha y no marcados como "presentado", más el trimestre en curso
reservaIVA      = Σ_{T ∈ noPresentados} max(0, R303(T))
reserva130      = obligado130 ? Σ_{T ∈ noPresentados} max(0, c19(T)) : 0
colchonRenta    = colchonActivado ? max(0, pctRenta × max(0, c03_acum) − c06_acum − Σ c19 positivos del año (presentados + estimados)) : 0
                  (para quien no está obligado al 130, colchonActivado = true siempre)
reservaIRPF     = reserva130 + colchonRenta
retPracticadas  = Σ retenciones de documentos recibidos en trimestres noPresentados
reservas        = reservaIVA + reservaIRPF + retPracticadas                 ← única salida de Taxation

cashBase        = saldoManual(D) + Σ cobros(fecha > D) − Σ pagos(fecha > D)   (los pagos de 303/130/RETA son pagos registrados)
compromisos     = Σ cuotas RETA configuradas con cargo ≤ fin del trimestre en curso y aún NO registradas como pago
Disponible      = cashBase − reservas − compromisos
```

**Aclaración de la doble cuenta (E3):**
- El IVA de una factura emitida y **no cobrada** del trimestre abierto entra **una sola vez**, dentro de `R303`.
- El dinero de esa factura no está en `cashBase` porque no se ha cobrado. Por eso el «Disponible» baja en la cuota sin haber subido por el cobro, y eso es correcto: ese IVA hay que pagarlo con el dinero que ya hay en la cuenta.
- Las facturas de trimestres **ya presentados** no generan reserva: su IVA ya se pagó.

**Sin saldo manual:**
- Fiscalmente, `reservas` es una cifra absoluta, válida siempre. «Cobrado − pagos» de un periodo no es un saldo.
- Recomiendo la postura de UX: sin saldo manual se muestra «Impuestos a apartar = reservas», no un «Disponible».
- QA y Producto prefieren «cobrado − reservas» con otra etiqueta. Queda para R4 (§3).

**Casos de prueba de la fórmula**

Fixture F-D:
- Ejercicio 2026; ED normal; rendimiento neto de 2025 = 30.000 (sin minoración); obligado al 130.
- 1T a 3T: rendimiento, retenciones, 303 y 130 a 0 y presentados (fixture artificial para aislar el 4T).
- Saldo manual de 5.000,00 a 01/10/2026; fecha de cálculo 15/11/2026; colchón desactivado y RETA sin configurar, salvo que se indique otra cosa.
- Todos los casos están en `draft`.

| ID | Entrada | Esperado |
|---|---|---|
| TC-25 | Factura registrada el 05/11 (base 1.000, IVA 210, retención 150, líquido 1.060), **no cobrada** | reservaIVA **210,00** (no 420). 130: c04 = 200, c06 = 150, c19 = 50 → reservaIRPF 50,00. Disponible = 5.000 − 210 − 50 = **4.740,00** |
| TC-25b | Igual que TC-25 con la variante «retención imputada al cobro» | c06 = 0, reservaIRPF = 200 → Disponible **4.590,00** (la decide el asesor; solo una variante será la oficial) |
| TC-26 | TC-25 + cobro de 1.060,00 el 10/11 | cashBase 6.060; reservas sin cambios → Disponible **5.800,00**. Invariante I4: el disponible sube exactamente el líquido cobrado |
| TC-27 | 4T: factura registrada de base 1.000 / IVA 210 / retención 150, cobrada (1.060); gasto con factura completa de base 2.000 / IVA 420, pagado (2.420) | R303 = −210 → reservaIVA **0** (nunca suma). c03 = −1.000, c04 = 0, c07 = −150, c12 = 0 → reservaIRPF 0. Disponible = 5.000 + 1.060 − 2.420 = **3.640,00** (3.850 sería un error) |
| TC-28 | Fecha 10/10/2026; 3T no presentado con R303 = 300,00; 4T en curso con R303 = 100,00. Después: 3T marcado como presentado y pago de 300,00 registrado | Antes: reservaIVA **400,00**. Después: reservaIVA **100,00**, con el Disponible **sin cambios** (invariante I2) |
| TC-29 | Factura del 2T (ya presentado; base 500, IVA 105, cliente particular sin retención) cobrada el 12/11 por 605,00 | reservaIVA sin cambios; Disponible **+605,00** |
| TC-30 | TC-26 con RETA configurada a 300,00 al mes (cargo a fin de mes). Después, a 01/12, se registra el pago de noviembre (300) como gasto | A 15/11: compromisos 600 → Disponible **5.200,00**. A 01/12: cashBase 5.760, compromisos 300; c03 = 700, c04 = 140, c07 = −10 → reservaIRPF 0 → Disponible = 5.760 − 210 − 0 − 300 = **5.250,00**. Registrar el pago no resta dos veces (invariante I6) |
| TC-31 | TC-26 + factura de alquiler del local (base 1.000, IVA 210, retención 19 % = 190), pagada por 1.020 | cashBase 5.040; R303 = 0; c03 = 0, c07 = −150 → reservaIRPF 0; retPracticadas 190 → Disponible **4.850,00**, más el aviso del 115 |
| TC-32 | No obligado al 130; colchón al 20 %; rendimiento neto acumulado 10.000; retenciones acumuladas 1.500 | reservaIRPF **500,00**. Con colchón al 25 %: **1.000,00** |
| TC-33 | Datos de TC-26 sin saldo manual | No se muestra el Disponible. «Impuestos a apartar» = 210 + 50 + 0 = **260,00** (pendiente de la decisión de R4) |
| TC-34 | TC-26 + gasto extraído por OCR **sin confirmar** (base 100, IVA 21) | Reservas y Disponible sin cambios hasta que se confirme |

**Invariantes (pruebas basadas en propiedades):**
- I1: cada cuota aporta como mucho una vez a `reservaIVA`.
- I2: presentar y pagar un modelo por su importe estimado no cambia el Disponible.
- I3: cada componente de las reservas es ≥ 0.
- I4: cobrar una factura del trimestre abierto aumenta el Disponible exactamente en el líquido cobrado (con la imputación de la retención al devengo).
- I5: un documento sin confirmar no altera las reservas.
- I6: ningún pago resta a la vez en `cashBase` y en `compromisos`.

### 2.7 Facturas emitidas registradas (opción c)

- Son una **copia de datos** del documento original: número y fecha de origen, importes impresos y el adjunto (con su SHA-256).
- **Edición** (posición de compromiso con Arquitectura):
  - Mientras el 303 del trimestre **no** esté marcado como presentado: se puede editar **solo para corregir la transcripción** y que coincida con el adjunto, con motivo obligatorio y auditoría.
  - Un cambio de la operación en sí (importe, cliente, tipo) no es una edición: es una **rectificativa externa registrada** que referencia a la original.
  - Con el trimestre presentado, el registro queda bloqueado. Un error de transcripción que se descubra después se corrige mediante una regularización auditada, con el aviso «puede requerir una autoliquidación complementaria».

### 2.8 Contrato mínimo de extracción (OCR), para IA

`{issuerTaxId, issuerName, issuerCountry/vatId, recipientTaxId?, documentNumber, issueDate, operationDate?, taxLines[{taxKind, rate, base, amount}], withholding?, total, paymentMethod?, reverseChargeMention?, fiscalQr?}`

- `documentKind`, la deducibilidad y la coherencia los decide `Taxation`.
- La manutención solo es deducible en el IRPF si `paymentMethod` es electrónico (F-IRPF-09).

### 2.9 Conservación

- `retainUntil = max(31/12/(N+7); fin de la regularización de bienes de inversión + 4 años; 31/12/(N+11) si el ejercicio generó IVA a compensar, rendimientos negativos o deducciones pendientes) + legalHold`.
- Al darse de baja, los datos fiscales se **bloquean**, no se suprimen, hasta `retainUntil`.
- El original del ticket se guarda tal cual llegó, con su SHA-256; el derivado para el OCR va aparte.
- Fuentes: LGT arts. 66, 66 bis, 67 y 70 (VERIFICADO por Legal), y la página de la AEAT sobre conservación de facturas (VERIFICADO en R1).

### 2.10 Batería de casos fiscales (reetiquetada)

- **-REG** (validación de registradas; M1): TC-04, TC-05 y TC-05b como coherencia de documento; TC-06 (precio con IVA incluido); TC-13-REG (rectificativa externa); TC-20 (simplificada de más de 400 € → aviso).
- **-SIM** (motor de cálculo; M1, sin documento emitido): TC-01, TC-02 y TC-03 como simulación de líquido y retención.
- **Motor de estimación y reservas** (M1): TC-07 (corregido), TC-08, TC-09, TC-09b, TC-09c, TC-09d y TC-09e, TC-10, TC-11a y TC-11b, TC-12, TC-14 a TC-16, TC-21, TC-24 y TC-25 a TC-34.
- **Bloqueos** (M1): TC-17 (emisión a la UE), TC-18 (exenta), TC-19 (perfiles fuera de alcance), TC-22 (moneda extranjera) y TC-23 (borrado dentro del plazo).
- **-EMI** (`phase: 2`): la versión de emisión de TC-01 a TC-05b y TC-13.

Casos nuevos del 130 (O-qa-11). Rendimiento neto del año anterior = 8.500, es decir, minoración de 100:
- **TC-09d.** 1T con rendimiento 250 y sin retenciones: c04 = 50, c07 = 50, c14 = −50, c19 = −50 → pago 0. 2T con rendimiento acumulado 2.250: c04 = 450, c05 = 50, c07 = 400, c14 = 300, c15 = 50 → c19 = **250,00**.
- **TC-09e.** 1T con rendimiento 1.000 y retenciones 600: c07 = −400, c12 = 0, c14 = −100, c19 = −100. 2T con rendimiento acumulado 5.000 y retenciones acumuladas 600: c05 = 0, c07 = 400, c14 = 300, c15 = 100 → c19 = **200,00**.

Casos corregidos:
- **TC-07.** Emitidas: base 10.000 al 21 %. Recibidas: factura completa de base 1.000 / IVA 210; ticket sin NIF de base 45,00 / cuota 9,45; combustible de turismo de base 100 / IVA 21 al 50 %. Deducible = 210 + 0 + 10,50 = **220,50**; R303 = **1.879,50**.
- **TC-11a.** Luz de base 100 / IVA 21 con un 20 % de la vivienda afecta. IVA deducible 0. Gasto en el IRPF = 30 % × 20 % × 121 = **7,26**.
- **TC-11b** (variante del asesor). IVA deducible = 6 % × 21 = 1,26. Gasto en el IRPF = 6 % × 100 = **6,00**.

### 2.11 Calendario normativo que condiciona el diseño

- **VERI*FACTU:** autónomos a partir del 01/07/2027; plazo del productor ya en vigor (RDL 15/2025, VERIFICADO: https://www.boe.es/buscar/doc.php?id=BOE-A-2025-24446). El aplazamiento a octubre de 2028 está **anunciado, pero no publicado** en el BOE.
- **Factura electrónica B2B** (Orden HAC/1028/2026, VERIFICADO por Legal): emisión y recepción desde el 06/10/2028; comunicación de estados y pagos de personas físicas desde el 06/10/2029. Los cobros y pagos guardan la **fecha efectiva** del cargo o abono real.
- **Revisión normativa trimestral** como tarea del backlog. Cada cambio entra como PR de reglas con su caso golden.

### 2.12 Glosario de interfaz (revisado por Fiscal)

| Término técnico | Texto en la interfaz |
|---|---|
| `deducible` / `parcial` / `no_deducible` / `pendiente_revision` | Deducible / Deducible en parte (X %) / No deducible / Por revisar |
| devengado | IVA de tus facturas de este trimestre (aunque no las hayas cobrado) |
| deducible (303) | IVA de tus gastos que puedes descontar |
| R303 | IVA estimado del trimestre (modelo 303) |
| c19 | Pago a cuenta del IRPF estimado (modelo 130) |
| retención | Adelanto de tu IRPF que ingresa tu cliente; se descuenta en el 130 y en la Renta |
| reservas | Impuestos a apartar (estimación) |
| Disponible | Disponible para ti (estimación) |

Regla: nunca se escribe «a pagar» sin «estimado».

---

## 3. Puntos todavía en conflicto (para la R4)

| Conflicto | Partes | Postura final de Fiscal | Criterio para decidir en R4 |
|---|---|---|---|
| Actividad 100 % exenta en M1 | Producto (sí) frente a Fiscal, UX y Arquitectura (no) | Fuera de M1; es la primera ampliación | Corrección fiscal (riesgo de prorrata y de encaje de la exención) y coste de pruebas (unos 15 casos) frente al tamaño del segmento, que Producto debe aportar con datos |
| Disponible sin saldo manual | UX (no se muestra) frente a QA y Producto («cobrado − reservas» con etiqueta) | Apoyo a UX. Las reservas son una cifra absoluta; «cobrado − pagos» no es un saldo | Que la cifra no induzca a error (prueba con usuarios), con la condición de que solo haya un cálculo de reservas |
| Edición de facturas registradas | Arquitectura (editable mientras el periodo esté abierto) frente a Fiscal en R2 | Compromiso de §2.7 (solo transcripción, con motivo, hasta que se presenta) | Trazabilidad (art. 29.2.j LGT) y coherencia con el modelo ya presentado |
| Imputación de la retención en el 130 (c06) | Interno, pendiente del asesor | Devengo por defecto, con la variante TC-25b | Criterio del asesor colegiado y de la AEAT |
| Tolerancias frente a la validación de la AEAT (fase 2) | Legal | La tolerancia es un parámetro de `TaxRule`; manda la AEAT | Lectura del documento de validaciones de VERI*FACTU |

---

## 4. Decisiones para aprobación humana (área fiscal, por prioridad)

1. **Fórmula única de reservas y Disponible** (§2.6), con los casos TC-25 a TC-34, y qué se muestra sin saldo manual.
2. **Perfil de M1** (§2.1): estimación directa normal y simplificada, inversión del sujeto pasivo recibida con soporte mínimo, y actividad exenta fuera.
3. **Contratar un asesor colegiado** que firme los casos (puerta M2). Lo que debe resolver:
   - imputación de la retención en el 130;
   - IVA de los suministros de una vivienda parcialmente afecta (TC-11a o TC-11b);
   - si se admiten tickets como justificante en el IRPF;
   - porcentaje de gastos de difícil justificación en 2026;
   - redondeo y tolerancias.
4. **Valores del colchón para la Renta** (20, 25 o 30 %) y su texto.
5. **Política de edición de facturas registradas** (§2.7).
6. **Conservación** (§2.9) con `legalHold`.
7. **Sin proformas en M1** y sin presentación de modelos (solo estimación y exportación).
