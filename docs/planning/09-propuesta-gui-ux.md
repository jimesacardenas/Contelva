# 09 · Propuesta de GUI y UX

> Proyecto: **Contelva**. Fase: planificación (sin código). Fecha: 2026-10-23.
> Autor: ux-gui (comité). Estado: **pendiente de aprobación humana**.
> Fuentes: requisitos de experiencia y decisiones consolidados en este documento; decisiones vigentes en `16-decisiones-arquitectonicas.md`; referencias verificadas en `17-referencias-verificadas.md`.

> **Nota de vigencia (2026-10-23):** tras las enmiendas E-01..E-08 (final de `16-decisiones-arquitectonicas.md`), `Treasury` se integra en `Invoicing` (6 módulos), el antivirus y el ADR de KMS pasan a M2, la demo usa solo la cuenta de solo lectura (sin tenant efímero) y el motor fiscal va primero. Donde este documento diga otra cosa, prevalece `16`.


Leyenda de origen: **[TFM]** documento del Trabajo Final · **[PM]** prompt maestro · **[REC]** recomendación del comité · **[HUMANA]** requiere aprobación. Leyenda de evidencia: **VERIFICADO** (URL o lección consultada el 2026-10-23), **SUPUESTO**, **PENDIENTE**.

Este documento consolida también el sistema de diseño: tokens y componentes propuestos, estados, accesibilidad, microcopy y glosario.

---

## 1. Resumen de decisiones

| # | Decisión | Origen | ADR |
|---|---|---|---|
| U-01 | Navegación **A adaptativa**, centrada en tareas: Inicio · Ingresos · **+** · Gastos · Impuestos. Barra inferior en móvil, *rail* en tablet y barra lateral en desktop | [REC] [HUMANA] | ADR-015 |
| U-02 | Sin emisión de facturas en el MVP. Contelva **registra** las facturas emitidas en otro sistema (PDF + QR VERI*FACTU + OCR, o de forma manual). La palabra «Emitir» no aparece nunca en la interfaz | [PM] condicionado, [REC] [HUMANA] | ADR-001 |
| U-03 | Sin proformas ni presupuestos en M1 | [REC] | ADR-002 |
| U-04 | Cifra principal en M1: **«Impuestos a apartar»** y, debajo, «Cobrado neto del trimestre». **«Disponible para ti»** pasa a M2, solo con saldo declarado y mostrando su antigüedad | [REC] [HUMANA] | ADR-006 |
| U-05 | Toda cifra fiscal lleva la palabra «estimado», su desglose, la fecha de cálculo y la lista de lo que todavía no incluye | [REC] | ADR-005, ADR-015 |
| U-06 | La IA propone y el usuario confirma siempre con un toque. Solo se resaltan los campos dudosos. Lo que no está confirmado no computa | [REC] | ADR-012 |
| U-07 | Presentaciones registradas **por modelo**. Los periodos se cierran automáticamente al vencer el plazo. Si los datos cambian después, se muestra un **aviso de diferencias** y lo declarado no se reescribe nunca | [REC] [HUMANA] | ADR-003 |
| U-08 | Sin *push*, sin modo oscuro y sin modo sin conexión persistente en el MVP. Avisos en la bandeja de Inicio (3 como máximo) y email solo para los plazos fiscales | [REC] | ADR-013, ADR-015 |
| U-09 | Los recordatorios de cobro los envía el propio usuario desde su correo (`mailto:` o copiar texto) | [REC] | ADR-015 |
| U-10 | Objetivo voluntario de **WCAG 2.2 AA**. No se afirma cumplimiento legal de accesibilidad | [REC] | ADR-015 |

---

## 2. Referentes analizados (sin copiar diseños)

| Referente | Qué aprendemos | Qué evitamos | Evidencia |
|---|---|---|---|
| FreeAgent | *Tax Timeline* con fechas e importes; separa lo esperado de lo recibido | Exceso de paneles; jerga de *cashflow* frente a beneficio | VERIFICADO: https://support.freeagent.com/hc/en-gb/articles/115001218610 |
| Monzo Tax Pots | Apartar impuestos fuera del saldo disponible | Porcentajes cerrados que no se ajustan al caso del usuario | VERIFICADO: https://monzo.com/business-banking/features/tax-pots |
| Qonto | Captura de tickets y recordatorios **agrupados** cada semana | Varios canales y días de aviso distintos | VERIFICADO: https://support-es.qonto.com/hc/en-us/articles/23950934885393 |
| Holded | Escáner con revisión humana («el control final es tuyo») | Reseñas: «excesivo para pequeños autónomos», lenguaje contable | VERIFICADO: https://www.holded.com/es/escaner · https://www.capterra.es/software/153384/holded |
| Quipu | Tres vías de entrada (email, app, web) y detección de duplicados | Latencia de la validación humana (hasta 24 h) | VERIFICADO (fuente del vendedor): https://getquipu.com/es/digitalizacion-facturas |
| Declarando | «Saber en tiempo real lo que vas a pagar» | — (fuente comercial) | VERIFICADO: https://declarando.es/programa-contabilidad-autonomos |
| QuickBooks Solopreneur | Estimación trimestral | La estimación sale 0 € sin explicar qué quedó fuera | VERIFICADO: https://quickbooks.intuit.com/community/taxes-8/estimation-for-quarterly-tax-payment-16466 |
| Contasimple | Precio bajo | Interfaz anticuada | VERIFICADO (secundaria): https://www.guiadesoftware.com/software/contasimple |
| Lunch Money | Verificar un movimiento con un solo *check* | — | VERIFICADO (reseñas): https://www.retirebeforedad.com/lunch-money-review/ |

La hipótesis de posicionamiento derivada del benchmark se resume en `02-vision-producto.md`. Lecciones del máster aplicadas (VERIFICADO, rutas en `D:\DessarolloIA\md_docs\`):

- `071-usabilidad/01`: consistencia, POUR, foco visible.
- `071-usabilidad/02`: etiqueta visible, validación al salir del campo (*blur*), revelación progresiva, campos ≥16 px, prevención del doble envío.
- `071-usabilidad/03`: microcopy y estados vacíos con acción.
- `071-usabilidad/04`: menos de 100 ms se percibe como instantáneo; de 300 ms a 1 s hace falta un indicador; a partir de 3 s hay riesgo de abandono; nada de interfaz optimista en operaciones críticas.
- `045-diseno-visual-asistido-por-ia/01`: mapa de pantallas, *wireframes* de baja fidelidad, tokens, rejilla de 8 y contraste de 4,5:1.
- `046-mvp-con-ia/01`: MVP funcional y mínimo.

---

## 3. Alternativas de navegación e interfaz

### 3.1 Alternativas

- **A — «Inicio + acciones» (centrada en tareas).**
  - Móvil: barra inferior con cinco destinos y un «+» central.
  - Inicio funciona como bandeja de tareas.
  - Desktop: la misma arquitectura de información en una barra lateral, con [+ Nuevo] arriba.
- **B — Módulos clásicos.** Barra lateral con Panel, Ventas, Compras, Tesorería, Impuestos, Informes y Ajustes; menú hamburguesa en móvil. Cada módulo sigue el patrón lista → «Nuevo».
- **C — Asistente conversacional («cuéntale a Contelva qué hiciste»).** Descartada como navegación principal: la ambigüedad provoca errores fiscales, es difícil de auditar y de hacer accesible, y añade coste de IA recurrente. Queda como atajo futuro, y siempre terminaría en el mismo formulario de revisión.

### 3.2 Criterios y puntuación (SUPUESTO; se valida en el plan de §11)

| Criterio (peso) | A | B |
|---|---|---|
| Simplicidad para personas sin formación contable (30 %) | 5 | 2 |
| Eficiencia en las tareas frecuentes en móvil (20 %) | 5 | 3 |
| Escalabilidad a más módulos (15 %) | 3 | 5 |
| Coherencia entre móvil y desktop (10 %) | 4 | 3 |
| Accesibilidad (10 %) | 4 | 4 |
| Coste de implementación en Angular (15 %) | 4 | 5 |
| **Total ponderado** | **4,40** | **3,40** |

### 3.3 Tareas representativas

Método (SUPUESTO): se cuentan toques o clics desde Inicio en el caso favorable. El tiempo se estima con un modelo tipo KLM: unos 0,3 s por toque, 1,2 s por decisión y 0,4 s por carácter tecleado en móvil. Los errores probables se deducen por heurística. Todo se valida con usuarios (§11).

| # | Tarea | A: toques · tiempo | B: toques · tiempo | Error probable → mitigación |
|---|---|---|---|---|
| T1 | Gasto con foto (factura completa, OCR seguro) | 5 · ~10 s de interacción | 8 · ~20 s | Confirmar sin leer → solo se resalta lo dudoso; aviso de duplicado probable |
| T2 | Gasto sin ticket a un proveedor habitual | 5 + importe · ~12 s | 7 + importe · ~20 s | Categoría heredada errónea → se ve y se puede editar |
| T3 | Registrar una factura emitida (PDF con QR) | 5 · ~15 s | 7 · ~25 s | Base tecleada mal → el QR fija el total y la validación de coherencia avisa |
| T4 | Marcar una factura como cobrada | 3 · ~5 s | 5 · ~10 s | Fecha equivocada → «¿Qué día recibiste el dinero?», hoy por defecto |
| T5 | Ver el IVA estimado y por qué sale esa cifra | 2 · ~8 s | 3 · ~12 s | Tomar la estimación por definitiva → etiqueta «estimado» |
| T6 | Reclamar la factura vencida más antigua | 3 + envío · ~10 s | 5 + envío · ~15 s | Reclamar la factura equivocada → la lista está ordenada por antigüedad |
| T7 | Saber cuánto apartar para impuestos | 0 · ~3 s | 2 · ~8 s | Confundirlo con dinero gastable → nombre y desglose fijos |
| T8 | Exportar los libros del trimestre (desktop) | 4 · ~15 s | 4 · ~15 s | Trimestre equivocado → se preselecciona el actual o el anterior |
| T9 | Registrar la presentación del 303 con el importe estimado | 3 · ~8 s | 5 · ~15 s | Registrar el modelo equivocado → un *check* por modelo con su nombre |

Notas:
- T1 sube de 4 a 5 toques respecto a R1: la cámara nativa añade el paso «Usar foto» (SUPUESTO, se mide en dispositivo).
- El tiempo de procesamiento del OCR no cuenta en la meta de interacción (≤10 s de mediana, ver `13-mvp-backlog.md`).

### 3.4 Recomendación

**A adaptativa** (ADR-015) **[HUMANA]**:

| Ancho | Navegación |
|---|---|
| < 600 px | Barra inferior |
| 600–1239 px | *Navigation rail* |
| ≥ 1240 px | Barra lateral expandida |

- La debilidad de A es la escalabilidad. Se compensa con «Más» (Contactos, Exportar, Ajustes, Actividad) y con secciones secundarias en la barra lateral de desktop.
- B queda descartada porque reproduce el patrón que las reseñas critican en Holded y casi duplica los pasos de las tareas más frecuentes (T1, T4, T9).

---

## 4. Respuestas a las preguntas de UX del prompt maestro [PM]

**1. ¿Qué debe aparecer en el dashboard?** Por orden de jerarquía:
1. **Impuestos a apartar (estimado)** con desglose en una línea: IVA + IRPF + colchón Renta + retenciones. Debajo, **Cobrado neto del trimestre**. En M2, si hay saldo declarado, **Disponible para ti (estimado)** con la antigüedad del saldo.
2. Próximo plazo fiscal por modelo, con su estimación.
3. **Te deben**: total, número de facturas vencidas y la más antigua.
4. Bandeja «Pendiente de ti», con 3 tareas visibles como máximo.
5. Resumen del trimestre: facturado, cobrado y gastos, en barras horizontales.
6. Actividad reciente, solo en desktop.

No entran en el MVP los gráficos de evolución, los rankings ni los indicadores contables.

**2. ¿Cómo registrar un gasto con los mínimos pasos?** «+» → «Gasto sin ticket» → **importe** (`inputmode="decimal"`) → **proveedor** (chips de recientes o autocompletado) → Guardar.
- Son **5 toques más el importe**, con **2 campos visibles**.
- Valores por defecto: fecha de hoy; tipo de IVA y categoría del último gasto con ese proveedor; último medio de pago usado; deducibilidad según la categoría. Todo es editable en «Más detalles», que está plegado.

**3. ¿Cómo fotografiar un ticket y confirmarlo?** Flujo F-02 (§6.2):
- Cámara nativa → subida del original → «Leyendo el documento…» → revisión.
- En la revisión se resaltan los campos de baja confianza (icono, texto y borde) y se desglosa el IVA por tipos → Confirmar.
- Son 5 toques si todo es fiable, más 1 o 2 por cada campo dudoso.
- Si la lectura tarda más de 3 s, el usuario puede seguir usando la app y el gasto queda en «Por revisar».

**4. ¿Cómo mostrar claramente el dinero pendiente de cobro?** Con la tarjeta «Te deben» en Inicio y la lista «Te deben» ordenada por antigüedad.
- Cada factura muestra su estado en texto («Vencida hace 45 días») además del color.
- El importe que se muestra es **lo que recibirás**: total menos retención menos cobros parciales.
- Un enlace explica que la retención no se pierde: es un pago a cuenta del IRPF.

**5. ¿Cómo explicar el IVA estimado?** «IVA de tus facturas de este trimestre (aunque no las hayas cobrado) − IVA de tus gastos deducibles − compensación de trimestres anteriores = **IVA estimado a pagar**».
- Cada sumando enlaza a sus documentos.
- La pantalla incluye «No incluye todavía» y «¿Por qué es una estimación?».
- El término oficial (modelo 303) aparece como subtítulo.
- Con criterio de devengo, el IVA se declara aunque la factura no se haya cobrado (Fiscal, R2 O-fiscal-16).

**6. ¿Cómo distinguir dinero facturado de dinero disponible?** Con nombres fijos en toda la app, recogidos en el glosario de este documento:
- **Facturado**: facturas emitidas que el usuario ha registrado.
- **Cobrado**: dinero recibido.
- **Impuestos a apartar**: la parte que no es del usuario.
- **Cobrado neto del trimestre**: cobros menos pagos registrados del trimestre, sin restar impuestos. Se muestra junto a «Impuestos a apartar» para que el usuario los compare.
- **Disponible para ti** (M2): saldo declarado − impuestos a apartar − compromisos. Siempre con «estimado» y la fecha del saldo.

Nunca se llama «disponible» a una cifra que no descuenta lo gastado (ADR-006).

**7. ¿Qué debe verse en móvil?** Ver §9.

**8. ¿Qué requiere desktop?** Ver §9.

**9. ¿Cómo evitar formularios extensos?**
- Valores por defecto tomados del perfil y del **último uso** de cada contacto.
- Datos traídos del QR o del OCR, para no pedir dos veces lo que ya se conoce (WCAG 3.3.7).
- Validación del formato y del dígito de control del NIF en el cliente. No se promete autocompletar la razón social a partir del NIF: no hay una fuente pública verificada para ello (PENDIENTE).
- «Más detalles» plegado; se marcan los campos opcionales, no los obligatorios; validación al salir del campo.
- Borradores guardados en el servidor.
- *Onboarding* con 2 pasos obligatorios. Lo demás se pregunta en contexto, por ejemplo el % del colchón para la Renta la primera vez que se muestra la reserva.

**10. ¿Cómo ayudar sin saturar de alertas?** Con un presupuesto de avisos por prioridad, agrupación y canal mínimo (§10).

**Pregunta extra. ¿Cómo registrar lo que se ha presentado y avisar si los datos cambian después?** Flujos F-06 y F-07 (§6.6–6.7):
- Un *check* por modelo con el importe declarado.
- Al vencer el plazo, el periodo se cierra solo.
- Si cambia algo en un periodo cerrado, se muestra un aviso de diferencias con el importe y el procedimiento adecuado a cada modelo.

> Observación: el encargo de UX juntaba en una sola pregunta «móvil» y «desktop»; aquí se separan en las preguntas 7 y 8. La pregunta extra se añade para cubrir el flujo que exige `r5-resolucion-coordinador.md` (D-03 bis). Ver §13.

---

## 5. Mapa de pantallas del MVP (M1)

```
Acceso
├─ Iniciar sesión (passkey primero · TOTP · recuperar) — MFA obligatoria en producción (ADR-014)
└─ Demo → cuenta de solo lectura con datos sintéticos, restaurada cada noche; sin tenant efímero (E-03)

Onboarding (2 pasos + 1 informativo)
├─ 1 Tus datos: NIF, nombre, domicilio fiscal → bloqueo de territorios no soportados
├─ 2 Tu actividad: IVA e IRPF → bloqueo de perfiles no soportados ("aún no" / "no", ADR-004)
└─ 3 (informativo) ¿Con qué programa facturas? → guía para importar PDF

Inicio — Impuestos a apartar · plazos · Te deben · Pendiente de ti · Este trimestre
│
├─ Ingresos
│   ├─ Facturas registradas (registrada · pendiente · vencida · cobrada · rectificada · anulada)
│   ├─ Registrar factura emitida (PDF/QR/OCR o a mano) → Revisión → Registrar        [F-03]
│   ├─ Detalle: documento original, cobros, revisiones, "Corregir datos copiados",
│   │           "Registrar rectificativa", "Registrar anulación"
│   └─ Te deben → Marcar cobrada [F-04] · Reclamar (mailto)
│
├─ (+) Hacer foto · Subir gasto · Gasto sin ticket · Registrar factura emitida · Registrar cobro
│
├─ Gastos
│   ├─ Por revisar · Confirmados · No deducibles
│   ├─ Captura → Procesando → Revisión → Confirmar                                 [F-01, F-02]
│   └─ Detalle: imagen, desglose por tipos, revisiones, "Anular gasto"
│
├─ Impuestos
│   ├─ IVA del trimestre (303 estimado)                                            [F-05]
│   ├─ IRPF: pago fraccionado (130 estimado) o colchón para la Renta
│   ├─ Registrar presentación (por modelo)                                         [F-06]
│   └─ Avisos de diferencias en periodos cerrados                                  [F-07]
│
└─ Más
    ├─ Contactos (clientes y proveedores; alta por NIF)
    ├─ Exportar (libros CSV/Excel + ZIP de justificantes)
    ├─ Ajustes (perfil fiscal, colchón Renta, notificaciones, seguridad/MFA, exportación y baja)
    └─ Actividad (auditoría legible: quién cambió qué y por qué)

M2: "Disponible para ti" (saldo declarado) · Fase 2: emitir facturas y series · Proformas: reevaluar tras M2 (ADR-002)
```

---

## 6. Flujos principales

### 6.1 F-01 · Gasto sin ticket
```mermaid
flowchart LR
  A[+] --> B[Gasto sin ticket]
  B --> C[Importe]
  C --> D[Proveedor: recientes o búsqueda]
  D --> E{¿Más detalles?}
  E -- No --> F[Guardar]
  E -- Sí --> G[Fecha · IVA por tipos · categoría · pago] --> F
  F --> H[Toast: Gasto guardado · Ver]
```
- Sin justificante, el IVA deducible por defecto es 0 %. El aviso dice: «Sin factura no puedes deducir el IVA; sí cuenta como gasto si está justificado». Pendiente de criterio del asesor sobre el IRPF (`04-investigacion-normativa.md`).

### 6.2 F-02 · Foto del ticket → OCR → revisión → confirmar
```mermaid
flowchart TD
  A[+ Hacer foto] --> B[Cámara nativa del sistema]
  B --> C[Subida del ORIGINAL vía API, multipart, Idempotency-Key]
  C -->|SHA-256 ya existe| D[Ya subiste este archivo el 21/10 · Ver gasto]
  C --> E[Leyendo el documento… skeleton]
  E -->|≤ 3 s| F[Revisión]
  E -->|> 3 s| G[Puedes seguir; lo tendrás en Por revisar]
  G --> F
  F --> H{¿Campos dudosos?}
  H -- Sí --> I[Foco en el primero · zoom a la región o imagen completa]
  I --> J
  H -- No --> J{¿Duplicado probable? NIF+número+total o NIF+fecha+total}
  J -- Sí --> K[Parece que ya registraste este gasto el 03/05 · Es otro / Ver]
  J -- No --> L[Confirmar gasto]
  K --> L
  L --> M[Computa en IVA e IRPF estimados]
```
- Reglas:
  - Lo que no está confirmado no computa.
  - Si el ticket no lleva el NIF del titular, el IVA deducible es 0 % y se muestra una línea informativa que no añade toques (ADR-012).
  - En la pantalla de captura siempre figura «Guarda el ticket en papel: la foto es una copia» (Orden EHA/962/2007; ver `04-investigacion-normativa.md`).
- Sin conexión:
  - Banner fijo y aviso «No cierres la app hasta que se suba».
  - Reintento dentro de la sesión con la misma `Idempotency-Key`.
  - No hay cola persistente (ADR-013).
- Contrato con IA y OCR (`11-ia-ocr-automatizacion.md`): `ExtractedField{value, confidence?, source, boundingBox?{page,x,y,w,h ∈ 0..1}}` sobre la imagen normalizada que se sirve. Si falta la caja, se muestra la imagen completa con zoom. Si un campo contradice el QR o la aritmética, nunca se muestra como «alta confianza».

### 6.3 F-03 · Registrar factura emitida en otro sistema
```mermaid
flowchart TD
  A[+ Registrar factura emitida] --> B{Origen}
  B -- Subir PDF --> C[Lectura de QR VERI*FACTU + OCR]
  B -- A mano --> D[Declarar programa de origen]
  C --> E[Revisión: número libre de origen · fecha · fecha de devengo · cliente · IVA por tipos · retención]
  D --> E
  E --> F{¿Duplicado? NIF emisor + número normalizado + ejercicio}
  F -- Sí --> G[Bloqueo: Ya registraste la A-2026-013 · Ver · Es otra factura]
  F -- No --> H[Registrar factura]
  G -->|Es otra factura, con motivo| H
  H --> I[Aparece en Te deben con su vencimiento]
```
- Condiciones de ADR-001 (D-01 bis):
  - Hay que **adjuntar el documento externo o declarar el programa de origen**.
  - El número lo escribe el usuario **libremente**: Contelva nunca lo sugiere ni lo autoincrementa.
  - Contelva **no genera ningún PDF de factura**.
  - Ingresos muestra siempre «Contelva no emite facturas en esta versión».
- QR y retención: según fuentes secundarias, el total del QR VERI*FACTU no descuenta la retención (PLAUSIBLE, `r5-auditoria-fiscal-legal.md` A-20). La UI lo muestra como «Total factura 1.210,00 €» y a continuación «Retención −150,00 € · Recibirás 1.060,00 €». La validación de coherencia compara el total con base + cuota, **no** con el líquido.
- Corrección (ADR-003):
  - Periodo abierto: «Corregir datos copiados» crea una **revisión nueva** con motivo obligatorio. La anterior se conserva y aparece en Actividad.
  - Periodo cerrado: solo «Registrar rectificativa» (por diferencias o por sustitución) o «Registrar anulación».

### 6.4 F-04 · Registrar cobro
1. Desde la tarjeta o la lista «Te deben» → «Marcar cobrada».
2. Hoja inferior: «¿Qué día recibiste el dinero?» (hoy por defecto) e importe (el pendiente por defecto; admite cobros parciales).
3. Confirmar. El botón pasa a `aria-disabled` con el texto «Guardando…» y se usa una `Idempotency-Key` por intención del usuario.

- Si un cobro estaba mal, se usa «Anular cobro» con motivo. No hay «Deshacer» en operaciones con efecto fiscal o financiero (ADR-010).
- Un 412 (otro dispositivo cambió el documento) muestra «Esto cambió en otro dispositivo» y la versión actual.

### 6.5 F-05 · IVA del trimestre
1. Inicio → tarjeta del plazo (o Impuestos → IVA).
2. Desglose: facturas (+), gastos deducibles (−), compensación anterior (−) = IVA estimado a pagar.
3. «No incluye todavía»: documentos por revisar y documentos con incoherencias.
4. Acciones: «Exportar para tu gestoría» y «Registrar presentación».

- Resultado negativo: en el 1T–3T se muestra «A compensar en el próximo trimestre». En el 4T se muestra «A compensar o a devolver»; el usuario elige al registrar la presentación y solo la compensación se arrastra (ADR-005 bis).
- Inversión del sujeto pasivo recibida: «Se suma y se resta a la vez; el efecto es neutro solo si el gasto es 100 % deducible» (`r5-auditoria-fiscal-legal.md` A-22).

### 6.6 F-06 · Registrar presentación (por modelo)
```mermaid
flowchart TD
  A[Impuestos o tarea de bandeja: ¿Presentaste el 303 del 3T?] --> B{¿Con el importe estimado?}
  B -- Sí, 1.460,00 € --> D[Fecha de presentación · fecha de cargo]
  B -- No, otro importe --> C[Casillas clave del modelo, tecleadas] --> D
  B -- Aún no --> X[Sigue como tarea; aviso de plazo; al vencer, sigue sumando como 'Fuera de plazo – pendiente de registrar']
  D --> E[Guardar presentación: TaxFiling inmutable]
  E --> F[El importe pasa a 'Pendiente de pago' hasta la fecha de cargo y deja de sumar en Impuestos a apartar]
```
- Hay un *check* independiente por modelo (303, 130 y, si aplica, 115) dentro de la tarea del trimestre. No existe un botón único «Ya lo he presentado» (D-03 bis).
- Cierre automático:
  - Al vencer el plazo, el periodo de ese modelo queda bloqueado.
  - Si el usuario no ha registrado la presentación, la bandeja pregunta «¿Presentaste el 303 del 3T?» con las opciones [Sí, registrar] y [Aún no].
  - Con «Aún no», el periodo vencido sin `TaxFiling` **sigue sumando** en «Impuestos a apartar» con la etiqueta «Fuera de plazo – pendiente de registrar» hasta que se registre la presentación o el usuario indique que no aplica (R-06).
- Una corrección de lo declarado se registra como otra presentación vinculada a la original, con la vía propia de cada modelo (R-09): autoliquidación rectificativa en el 303; complementaria o solicitud de rectificación en el 130; en el 115 la UI no nombra la vía hasta que la confirme el asesor. Desbloquear un periodo no existe en el MVP.

### 6.7 F-07 · Aviso de diferencias
- Se activa cuando se registra o corrige un documento con fecha de devengo en un periodo cerrado. El documento queda como **ajuste posterior** y nunca altera lo declarado.
- Aviso en Inicio (prioridad P1, agrupado por periodo) y en la ficha del periodo:

```
⚠ Tus datos del 2T han cambiado desde que lo presentaste
  303 · diferencia estimada: +200,00 € (2 documentos)
  Puede que necesites una autoliquidación rectificativa. [Ver documentos] [Exportar para tu gestoría]
```
- El texto cambia según el modelo (`r5-auditoria-fiscal-legal.md` A-14):
  - **303**: «autoliquidación rectificativa», vía general desde 2024.
  - **130**: si sale a pagar más, «declaración complementaria»; si sale menos, «solicitud de rectificación».
  - La URL oficial queda PENDIENTE en `17-referencias-verificadas.md`.
- Contelva nunca dice qué presentar: «puede que necesites…» y «consulta a tu gestoría».

---

## 7. Wireframes (baja fidelidad)

Las cifras son ilustrativas. Los cálculos los hace el backend (`Taxation`); el frontend solo muestra `{amount, components[], excluded[], calculatedAt, mode}`.

### 7.1 Inicio — móvil (M1)
```
┌──────────────────────────────────┐
│ Contelva            4T 2026  (◉) │
├──────────────────────────────────┤
│ Impuestos a apartar  (estimado)  │
│ 2.340,00 €                   [ⓘ] │
│ IVA 1.460 · IRPF 880             │
│ Cobrado neto del trimestre       │
│ 5.580,00 €  · Calculado hace 5 s │
├──────────────────────────────────┤
│ 303 · 4T · hasta el 30 de enero  │
│ IVA estimado a pagar 1.460,00 € >│
├──────────────────────────────────┤
│ Te deben 4.235,00 €              │
│ 2 vencidas · la más antigua 45 d>│
├──────────────────────────────────┤
│ Pendiente de ti (3)              │
│ ▢ 2 tickets por revisar        > │
│ ▢ ¿Presentaste el 130 del 3T?  > │
│ ▢ Factura A-0012 vencida       > │
├──────────────────────────────────┤
│ Este trimestre                   │
│ Facturado ███████████ 9.800,00 € │
│ Cobrado   ████████    6.540,00 € │
│ Gastos    ███         2.900,00 € │
├──────────────────────────────────┤
│[Inicio][Ingresos][ + ][Gastos][Impuestos]
└──────────────────────────────────┘
```
- Plazos del 303 y el 130: del 1 al 20 de abril, julio y octubre, y del 1 al 30 de enero (VERIFICADO por Fiscal: https://sede.agenciatributaria.gob.es/Sede/todas-gestiones/impuestos-tasas/iva/modelo-303-iva-autoliquidacion_/instrucciones-2026.html). Salen siempre del calendario versionado de `Taxation`.

### 7.2 Inicio — desktop (≥1240 px)
```
┌────────────┬────────────────────────────────────────────────────────────┐
│ Contelva   │ Inicio                                   4T 2026 ▾   (◉)   │
│ [+ Nuevo ▾]├───────────────────┬───────────────────┬────────────────────┤
│            │ Impuestos a       │ 303 · 4T          │ Te deben           │
│ ⌂ Inicio   │ apartar (estim.)  │ IVA estimado      │ 4.235,00 €         │
│ ↗ Ingresos │ 2.340,00 €        │ 1.460,00 €        │ 2 vencidas         │
│ ↘ Gastos   │ IVA 1.460,00      │ hasta 30 ene      │ [Ver lista]        │
│ % Impuestos│ IRPF  880,00      │ [Ver desglose]    │                    │
│ ────────── │ Cobrado neto 4T   │                   │                    │
│ Contactos  │ 5.580,00          │                   │                    │
│ Exportar   ├───────────────────┴───────────────────┼────────────────────┤
│ Ajustes    │ Pendiente de ti                       │ Este trimestre     │
│ Actividad  │ ▢ 2 tickets por revisar   [Revisar]   │ Facturado 9.800,00 │
│            │ ▢ ¿Presentaste el 130 3T? [Sí][Aún no]│ Cobrado   6.540,00 │
│            │ ▢ A-0012 vencida 45 d     [Reclamar]  │ Gastos    2.900,00 │
│            ├───────────────────────────────────────┴────────────────────┤
│            │ Actividad reciente (tabla: fecha · concepto · importe)     │
└────────────┴────────────────────────────────────────────────────────────┘
```

### 7.3 Captura de ticket — móvil
```
┌──────────────────────────────────┐
│ ✕  Nuevo gasto                   │
│                                  │
│  [ 📷  Hacer foto            ]   │
│  [ ⬆  Subir archivo (PDF/img) ]  │
│                                  │
│  Guarda el ticket en papel:      │
│  la foto es una copia.           │
└──────────────────────────────────┘
```
- Son dos controles distintos. «Hacer foto» usa `accept="image/jpeg,image/png,application/pdf" capture="environment"`. «Subir archivo» usa el mismo `accept="image/jpeg,image/png,application/pdf"`, admite `multiple` y no lleva `capture`. HEIC queda excluido en M1; que iOS lo convierta está PENDIENTE de probar en dispositivo (R-01).
- MDN marca `capture` como de disponibilidad limitada: VERIFICADO, https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Attributes/capture.

### 7.4 Revisión OCR — móvil (en desktop, imagen a la izquierda y campos a la derecha)
```
┌──────────────────────────────────┐
│ ←  Revisa el gasto     [🖼 Ver]  │
│ Revisa 2 datos marcados ⚠        │
├──────────────────────────────────┤
│ Proveedor  [Papelería Sol S.L.] ✓│
│ ⚠ NIF proveedor  [B1234567?]     │
│   Leído: "B1234567?" · Ver zona  │
│ Fecha      [21/10/2026]        ✓ │
│ Total      [48,40 €]           ✓ │
│ IVA por tipos                    │
│  21 % base 30,00 cuota 6,30    ✓ │
│ ⚠ 10 % base 11,00 cuota 1,10     │
│  Suma 48,40 = total ✓            │
│ ⓘ Ticket sin tus datos: cuenta   │
│   como gasto; su IVA no se       │
│   deduce. [Cómo pedir factura]   │
│ Categoría (sugerida) [Material ▾]│
│  Porque la última vez elegiste…  │
│ ▸ Más detalles (pago, notas)     │
├──────────────────────────────────┤
│ [      Confirmar gasto      ]    │
│ Guardar para después             │
└──────────────────────────────────┘
```

### 7.5 Registrar factura emitida — móvil
```
┌──────────────────────────────────┐
│ ←  Factura emitida (copia)       │
│ Contelva no emite facturas.      │
│ [⬆ Subir PDF]  ·  Introducir a mano
├──────────────────────────────────┤
│ ✓ Leído del código QR            │
│ Número de origen [A-2026-013]    │
│ Fecha [21/10/2026] · Devengo [=] │
│ Cliente [Acme SL ▾] (por NIF)    │
│ IVA por tipos                    │
│  21 % base 1.000,00 cuota 210,00 │
│ Total factura        1.210,00 €  │
│ Retención 15 %      −150,00 € [ⓘ]│
│ Recibirás            1.060,00 €  │
│ Vence [20/11/2026]               │
├──────────────────────────────────┤
│ [    Registrar factura    ]      │
└──────────────────────────────────┘
```
- La ayuda [ⓘ] de la retención dice: «No la pierdes: es un pago a cuenta de tu IRPF que se descuenta en el 130 y en la Renta».

### 7.6 Te deben — móvil
```
┌──────────────────────────────────┐
│ ←  Te deben                      │
│ 4.235,00 € · 5 facturas          │
│ [Todas] [Vencidas (2)] [Por vencer]
├──────────────────────────────────┤
│ ● Vencida hace 45 días           │
│ Acme SL · A-0012      1.060,00 € │
│ [Reclamar] [Marcar cobrada]      │
├──────────────────────────────────┤
│ ● Vencida hace 12 días           │
│ J. Pérez · A-0015       605,00 € │
├──────────────────────────────────┤
│ ○ Vence en 5 días                │
│ Beta SL · A-0017      2.570,00 € │
└──────────────────────────────────┘
```

### 7.7 IVA del trimestre — móvil
```
┌──────────────────────────────────┐
│ ←  IVA 4T 2026         Estimado  │
│ IVA estimado a pagar  (mod. 303) │
│ 1.460,00 €   hasta el 30 de enero│
├──────────────────────────────────┤
│ IVA de tus facturas de este      │
│ trimestre (aunque no las hayas   │
│ cobrado)         + 2.100,00 € (10)>
│ IVA de tus gastos deducibles     │
│                  −   640,00 € (23)>
│ Compensación anterior −   0,00 € │
│ = 1.460,00 € IVA estimado a pagar│
├──────────────────────────────────┤
│ ⚠ No incluye todavía             │
│ · 2 tickets por revisar [Revisar]│
├──────────────────────────────────┤
│ ¿Por qué es una estimación?  [▸] │
│ Calculado el 23/10/2026 10:14    │
│ Reglas fiscales v2026.3          │
│ [Exportar para tu gestoría]      │
│ [Registrar presentación]         │
└──────────────────────────────────┘
```
- Se muestra la versión de las reglas aplicada como prueba de diligencia (`r5-auditoria-fiscal-legal.md` §3).
- Si una regla está marcada `pendingRegulatoryReview`, aparece el banner «Estimación pendiente de actualización normativa».

### 7.8 Registrar presentación — hoja inferior en móvil
```
┌──────────────────────────────────┐
│ Registrar presentación · 3T 2026 │
│ ☑ 303 IVA   ☐ 130 IRPF           │
├──────────────────────────────────┤
│ 303 · ¿Presentaste 1.460,00 €?   │
│ (◉) Sí, ese importe              │
│ ( ) Otro importe → casillas      │
│ Fecha de presentación [20/10/26] │
│ Fecha de cargo        [20/10/26] │
│ Una vez guardado no se edita;    │
│ las correcciones se registran    │
│ como rectificativa.              │
├──────────────────────────────────┤
│ [ Guardar presentación ]         │
└──────────────────────────────────┘
```

---

### Sistema de diseño consolidado

La interfaz propuesta usa Angular Material M3 y CDK tras una fachada `shared/ui`, con tokens de UX como fuente única y componentes propios para importes, confianza OCR, documentos y tareas. El modo oscuro queda fuera del MVP. La meta de accesibilidad propuesta es WCAG 2.2 AA; se plantean pruebas automáticas y revisión manual de los recorridos principales. Paleta, tipografía y glosario siguen sujetos a las aprobaciones y verificaciones de licencias indicadas en este documento.

## 8. Estados transversales de la interfaz

Las especificaciones completas están en este documento. En resumen:
- *Skeleton* al cargar; indicador a partir de 300 ms; salida a los 3 s.
- Estados vacíos que proponen una acción.
- Errores que dicen qué ha pasado, qué hacer y que no se han perdido datos.
- Éxitos que confirman lo hecho.
- Banner de «sin conexión».
- 412 → «Esto cambió en otro dispositivo».
- Cifras marcadas «en revisión» cuando la reconciliación nocturna detecta un dato huérfano (`r5-auditoria-tecnica.md`).
- Interfaz optimista solo en acciones no fiscales.

---

## 9. Móvil frente a desktop

| Operación | Móvil | Desktop | Motivo |
|---|---|---|---|
| Consultar Inicio, impuestos a apartar y plazos | ●● prioritaria | ● | Consulta rápida |
| Foto de ticket y revisión OCR | ●● prioritaria | ● (subida de PDF y arrastre con botón alternativo) | Captura en el momento |
| Gasto sin ticket | ●● | ● | — |
| Registrar factura emitida desde PDF | ● | ●● (varios PDF a la vez) | El PDF suele estar en el ordenador |
| Marcar cobrada y reclamar | ●● | ● | — |
| Registrar presentación | ● | ● | Formulario corto |
| Revisión trimestral detallada y libros | ○ (lectura) | ●● recomendada | Tablas anchas |
| Exportaciones | ○ | ●● recomendada | Descarga de archivos |
| Configuración fiscal completa y seguridad | ● | ●● recomendada | Formularios largos y reautenticación |
| Actividad o auditoría | ○ | ●● | Tablas |

●● optimizada · ● completa · ○ disponible con aviso suave («Se ve mejor en un ordenador»).

No se bloquea ninguna función en móvil: el *reflow* a 320 px es requisito WCAG 1.4.10.

---

## 10. Estrategia de alertas

| Prioridad | Ejemplos | Canal en M1 | Límite |
|---|---|---|---|
| P1 fiscal | Plazo del 303/130 a 7 y a 2 días; «¿Presentaste…?» tras el vencimiento; aviso de diferencias | Email e Inicio | ≈8–12 al año; agrupados por periodo |
| P2 dinero | Facturas vencidas (agrupadas en un solo aviso) | Inicio; resumen semanal opcional por email | Máximo 1 email a la semana |
| P3 mantenimiento | Tickets por revisar, datos incompletos | Solo la bandeja de Inicio | Sin email |
| P4 novedades | Consejos, novedades | **Desactivado por defecto**; requiere consentimiento y baja en cada envío (art. 21 LSSI, SUPUESTO según Legal) | Nunca *push* |

Reglas:
- La bandeja muestra 3 tareas como máximo, ordenadas por prioridad y antigüedad.
- Cada aviso lleva una acción directa y la opción «No avisar de esto», salvo los P1.
- Silencio nocturno para los emails.
- Los envíos tienen clave de idempotencia por trabajo para no duplicarse (ADR-008 bis).
- Sin *push* en el MVP (ADR-013).

---

## 11. Plan de pruebas con usuarios

| Aspecto | Propuesta [REC] |
|---|---|
| Objetivo | Validar la navegación A, T1–T9, la comprensión de «Impuestos a apartar», «Cobrado neto del trimestre» y «estimado», y la confianza en la revisión OCR |
| Participantes | 5 por ronda: perfiles P1 (profesional de servicios en solitario) y P2 (pluriactivo o primer año) de `02-vision-producto.md`. Se intentará incluir al menos una persona usuaria de lector de pantalla (PENDIENTE de reclutamiento) |
| Rondas | **R-A**: prototipo navegable de baja fidelidad (Figma u otra herramienta) antes de construir la capa `ui/`. **R-B**: build de M1 en el entorno demo, antes de cerrar M1. Se pueden compartir sesiones con las 6–8 entrevistas de Producto |
| Formato | Moderado, remoto, pensando en voz alta, 45 min, con datos sintéticos. Consentimiento informado y grabación sin datos reales (RGPD; ver `12-seguridad-y-pruebas.md`) |
| Tareas | T1–T9, más preguntas de comprensión: «¿Cuánto puedes gastarte hoy?» (respuesta esperada: «no lo sé; esto es lo que debo apartar») y «¿Qué significa estimado?» |
| Métricas | Éxito de la tarea (sí, con ayuda, no); toques y tiempo frente a §3.3; errores; SEQ por tarea (1–7); comprensión correcta de las cifras clave (objetivo ≥ 4 de 5); SUS al final de R-B (objetivo ≥ 70, SUPUESTO) |
| Criterio de cambio | Si una tarea falla en ≥ 2 de 5 participantes, se rediseña. Si más de 1 de 5 interpreta «Cobrado neto» como dinero gastable, se añade una aclaración explícita o se renombra |
| Accesibilidad | axe en cada PR. Pasada manual con NVDA y TalkBack sobre los 5 recorridos principales en cada release, con checklist versionado (este documento §6) |
| Coste | Incluido en la épica de UX y accesibilidad de `13-mvp-backlog.md` (≈35/45/65 h, SUPUESTO) |

---

## 12. Riesgos y decisiones para aprobación humana

| # | Decisión o riesgo | Recomendación | Marca |
|---|---|---|---|
| 1 | Nombres de las cifras principales («Impuestos a apartar», «Cobrado neto del trimestre» y, en M2, «Disponible para ti» o «Margen estimado») | Validar en R-A con 5 usuarios | [HUMANA] |
| 2 | Navegación A adaptativa | Aprobar | [HUMANA] ADR-015 |
| 3 | Registro de presentaciones por modelo y aviso de diferencias | Aprobar el flujo F-06/F-07 | [HUMANA] ADR-003 |
| 4 | Dónde se pide el % del colchón para la Renta (en contexto o en el onboarding) | En contexto | [HUMANA] |
| 5 | Riesgo: el usuario confirma el OCR sin leerlo | Resaltar solo lo dudoso, no mostrar como «alta confianza» lo que contradice el QR o la aritmética, y medir la tasa de correcciones | [REC] |
| 6 | Riesgo: tomar una estimación por un importe oficial | «Estimado» en todas las cifras, versión de reglas, textos prohibidos (este documento §7.3) | [REC] |

---

## 13. Observaciones para el coordinador

1. **Número de preguntas de UX.** El encargo que recibió el agente UX enumeraba 9 preguntas, no 10, porque juntaba «móvil» y «desktop» en la 7.ª. Se separan en las preguntas 7 y 8, y la de «registrar presentación y aviso de diferencias» se mantiene como pregunta extra para cubrir D-03 bis.
2. **Hueco en D-03 bis y D-06 bis.** «Impuestos a apartar» solo suma periodos **no bloqueados ni declarados**, y el periodo se bloquea al vencer el plazo. Si el usuario **no presentó** el modelo y responde «Aún no» en la bandeja, la deuda desaparecería de la cifra principal justo cuando es más urgente (plazo vencido, posibles recargos). Propuesta: un periodo bloqueado y sin presentación registrada sigue sumando, como «Fuera de plazo», hasta que se registre la presentación. Necesita la confirmación de Fiscal y un caso golden. *→ Resuelta por R-06: sigue sumando como «Fuera de plazo – pendiente de registrar» (caso FIS-TC-49 en `12`).*
3. **Definición de «Cobrado neto del trimestre».** `r5-auditoria-fiscal-legal.md` señala que en R3 esta cifra restaba las reservas y mezclaba un saldo con un flujo. En este documento se define como **cobros − pagos registrados del trimestre, sin restar impuestos**. Debe coincidir con la fórmula de `08-modelo-dominio-datos.md` y con los casos de `12-seguridad-y-pruebas.md`.
4. **CAPTCHA en la demo efímera** (D-14 bis). Si se usa un CAPTCHA, debe cumplir WCAG 3.3.8 (sin pruebas cognitivas). Se recomienda limitar por IP más una cuota, o usar un CAPTCHA sin interacción, en lugar de reconocimiento de imágenes. *→ Resuelta por R-07: CAPTCHA de terceros descartado; limitación por IP (`AddRateLimiter`) y cuotas por tenant efímero. → E-03: tenant efímero eliminado; queda la limitación por IP.*
5. **Inversión del sujeto pasivo de proveedores de fuera de la UE** (A-22). r5 no la resuelve en sus decisiones. La UI necesita saber si se bloquea o se admite en EUR para escribir el mensaje del alta y de la revisión. *→ Resuelta por R-10: bloqueada con explicación hasta M2.*
