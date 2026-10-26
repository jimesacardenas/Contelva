# R5 — Auditoría adversarial fiscal, financiera y legal

Fecha: 2026-10-23. Auditor independiente (no participó en R1–R4).
Entradas: `00-brief-comite.md`, `r4-seleccion-coordinador.md` (D-01..D-16), `r3-fiscal.md`, `r3-legal-seguridad.md`, `r3-producto-benchmark.md`, `r3-ux-gui.md`. También se consultaron `r1-fiscal.md` (casos TC-07..TC-24) y `r3-qa-fiabilidad.md` / `r3-ia-ocr.md` (duplicados).

Marcas de estado:
- **CONFIRMADO**: hay evidencia, ya sea fuente oficial con URL, aritmética reproducible o el texto literal de la propuesta.
- **PLAUSIBLE**: el razonamiento se sostiene, pero falta verificar la fuente primaria o el dato de diseño.

Severidad:
- **CRÍTICA**: produce cifras fiscales erróneas en silencio o expone al proyecto a una infracción.
- **ALTA**: error financiero o legal probable en un uso normal.
- **MEDIA**: error en casos frecuentes pero acotados, o una inconsistencia entre documentos.
- **BAJA**: error en un caso límite o un problema de redacción.

---

## 0. Resumen ejecutivo

La fórmula de reservas de D-05 es **aritméticamente correcta en 21 de los 22 casos recalculados**. El fallo está en el **TC-30**.

El problema de fondo es otro. El motor recalcula **todo** desde el estado vivo de los datos y **no guarda lo que el usuario realmente declaró**. Además, la protección de D-03 depende de una marca **opcional, global por trimestre y reversible** que pone el propio usuario. Juntos, estos dos defectos hacen que:

1. los trimestres ya presentados a la AEAT cambien en silencio;
2. los pagos del 130 se calculen con una casilla 05 que no es la declarada;
3. las facturas registradas tarde en un trimestre cerrado no generen ni reserva ni aviso.

En lo legal, la opción (c) **no saca a Contelva del art. 201 bis LGT**. Ese artículo alcanza a cualquier software que soporte procesos contables o de gestión, no solo a los SIF. Por eso la tabla de D-01 subestima el riesgo.

| Severidad | N.º | IDs |
|---|---|---|
| CRÍTICA | 2 | A-01, A-02 |
| ALTA | 11 | A-03 … A-13 |
| MEDIA | 12 | A-14 … A-25 |
| BAJA | 5 | A-26 … A-30 |

---

## 1. Recalculado a mano de los casos de prueba

Fuentes de las fórmulas:
- r3-fiscal §2.4, §2.5 y §2.6;
- casillas del 130 contrastadas con las instrucciones oficiales: https://sede.agenciatributaria.gob.es/Sede/impuestos-tasas/impuesto-sobre-renta-personas-fisicas/modelo-130-irpf______esionales-estimacion-directa-fraccionado_/instrucciones.html (consultadas hoy).

| Caso | Cálculo del auditor | Esperado en la propuesta | Veredicto |
|---|---|---|---|
| TC-07 | Devengado 2.100. Deducible 210 + 0 (ticket sin NIF) + 21 × 50 % = 220,50 → R303 1.879,50 | 1.879,50 | OK |
| TC-08 | 1T: 210 − 500 = −290. 2T: 1.000 − 100 − 290 = 610 | 610,00 | OK |
| TC-09 | 1T: 20 % × 6.000 − 600 = 600. 2T: c04 2.600 − c05 600 − c06 1.500 = 500 | 600 / 500 | OK |
| TC-09b | 400 − 100 (minoración) = 300 | 300,00 | OK |
| TC-09c | c07 = 600 − 900 = −300 → c12 = 0, c14 = 0 → pago 0 | 0,00 | OK |
| TC-09d | 1T: c04 50, c07 50, c14 = 50 − 100 = −50 → c19 −50. 2T: c04 450, c05 50, c07 400, c14 300, c15 50 → c19 250. Comprobación: 20 % × 2.250 − 2 × 100 = 250 | 250,00 | OK. La instrucción oficial de la casilla 14 admite resultado negativo: «se hará constar con signo menos» |
| TC-09e | 1T: c07 −400, c12 0, c14 −100. 2T: c04 1.000, c05 0, c06 600, c07 400, c14 300, c15 100 → 200. Comprobación: 1.000 − 600 − 200 = 200 | 200,00 | OK |
| TC-11a | 0,30 × 0,20 × 121 = 7,26 | 7,26 | OK (el criterio sigue PENDIENTE del asesor) |
| TC-11b | IVA 0,06 × 21 = 1,26; IRPF 0,06 × 100 = 6,00 | 1,26 / 6,00 | OK |
| TC-13 | −200 − 42 + 30 = −212 | −212,00 | OK (solo vale para la rectificativa **por diferencias**; ver A-03) |
| TC-16 | 5 % × 30.000 = 1.500; 5 % × 50.000 = 2.500, con tope de 2.000 | 1.500 / 2.000 | OK para 2025. Para 2026, ver A-27 |
| TC-25 | R303 210. 130: c04 200 − c06 150 = 50. Disponible 5.000 − 260 = 4.740 | 4.740,00 | OK |
| TC-25b | c06 0 → 200. 5.000 − 410 = 4.590 | 4.590,00 | OK |
| TC-26 | cashBase 6.060 − 260 = 5.800 | 5.800,00 | OK |
| TC-27 | R303 = 210 − 420 = −210 → 0. c03 −1.000, c07 −150 → 0. 5.000 + 1.060 − 2.420 = 3.640 | 3.640,00 | OK |
| TC-28 | Antes: 300 + 100 = 400. Después: 100, y el Disponible no cambia **solo si** el pago de 300 está registrado | 400 → 100 | OK, pero I2 es frágil (ver A-07) |
| TC-29 | cashBase +605; las reservas no cambian | +605 | OK |
| **TC-30** | El fixture parte del saldo a 01/10. La cuota RETA de **octubre** (cargo el 31/10) cumple «cargo ≤ fin del trimestre en curso y no registrada como pago». A 15/11: compromisos = oct + nov + dic = **900** → Disponible **4.900,00**. A 01/12: compromisos = oct + dic = 600 → 5.760 − 210 − 0 − 600 = **4.950,00** | 5.200 / 5.250 | **FALLO** (A-08) |
| TC-31 | 1.000 + 210 − 190 = 1.020 pagado → cashBase 5.040. R303 0; c03 0 → 0; retPracticadas 190 → 4.850 | 4.850,00 | OK |
| TC-32 | 0,20 × 10.000 − 1.500 = 500; 0,25 × 10.000 − 1.500 = 1.000 | 500 / 1.000 | OK (ver A-05 sobre el cambio de año) |
| TC-33 | 210 + 50 = 260 | 260,00 | OK |
| TC-34 | Sin cambios | Sin cambios | OK |

Observación sobre el diseño de los casos:
- El fixture F-D fija del 1T al 3T a 0 y como «presentados».
- Por eso **ningún caso ejercita**:
  - la compensación de un trimestre presentado;
  - la casilla 05 con datos reales;
  - el registro tardío en un trimestre cerrado.
- Que son justo los caminos donde el motor falla (A-01).

---

## 2. Hallazgos

### A-01 · CRÍTICA · CONFIRMADO · D-03, D-05 — El motor recalcula los trimestres presentados en lugar de usar lo declarado

**Evidencia:**
- Instrucciones oficiales del 130, casilla 05: «la suma de las cantidades positivas **consignadas** en la casilla 07» de las declaraciones anteriores (URL de §1). Es decir, lo **declarado**, no un recálculo.
- r3-fiscal §2.5 define `c05 = Σ c07 POSITIVOS de los trimestres anteriores`, recalculados con los datos actuales.
- §2.4 hace lo mismo con `compensaciónPendiente(T−1)`.
- §2.6 excluye de las reservas todo trimestre marcado como «presentado».

**Escenario 1: el 130.**
- Datos de partida: los de TC-09. El 1T se presentó con c07 = 600.
- En mayo el usuario registra un gasto de **febrero** de 1.000 €. La política lo admite porque es un gasto nuevo, no una edición.
- El motor recalcula el c07 del 1T: 20 % × 5.000 − 600 = **400**.
- Pago del 2T según el motor: c04 = 20 % × 12.000 = 2.400; 2.400 − **400** − 1.500 = **500**.
- Pago correcto: c05 = 600 (lo declarado) → 2.400 − 600 − 1.500 = **300**.
- Consecuencia: la reserva y la estimación del 130 se inflan en **200 €**. Con un ingreso tardío el error va en sentido contrario: el usuario **paga de menos**, con el recargo del art. 27 LGT.

**Escenario 2: el 303.**
- El usuario olvidó registrar una factura emitida del 2T (base 2.000, IVA 420) y la registra en noviembre.
- La factura cae en el 2T, que está «presentado». `reservaIVA` la ignora y no se genera ningún aviso.
- Consecuencia: hay 420 € de IVA no declarados, nunca reservados ni señalados. La autoliquidación rectificativa se presentaría tarde y con recargo.

**Escenario 3: la compensación.**
- Un gasto del 3T (presentado con −300 a compensar) se anula después.
- El motor recalcula R303(3T) = −100 y reduce en silencio la compensación que aplica al 4T.
- La compensación correcta es la declarada (−300). La discrepancia se debe **señalar**, no aplicar.

**Corrección:**
1. Entidad `FiledReturn {model, period, filedAt, declaredBoxes (c05/c07/c19 o resultado/compensación del 303), rulesetVersion, receiptRef?}`, creada al marcar como presentado. El usuario confirma o corrige las casillas clave.
2. El motor usa `FiledReturn` para c05, c15 y la compensación de periodos cerrados. Solo recalcula periodos abiertos.
3. Proceso `DeclaredVsCurrentDiff`: cualquier alta, anulación o rectificativa que afecte a un periodo con `FiledReturn` genera la tarea «Tus datos del 2T ya no coinciden con lo presentado (+420 € de IVA)». Para el 303 enlaza con la **autoliquidación rectificativa** (A-14). Además añade esa diferencia a las reservas.
4. Casos nuevos: TC-35 (gasto tardío en el 1T presentado → c05 = 600), TC-36 (factura tardía en el 2T presentado → aviso y reserva de 420) y TC-37 (compensación declarada frente a recalculada).

### A-02 · CRÍTICA · CONFIRMADO · D-03, D-10 — La marca «Ya lo he presentado» no protege nada

**Evidencia:** D-03 hace depender la inmutabilidad de una marca que pone el usuario. Las tres propuestas no coinciden en qué pasa después de marcarla:
- r3-fiscal §2.7: «regularización auditada»;
- r3-producto §2.3: «nada se edita»;
- r3-legal §2.3: «rectificativas o ajustes en un periodo abierto».

Ninguna propuesta define si la marca **se puede quitar**.

**Escenario A (nunca se marca, que será lo normal):**
- El usuario presenta el 303 del 2T en julio a través de su gestor y no toca la app.
- En noviembre «corrige» tres facturas del 2T con revisiones. D-03 lo permite porque el 2T no está marcado.
- Consecuencia: los datos que respaldan una autoliquidación ya presentada cambian sin aviso. Los libros que exporta Contelva dejan de cuadrar con el 303 presentado.

**Escenario B (desmarcar):**
- Si la marca se puede quitar, basta desmarcar, revisar y volver a marcar para saltarse D-03.
- Si no se puede quitar, quien la puso por error no tiene salida.

**Riesgo legal:** el art. 201 bis.1.d LGT sanciona los programas que «permitan alterar transacciones ya registradas incumpliendo la normativa aplicable». Ver A-10.

**Corrección:**
1. **Cierre automático** al vencer el plazo legal de cada modelo (20/04, 20/07, 20/10, 30/01). Pasada esa fecha, el periodo se trata como declarado aunque no esté marcado y se pide confirmar el `FiledReturn`. La marca manual solo **adelanta** el cierre.
2. Para desmarcar hace falta motivo, reautenticación y una entrada de auditoría, y el sistema genera un `DeclaredVsCurrentDiff`. Nunca se borra el `FiledReturn` anterior: se versiona.
3. Una sola política escrita, que sustituye a las tres: en un periodo cerrado, ninguna revisión de transcripción. Solo se admiten rectificativas o anulaciones de registro **en el periodo actual**, con diff frente a lo declarado.
4. Prueba L3 ampliada: un periodo vencido y sin marcar también devuelve 409 ante una revisión.

### A-03 · ALTA · CONFIRMADO (texto de la fórmula) / PLAUSIBLE (frecuencia) · D-03, D-05 — Una rectificativa por sustitución se cuenta dos veces

**Evidencia:** r3-fiscal §2.4: «devengado = Σ cuotas … (las rectificativas con su signo)». Ese modelo solo vale para la rectificativa **por diferencias**. El art. 15 del RD 1619/2012 y el registro VERI*FACTU (`TipoRectificativa` S o I) admiten también la rectificativa **por sustitución**, que contiene los importes completos nuevos.

**Escenario:**
- Original del 4T: base 1.000, IVA 210. Rectificativa por sustitución: base 1.200, IVA 252.
- El motor suma: devengado = 210 + 252 = **462**. Lo correcto es 252.
- El 130 también suma 2.200 de ingresos en lugar de 1.200.
- Una rectificativa sobre otra rectificativa encadena el error.

**Corrección:**
- Añadir `correctionMethod ∈ {differences, substitution}` y una cadena `correctsInvoiceId`.
- Calcular el efecto neto como «último estado vigente» de la cadena.
- La validación rechaza una rectificativa por sustitución que no referencia a la original.
- Caso TC-13S y caso de rectificativa sobre rectificativa.

### A-04 · ALTA · CONFIRMADO (fórmula) · D-05 — Si en el 4T se pide la devolución, el saldo se compensa además en el 1T siguiente

**Evidencia:** §2.4 dice «en el 4T, el usuario elige compensar o pedir devolución», pero no existe ningún dato que guarde esa elección. `compensaciónPendiente(4T)` entra siempre en el R303 del 1T siguiente.

**Escenario:**
- El 4T sale a −800 y el usuario pide la devolución.
- 1T del año siguiente: devengado 1.000, deducible 200.
- El motor calcula 800 − 800 = 0 y no reserva nada. Lo correcto es **800**.
- Consecuencia: 800 € sin reservar.

**Corrección:** guardar la opción del 4T en `FiledReturn` (ver A-01). Caso TC-38.

### A-05 · ALTA · CONFIRMADO (fórmula) · D-05 — El colchón de la Renta desaparece el 1 de enero

**Evidencia:** `colchonRenta` usa `c03_acum` y «c19 positivos **del año**». No existe el concepto de «Renta del año N pendiente de presentar», que se paga entre abril y junio de N+1.

**Escenario:**
- Profesional no obligado al 130 (TC-10), con el colchón al 25 %.
- Rendimiento neto de 2026: 30.000. Retenciones: 4.500. El 31/12/2026 la reserva es 7.500 − 4.500 = 3.000.
- El 01/01/2027 `c03_acum` vuelve a 0, la reserva baja a 0 y el «Disponible» sube **+3.000 €**.
- Pero la Renta de 2026 se paga en junio de 2027.
- Para este perfil, el colchón es la **única** reserva del IRPF.

**Corrección:**
- `colchonRenta` se mantiene por ejercicio hasta que se marque como presentado el modelo 100 de ese ejercicio (otro `FiledReturn`).
- Caso TC-39 en el cambio de año.

### A-06 · ALTA · CONFIRMADO · D-05, D-15 — «Presentado» se marca por trimestre, no por modelo

**Evidencia:**
- `noPresentados` es un conjunto de **trimestres** (r3-fiscal §2.6).
- La interfaz tiene un único botón «Ya lo he presentado» por periodo (r3-ux §2, líneas 86 y 258).
- Sin embargo, el 303, el 130 y el 115 son autoliquidaciones independientes.

**Escenario:**
- El 15/10 el usuario presenta el 303 del 3T y marca el periodo como presentado.
- El 130 del 3T (450 €) y el 115 (190 €) todavía no se han presentado.
- Las dos reservas desaparecen y el «Disponible» sube 640 € que siguen siendo de Hacienda.

**Corrección:**
- La marca se pone por `(modelo, periodo)`.
- La interfaz muestra un check por modelo dentro de la tarea del trimestre.

### A-07 · ALTA · CONFIRMADO (diseño) / PLAUSIBLE (impacto) · D-06 — El «Disponible para ti» se construye sobre un saldo que se queda viejo

**Evidencia:** `cashBase = saldoManual(D) + cobros − pagos registrados`. Lo que el usuario **no registra** nunca resta. Eso incluye:
- los gastos personales, que el autónomo no registra porque no son de la actividad;
- las comisiones bancarias y las transferencias a ahorro;
- los cargos domiciliados del 303 o del 130;
- la cuota de un préstamo.

Producto solo propone «sugerir actualizarlo cada mes».

**Escenario:**
- Saldo declarado de 5.000 el 01/09.
- En septiembre y octubre el usuario gasta 1.800 de la misma cuenta en cosas personales.
- 303 del 3T domiciliado y cargado el 20/10, marcado como presentado y sin registrar el pago.
- Por TC-28, el «Disponible» sube al marcar como presentado. En total queda **inflado en 1.800 + el importe del 303**.
- Consecuencia: el usuario gasta dinero de los impuestos. Es el daño que D-06 dice evitar.

**Corrección:**
1. Si el saldo tiene más de 14 días, la cifra se muestra atenuada con «basado en tu saldo del dd/mm». Si tiene más de 31 días, no se muestra y se vuelve a «Impuestos a apartar».
2. Al marcar un modelo como presentado se crea un **pago pendiente** por el importe declarado. Ese pago resta en `compromisos` hasta que se registra o se confirma su cargo.
3. La etiqueta «Disponible para ti» exige test con usuarios. La alternativa es «Margen estimado».
4. **Recorte recomendado para M1:** solo «Impuestos a apartar». Ver §4.

### A-08 · ALTA · CONFIRMADO (aritmética) · D-05 — El TC-30 es un oráculo erróneo, o la fórmula de `compromisos` es ambigua

Ver §1:
- Con la fórmula escrita, los resultados correctos son 4.900 y 4.950, no 5.200 y 5.250.
- Si la intención era contar solo los cargos **futuros**, entonces la cuota de octubre, ya cargada y no registrada, no resta en ningún sitio, y el «Disponible» queda inflado en 300.

Un caso *golden* incorrecto fija el defecto en el código: el test pasa con una implementación mal hecha.

**Corrección:**
- Definir que `compromisos` = cuotas con cargo en (D, fin del trimestre] y no registradas.
- Corregir el TC-30 a 4.900 y 4.950.
- Añadir el invariante I7: «una cuota con cargo posterior a D resta exactamente una vez, esté registrada o no».

### A-09 · ALTA · PLAUSIBLE · D-04, D-05 — `accrualDate` no está definido

**Evidencia:**
- El IVA se devenga con la operación (art. 75 de la LIVA) y los anticipos lo devengan al cobrarse (art. 75.Dos).
- Una factura a un empresario puede expedirse hasta el día 16 del mes siguiente (RD 1619/2012, art. 11).
- El contrato de datos tiene `issueDate` y un `operationDate?` opcional.
- Ningún documento dice cuál de las dos fechas es `accrualDate`.

**Escenario:**
- Servicio prestado el 28/09 y facturado el 05/10. Si `accrualDate` es igual a `issueDate`, el IVA cae en el 4T en lugar del 3T.
- Consecuencia: el 303 del 3T sale bajo y el del 4T sale alto, con riesgo de recargo.
- Un anticipo cobrado sin factura registrada no devenga nada en el motor.
- Además, la prueba L8 («un anticipo no cuenta como pago») puede inducir a pensar que tampoco devenga IVA.

**Corrección:**
- `accrualDate = operationDate ?? issueDate`, con aviso si la diferencia cruza un trimestre.
- Un cobro sin factura asociada genera la tarea «¿Es un anticipo? Registra su factura».
- Caso TC-40.

### A-10 · ALTA · CONFIRMADO · D-01, D-10 — La opción (c) no saca a Contelva del art. 201 bis LGT

**Evidencia** (texto consolidado de la LGT, https://www.boe.es/buscar/act.php?id=BOE-A-2003-23186, art. 201 bis, consultado hoy):
- El apartado 1 tipifica como infracción la fabricación de programas «que soporten los procesos **contables**, de facturación **o de gestión**» cuando:
  - a) «permitan llevar contabilidades distintas»;
  - b) «permitan no reflejar, total o parcialmente, la anotación de transacciones realizadas»;
  - d) «permitan alterar transacciones ya registradas incumpliendo la normativa aplicable»;
  - e) no garanticen la «integridad, conservación, accesibilidad, legibilidad, trazabilidad e inalterabilidad» del art. 29.2.j.
- La multa es de **150.000 € por ejercicio en el que haya habido ventas** y por tipo de sistema.
- La tabla de D-01 asigna ese riesgo solo a la opción (a) y puntúa (c) con «+».

**Vectores concretos en Contelva:**
- (a) Un usuario puede abrir **dos tenants con el mismo NIF**: uno «real» y otro «para enseñar».
- (b) Borradores que no se confirman nunca y que quedan fuera de los libros sin rastro.
- (d) Revisiones en periodos declarados (A-02).

**Corrección:**
- Unicidad del NIF del obligado tributario entre tenants activos, con verificación en el alta.
- Los borradores de más de 30 días aparecen en la bandeja. La exportación de libros incluye un anexo de «registros no confirmados».
- A-01 y A-02.
- Reescribir D-01: con (c), la exposición al art. 201 bis.1.a–e **se mantiene** y la mitiga D-10. Lo que desaparece es la letra f (certificación) y el RRSIF.
- Mientras Contelva sea gratuito o un TFM, el criterio «ejercicio con ventas» reduce la exposición (PLAUSIBLE; confirmarlo en la consulta escrita).

### A-11 · ALTA · PLAUSIBLE · D-01 — La opción (c) puede convertirse en un SIF de hecho

**Evidencia:**
- La FAQ oficial de ámbitos de VERI*FACTU (https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/cuestiones-generales-ambitos-aplicacion.html, consultada hoy) **no trata de forma expresa** el software que solo registra facturas expedidas en otro sistema. La afirmación de r3-legal L1 está **sobrevalorada**: es una inferencia a partir de la definición de SIF.
- La FAQ de hojas de cálculo y procesadores de texto dice que un programa que expide facturas pasa a ser SIF si se procesa la información de facturación **contenida en el programa** para generar los libros registro de IVA o IRPF.

**Escenario:**
- El usuario usa el flujo «Registrar factura emitida → manual» **antes** de hacer la factura. Contelva es entonces la fuente de los datos y, a la vez, genera los libros.
- Después copia los datos a Word o imprime la ficha de Contelva y se la envía al cliente.
- La combinación funciona como un SIF y Contelva sería su componente central.

**Corrección:**
1. En una factura emitida manual, `issueDate ≤ hoy` es obligatorio. Hay que adjuntar el documento original o declarar «factura en papel o manual».
2. Ninguna vista ni exportación de una factura individual con formato de factura, tampoco un PDF de la ficha.
3. La consulta escrita (D-01, condición 1) debe preguntar **literalmente** por este flujo y por la generación de libros a partir de datos tecleados.
4. Las fichas de Contelva no muestran un número de factura generado por Contelva (ya cubierto por L1).

### A-12 · ALTA · PLAUSIBLE (requiere jurista) · D-11 — Roles RGPD y conservación tras la baja

**Evidencia:**
- r3-legal §2.5 hace a Contelva **encargado** de «los datos de la actividad del autónomo». Pero el autónomo es una persona física: sus ingresos, gastos e impuestos son **sus propios datos personales**. Solo los datos de clientes y proveedores que son personas físicas encajan bien en el esquema responsable–encargado.
- D-11 dice: «al darse de baja: exportación + bloqueo» hasta N+7. Pero el RGPD, art. 28.3.g, obliga al encargado a **suprimir o devolver** los datos al terminar el servicio, salvo que una norma de la UE o de un Estado miembro le obligue **a él** a conservarlos (https://eur-lex.europa.eu/eli/reg/2016/679/oj).
- La obligación de conservar de la LGT es **del contribuyente**, no de Contelva. El bloqueo del art. 32 de la LOPDGDD está pensado para el responsable.

**Escenario:**
- Un usuario se da de baja y pide la supresión.
- Contelva conserva siete años sus datos fiscales y los de sus clientes sin una base jurídica propia.

**Corrección:**
- Al darse de baja, el usuario elige entre:
  - exportar y suprimir; o
  - mantener un «archivo fiscal» como servicio, con una instrucción expresa y su duración.
- Para los datos propios del autónomo, Contelva actúa como **responsable** (base: el contrato), con una política de conservación publicada.
- Lo validan la EIPD y un jurista antes de M2.

### A-13 · ALTA · CONFIRMADO (diseño) · D-12, D-03 — Detección de duplicados en facturas registradas

**Evidencia:**
- La clave de QA es `(tenant, NIF emisor, número de origen, fecha)` y solo genera un **aviso** (r3-qa, línea 141).
- IA usa `NIF + número (+ total)` (r3-ia-ocr, línea 92).
- La deduplicación fuerte solo funciona con el SHA-256 de un fichero idéntico.

**Escenarios:**
1. **La misma factura registrada a mano y por PDF.** A mano: «1/2026»; por el QR: «2026-001». Las claves no coinciden y el ingreso se duplica: el IVA devengado, el c01 y los libros exportados quedan **mal**.
2. **El mismo número con otro cliente y otra fecha.** Como la fecha forma parte de la clave, no hay ningún aviso. En las facturas **emitidas**, el número es único por serie del emisor, sea cual sea el cliente o la fecha. Una colisión indica un duplicado o un error de numeración en el sistema de origen.
3. **Revisiones.** Si la restricción de unicidad se pone sobre filas *append-only*, una revisión choca con su propia versión anterior. El riesgo es que se elimine la restricción y se pierda la protección.
4. **Rectificativa de rectificativa:** ver A-03.

**Corrección:**
- Para las **emitidas**: clave `(tenant, serie normalizada, número normalizado)` sobre la versión vigente, con índice parcial `WHERE is_current`. Una colisión **bloquea** el registro, con la salida «es otra factura: revisa la numeración».
- Clave secundaria de aviso fuerte: `(NIF del cliente, fecha, total)`.
- Para las **recibidas**: `(NIF del proveedor, número normalizado)`. Un mismo número de proveedores distintos es legítimo.
- Normalización: mayúsculas, sin espacios y sin separadores `/-.`, y sin ceros a la izquierda en el tramo numérico.
- Si hay QR, sus datos (NIF, número, fecha, importe) ganan a lo tecleado y se comparan con ello.

### A-14 · MEDIA · CONFIRMADO · D-03 — Terminología de corrección desactualizada para el 303

**Evidencia:**
- Desde el 3T de 2024, el 303 usa la **autoliquidación rectificativa** como vía general (art. 74 bis del RIVA y Orden HAC/819/2024). Manual práctico de IVA 2025: https://sede.agenciatributaria.gob.es/Sede/ayuda/manuales-videos-folletos/manuales-practicos/manual-iva-2025/capitulo-08-gestion-iva/modelo-303-autoliquidacion-rectificativa.html
- r3-fiscal §2.7 habla de «autoliquidación complementaria».
- En el 130, la complementaria solo vale si sale un importe mayor. En caso contrario, se pide una solicitud de rectificación (instrucciones del 130, URL de §1).

**Consecuencia:** el texto de la interfaz indicaría al usuario un procedimiento equivocado.

**Corrección:** usar textos por modelo y añadirlos al glosario de §2.12.

### A-15 · MEDIA · CONFIRMADO · D-05 — Minoración en el inicio de actividad

**Evidencia:** las instrucciones del 130 (casilla 13) dicen que, si no hubo actividad el año anterior, el rendimiento previo se considera 0 y la minoración es de **100 €**. r3-fiscal no lo dice.

**Escenario:**
- Autónomo nuevo en 2026 que deja vacío el «rendimiento del año anterior».
- Si la implementación lo trata como «desconocido, sin minoración», cobra 100 € de más en cada trimestre.

**Corrección:** el alta pregunta si hubo actividad el año anterior. Si no la hubo, c13 = 100. Caso TC-41.

### A-16 · MEDIA · PLAUSIBLE · D-04 — Proveedor en criterio de caja: pagos parciales y fecha límite

**Evidencia:**
- §2.4 deduce el IVA «con fecha de pago ∈ T», como si hubiera un solo pago.
- El régimen especial permite deducir en proporción a lo pagado, y si no se paga, el 31/12 del año siguiente al de la operación (LIVA, art. 163 terdecies; página de la AEAT citada en r3-fiscal §2.1).

**Escenario:**
- Una factura de 1.210 € se paga en dos plazos.
- El motor no deduce nada hasta el último pago, o lo deduce todo con el primero.
- Si la factura nunca se paga, el IVA no se deduce nunca.

**Corrección:** deducir `cuota × pagado / total` en cada pago, más la regla de la fecha límite. Casos TC-21b y TC-21c.

### A-17 · MEDIA · CONFIRMADO (fórmula) · D-05 — Reservas fantasma de trimestres anteriores al alta

**Evidencia:** `noPresentados` incluye todo trimestre ya terminado y no marcado, sin límite inferior.

**Escenario:**
- El usuario se da de alta en octubre de 2026 y sube algunas facturas de 2T y 3T para probar.
- Esos trimestres, ya presentados fuera de la app, suman reservas de IVA que no existen.
- Si ha subido pocos gastos de esos trimestres, el error es grande.

**Corrección:**
- `fiscalStartPeriod` en el alta: los periodos anteriores son solo de consulta.
- Junto con el cierre automático de A-02.

### A-18 · MEDIA · CONFIRMADO · D-05, D-06 — Persisten varias fórmulas y un mismo ID de caso con distintos datos

**Evidencia:**
- r3-ux (líneas 98 y 99) y r3-producto (línea 121) definen el disponible sin `compromisos`.
- El «modo B» de UX resta las reservas de **todos** los trimestres abiertos a los flujos de **un solo** trimestre: mezcla un saldo con un flujo.
- El TC-26 de UX (reservas 1.460 y 880 → 2.660) no tiene nada que ver con el TC-26 de Fiscal (5.800).
- Además, D-06 llama «Cobrado neto del trimestre» a una cifra que en UX ya descuenta las reservas.

**Corrección:**
- Única fuente: r3-fiscal §2.6, corregido con este informe.
- El modo B se elimina, o pasa a ser «Cobrado − pagado en el trimestre» **sin** restar reservas.
- Espacio de nombres único para los casos: `FIS-TC-nn`.

### A-19 · MEDIA · PLAUSIBLE · D-05 — Versionado normativo: no todo se fecha por devengo

**Evidencia:** TC-24 elige la regla por la fecha de la operación. Eso es correcto para los tipos de IVA, pero no para:
- los parámetros **anuales**: el porcentaje de difícil justificación, los tramos de la minoración y el 20 % del 130, que van **por ejercicio**;
- el **diseño del modelo** y sus casillas, que van por periodo de liquidación (por ejemplo, el cambio del 303 en el 3T de 2024);
- los **plazos**, que pueden prorrogarse por territorio. Ejemplo: la DANA de 2024 amplió los plazos de los municipios afectados.
- los cambios con efecto retroactivo, que alteran estimaciones de periodos ya cerrados.

**Escenario:**
- Una norma publicada en diciembre fija el porcentaje de difícil justificación con efecto desde el 1 de enero.
- Hasta que se despliega el PR, las estimaciones del año usan el valor anterior sin ningún aviso.
- Un usuario de un municipio con prórroga recibe alertas de «plazo vencido» que no son ciertas.

**Corrección:**
- Las reglas llevan `scope ∈ {document(accrualDate), period, fiscalYear}`.
- `FiledReturn.rulesetVersion` congela la versión usada en cada declaración.
- Interruptor por regla `pendingRegulatoryReview`, que muestra «estimación pendiente de actualización normativa».
- Los plazos se pueden sobrescribir por calendario. La edición sigue siendo solo por PR.

### A-20 · MEDIA · PLAUSIBLE · D-12 — El total del QR VERI*FACTU no descuenta la retención

**Evidencia:** fuentes secundarias indican que VERI*FACTU solo recoge datos del IVA: el importe total del registro y del QR no resta la retención del IRPF. Por ejemplo, https://workspace.fiskaly.com/countries/spain/faq/sign-es-verifactu-are-disbursements-and-withholdings-included-on-the-invoice-tot-21952002823708. Hay que verificarlo en las especificaciones técnicas de la AEAT.

**Escenario:**
- Factura de TC-25 leída por el QR: total 1.210. El líquido es 1.060.
- El validador de §2.3 (`total − (bases + cuotas − retención)`) marca una incoherencia de 150 en cada factura con retención.
- Resultado: fatiga de avisos, o que alguien «arregle» el dato a mano.

**Corrección:**
- `qrTotal` es un campo distinto de `payableTotal`.
- La validación se adapta al origen del dato.

### A-21 · MEDIA · PLAUSIBLE · D-03, D-05 — Periodo de imputación de las rectificativas

**Evidencia:** según el art. 89.Cinco de la LIVA, si una rectificativa **aumenta** las cuotas por un error en la original, la regularización corresponde al periodo en que se devengó la operación. Si las **reduce**, puede imputarse en el periodo de la rectificación. La fórmula usa `accrualDate` de la rectificativa en todos los casos.

**Escenario:** una rectificativa de +100 € de IVA sobre una factura del 2T presentado, registrada en el 4T. El motor la suma al 4T. Lo correcto es rectificar el 2T, con recargo.

**Corrección:**
- `correctionReason`. Los aumentos generan un `DeclaredVsCurrentDiff` en el periodo original.
- En el IRPF, una rectificativa de un ejercicio cerrado avisa de la Renta afectada.

### A-22 · MEDIA · CONFIRMADO (texto) · D-04 — La inversión del sujeto pasivo «neutra» no siempre lo es, y los proveedores de fuera de la UE quedan descolgados

**Evidencia y escenarios:**
- D-04 dice «efecto neutro en el 303». La fórmula aplica bien `deductiblePct`. Con un 50 % de afectación, se devengan 21 y se deducen 10,50, así que **no es neutro**. El texto del aviso inducirá a error.
- D-04 limita la inversión a proveedores de la UE y bloquea la moneda extranjera. Los SaaS de EE. UU. que facturan en USD sin IVA también dan lugar a inversión del sujeto pasivo (art. 84.Uno.2º y art. 69 de la LIVA). Es un gasto habitual del segmento.
- El usuario o no puede registrarlo, o lo registra al «0 %» y omite la autoliquidación.

**Corrección:**
- Corregir el texto: «neutro si el gasto es 100 % deducible».
- Aceptar inversión del sujeto pasivo de proveedores no UE en EUR, o como mínimo un importe en EUR introducido a mano.
- Bloqueo explícito con explicación cuando no se pueda.

### A-23 · MEDIA · PLAUSIBLE · D-10 — Cobros parciales, abonos y devoluciones al cliente

**Evidencia:** `ReceivableAccount` impide cobrar de más, pero no hay movimiento de **devolución al cliente**. Tampoco se define cómo afecta a la cuenta una rectificativa negativa de una factura ya cobrada.

**Escenario:**
- Factura de TC-26 cobrada (1.060). Rectificativa de −212 y devolución de 212.
- Sin un tipo «devolución», el usuario lo registra como gasto: los libros y el c02 quedan **mal**. O no lo registra: el `cashBase` queda **mal**.

**Corrección:**
- `Treasury` con movimientos `refundToCustomer` y `refundFromSupplier` vinculados a la rectificativa.
- Saldo de la cuenta = total vigente de la cadena − cobros + devoluciones.
- Casos de prueba basados en propiedades.

### A-24 · MEDIA · CONFIRMADO · D-05, D-15 — Concurrencia entre «presentado» y una revisión en curso

**Escenario:**
- Pestaña 1: el usuario abre «Corregir datos copiados» de una factura del 3T.
- Pestaña 2: marca el 3T como presentado.
- Pestaña 1: confirma la revisión. Como el `If-Match` es de la factura y no del periodo, la revisión entra **después** del cierre.

**Corrección:**
- Bloqueo de fila sobre `FiscalPeriod(tenant, modelo, periodo)` dentro de la misma transacción de cualquier escritura que afecte al periodo.
- Test concurrente.

### A-25 · MEDIA · CONFIRMADO · D-16, D-01 — El MVP sin emisión pide teclear dos veces y la estimación es optimista

**Evidencia:**
- La página oficial de la app gratuita VERI*FACTU de la AEAT dice: «No es posible exportar registros para continuar la facturación en otro sistema informático de facturación» (https://sede.agenciatributaria.gob.es/Sede/ayuda/consultas-informaticas/presentacion-declaraciones-ayuda-tecnica/aplicacion-gratuita-verifactu-aeat.html). La página tampoco dice que se pueda descargar el PDF, que sigue **PENDIENTE**.
- El QR solo trae NIF, número, fecha y total (A-20). El desglose y la retención salen del OCR o se teclean.
- El «flujo de 5 toques» no está demostrado. Para quien factura con un ERP del mercado, Contelva compite con herramientas que ya calculan el IVA.

**Estimación:**
- E7 (motor del 303 y el 130, reservas, reglas y calendario) = 75 h probables. No es creíble con más de 40 casos *golden*, `FiledReturn`, diffs frente a lo declarado, versionado por alcance y cierres automáticos (A-01, A-02, A-19). Estimación propia: **110–150 h** (PLAUSIBLE).
- E5a (ingresos registrados) = 50 h. No cubre la cadena de rectificativas (A-03), la deduplicación normalizada (A-13) ni el QR. Estimación propia: **70–90 h**.
- Ajuste neto: **+55 a +115 h** en M1, aunque se compensa con los recortes de §4.

**Utilidad:**
- Para el TFM, el MVP sí es útil: demuestra el motor fiscal, el OCR y la tesorería.
- Como producto, sin importación (CSV o UBL desde los ERP más usados) el valor es bajo para quien ya factura con otro sistema.
- Si se quiere validar el mercado, la importación CSV debería adelantarse de M2 a M1.5.

### A-26 · BAJA · CONFIRMADO · D-11 — Fórmulas de conservación inconsistentes

**Evidencia:** en el plazo de conservación no coinciden:
- r3-legal §1 (O-fiscal-5): «N+6; 10 años»;
- r3-fiscal §2.9 y D-11: «N+7; N+11»;
- r3-producto: «N+7 fija».

**Corrección:** una sola fórmula en el ADR y tests con los mismos límites.

### A-27 · BAJA · PLAUSIBLE · D-04 — Porcentaje de difícil justificación en 2026

**Evidencia:**
- Fuentes secundarias indican el 5 % (con tope de 2.000 €) para 2026.
- La página de ayuda de la AEAT que aparece en la búsqueda menciona el 7 %: https://sede.agenciatributaria.gob.es/Sede/Ayuda/23Presentacion/100/7_4_2.html. Probablemente es texto de una campaña anterior.
- El porcentaje es incompatible con la reducción del art. 32.2.3º de la LIRPF (efecto solo en la Renta).

**Corrección:** dato PENDIENTE del asesor (ya figura en R4). La regla debe tener `scope = fiscalYear` (A-19).

### A-28 · BAJA · CONFIRMADO · D-04 — Casos sin bloquear en el alta

**Evidencia y casos:**
- La casilla 05 resta la **casilla 16** (deducción por vivienda, DT 18ª): instrucciones del 130.
- El perfil de M1 no la bloquea.
- Tampoco bloquea el **criterio de cobros y pagos** del IRPF (RIRPF, art. 7.2), que muchos autónomos aplican.
- En los dos casos el motor calcularía en silencio con un modelo que no corresponde.

**Corrección:** añadir dos preguntas de bloqueo al alta (TC-19).

### A-29 · BAJA · PLAUSIBLE · D-04 — La regla del 70 % en el inicio de actividad

**Evidencia:** el art. 109 del RIRPF mide el 70 % sobre el año anterior. En el inicio de actividad, la AEAT aplica el porcentaje del propio periodo (PLAUSIBLE; verificar el texto del RIRPF). Con 7 % o 15 % de retención en todas las facturas desde el primer día, un profesional nuevo puede no estar obligado al 130.

**Corrección:** pregunta en el alta y caso TC-10b.

### A-30 · BAJA · CONFIRMADO (estado normativo) · D-01 — El calendario sigue en 2027 mientras no haya BOE

**Evidencia:**
- A 23/10/2026 **no consta en el BOE** la norma del aplazamiento a octubre de 2028. Solo existe la nota de Hacienda del 05/10/2026. Varias fuentes secundarias del 14/10/2026 lo confirman, por ejemplo https://www.facturadirecta.com/blog/verifactu-aplazamiento-octubre-2028/.
- Siguen vigentes las fechas del RDL 15/2025: 01/01/2027 para el Impuesto sobre Sociedades y 01/07/2027 para el resto (https://www.boe.es/buscar/doc.php?id=BOE-A-2025-24446).
- La Orden HAC/1028/2026 (BOE del 05/10/2026) fija la factura electrónica para el 06/10/2027 (más de 8 M€) y el 06/10/2028 (resto). Encaja con D-01.

**Corrección:**
- Ningún texto de producto ni de marketing da por hecho 2028.
- La revisión normativa trimestral (L11) tiene como siguiente hito comprobar el BOE antes del 01/01/2027.

---

## 3. Afirmaciones que la interfaz y el marketing no deben hacer (D-15, D-01)

Fuente del riesgo:
- publicidad engañosa (Ley 3/1991 de Competencia Desleal, arts. 5 y 7; SUPUESTO);
- responsabilidad contractual (Código Civil, arts. 1101 y 1102: la negligencia grave y el dolo no se pueden excluir).

**Prohibidas:**
- «Cumple VERI*FACTU», «homologado», «certificado por Hacienda» o «software verificado».
- «Libros oficiales», «listo para presentar», «presenta tus impuestos» o «sin errores».
- «Tira tus tickets» o «digitaliza y olvídate del papel» (Orden EHA/962/2007).
- «Evita sanciones», «garantizado» o «tu gestor ya no hace falta».
- «Disponible» sin la palabra «estimado» y sin la fecha del saldo (A-07).
- Cualquier cifra «a pagar» que no diga «estimado» (ya figura en el glosario).

**Necesario antes de M2:**
- Aviso legal y condiciones con limitación de responsabilidad por estimaciones. Es viable frente a un profesional, porque no es consumidor según el TRLGDCU, pero no cubre la negligencia grave.
- Información de la LSSI, art. 10.
- Seguro de responsabilidad civil profesional **y** de ciberriesgo. Producto solo presupuesta el de responsabilidad civil.
- Registro de la versión de reglas aplicada en cada estimación mostrada, como prueba de diligencia.

---

## 4. Recortes de M1 sin riesgo fiscal o legal (contrapeso a A-25)

| Recorte | Ahorro estimado | Por qué no añade riesgo |
|---|---|---|
| Solo «Impuestos a apartar»; sin saldo manual ni «Disponible» en M1 | 25–40 h (parte de E8 y TC-26..31) | Elimina A-07, A-08 y A-18. Las reservas son una cifra absoluta (lo dice Fiscal) |
| Bloquear en el alta la inversión del sujeto pasivo recibida, el proveedor en criterio de caja y las retenciones practicadas (115) | 20–35 h | Bloquear es seguro (regla de Legal, K5). Se elimina A-16 y parte de A-22 |
| Sustituir las revisiones de transcripción por «anular el registro y volver a registrar» (*append-only* puro) | 10–20 h | La trazabilidad es la misma y se simplifica A-02 y A-24 |
| Un solo valor del colchón (20 %) en M1 | 3–5 h | Se elimina la elección. El texto «la Renta puede salir a pagar» se mantiene |
| Sin ED simplificada en M1 (solo normal) | 5–8 h | Se elimina la incertidumbre del porcentaje de 2026 (A-27) |

**Lo que no se puede recortar:**
- `FiledReturn` y el cierre automático (A-01, A-02);
- la deduplicación de las emitidas (A-13);
- la unicidad del NIF (A-10).

---

## 5. Correcciones propuestas por decisión

| Decisión | Cambio |
|---|---|
| D-01 | Reescribir el riesgo legal de (c): el art. 201 bis.1.a–e sigue aplicando. Ampliar el texto de la consulta escrita (A-11). Ninguna afirmación sobre 2028 (A-30). |
| D-03 | Cierre automático por plazo, marca por (modelo, periodo), desmarcado auditado, `FiledReturn` versionado, `DeclaredVsCurrentDiff` y una sola política. Terminología de rectificación por modelo (A-01, A-02, A-06, A-14, A-24). |
| D-04 | Bloquear la casilla 16 y el criterio de cobros y pagos. Pregunta de inicio de actividad (minoración y 70 %). Inversión del sujeto pasivo no UE. Corregir el texto «neutro» (A-15, A-22, A-28, A-29). |
| D-05 | Usar lo declarado en los periodos cerrados. Opción de devolución del 4T. Colchón por ejercicio hasta el modelo 100. `accrualDate`. Rectificativas por sustitución. Criterio de caja parcial. `fiscalStartPeriod`. Corregir el TC-30. Reglas con `scope` (A-01, A-03, A-04, A-05, A-08, A-09, A-16, A-17, A-19). |
| D-06 | Saldo con caducidad, pago pendiente al presentar y, en M1, solo «Impuestos a apartar» (A-07, §4). |
| D-10 | Unicidad del NIF entre tenants. Borradores visibles en la exportación. Devoluciones en `Treasury` (A-10, A-23). |
| D-11 | Una sola fórmula. Alternativa en la baja: suprimir o archivo como servicio. Revisar los roles RGPD (A-12, A-26). |
| D-12 | Separar `qrTotal` de `payableTotal`. Claves de duplicado normalizadas por tipo de documento (A-13, A-20). |
| D-16 | E7 a 110–150 h y E5a a 70–90 h, compensados con los recortes de §4 (A-25). |

---

## 6. Fuentes consultadas hoy (2026-10-23)

- Instrucciones del modelo 130 (AEAT): https://sede.agenciatributaria.gob.es/Sede/impuestos-tasas/impuesto-sobre-renta-personas-fisicas/modelo-130-irpf______esionales-estimacion-directa-fraccionado_/instrucciones.html
- FAQ de VERI*FACTU, ámbitos de aplicación (AEAT): https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/cuestiones-generales-ambitos-aplicacion.html
- Aplicación gratuita VERI*FACTU (AEAT): https://sede.agenciatributaria.gob.es/Sede/ayuda/consultas-informaticas/presentacion-declaraciones-ayuda-tecnica/aplicacion-gratuita-verifactu-aeat.html
- Manual de IVA 2025, autoliquidación rectificativa (AEAT): https://sede.agenciatributaria.gob.es/Sede/ayuda/manuales-videos-folletos/manuales-practicos/manual-iva-2025/capitulo-08-gestion-iva/modelo-303-autoliquidacion-rectificativa.html
- LGT consolidada, arts. 29.2.j y 201 bis (BOE): https://www.boe.es/buscar/act.php?id=BOE-A-2003-23186
- RDL 15/2025 (BOE): https://www.boe.es/buscar/doc.php?id=BOE-A-2025-24446
- RGPD, art. 28.3.g: https://eur-lex.europa.eu/eli/reg/2016/679/oj
- Ayuda de la Renta, difícil justificación (AEAT): https://sede.agenciatributaria.gob.es/Sede/Ayuda/23Presentacion/100/7_4_2.html
- Secundarias, que no sustituyen a la fuente oficial:
  - aplazamiento a 2028 sin BOE: https://www.facturadirecta.com/blog/verifactu-aplazamiento-octubre-2028/ y https://veribai.com/calendario-verifactu ;
  - total del QR sin retención: https://workspace.fiskaly.com/countries/spain/faq/sign-es-verifactu-are-disbursements-and-withholdings-included-on-the-invoice-tot-21952002823708 ;
  - porcentaje de difícil justificación en 2026: https://www.bankinter.com/blog/finanzas-personales/novedades-renta-autonomos

**Límites de esta auditoría:**
- No se ha leído el texto del RIRPF (arts. 109 y 110) ni el de la LIVA (arts. 75, 89 y 163 terdecies) en el BOE: A-09, A-16, A-21 y A-29 quedan como PLAUSIBLE.
- No se han leído las especificaciones técnicas del registro VERI*FACTU (A-20).
- La valoración RGPD de A-12 requiere un jurista.
