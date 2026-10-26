# R3 — Defensa y revisión · Agente 3 (UX/GUI) · clave `ux-gui`

Fecha: 2026-10-23. Marcas: **VERIFICADO** (fuente o ejecución de hoy), **SUPUESTO**, **PENDIENTE**. **[REQ]** = requisito del brief; **[REC]** = recomendación de UX.
Base: `r1-ux-gui.md` y `r2-ux-gui.md`, más las secciones dirigidas a mí en los 7 informes `r2-*.md`.

---

## 1. Respuesta a las objeciones recibidas

| ID | Autor | Veredicto | Justificación con evidencia | Cambio aplicado |
|---|---|---|---|---|
| O-arquitectura-dotnet-24 | Arquitectura | ACEPTADA | Ya la acepté en R2 (§3.1). Con la opción (c) el MVP no expide facturas (`r1-legal-seguridad.md` §2.1; FAQ de ámbitos de la AEAT, H12). | «Emitir» y «series» salen del MVP. Entra «Registrar factura emitida» (§2.5.E). |
| O-arquitectura-dotnet-25 | Arquitectura | ACEPTADA | Deshacer un hecho con efecto fiscal con un borrado contradice la trazabilidad del art. 29.2.j LGT (`r1-legal-seguridad.md` H1). | «Deshacer» solo en acciones no fiscales (filtros, ocultar una tarea) y dentro de borradores. En cobros y gastos confirmados: «Anular cobro» / «Anular gasto», con motivo y auditoría. |
| O-fiscal-16 | Fiscal | ACEPTADA | Con criterio de devengo, el IVA se declara en el trimestre del devengo aunque la factura no se haya cobrado (página de criterio de caja de la AEAT, citada por Fiscal en R1, F-IVA-03). Mi texto «IVA que cobraste» inducía a error. | Nuevo texto: «IVA de tus facturas de este trimestre (aunque no las hayas cobrado)». |
| O-fiscal-17 | Fiscal | ACEPTADA | El 130 se calcula con un 20 % fijado por norma (RIRPF art. 110, VERIFICADO por Fiscal). El porcentaje elegido por el usuario solo tiene sentido si no está obligado al 130 (art. 109). | La tarea «Falta tu % de IRPF» solo aparece si no está obligado al 130 y pasa a llamarse «% a apartar para la Renta». |
| O-fiscal-18 | Fiscal | ACEPTADA | Si no se explica la retención, el usuario percibe un descuadre entre lo facturado y lo cobrado. | Detalle de la factura: «Retención 150,00 €: no la pierdes; es un pago a cuenta de tu IRPF que se descuenta en el 130 y en la Renta» [ⓘ]. |
| O-fiscal-19 | Fiscal | ACEPTADA | La serie de facturas solo tiene sentido si Contelva emite facturas, y en el MVP no lo hace. | El paso 3 del *onboarding* pasa a ser «¿Con qué programa facturas?» (informativo; sirve para mostrar la guía de importación). |
| O-frontend-angular-1 | Frontend | ACEPTADA | La guía de encuadre en vivo exige `getUserMedia`, un visor propio y detección de bordes, y no está estimada. Además, `capture` no es Baseline y el sistema puede mostrar su propio selector (MDN, VERIFICADO en R2). La cámara nativa ya es accesible. | El MVP usa la cámara nativa y el botón «Subir archivo». El modo «Varios» se resuelve con `multiple` en «Subir» y con fotos sucesivas que se acumulan en «Por revisar». El encuadre guiado pasa a post-MVP. **T1 pasa de 4 a 5 toques**: la cámara nativa de iOS y Android añade «Usar foto», un paso que también es SUPUESTO y está por medir en dispositivo. |
| O-frontend-angular-2 | Frontend | ACEPTADA | Recalcular en el cliente duplica la lógica fiscal [REQ] y se rompe con el redondeo por tipo (TC-05 de Fiscal). | Los importes de una factura registrada se transcriben del documento, no se calculan. La coherencia la valida el servidor (con tolerancia) y la UI muestra el resultado. Si se aprueban proformas, su vista previa sale del endpoint de previsualización, con «Calculando…» a partir de 300 ms. |
| O-frontend-angular-3 | Frontend | ACEPTADA | Cargar fuentes de un CDN externo amplía la CSP y cede la IP del usuario a un tercero (SUPUESTO sobre el precedente judicial; el argumento de la CSP es VERIFICADO en `r1-frontend-angular.md` §1.5). | Una familia variable autoalojada en WOFF2 (Inter, licencia OFL PENDIENTE de confirmar en su repositorio), con `font-display: swap` y precarga de un solo archivo. Si la licencia o el tamaño fallan, se usa la pila del sistema (`system-ui`) con `tabular-nums`. |
| O-frontend-angular-4 | Frontend | ACEPTADA PARCIAL | Acepto que sean dos flujos distintos. Sigo sin incluir la proforma en el MVP (§3.1): ningún *job* del segmento la pide (`r1-producto-benchmark.md` J1–J4) y es justo el riesgo nº 7 que Legal identifica en R1. | «Registrar factura emitida» queda en el MVP. «Proforma» queda especificada como *Could* condicionada (§2.5.F) por si la decisión humana la incluye. |
| O-frontend-angular-7 / 13 / 16 / 17 | Frontend | ACEPTADA (13: PARCIAL) | Contratos de DTO coherentes con mi O-ux-gui-19 de R2: `calculatedAt` e `isStale`, cajas de región en coordenadas relativas (0..1) y consulta periódica con espera creciente. En O-13 acepto que la fórmula viva en el servidor y que la RETA sea un componente visible. Rechazo mostrar «cobrado − reservas» con el nombre de la cifra de disponible (ver O-producto C5, más abajo). | Se aplican en §2.7 y §2.9. |
| O-ia-ocr-11 | IA | ACEPTADA | Los tickets de supermercado y restauración mezclan el 4 %, el 10 % y el 21 %. Con un solo selector de tipo, el IVA deducible queda mal. | Componente `TaxLinesField`: N filas {tipo, base, cuota} y la comprobación «base + cuota = total» visible. Plegado cuando solo hay un tipo. |
| O-ia-ocr-12 | IA | ACEPTADA | Si un aviso de duplicado se equivoca a menudo, el usuario aprende a ignorarlo (fatiga de alertas, mi propio principio 6 de R1). | Tres niveles. SHA-256 igual: respuesta idempotente y se abre el gasto existente. Mismo NIF + número (+ importe): aviso fuerte en la revisión. Mismo proveedor + fecha + importe, o mismo hash perceptual: nota discreta en la bandeja, nunca un modal. |
| O-ia-ocr-13 | IA | ACEPTADA | El diseño ya preveía qué hacer sin cajas (R2, O-ux-gui-13). | Si falta la caja, se muestra la imagen completa con zoom (pellizco y botones +/−, alternativa a WCAG 2.5.7) y la etiqueta del origen («Leído del QR» / «Leído por IA»). Lo considero aceptable para que un LLM pueda ser el extractor primario. |
| O-legal-26 | Legal | ACEPTADA PARCIAL | Igual que O-frontend-angular-4. Acepto los estados `registrada · pendiente · vencida · cobrada · rectificada`. El diseño de «Emitir» se guarda para la fase 2. | §2.5.E. Proforma: §3.1. |
| O-legal-28 | Legal | ACEPTADA | Las «novedades» son comunicación comercial (art. 21 LSSI; SUPUESTO según Legal). | P4 desactivado por defecto, con baja en cada envío. |
| O-producto-benchmark-23 | Producto | ACEPTADA | Igual que Arquitectura 24 y Fiscal 19. | *Onboarding*: 2 pasos obligatorios más 1 informativo. T3 se mide con «Registrar factura emitida». |
| O-producto-benchmark-24 | Producto | ACEPTADA | Ya aceptada en R2 (§3.2). | Sin *push* en el MVP. |
| O-producto-benchmark-25 | Producto | ACEPTADA | Coincide con mi O-ux-gui-7 de R2. | Métrica de interacción con mediana ≤ 10 s. Si el p50 de extracción medido supera 3 s, el flujo por defecto pasa a ser «Foto ahora, revisar después». Si no, se espera en pantalla hasta 3 s y después se ofrece «Seguir usando la app». |
| O-producto-benchmark-4 (afecta a UX) | Producto | ACEPTADA PARCIAL | Acepto el riesgo de dar falsa seguridad con un 20 % fijo. Rechazo pedir el porcentaje en el *onboarding*: alarga el alta para todos aunque solo afecta a quien no está obligado al 130 (O-fiscal-17), y va contra la divulgación progresiva de 071-02. | Se pregunta en contexto, la primera vez que se ve la reserva de IRPF, con tres opciones explicadas («Prudente 25 % · Medio 20 % · A medida»; valores SUPUESTO a validar por Fiscal) y el aviso «la Renta puede salir a pagar». |
| O-qa-28 | QA | ACEPTADA PARCIAL | Igual que Frontend 4. | §2.5.E; proforma condicionada. |
| O-qa-29 | QA | ACEPTADA | Ya lo acepté en R2 (O-ux-gui-15): un duplicado idéntico es un contrato de backend, no una preferencia de UX. | Igual que en IA-12. |
| O-qa-30 | QA | ACEPTADA | Coste sostenible para una sola persona. Mi R1 pedía revisar con lector de pantalla «cada pantalla clave», sin frecuencia. | axe en cada PR. Pasada manual con NVDA y TalkBack en cada *release*, sobre los 5 recorridos, con un checklist versionado que incluye 2.4.11 y 3.3.7. |
| C5: fórmula de la cifra principal (Fiscal C5, Producto C5, Frontend O-13) | Fiscal / Producto / Frontend | ACEPTADA PARCIAL | Adopto la fórmula de Fiscal en R2 (corrige la doble cuenta que señalé, no suma resultados negativos y trata la RETA como un pago). Producto y Frontend quieren mostrar «cobrado − reservas» si el usuario no da su saldo. Lo acepto **solo con otro nombre**: llamar «Disponible» a una cifra que no descuenta los gastos pagados de la cuenta engaña al usuario (principio 2 de R1; riesgo R1 de Fiscal: confundir la estimación con la cifra real). | §2.4: dos modos, con dos nombres y la misma función de reservas de `Taxation`. |

---

## 2. Propuesta consolidada de UX/GUI (versión final de R3)

### 2.1 Principios [REC]

1. **Lenguaje llano primero, término oficial después**: «IVA estimado a pagar (modelo 303)».
2. **Una cifra, un nombre, una fórmula**: un glosario único revisado por Fiscal (§2.4).
3. **Toda cifra fiscal es «estimada»** y muestra su desglose, cuándo se calculó (`calculatedAt`) y qué no incluye todavía.
4. **El sistema propone y el usuario confirma**: siempre hay un toque de confirmación y solo se resalta lo dudoso. Nada se confirma solo.
5. **Lo irreversible se nota y lo fiscal no se deshace**: no hay UI optimista para cobros, gastos confirmados ni exportaciones cerradas. Se anulan con una operación auditada.
6. **Pocas alertas y agrupadas**, con un presupuesto fijo (§2.10).
7. **Accesible desde el principio**: el objetivo es WCAG 2.2 AA (§2.11).

### 2.2 Navegación: alternativa A adaptativa (decisión)

- Comparé A («Inicio + acciones») con B (módulos clásicos con barra lateral) y obtuvo 4,40 frente a 3,40 en criterios ponderados (`r1-ux-gui.md` §2.2). Descarté C (conversacional) por el riesgo fiscal y la dificultad de auditarlo.
- **Móvil (<600 px)**: barra inferior con *Inicio · Ingresos · **+** · Gastos · Impuestos*. «Más» (Contactos, Exportar, Ajustes, Actividad) se abre desde el avatar.
- **600–1239 px**: *navigation rail*. **≥1240 px**: barra lateral expandida con [+ Nuevo] arriba.
- Botón «+»: *Hacer foto de ticket · Subir gasto (PDF/imagen) · Gasto sin ticket · Registrar factura emitida · Registrar cobro*.

**Tareas representativas revisadas tras R2** (toques desde Inicio en el caso favorable; SUPUESTO hasta el test con 5 usuarios):

| # | Tarea | Opción A | Opción B | Error probable y mitigación |
|---|---|---|---|---|
| T1 | Gasto con foto (factura completa, OCR seguro) | 5 · ~10 s de interacción | 8 | Confirmar sin mirar: solo se resaltan los campos dudosos. Ticket sin NIF del titular: aviso informativo, sin toque extra |
| T2 | Gasto sin ticket a un proveedor habitual | 5 + importe | 7 + importe | Categoría heredada mal: visible y editable |
| T3 | Registrar factura emitida (PDF con QR) | 5 | 7 | Escribir mal la base: el QR fija el total y la validación de coherencia avisa |
| T4 | Marcar una factura como cobrada | 3 | 5 | Fecha equivocada: «¿Qué día recibiste el dinero?», con hoy por defecto |
| T5 | Ver el IVA estimado y su desglose | 2 | 3 | Confundir la estimación con lo definitivo: etiqueta «Estimado» |
| T6 | Reclamar la factura vencida más antigua | 3 + envío desde tu correo | 5 + envío | Plantilla editable; envía el usuario |
| T7 | Saber cuánto es «tuyo» | 0 | 2 | Confundir modos: dos nombres distintos (§2.4) |
| T8 | Exportar los libros del trimestre (escritorio) | 4 | 4 | Trimestre equivocado: el actual o el anterior, preseleccionado |

### 2.3 Mapa de pantallas del MVP

```
Onboarding: 1 Tus datos (NIF, nombre, domicilio fiscal → bloqueo de territorios no soportados)
            2 Tu actividad (régimen IVA/IRPF → bloqueo de perfiles no soportados, mensaje honesto)
            3 (informativo) ¿Con qué programa facturas? → guía de importación
Inicio (dashboard + bandeja "Pendiente de ti")
Ingresos ─ Facturas registradas (registrada · pendiente · vencida · cobrada · rectificada)
         ├ Registrar factura emitida (PDF/QR/OCR o manual) → Revisión → Confirmar
         ├ Detalle (documento original, cobros, "Corregir datos copiados", "Registrar rectificativa")
         └ Te deben (por antigüedad) → Marcar cobrada · Reclamar
Gastos ── Por revisar · Confirmados · No deducibles
         ├ Captura (cámara nativa / subir) → Procesando → Revisión OCR → Confirmar
         └ Detalle (imagen, desglose por tipos, "Anular gasto")
Impuestos ─ IVA del trimestre (estimado) · IRPF pago a cuenta (130 estimado o reserva Renta)
           └ "Ya lo he presentado" (cierra el periodo)
Más ── Contactos · Exportar (libros CSV/Excel + ZIP de justificantes) · Ajustes (perfil, saldo,
       reservas, notificaciones, seguridad/MFA) · Actividad (auditoría legible)
Fase 2 (diseño guardado): Emitir factura · Series · Proformas (si no entran como Could)
```

### 2.4 Cifra principal y glosario (respuesta a C5 y E3)

Los cálculos los hace una única función de reservas de `Taxation` (E2). La UI solo muestra `{amount, components[], excluded[], calculatedAt, isStale, mode}`.

| Modo | Condición | Nombre en pantalla | Fórmula (Fiscal R2, C5) |
|---|---|---|---|
| A | El usuario declaró su saldo en la fecha D | **Disponible para ti** | `saldoBase − reservaIVA − reservaIRPF − retPendientes`, con `saldoBase = saldo(D) + cobros − pagos registrados desde D` |
| B | Sin saldo declarado | **Cobrado neto del trimestre** | `cobros − pagos registrados en T − reservaIVA − reservaIRPF − retPendientes` |

- `reservaIVA = Σ max(0, 303 estimado)` de los trimestres no presentados; ya incluye el IVA de lo no cobrado y no se suma dos veces.
- La RETA no se resta si ya está registrada como pago. La siguiente cuota aparece aparte como «Próximo pago: cuota de autónomos, 1 nov».
- **Puede salir negativa**: se muestra con «−» y el texto «Te falta dinero para cubrir lo estimado. [Ver desglose]».
- En el modo B, la bandeja muestra la tarea «Añade tu saldo para ver lo que es tuyo de verdad» (descartable).
- Glosario controlado, revisado por Fiscal:

| Término | Uso |
|---|---|
| Facturado | Facturas emitidas registradas, cobradas o no |
| Cobrado | Dinero recibido |
| Te deben | Lo que queda pendiente de cobrar: total menos retención menos cobros |
| IVA estimado a pagar | Resultado del 303 estimado, si es positivo |
| A compensar | Resultado negativo del 303 en el 1T–3T |
| IRPF estimado (pago a cuenta) | El 130 estimado |
| A apartar para la Renta | Reserva de IRPF de quien no está obligado al 130 |
| Impuestos a apartar | Suma de las reservas |
| Disponible para ti / Cobrado neto del trimestre | Los dos modos de la cifra principal |
| Deducible · Deducible en parte (x %) · No deducible · Por revisar | Estados de deducibilidad de un gasto |

- Casos de prueba que pido a Fiscal y QA:
  - `TC-25`: una factura con base 1.000 € e IVA 210 €, sin cobrar y sin gastos → reserva de IVA de 210,00 €.
  - `TC-26`: saldo declarado de 5.000 €, reserva de IVA de 1.460 € y reserva de IRPF de 880 € → disponible de 2.660,00 €.
  - `TC-27`: reservas mayores que el saldo → cifra negativa visible.

### 2.5 Pantallas clave (wireframes low-fi)

**A. Inicio — móvil (modo A)**
```
┌──────────────────────────────────┐
│ Contelva            4T 2026  (◉) │
├──────────────────────────────────┤
│ Disponible para ti  (Estimado)   │
│ 3.240,00 €                   [ⓘ] │
│ Saldo 5.580 − Impuestos 2.340    │
│ Calculado hace 5 s               │
├──────────────────────────────────┤
│ IVA 4T · hasta el 30 de enero    │
│ IVA estimado a pagar 1.460,00 € >│
├──────────────────────────────────┤
│ Te deben 4.235,00 €              │
│ 2 vencidas · la más antigua 45 d>│
├──────────────────────────────────┤
│ Pendiente de ti (3)              │
│ ▢ 2 tickets por revisar        > │
│ ▢ Factura F-0012 vencida       > │
│ ▢ Próximo pago: cuota autónomos >│
├──────────────────────────────────┤
│ Este trimestre                   │
│ Facturado ███████████ 9.800,00 € │
│ Cobrado   ████████    6.540,00 € │
│ Gastos    ███         2.900,00 € │
├──────────────────────────────────┤
│[Inicio][Ingresos][ + ][Gastos][Impuestos]
└──────────────────────────────────┘
```
Plazos sacados del calendario versionado de `Taxation`. Fechas del 303 y del 130: 1–20 de abril, julio y octubre, y 1–30 de enero (VERIFICADO por Fiscal: instrucciones del 303 de la AEAT; RIRPF art. 111).

**B. Inicio — escritorio**: tres tarjetas arriba (cifra principal · IVA estimado · Te deben), bandeja y resumen del trimestre en dos columnas, y la actividad reciente en una tabla. Barra lateral con [+ Nuevo]. Misma jerarquía que en `r1-ux-gui.md` §2.5.

**C. Captura (móvil)**
```
┌──────────────────────────────────┐
│ ✕  Nuevo gasto                   │
│  [ 📷 Hacer foto ]               │
│  [ ⬆ Subir archivo (PDF/imagen) ]│
│  Guarda el ticket en papel:      │
│  la foto es una copia.           │
└──────────────────────────────────┘
→ cámara nativa → "Leyendo el documento…" (skeleton de campos)
  a los 3 s: "Puedes seguir; lo tendrás en Por revisar" [Seguir usando la app]
  sin conexión: "No cierres la app hasta que se suba" + reintento con la misma Idempotency-Key
```
La primera vez se explica una sola vez por qué hay que guardar el papel (Orden EHA/962/2007, conclusión D2 de Legal). Después queda el texto fijo.

**D. Revisión OCR (móvil; en escritorio, imagen a la izquierda y campos a la derecha)**
```
┌──────────────────────────────────┐
│ ←  Revisa el gasto     [🖼 Ver]  │
│ Revisa 2 datos marcados ⚠        │
├──────────────────────────────────┤
│ Proveedor  [Papelería Sol S.L.] ✓│
│ ⚠ NIF proveedor [B1234567?]      │
│ Fecha      [21/10/2026]        ✓ │
│ Total      [48,40 €]           ✓ │
│ IVA por tipos                    │
│  21 % base 40,00 cuota 8,40   ✓  │
│ ⚠ 10 % base  ?    cuota  ?       │
│  Suma: 48,40 = total ✓           │
│ ⓘ Ticket sin tus datos: cuenta   │
│   como gasto, su IVA no se deduce│
│   [Cómo pedir factura]           │
│ Categoría (sugerida) [Material ▾]│
│  "Porque la última vez elegiste…"│
│ ▸ Más detalles (pago, notas)     │
├──────────────────────────────────┤
│ [   Confirmar gasto   ]          │
│ Guardar para después             │
└──────────────────────────────────┘
```
- Los campos dudosos se marcan con icono, texto y borde, nunca solo con color (WCAG 1.4.1). El foco empieza en el primer campo dudoso.
- Al tocar un campo, la imagen se amplía en la zona de la que se leyó, si hay caja de región (coordenadas relativas). Si no la hay, se ve la imagen completa con zoom.
- Duplicados: se aplica la jerarquía de la respuesta a O-ia-ocr-12.

**E. Registrar factura emitida**
```
┌──────────────────────────────────┐
│ ←  Factura emitida (copia)       │
│ [⬆ Subir PDF]  o  Introducir a mano
│ ✓ Leído del código QR:           │
│   Nº A-2026-013 · 21/10/2026 ·   │
│   Total 1.060,00 € · NIF emisor ✓│
│ Cliente  [Acme SL ▾] (por NIF)   │
│ IVA por tipos: 21 % base 1.000,00│
│   cuota 210,00                   │
│ Retención 15 %: 150,00 [ⓘ no la  │
│   pierdes, es pago a cuenta]     │
│ Vence  [20/11/2026] (30 días)    │
│ Coherencia: 1.000+210−150=1.060 ✓│
├──────────────────────────────────┤
│ [ Registrar factura ]            │
└──────────────────────────────────┘
```
- Ingresos muestra, sin cargar la pantalla, el texto legal de Legal: «Contelva no emite facturas en esta versión».
- **«Corregir datos copiados»**, para errores de transcripción: disponible mientras el trimestre no esté marcado como presentado, con motivo obligatorio y entrada en Actividad.
- **«Registrar rectificativa»**, cuando el cliente cambió la factura: se registra otro documento externo vinculado a la original.
- Después de «Ya lo he presentado», solo se puede registrar una rectificativa. Esta regla une la postura de Fiscal (O-fiscal-6) y la de Arquitectura (§3.1); la validación final es de Legal.

**F. Proforma (solo si la decisión humana la incluye; *Could*)**: el título es «Presupuesto», nunca «Factura». Identificador `PRO-…`, sin campo de serie, marca de agua «Documento sin validez como factura» y sin acción «convertir en factura» (Fiscal R2, Legal R2).

**G. Te deben**: lista ordenada por antigüedad con el estado en texto («Vencida hace 45 días») además del color. Acciones [Reclamar] y [Marcar cobrada].
- «Marcar cobrada» pregunta «¿Qué día recibiste el dinero?» y propone el importe pendiente (admite cobros parciales). Usa una `Idempotency-Key` por intención y un botón con `aria-disabled` y el texto «Guardando…».
- «Reclamar» abre el correo con una plantilla editable (`mailto:`) o la copia. **La envía el usuario**.

**H. IVA del trimestre**
```
┌──────────────────────────────────┐
│ ←  IVA 4T 2026        Estimado   │
│ IVA estimado a pagar             │
│ 1.460,00 €  hasta el 30 de enero │
├──────────────────────────────────┤
│ IVA de tus facturas de este      │
│ trimestre (aunque no las hayas   │
│ cobrado)        + 2.100,00 €  (10)>
│ IVA de tus gastos deducibles     │
│                 −   640,00 €  (23)>
│ Compensación de trimestres       │
│ anteriores      −     0,00 €     │
│ = 1.460,00 € IVA estimado a pagar│
├──────────────────────────────────┤
│ ⚠ No incluye todavía:            │
│ · 2 tickets por revisar          │
│ [Revisar ahora]                  │
├──────────────────────────────────┤
│ ¿Por qué es una estimación? [▸]  │
│ Calculado el 23/10/2026 10:14    │
│ Se presenta con el modelo 303.   │
│ [Exportar para tu gestoría]      │
│ [Ya lo he presentado]            │
└──────────────────────────────────┘
```
- Si el resultado es negativo: en el 1T–3T se muestra «A compensar en el próximo trimestre»; en el 4T, «A compensar o a devolver (tú eliges al presentarlo)» (Fiscal, fórmula A).

### 2.6 Respuestas a las preguntas del brief (versión final)

- **Dashboard**: cifra principal (modo A o B) → próximo plazo con su estimación → Te deben → bandeja (máx. 3) → resumen del trimestre → actividad reciente (solo en escritorio). Sin gráficos de evolución ni KPIs contables en el MVP.
- **Gasto con mínimos pasos**: si no hay ticket, 5 toques más el importe; solo hay 2 campos visibles (importe y proveedor). Con foto, 5 toques. El resto de valores salen del último uso con ese proveedor.
- **Foto → OCR → revisión → confirmar**: cámara nativa → procesamiento asíncrono (espera hasta 3 s y después la bandeja) → solo se resaltan los campos dudosos, con desglose por tipos → un toque de confirmación. Los datos sin confirmar **no** cuentan en el IVA (IA D2).
- **Pendiente de cobro**: tarjeta en Inicio y la pantalla «Te deben». El importe es lo que recibirás tras la retención, y se explica que la retención no se pierde.
- **IVA estimado**: «IVA de tus facturas − IVA de tus gastos deducibles − compensación = IVA estimado a pagar», con enlaces a cada documento, «No incluye todavía» y «¿Por qué es una estimación?».
- **Facturado frente a disponible**: Facturado → Cobrado → Disponible para ti (o Cobrado neto del trimestre). Nombres fijos y glosario (§2.4).
- **Móvil frente a escritorio**: todo funciona en móvil. Se recomienda el escritorio, con un aviso suave en móvil, para la configuración completa, la revisión trimestral detallada, las exportaciones, el registro masivo de PDF y la auditoría.
- **Evitar formularios largos**:
  - Valores por defecto tomados del perfil y del último uso, y datos traídos del QR o del OCR (WCAG 3.3.7).
  - «Más detalles» plegado; validación al salir del campo; se marcan los campos opcionales, no los obligatorios.
  - Autoguardado de borradores en el servidor; ninguna pregunta en el *onboarding* que pueda hacerse en contexto (p. ej., el % para la Renta).
- **Ayudar sin saturar**: ver §2.10.

### 2.7 Contratos que la UX necesita de otros módulos

| Contrato | Origen | Uso en la UI |
|---|---|---|
| `{amount, components[], excluded[], calculatedAt, isStale, mode}` | `Taxation` + `Treasury` (endpoint de composición en `Contelva.Api`) | Cifra principal, IVA, IRPF |
| `ExtractedField{value, confidence?, source, boundingBox?{page,x,y,w,h ∈ 0..1}}` sobre la imagen normalizada que se sirve | IA y Expenses | Revisión OCR (zoom y resaltado) |
| Estados `Processing / PendingExtraction / ReadyForReview / Confirmed` | Expenses | Bandeja y consulta periódica con espera creciente (1–2–4–8 s, máx. 60 s) |
| ProblemDetails con `type` estable (409, 412, 422) | API | Mensajes en español; diálogo «Esto cambió en otro dispositivo» [Ver la versión actual] / [Mantener mis cambios] (lo segundo solo en entidades editables) |
| Calendario de plazos versionado | `Taxation` | Avisos, Inicio, IVA |
| Importes como cadena decimal; fechas fiscales `YYYY-MM-DD` | API (E11) | Pipe `money` |

### 2.8 Sistema de diseño (versión final)

- **Color** (contraste calculado con la fórmula WCAG, VERIFICADO en R1): texto #1B1F24 (16,56:1); texto secundario #57606A (6,39:1); primario #0B5FA5 (6,57:1); positivo #1A7F37 (5,08:1); negativo #B42318 (6,57:1); aviso #7A4E00 sobre #FFF8E1 (6,78:1); borde de control #8C959F (3,04:1, WCAG 1.4.11); el separador #D0D7DE es solo decorativo. El significado nunca depende solo del color: los negativos llevan «−» (U+2212) y un texto accesible.
- **Tipografía**: una familia variable autoalojada (Inter, OFL PENDIENTE) o la pila `system-ui`, con `font-variant-numeric: tabular-nums` en todos los importes, alineados a la derecha. Escala: 12 (solo metadatos), 14, **16 base** (16 px mínimo en los campos), 20, 24 y 32 (cifra principal). Zoom al 200 % y *reflow* a 320 px.
- **Espaciado**: base de 4 y escala 4/8/12/16/24/32/48, con 16 px de margen lateral en móvil. **Radios**: 4/8/12/16/full. **Elevación**: 0 a 3; mejor bordes que sombras. **Áreas táctiles**: 44 px como objetivo y nunca menos de 24 px (WCAG 2.5.8). **Movimiento**: 150–250 ms, respetando `prefers-reduced-motion`.
- **Fuente única de tokens**: los tokens de UX se inyectan en `mat.theme(..., $overrides)`. Los componentes de Angular Aria y los de `ui/` usan esas mismas variables (`mat.theme` genera variables CSS con `light-dark()`, VERIFICADO: https://github.com/angular/components/blob/main/guides/theming.md). En CI, un *lint* impide colores escritos a mano fuera de los tokens.
- **Componentes `ui/`**: AppShell (barra inferior, *rail* o barra lateral), menú «+», MoneyAmount, MoneyInput (solo valida y normaliza; no suma), TaxLinesField, ConfidenceField, DocumentViewer, KpiCard, TaskInboxItem, StatusBadge, ContactPicker, BottomSheet, ConfirmDialog, Banner, Toast (con «Deshacer» solo en lo no fiscal), EmptyState, Skeleton, DataTable y FilterChips.
- **Estados**:
  - Carga: *skeleton*; indicador a partir de 300 ms; salida a los 3 s.
  - Vacío: siempre propone una acción.
  - Error: qué ha pasado, qué hacer y la garantía de que no se pierden los datos.
  - Éxito: confirma qué se ha hecho.
  - Sin conexión: un banner y reintento dentro de la sesión, con la misma `Idempotency-Key`. Sin cola persistente ni *service worker* en el MVP (Frontend R2 §3.3).
  - 409/412: el diálogo de §2.7.
- **Formato de dinero**: un solo pipe `money` cuyo resultado es «1.234,50 €» (`useGrouping` en `'always'` o en `true`, que son equivalentes; VERIFICADO en Node 24 y MDN). Lo cubre un test.
- **Microcopy**: tuteo y verbos concretos («Confirmar gasto», «Registrar factura»), sin culpar al usuario, y la palabra «estimado» en toda cifra fiscal.
- **Modo oscuro**: no en el MVP. Los tokens se preparan con `light-dark()`.

### 2.9 Alternativas descartadas en R3 y por qué

- **Visor de cámara propio con encuadre** → post-MVP, por coste y accesibilidad (O-frontend-angular-1).
- **Calcular totales en el cliente** → descartado: duplicaría la lógica fiscal.
- **Mostrar «Disponible» sin saldo** → se sustituye por el modo B, con otro nombre.
- **Pedir el % para la Renta en el *onboarding*** → se pregunta en contexto.
- **Avisos modales de duplicado débil** → solo una nota en la bandeja.
- **Proformas en el MVP** → *Could* condicionada (§3.1).

### 2.10 Notificaciones (versión final)

| Prioridad | Ejemplos | Canal en el MVP | Límite |
|---|---|---|---|
| P1 fiscal | Plazo del 303/130 a 7 días y a 2 días | Email y Inicio | ≈8 al año |
| P2 dinero | Facturas vencidas (agrupadas) | Inicio; resumen por email opcional | 1 email a la semana como máximo |
| P3 mantenimiento | Tickets por revisar, saldo no declarado | Solo la bandeja | Sin email |
| P4 novedades | Consejos, novedades | Desactivado por defecto; con consentimiento y baja | Nunca *push* |

Sin *push* en el MVP. Cada aviso lleva una acción directa y la opción «No avisar de esto».

### 2.11 Accesibilidad

- **Objetivo voluntario WCAG 2.2 AA.** La Ley 11/2023 no obliga previsiblemente a Contelva: su art. 2.2 cubre servicios a consumidores y su art. 3.3 exime a las microempresas que prestan servicios (VERIFICADO en el BOE; coincide con Legal). Se reevalúa si Contelva deja de ser microempresa. La versión armonizada de EN 301 549 es la v3.2.1, basada en WCAG 2.1 (VERIFICADO, Comisión Europea).
- **Criterios críticos del producto**:
  - 2.4.11: la barra inferior y los banners no deben tapar el foco (`scroll-padding`).
  - 2.5.7 y 2.5.8: el zoom tiene botones como alternativa al arrastre.
  - 3.2.6: la ayuda está siempre en el mismo sitio.
  - 3.3.7: los datos del OCR, del QR y del perfil no se piden dos veces.
  - 3.3.8: *passkey* como primer método; el TOTP se puede pegar y usa `autocomplete="one-time-code"`.
  - 2.2.1: aviso 2 minutos antes de que caduque la sesión (30 min de inactividad y 12 h absolutas, como proponen Legal y Frontend) y autoguardado.
- **Verificación**: axe en cada PR (fallos *serious* o *critical* bloquean) y pasada manual con NVDA y TalkBack en cada *release*, sobre los 5 recorridos.

### 2.12 Qué pido a la librería (Frontend)

- **CDK**: `a11y`, `layout`, `overlay`, `scrolling`.
- **Angular Aria**: Combobox, Listbox y Menu, para ContactPicker y el menú «+».
- **Material**, envuelto en `ui/`: datepicker es-ES con la semana empezando en lunes, table/sort/paginator, dialog, snackbar y bottom-sheet.
- **Componentes propios**: barra inferior, TaxLinesField, ConfidenceField, DocumentViewer y MoneyAmount/MoneyInput.
- **Densidad**: 0 en móvil, −1 en las tablas de escritorio.

---

## 3. Puntos aún en conflicto (postura final y criterio para R4)

1. **Proformas en el MVP.**
   - A favor: Legal, Arquitectura, Fiscal, Frontend y QA. En contra: Producto y UX.
   - Mi postura: *Could*, fuera del primer corte, con el diseño ya especificado (§2.5.F).
   - Criterios para R4: (a) ¿responde a algún *job* validado en las entrevistas (H1–H3 de Producto)?; (b) coste en horas, que incluye plantilla PDF, marca de agua, contador `PRO-` y E2E; (c) riesgo legal de confusión, que es el riesgo 7 de Legal. Si (a) es «no», fuera.
2. **Modo B de la cifra principal.**
   - Producto y Frontend aceptan «cobrado − reservas» como cifra por defecto. Acepto la fórmula, pero no que lleve el mismo nombre.
   - Criterio: test de comprensión con 5 usuarios. ¿Interpretan «Cobrado neto del trimestre» como el dinero que pueden gastar? Si más de 1 de cada 5 lo hace, hay que añadir un aviso explícito.
3. **% de reserva de IRPF para quien no está obligado al 130**: valor por defecto (20 % según Fiscal, o tres opciones según Producto) y dónde se pregunta (en contexto según UX, en el *onboarding* según Producto). Criterio: desviación medida respecto a la Renta real en el piloto, y abandono del *onboarding*.
4. **Corrección de facturas registradas**: mi regla de §2.5.E combina las de Arquitectura y Fiscal. Falta que Legal confirme que basta con la auditoría para cumplir el art. 29.2.j LGT.
5. **Horas de UX (E14)**: mantengo la épica E12 de **40/60/90 h**. Puede solaparse con las 50/70/100 h del *shell* de Frontend en la capa `ui/`: propongo que Producto cuente una sola vez ~25 h de componentes y deje en UX el diseño, el test de usabilidad y la auditoría manual (≈35/45/65 h). Criterio: que no haya horas contadas dos veces entre las épicas.
6. **Perfil fiscal (E7)**: no es una decisión de UX, pero cambia el *onboarding*. Solo pido que la regla de bloqueo sea **una lista cerrada** con un mensaje por caso («aún no» para lo que está en el roadmap, «no» para lo que queda fuera).

## 4. Decisiones para aprobación humana (UX, por prioridad)

1. **Nombre y modos de la cifra principal**: «Disponible para ti» (con saldo) y «Cobrado neto del trimestre» (sin saldo), validados con 5 usuarios.
2. **Proformas**: fuera del MVP (recomendación de UX) o *Could* en M1.
3. **Navegación A adaptativa** (barra inferior, *rail* y barra lateral con «+»), que sustituye a la barra lateral por módulos.
4. **Regla de corrección de facturas registradas**: «Corregir datos copiados» mientras el trimestre está abierto y solo rectificativa después de «Ya lo he presentado».
5. **Dónde se pide el % a apartar para la Renta**: en contexto (UX) o en el *onboarding* (Producto).
6. **Épica de UX y accesibilidad** de ≈35/45/65 h, sin contar los componentes ya imputados a Frontend.
7. **Sin modo oscuro ni *push* en el MVP** (confirmar).
8. **Tipografía**: Inter autoalojada (tras verificar la licencia OFL) o la pila del sistema.
