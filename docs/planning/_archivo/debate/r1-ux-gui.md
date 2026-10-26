# R1 — Agente 3: Diseño GUI/UX (visual, UX, accesibilidad, apps financieras)

Fecha: 2026-10-23 · Ronda 1 (investigación independiente) · Autor: Agente 3 (UX/GUI)

Convención de marcas: **VERIFICADO** (fuente consultada hoy, con URL o ruta), **SUPUESTO** (criterio de diseño o inferencia no contrastada), **PENDIENTE** (necesita validación de otro experto o de usuarios).
Distinción: **[REQ]** = requisito existente en el brief/prompt maestro; **[REC]** = nueva recomendación de este agente.

---

## 1. Hallazgos con evidencia

### 1.1 Referentes (qué aprender, sin copiar diseños)

| Referente | Lo que hace bien | Lo que hace mal / riesgo | Estado |
|---|---|---|---|
| **FreeAgent** (UK) | Dashboard por paneles reordenables; *Tax Timeline* con próximas fechas e importe a pagar; *Invoice Timeline* que separa "esperado" (incluye vencidas) de "recibido". Distingue explícitamente *cashflow* (solo banco) de *beneficio* (incluye facturas no cobradas). | Exige entender beneficio vs cashflow; muchos paneles. | VERIFICADO — https://support.freeagent.com/hc/en-gb/articles/115001218610 · https://www.freeagent.com/features/dashboard/ · https://freeagent.com/blog/run-tasks-like-clockwork-with-the-tax-timeline |
| **Monzo Business – Tax Pots** | El usuario fija un % y cada cobro aparta automáticamente dinero para impuestos; ese dinero **no cuenta en el saldo disponible**. Avisa de que no garantiza que el importe sea correcto. | Porcentajes predefinidos que no encajan (queja de comunidad); depende de ser el banco. | VERIFICADO — https://monzo.com/business-banking/features/tax-pots · https://community.monzo.com/t/tax-saving-pot/67884 |
| **Qonto** | Captura de ticket con foto que extrae fecha, importe, IVA y proveedor, y lo vincula a la transacción. Recordatorios de justificantes **agrupados semanalmente**, desactivables por el titular. | Varios canales y días (lunes email, miércoles push, viernes resumen): riesgo de saturación. | VERIFICADO — https://qonto.com/en/accounting/receipt-management · https://support-es.qonto.com/hc/en-us/articles/23950934885393 · https://support-es.qonto.com/hc/en-us/articles/23950917134609 |
| **Declarando** (ES) | Mensaje central: "conoce en tiempo real lo que vas a pagar a Hacienda"; cada gasto/ingreso actualiza la previsión de IVA e IRPF; avisos de plazos. | Fuente comercial; no verificada la UI real. | VERIFICADO (afirmación comercial) — https://declarando.es/programa-contabilidad-autonomos |
| **Holded** (ES) | Escáner por foto, email o arrastrar; IA extrae proveedor/fecha/importe/IVA; "el control final siempre es tuyo" (revisión humana). Valoración alta en facilidad de uso. | Reseñas: "excesivo para pequeños autónomos", lenguaje contable poco accesible, precio alto si no se usa todo. | VERIFICADO — https://www.holded.com/es/escaner · https://www.capterra.es/software/153384/holded |
| **Quipu** (ES) | Tres vías de entrada (email dedicado, app, web arrastrar); detección de duplicados; OCR+IA+validación humana. | La validación humana del proveedor puede tardar hasta 24 h laborables (latencia visible al usuario). | VERIFICADO (fuente del propio vendedor) — https://getquipu.com/blog/mejores-apps-para-guardar-facturas/ · https://getquipu.com/es/digitalizacion-facturas |
| **Contasimple** (ES) | Precio bajo, cubre lo básico. | Interfaz anticuada citada como limitación; opiniones divididas (3,4/5 Trustpilot según guía). | VERIFICADO (fuente secundaria) — https://www.guiadesoftware.com/software/contasimple |
| **QuickBooks Solopreneur** (US) | Estimación trimestral basada en ingresos/gastos categorizados. | Si el ingreso no está categorizado como negocio, la estimación sale 0 sin explicación clara (hilo de comunidad). Lección: **explicar qué queda fuera del cálculo**. | VERIFICADO (comunidad Intuit) — https://quickbooks.intuit.com/community/taxes-8/estimation-for-quarterly-tax-payment-16466 |
| **Wave** | Captura móvil, web y reenvío por email. | El escaneo pasó a ser de pago / add-on. | VERIFICADO — https://support.waveapps.com/hc/en-us/articles/360059848112 |
| **Lunch Money** | Layout limpio; categorización automática con regla editable; verificación de cada transacción con **un solo check**. | Curva inicial con tipografía/densidad. | VERIFICADO (reseñas) — https://www.retirebeforedad.com/lunch-money-review/ · https://petetheplanner.com/financial-app-review-lunch-money/ |
| Billin, Revolut Business | No consultados hoy en fuente primaria. | — | PENDIENTE |

**Patrones extraídos [REC]:**
1. Separar siempre tres cantidades: *facturado*, *cobrado* y *disponible tras impuestos* (FreeAgent + Monzo).
2. La revisión humana del OCR es la norma del mercado; la diferencia está en **cuánto cuesta revisar** (resaltar solo lo dudoso).
3. Avisos agrupados y desactivables (Qonto), con tope explícito.
4. Explicar la estimación fiscal y **lo que no incluye** (lección QuickBooks).
5. El riesgo nº1 de los competidores españoles fuertes es la **complejidad percibida** (Holded): no exponer vocabulario contable en el primer nivel.

### 1.2 Lecciones del máster aplicables

- **071-01 Heurísticas + a11y**: consistencia de componentes (un único estilo de botón primario), POUR, foco visible, HTML semántico antes que ARIA. Nota: la lección trabaja con WCAG 2.1; aquí elevamos a 2.2. VERIFICADO — `D:\DessarolloIA\md_docs\071-usabilidad\01-heuristicas-rapidas-a11y.md`
- **071-02 Formularios**: label siempre visible (no placeholder como etiqueta), `type`/`inputmode` correcto para teclado móvil, validación en *blur*, errores accionables, marcar opcionales en lugar de obligatorios, `autocomplete`, divulgación progresiva, multipaso, fuente ≥16 px para evitar zoom en iOS, **prevenir doble envío**. VERIFICADO — `...\071-usabilidad\02-formularios-que-no-pegan.md`
- **071-03 Microcopy**: botones con verbo concreto, errores sin tecnicismos, estados vacíos que proponen la siguiente acción, éxito que confirma qué ocurrió; tono formal para banca/salud. VERIFICADO — `...\071-usabilidad\03-microcopy-con-ia.md`
- **071-04 Rapidez percibida**: <100 ms instantáneo; 300 ms–1 s requiere indicador; >3 s riesgo de abandono sin estimación; skeletons; UI optimista **evitarla en pagos, operaciones críticas e irreversibles**. VERIFICADO — `...\071-usabilidad\04-medir-sensacion-de-rapidez.md`
- **045-01 Diseño visual**: brief → mapa de pantallas → wireframes low-fi → tokens (8 pt, radios, tipografía) → componentes y estados; "3 tareas clave en ≤3 clics"; contraste ≥4,5:1, targets ≥44 px; inspiración sin copiar. VERIFICADO — `...\045-diseno-visual-asistido-por-ia\01-introduccion-al-diseno-de-webs-apps.md`
- **046-01 MVP**: el MVP es funcional (no simulación) y mínimo; priorizar validar con usuarios reales. VERIFICADO — `...\046-mvp-con-ia\01-que-es-un-mvp.md`

### 1.3 Normativa de accesibilidad (verificación)

- **WCAG 2.2** añade como nivel A/AA: 2.4.11 Foco no oculto (AA), 2.5.7 Movimientos de arrastre (AA), 2.5.8 Tamaño de objetivo mínimo (AA), 3.2.6 Ayuda consistente (A), 3.3.7 Entrada redundante (A), 3.3.8 Autenticación accesible mínima (AA); elimina 4.1.1. VERIFICADO — https://www.w3.org/WAI/standards-guidelines/wcag/new-in-22/
- **EN 301 549**: la versión armonizada vigente es la v3.2.1 (basada en WCAG 2.1). Una revisión con WCAG 2.2 está en elaboración; no confirmada su publicación en el DOUE. VERIFICADO (v3.2.1) — https://digital-strategy.ec.europa.eu/en/policies/web-accessibility-directive-standards-and-harmonisation · PENDIENTE (v4).
- **Ley 11/2023 (transposición de la Directiva (UE) 2019/882, Acta Europea de Accesibilidad)**: art. 2.2 limita el ámbito a determinados **servicios prestados a consumidores** (comunicaciones electrónicas, audiovisual, banca para consumidores, libros electrónicos, comercio electrónico, transporte, etc.); art. 3.3 exime a **microempresas que presten servicios**. VERIFICADO — https://www.boe.es/buscar/act.php?id=BOE-A-2023-11022
- **Conclusión [SUPUESTO, PENDIENTE de validación jurídica]**: Contelva es un SaaS B2B para autónomos (no un servicio a consumidores de los listados) y, en fase inicial, lo opera previsiblemente una microempresa; **probablemente no está obligado** por la Ley 11/2023. Aun así recomiendo **WCAG 2.2 AA como objetivo de diseño** (coste marginal bajo si se hace desde el inicio, mejora usabilidad para todos, y deja preparado el cumplimiento si cambia el ámbito o el tamaño). No afirmar "cumple EAA" en ningún material.

### 1.4 Hallazgo técnico relevante para UI de importes

`Intl.NumberFormat('es-ES', {style:'currency', currency:'EUR'})` formatea **1234,50 €** (sin separador de miles en 4 cifras) y **12.345,50 €** en 5 cifras; con `useGrouping: 'always'` da **1.234,50 €**. VERIFICADO hoy ejecutando Node v24.22.1 (CLDR `minimumGroupingDigits=2` para `es`). **[REC]** Usar `useGrouping: 'always'` en tablas y totales para que las columnas alineen y no se mezclen formatos; centralizarlo en un único pipe/formatter (coordinar con Frontend).

---

## 2. Propuesta para mi área

### 2.1 Principios de diseño [REC]

1. **Lenguaje llano primero, término oficial después**: "IVA a pagar este trimestre (modelo 303)". Nunca "repercutido/soportado" sin traducción.
2. **Tres cifras, nunca una**: facturado → cobrado → disponible tras impuestos.
3. **Estimado significa estimado**: toda cifra fiscal lleva la etiqueta "Estimación", su fecha de cálculo y qué no incluye.
4. **Revisar es barato**: el sistema propone, el usuario confirma; solo se resalta lo dudoso.
5. **Lo irreversible se nota**: emitir factura no es optimista ni se hace con un toque accidental; requiere vista previa y confirmación explícita (coherente con 071-04 y con la inalterabilidad de facturas emitidas — PENDIENTE detalle normativo, ver §4).
6. **Pocas alertas, bien elegidas** (presupuesto en §2.10).

### 2.2 Alternativas de navegación e interfaz

**A — "Inicio + acciones" (task-first).** Móvil: tab bar inferior de 5 destinos con botón central "+" (Inicio · Ingresos · **+** · Gastos · Impuestos). "Más" (Contactos, Informes, Ajustes) dentro de Inicio/avatar. Inicio funciona como **bandeja de tareas** ("3 tickets por revisar", "2 facturas vencidas"). Desktop: la **misma arquitectura** en un *navigation rail*/sidebar estrecho, con el "+" como botón primario fijo arriba.

**B — Módulos clásicos (sidebar).** Sidebar con módulos contables: Panel, Ventas (facturas, presupuestos, clientes), Compras (gastos, proveedores), Tesorería, Impuestos, Informes, Ajustes. En móvil, menú hamburguesa. Cada módulo: lista → botón "Nuevo".

**C — Asistente conversacional primero ("dile a Contelva qué hiciste").** Descartada como navegación principal: alto riesgo de errores fiscales por ambigüedad, difícil de auditar y de hacer accesible; coste de IA recurrente. Se reserva como **atajo** opcional futuro (p. ej., dictar un gasto), siempre terminando en el mismo formulario de revisión.

#### Tareas representativas y métrica

Método [SUPUESTO]: conteo de toques/clics desde la pantalla de inicio en el *happy path*; tiempo estimado tipo KLM (≈0,3 s/toque + 1,2 s por decisión + tecleo ≈0,4 s/carácter en móvil); errores probables por heurística. Debe validarse con test de usuarios (5 personas por iteración) — PENDIENTE.

| # | Tarea | A: toques · tiempo | B: toques · tiempo | Errores probables (A / B) |
|---|---|---|---|---|
| T1 | Registrar gasto con foto de ticket (OCR alta confianza) | 4 · ~10 s | 7 · ~18 s | A: confirmar sin mirar IVA → mitigado por resaltado / B: perderse entre "Compras" y "Gastos" |
| T2 | Registrar gasto sin ticket a proveedor habitual (importe + proveedor) | 5 + importe · ~12 s | 7 + importe · ~20 s | A: categoría heredada errónea (se muestra y es editable) / B: igual + navegación |
| T3 | Emitir factura a cliente habitual, 1 línea | 7 + importe · ~35 s | 9 + importe · ~45 s | Ambas: IVA/retención incorrectos → por defecto desde perfil del autónomo y del cliente |
| T4 | Marcar una factura como cobrada | 3 · ~5 s (desde tarjeta de Inicio) | 5 · ~10 s | B: marcar la factura equivocada en lista larga |
| T5 | Saber cuánto IVA pagaré y por qué | 2 · ~8 s | 3 · ~12 s | Ambas: confundir estimación con importe definitivo → etiqueta "Estimación" |
| T6 | Ver quién me debe y reclamar la más antigua | 3 · ~10 s | 5 · ~15 s | B: no ver vencidas si no se ordena por antigüedad |
| T7 | Saber cuánto dinero es "mío" para gastar | 0–1 · ~3 s (cifra en Inicio) | 2 · ~8 s | Ambas: confundir saldo con disponible → desglose visible |
| T8 | Exportar libros registro del trimestre para la gestoría (desktop) | 4 · ~15 s | 4 · ~15 s | Ambas: elegir trimestre equivocado → trimestre en curso/anterior preseleccionado |

#### Comparación con criterios explícitos (1 = peor, 5 = mejor) [SUPUESTO, a validar]

| Criterio (peso) | A | B |
|---|---|---|
| Simplicidad para no contables (30 %) | 5 | 2 |
| Eficiencia en tareas frecuentes móvil (20 %) | 5 | 3 |
| Escalabilidad a más módulos (15 %) | 3 | 5 |
| Coherencia móvil/desktop (10 %) | 4 | 3 |
| Accesibilidad (10 %) | 4 | 4 |
| Coste de implementación Angular (15 %) | 4 | 5 |
| **Total ponderado** | **4,40** | **3,40** |

**Recomendación**: **A adaptativa** — misma arquitectura de información en ambos tamaños; tab bar en <600 px, *navigation rail* en 600–1239 px, sidebar expandido ≥1240 px. Mitigar su debilidad (escalabilidad) agrupando lo avanzado bajo "Más" y en desktop permitiendo secciones secundarias en el sidebar. Se descarta B como principal porque reproduce el patrón que las reseñas critican en Holded (vocabulario contable y exceso de módulos) y duplica pasos en las dos tareas más frecuentes (T1, T4).

### 2.3 Mapa de pantallas del MVP

```
Onboarding (3 pasos: NIF/nombre → actividad y régimen IVA/IRPF → serie de facturas) [MVP-1]
│
├─ Inicio (dashboard + bandeja de tareas)                               [MVP-8]
│
├─ Ingresos
│   ├─ Facturas (filtros: borrador · emitidas · pendientes · vencidas · cobradas)  [MVP-3]
│   │   ├─ Nueva factura (wizard corto) → Vista previa → Emitir
│   │   └─ Detalle factura (PDF, cobros, rectificar)
│   └─ Pendiente de cobro (lista por antigüedad)                       [MVP-6]
│
├─ (+) Acciones rápidas: Foto de ticket · Gasto sin ticket · Factura · Registrar cobro
│
├─ Gastos
│   ├─ Lista (por revisar · confirmados · no deducibles)               [MVP-4]
│   ├─ Captura de ticket (cámara/subida) → Procesando → Revisión OCR    [MVP-5]
│   └─ Detalle gasto (imagen original, historial)
│
├─ Impuestos
│   ├─ IVA del trimestre (estimación + desglose + qué falta)            [MVP-7]
│   └─ IRPF pago fraccionado (estimación) — PENDIENTE reglas fiscales
│
└─ Más
    ├─ Clientes y proveedores (lista, ficha, alta desde NIF)            [MVP-2]
    ├─ Exportaciones (libros registro, CSV/PDF)                         [MVP-9]
    ├─ Ajustes (perfil fiscal, series, reservas %, notificaciones, seguridad) [MVP-1/10]
    └─ Actividad / auditoría (quién cambió qué)                         [MVP-10]
```

### 2.4 Dashboard: jerarquía de información

Orden por prioridad (de arriba a abajo):

1. **"Disponible para ti"** (cifra protagonista) con desglose de una línea: saldo − IVA a apartar − IRPF a apartar.
2. **Próximo plazo fiscal**: "IVA 4T · plazo hasta el 30 de enero · estimación 1.460 €". (Fechas: PENDIENTE de validar en sede AEAT por el experto normativo; una fuente secundaria indica 1–20 de abril/julio/octubre y 1–30 de enero: https://declarando.es/impuestos/declaraciones-trimestrales-autonomos.)
3. **Pendiente de cobro**: total + nº de vencidas + la más antigua.
4. **Bandeja de tareas** (máx. 3 visibles): tickets por revisar, facturas vencidas, datos que faltan para la estimación.
5. **Resumen del trimestre**: facturado · cobrado · gastos deducibles (barras horizontales simples, no gráficos complejos).
6. Actividad reciente (solo desktop o plegada en móvil).

Lo que **no** va en el dashboard del MVP: gráficos de evolución anual, rankings de clientes, KPIs contables (EBITDA, etc.).

### 2.5 Wireframes (low-fi)

**Inicio — móvil (360 px)**

```
┌──────────────────────────────────┐
│ Contelva            4T 2026  (◉) │
├──────────────────────────────────┤
│ Disponible para ti               │
│ 3.240,00 €                       │
│ Saldo 5.580 € − IVA 1.460 €      │
│ − IRPF 880 €   (Estimación) [ⓘ]  │
├──────────────────────────────────┤
│ ⏰ IVA 4T · hasta 30 ene          │
│ Estimación a pagar: 1.460,00 €  >│
├──────────────────────────────────┤
│ Te deben  4.235,00 €             │
│ 2 vencidas · la más antigua 45 d >│
├──────────────────────────────────┤
│ Pendiente de ti (3)              │
│ ▢ 2 tickets por revisar        > │
│ ▢ Factura F-0012 vencida       > │
│ ▢ Falta tu % de IRPF           > │
├──────────────────────────────────┤
│ Este trimestre                   │
│ Facturado  ████████████ 9.800 €  │
│ Cobrado    ████████     6.540 €  │
│ Gastos     ███          2.900 €  │
├──────────────────────────────────┤
│ [Inicio][Ingresos][ + ][Gastos][Impuestos]
└──────────────────────────────────┘
```

**Inicio — desktop (≥1240 px)**

```
┌────────────┬────────────────────────────────────────────────────────────┐
│ Contelva   │ Inicio                                   4T 2026 ▾   (◉)   │
│ [+ Nuevo ▾]├───────────────────┬───────────────────┬────────────────────┤
│            │ Disponible para ti│ IVA 4T (estimado) │ Te deben           │
│ ⌂ Inicio   │ 3.240,00 €        │ 1.460,00 €        │ 4.235,00 €         │
│ ↗ Ingresos │ Saldo 5.580,00    │ hasta 30 ene      │ 2 vencidas         │
│ ↘ Gastos   │ − IVA 1.460,00    │ [Ver desglose]    │ [Ver lista]        │
│ % Impuestos│ − IRPF  880,00    │                   │                    │
│ ────────── ├───────────────────┴───────────────────┼────────────────────┤
│ Contactos  │ Pendiente de ti                       │ Este trimestre     │
│ Exportar   │ ▢ 2 tickets por revisar   [Revisar]   │ Facturado 9.800,00 │
│ Ajustes    │ ▢ F-0012 vencida 45 d     [Reclamar]  │ Cobrado   6.540,00 │
│            │ ▢ Falta tu % de IRPF      [Completar] │ Gastos    2.900,00 │
│            ├───────────────────────────────────────┴────────────────────┤
│            │ Actividad reciente (tabla: fecha · concepto · importe)     │
└────────────┴────────────────────────────────────────────────────────────┘
```

**Captura de ticket (móvil)**

```
┌──────────────────────────────────┐
│ ✕  Foto del ticket         ⚡ Auto│
│ ┌──────────────────────────────┐ │
│ │  ┌ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ┐  │ │
│ │     Encuadra el ticket        │ │
│ │  └ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ┘  │ │
│ └──────────────────────────────┘ │
│ "Bien encuadrado" (aria-live)    │
│ [Subir archivo]   (◯)   [Varios] │
└──────────────────────────────────┘
→ al disparar: miniatura + "Leyendo el ticket…" (skeleton de campos)
  Si >3 s: "Puedes seguir; te avisamos al terminar" [Seguir usando la app]
```

**Revisión OCR (móvil)** — campos de baja confianza resaltados

```
┌──────────────────────────────────┐
│ ←  Revisa el gasto     [🖼 Ticket]│
│ Revisa 2 datos marcados ⚠        │
├──────────────────────────────────┤
│ Proveedor                        │
│ [ Papelería Sol S.L.        ] ✓  │
│ Fecha                            │
│ [ 21/10/2026                ] ✓  │
│ Total                            │
│ [ 48,40 €                   ] ✓  │
│ ⚠ IVA  — no estamos seguros      │
│ [ 21 % · 8,40 €            ▾ ]  │
│   Leído: "8,4O" · Toca para ver  │
│ ⚠ NIF proveedor                  │
│ [ B1234567?                 ]    │
│ Categoría (sugerida)             │
│ [ Material de oficina      ▾ ]  │
│ ▸ Más detalles (pago, notas)     │
├──────────────────────────────────┤
│ [   Confirmar gasto   ]          │
│ Guardar para después             │
└──────────────────────────────────┘
```
Reglas: el resaltado combina **icono + texto + borde** (no solo color, WCAG 1.4.1); al tocar un campo ⚠ se hace zoom en la región de la imagen de la que se extrajo; el foco inicial va al primer campo dudoso; coherencia aritmética (base + IVA = total) validada y explicada si no cuadra. El umbral de confianza y las coordenadas de la región los proporciona el módulo OCR (PENDIENTE contrato con Agente IA/OCR). En desktop: imagen a la izquierda, formulario a la derecha.

**Nueva factura (móvil, 1 pantalla + vista previa)**

```
┌──────────────────────────────────┐
│ ←  Nueva factura    Borrador     │
├──────────────────────────────────┤
│ Cliente                          │
│ [ Buscar o NIF…            ]     │
│ Recientes: (Acme SL) (J. Pérez)  │
│ Concepto                         │
│ [ Diseño web octubre       ]     │
│ Importe (sin IVA)                │
│ [ 1.000,00 €               ]     │
│ IVA 21 % · Retención IRPF 15 %   │
│ (de tu perfil y del cliente) [Cambiar]
│ ─────────────────────────────    │
│ Base          1.000,00 €         │
│ + IVA 21 %      210,00 €         │
│ − Retención 15 % 150,00 €        │
│ Recibirás     1.060,00 €         │
│ + Añadir línea · ▸ Más opciones  │
│   (vencimiento 30 d, notas)      │
├──────────────────────────────────┤
│ [ Ver vista previa ]             │
└──────────────────────────────────┘
→ Vista previa (PDF) → [Emitir factura F-2026-0013]
  Diálogo: "Una vez emitida no se puede editar; si te equivocas
  se corrige con una factura rectificativa." [Emitir] [Volver]
```
(Tipos de IVA/retención y requisitos de contenido de la factura: PENDIENTE del experto fiscal/normativo. Los valores mostrados son ilustrativos.)

**Pendiente de cobro**

```
┌──────────────────────────────────┐
│ ←  Te deben                      │
│ 4.235,00 € · 5 facturas          │
│ [Todas] [Vencidas (2)] [Por vencer]
├──────────────────────────────────┤
│ ● Vencida hace 45 días           │
│ Acme SL · F-0012     1.060,00 € │
│ [Reclamar] [Marcar cobrada]      │
├──────────────────────────────────┤
│ ● Vencida hace 12 días           │
│ J. Pérez · F-0015      605,00 € │
├──────────────────────────────────┤
│ ○ Vence en 5 días                │
│ Beta SL · F-0017     2.570,00 € │
└──────────────────────────────────┘
```
Orden por antigüedad de vencimiento; estado con texto ("Vencida hace 45 días") además del color; "Marcar cobrada" abre hoja con fecha=hoy e importe=pendiente (cobro parcial editable). "Reclamar" genera un email con plantilla editable que **el usuario envía** (no envío automático en MVP).

**IVA del trimestre**

```
┌──────────────────────────────────┐
│ ←  IVA 4T 2026     Estimación    │
│ A pagar (estimado)               │
│ 1.460,00 €   hasta el 30 ene [ⓘ] │
├──────────────────────────────────┤
│ IVA que cobraste en tus facturas │
│   + 2.100,00 €  (10 facturas)  > │
│ IVA que pagaste en gastos        │
│ deducibles                       │
│   −   640,00 €  (23 gastos)    > │
│ ─────────────────────────────    │
│ = 1.460,00 € a pagar a Hacienda  │
├──────────────────────────────────┤
│ ⚠ No incluye todavía:            │
│ · 2 tickets sin revisar (~35 €)  │
│ · 1 gasto sin IVA desglosado     │
│ [Revisar ahora]                  │
├──────────────────────────────────┤
│ ¿Por qué es una estimación? [▸]  │
│ Calculado el 23/10/2026 10:14    │
│ Se presenta con el modelo 303.   │
│ [Exportar para mi gestoría]      │
└──────────────────────────────────┘
```

### 2.6 Respuestas explícitas

**¿Cómo registrar un gasto con los mínimos pasos?** Gasto sin ticket: "+" → "Gasto sin ticket" → **importe** (teclado decimal, `inputmode="decimal"`) → **proveedor** (chips de recientes o autocompletado) → Guardar = **5 toques + importe; 2 campos visibles obligatorios**. Por defecto: fecha = hoy, IVA y categoría = los del último gasto de ese proveedor, método de pago = último usado, deducible = según categoría. Todo editable en "Más detalles" (plegado).

**¿Cómo fotografiar un ticket y confirmarlo?** "+" → "Foto de ticket" → disparar → (OCR en segundo plano, skeleton) → revisar solo campos ⚠ → "Confirmar" = **4 toques** si todo es de alta confianza, **+1–2 por campo dudoso**. Modo "Varios" para ráfaga: se fotografían N tickets y quedan en la bandeja "por revisar" (no bloquea). Si el OCR falla: formulario manual con la imagen adjunta, mensaje "No hemos podido leerlo; complétalo tú, la foto queda guardada". Detección de duplicado (mismo proveedor+fecha+importe): aviso no bloqueante "Parece que ya lo registraste el 21/10 [Ver] [Es otro]".

**¿Cómo mostrar el dinero pendiente de cobro?** Tarjeta en Inicio (total + vencidas + más antigua) y lista ordenada por antigüedad con estado textual. Importe mostrado = **lo que recibirás** (total a cobrar tras retención), con base visible en detalle. PENDIENTE: confirmar con el experto fiscal la fórmula de "total a cobrar".

**¿Cómo explicar el IVA estimado?** "IVA que cobraste − IVA que pagaste = lo que pagas a Hacienda", con enlaces a las facturas/gastos de cada sumando, sección "No incluye todavía" y "¿Por qué es una estimación?" (régimen, gastos pendientes, prorrata, etc. — redacción final con el experto fiscal). Nombre oficial (modelo 303) en segundo plano. Si sale negativo: "Te sale a compensar/devolver" con explicación — PENDIENTE reglas.

**¿Facturado vs disponible?** Tres niveles con nombres fijos en toda la app:
- **Facturado**: suma de facturas emitidas (aunque no cobradas).
- **Cobrado / Saldo**: dinero que realmente ha entrado.
- **Disponible para ti**: saldo − IVA a apartar − IRPF a apartar (estimaciones).
Prefiero "Disponible para ti" a "Tuyo de verdad" (más claro y menos coloquial para un contexto financiero; 071-03 recomienda tono formal en banca) — validar con usuarios. **Problema MVP**: sin integración bancaria no conocemos el saldo real. Propuesta: el usuario introduce opcionalmente su saldo ("¿Cuánto tienes ahora en la cuenta del negocio?") y se recalcula con cobros/pagos registrados; si no lo introduce, se muestra "Cobrado este trimestre − impuestos a apartar" con la etiqueta adecuada. PENDIENTE decisión humana (§3).

**¿Qué en móvil, qué en desktop?** Todo es responsive y usable en móvil (no bloquear funciones), pero se **optimiza**:
- Móvil (prioridad): ver Inicio, foto de ticket y revisión OCR, gasto sin ticket, marcar cobro, factura simple a cliente habitual, reclamar, consultar IVA.
- Desktop (recomendado, con aviso suave en móvil): configuración fiscal completa, facturas con muchas líneas, factura rectificativa, importación masiva/arrastrar varios PDF, revisión trimestral detallada y libros registro, exportaciones, gestión de series, auditoría.

**¿Cómo evitar formularios extensos?**
- Valores por defecto desde perfil fiscal y desde el **último uso** por proveedor/cliente.
- Alta de contacto **desde NIF**: validación de formato y dígito de control en cliente; autocompletar razón social solo si existe fuente fiable (PENDIENTE: no hay API pública abierta verificada hoy para consulta de razón social por NIF; no prometerlo). Reutilizar datos del OCR para crear proveedor nuevo (WCAG 3.3.7 Entrada redundante).
- Divulgación progresiva: "Más detalles"/"Más opciones" plegados.
- Onboarding en 3 pasos con progreso visible; lo no esencial se pide **en contexto** cuando hace falta (p. ej., % IRPF al ver la primera estimación — tarea en bandeja).
- Marcar opcionales, no obligatorios; validación en *blur*; errores accionables (071-02).
- Borrador automático (no perder datos) y prevención de doble envío.

**¿Cómo ayudar sin saturar de alertas?** Ver §2.10.

### 2.7 Sistema de diseño inicial

**Tokens de color (modo claro)** — contrastes calculados hoy con la fórmula WCAG (VERIFICADO por cálculo):

| Token | Valor | Uso | Contraste |
|---|---|---|---|
| `color.text.primary` | #1B1F24 | Texto principal | 16,56:1 sobre #FFF |
| `color.text.secondary` | #57606A | Texto secundario | 6,39:1 / 6,0:1 sobre #F6F8FA |
| `color.bg.surface` / `bg.subtle` | #FFFFFF / #F6F8FA | Fondos | — |
| `color.border.control` | #8C959F | Bordes de inputs (no-texto) | 3,04:1 (≥3:1, WCAG 1.4.11) |
| `color.border.divider` | #D0D7DE | Separadores decorativos | 1,45:1 (solo decorativo) |
| `color.primary` | #0B5FA5 | Acción primaria, enlaces | 6,57:1 (texto blanco sobre él 6,57:1) |
| `color.positive` | #1A7F37 | Cobrado, éxito | 5,08:1; sobre #EAF7EE 4,6:1 |
| `color.negative` | #B42318 | Vencido, error | 6,57:1; sobre #FEF3F2 6,05:1 |
| `color.warning.text` / `.bg` | #7A4E00 / #FFF8E1 | Baja confianza OCR, estimación | 6,78:1 |
| `color.info.bg` | #EAF2FB | Ayudas | primary sobre él 5,82:1 |

Reglas: nunca color como único portador de significado (signo +/−, icono y texto); importes negativos con signo "−" real (U+2212) y texto accesible ("menos 640 euros"). Verde/rojo con iconos para daltonismo.

**Tipografía**: Inter (licencia OFL — SUPUESTO, verificar) o, para no añadir dependencia, Roboto (ya usada por Angular Material) con `font-variant-numeric: tabular-nums` en **todas** las cifras de tablas, totales y KPIs; alineación a la derecha de importes. Escala: 12 (solo metadatos) / 14 / **16 base** (≥16 px en inputs, 071-02) / 20 / 24 / 32 (cifra protagonista). Interlineado 1,5 texto, 1,2 cifras. Soporta zoom 200 % y reflow a 320 px (WCAG 1.4.4/1.4.10).

**Espaciado**: base 4, escala 4/8/12/16/24/32/48 (rejilla de 8 de 045-01). Gutter móvil 16 px.
**Radios**: 4 (inputs), 8 (botones, chips), 12 (tarjetas), 16 (hojas inferiores), full (FAB, avatar).
**Elevación**: 0 (plano por defecto), 1 (tarjetas), 2 (menús/hojas), 3 (diálogos). Preferir bordes a sombras.
**Targets**: mínimo 44×44 px en móvil (045-01), nunca por debajo de 24×24 (WCAG 2.5.8).
**Movimiento**: 150–250 ms; respetar `prefers-reduced-motion`.

**Componentes base**: AppShell (tab bar / rail / sidebar), FAB/menú "+", MoneyAmount (formato único, signo, tabular, a11y), MoneyInput, KpiCard, TaskInboxItem, StatusBadge (texto+icono), ContactPicker (recientes + búsqueda + NIF), DocumentViewer (zoom de imagen/PDF), ConfidenceField (campo OCR con estado ⚠), Stepper corto, BottomSheet, ConfirmDialog para irreversibles, Banner (offline/estimación), Toast con "Deshacer" (solo reversibles), EmptyState, Skeleton, DataTable (desktop, ordenable, accesible), FilterChips.

**Estados**:
- *Carga*: skeleton con la forma del contenido (no spinner a pantalla completa); indicador si >300 ms; mensaje y opción de continuar si >3 s (071-04).
- *Vacío*: explica y propone acción ("Aún no tienes gastos. [Haz foto de un ticket]").
- *Error*: qué pasó + qué hacer + no perder datos ("No se ha guardado. Revisa tu conexión y vuelve a intentarlo. Tus datos siguen aquí.").
- *Éxito*: confirma qué ocurrió ("Factura F-2026-0013 emitida. [Descargar PDF] [Enviar]").
- *Offline*: banner persistente; en MVP permitir **solo captura de foto en cola** (subida al volver la conexión) y lectura de datos ya cargados; nada de emitir facturas offline. PENDIENTE: confirmar viabilidad con Frontend (Service Worker) — si no cabe en MVP, solo banner + bloqueo amable.
- *UI optimista*: sí para marcar tarea vista o cambiar filtros; **no** para emitir factura, registrar cobro, borrar.

**Tono y microcopy**: tú (tuteo), frases cortas, sin jerga; término oficial entre paréntesis la primera vez. Verbos concretos en botones ("Confirmar gasto", "Emitir factura", no "Aceptar"). Nunca culpar ("No hemos podido leer el NIF", no "NIF inválido"). Cifras fiscales siempre con "estimación". Glosario controlado (coordinar con requisitos): Facturado, Cobrado, Te deben, Disponible para ti, IVA a pagar, Gasto deducible.

**Modo oscuro**: **No en el MVP**, pero los tokens se definen semánticos y Angular Material ya genera variables con `light-dark()` y `color-scheme` (VERIFICADO — https://github.com/angular/components/blob/main/guides/theming.md), por lo que activarlo después es barato. Motivo: duplica la QA de contraste y de capturas para un beneficio no prioritario. Paleta oscura preliminar ya comprobada (≥7,4:1 sobre #0D1117 para texto/acentos).

### 2.8 Accesibilidad — objetivo WCAG 2.2 AA [REC]

Checklist mínima específica del producto:
- Formularios: label visible asociado, `autocomplete` (`organization`, `email`, `postal-code`…), errores con `aria-describedby` y resumen enfocable al enviar; no limitar tiempo.
- 2.5.8 / 2.5.7: targets ≥24 px (diseñamos 44); ninguna acción que requiera arrastrar (subir archivos por arrastre siempre con botón alternativo; reordenar con botones).
- 2.4.11: la tab bar fija y los banners no deben tapar el elemento con foco (scroll-padding).
- 3.2.6: "Ayuda" siempre en el mismo sitio (menú avatar/Más).
- 3.3.7: no pedir dos veces datos ya conocidos (proveedor del OCR, datos fiscales del perfil).
- 3.3.8: login sin pruebas cognitivas; permitir pegar contraseña y gestores; si hay 2FA, por app/código copiable (coordinar con Seguridad).
- Cámara: alternativa "Subir archivo" siempre; feedback de encuadre también por texto `aria-live`.
- Tablas de datos con `<th scope>`; importes leídos correctamente por lector de pantalla (probar NVDA + TalkBack + VoiceOver).
- Gráficos: siempre con tabla/valores en texto equivalentes.
- Verificación: axe automático en CI + revisión manual por teclado y lector en cada pantalla clave (coordinar con QA).

### 2.9 Lo que necesito de la librería de componentes (Frontend Angular)

Recomiendo **Angular Material (M3) + CDK** con tema propio por tokens (`mat.theme` + `mat.theme-overrides`, VERIFICADO en la guía de theming citada), en lugar de librerías de terceros, por accesibilidad probada y mantenimiento oficial. Necesito:
- CDK: `a11y` (FocusTrap, LiveAnnouncer, FocusMonitor), `layout` (BreakpointObserver para tab bar/rail/sidebar), `overlay` (bottom sheet, menús), `scrolling` (listas largas).
- Material: form-field, input, autocomplete, select, datepicker con locale es-ES y semana empezando en lunes, chips, bottom-sheet, dialog, snackbar (con acción "Deshacer"), sidenav, toolbar, table + sort + paginator, progress (skeleton propio), badge, tabs.
- Componentes propios (no existen en Material): MoneyAmount/MoneyInput (formato es-ES con `useGrouping:'always'`, entrada con coma decimal, cálculo con decimales exactos — nunca `number` en coma flotante para dinero: coordinar con Backend/Dominio), ConfidenceField, TaskInboxItem, DocumentViewer, tab bar inferior (Material no trae un *bottom navigation* M3 oficial — SUPUESTO, verificar en la versión elegida).
- Cámara: `<input type="file" accept="image/*" capture="environment">` como base (máxima compatibilidad) y `getUserMedia` solo si se quiere guía de encuadre — decisión de Frontend.
- Densidad 0 en móvil; −1/−2 en tablas de desktop.

### 2.10 Presupuesto de notificaciones [REC]

| Prioridad | Ejemplos | Canal | Límite |
|---|---|---|---|
| P1 Fiscal/legal | Plazo trimestral en 7 días y en 2 días | Push/email + Inicio | Siempre (≈8/año) |
| P2 Dinero | Facturas vencidas (agrupadas), cobro parcial | Resumen semanal + Inicio | 1/semana |
| P3 Mantenimiento | Tickets por revisar, datos que faltan | Solo bandeja de Inicio (badge) | Sin push |
| P4 Consejos | Sugerencias de ahorro, novedades | Solo en contexto, descartables | Nunca push |

Reglas: máximo **1 push/día y 3/semana** (P1 aparte); agrupar ("3 facturas vencidas" en una sola); silencio nocturno; cada aviso con acción directa y opción "No avisar de esto"; Ajustes > Notificaciones con controles por tipo. Inspirado en el agrupado semanal de Qonto, evitando su multiplicidad de canales.

---

## 3. Riesgos y preguntas abiertas (decisión humana)

1. **Saldo sin banca en el MVP**: ¿pedimos al usuario su saldo manual para calcular "Disponible para ti", o mostramos solo "cobrado − reservas"? (Afecta a la cifra protagonista del dashboard.)
2. **Nombre de la cifra clave**: "Disponible para ti" vs "Tuyo de verdad" vs "Libre para gastar". Requiere test con 5 autónomos.
3. **% de reserva IRPF**: ¿cálculo por reglas (pago fraccionado) o porcentaje elegido por el usuario (estilo Monzo)? Riesgo de falsa precisión.
4. **Alcance offline**: ¿solo captura en cola o nada en MVP?
5. **Envío de facturas/reclamaciones**: ¿solo plantilla que envía el usuario desde su correo, o envío desde Contelva (implica dominio, deliverability, RGPD)?
6. **Riesgo**: que el usuario confunda estimación con importe oficial y presente mal → etiquetas, fecha de cálculo, "no incluye" y descargo de responsabilidad redactado con legal.
7. **Riesgo**: OCR con confianza mal calibrada → usuarios confirman errores; necesitamos métricas de corrección por campo para ajustar umbrales.
8. **Riesgo de alcance**: el dashboard tiende a crecer; mantener la lista de "no incluido" de §2.4.
9. Accesibilidad legal: confirmar con experto normativo la no aplicabilidad de la Ley 11/2023 (§1.3).

## 4. Qué necesito de otros expertos / conflictos previstos

- **Normativa/Fiscal**: requisitos de contenido de factura, numeración por series, rectificativas y Verifactu (cómo condiciona "emitir" e impide editar); fórmulas de IVA (régimen general, prorrata, recargo de equivalencia, IVA no deducible) y de IRPF (modelo 130, retenciones); fechas oficiales de plazos con URL de la AEAT; vocabulario permitido en lenguaje llano sin inducir a error. **Conflicto previsto**: querrán exponer más campos y términos oficiales; propongo término oficial como subtítulo y campos avanzados plegados.
- **IA/OCR**: contrato de salida por campo `{value, confidence, boundingBox, source}`, umbral de confianza, latencia esperada (para decidir síncrono vs bandeja), detección de duplicados. **Conflicto**: si la latencia es alta, el flujo de 4 toques pasa a "foto ahora, revisar después".
- **Frontend Angular**: confirmar Material M3 + CDK, componente de navegación inferior, Service Worker/offline, formatter único de dinero, presupuesto de rendimiento (LCP del dashboard < 2,5 s en 4G — SUPUESTO). **Conflicto**: coste de componentes propios (tab bar, ConfidenceField, DocumentViewer).
- **Backend/Dominio**: endpoint agregado para el dashboard (una llamada, no N), dinero como decimal exacto, estados de factura (borrador/emitida/cobrada parcial/cobrada/vencida/rectificada), "último uso" por contacto para valores por defecto, registro de auditoría consultable.
- **Seguridad**: autenticación accesible (3.3.8), 2FA usable, confirmación de acciones sensibles sin fricción excesiva. **Conflicto**: timeouts de sesión agresivos vs formularios en curso (WCAG 2.2.1) → borrador automático.
- **Producto/MVP**: si el MVP debe incluir modo oscuro o integración bancaria (cambia el dashboard); priorización de "Varios tickets" y "Reclamar".
- **QA**: incluir en la estrategia axe + pruebas manuales con lector de pantalla y test de usabilidad de las tareas T1–T8.

---

### Fuentes consultadas hoy (2026-10-23)

- FreeAgent: https://support.freeagent.com/hc/en-gb/articles/115001218610 · https://www.freeagent.com/features/dashboard/ · https://freeagent.com/blog/run-tasks-like-clockwork-with-the-tax-timeline
- Monzo: https://monzo.com/business-banking/features/tax-pots · https://community.monzo.com/t/tax-saving-pot/67884
- Qonto: https://qonto.com/en/accounting/receipt-management · https://support-es.qonto.com/hc/en-us/articles/23950934885393 · https://support-es.qonto.com/hc/en-us/articles/23950917134609
- Declarando: https://declarando.es/programa-contabilidad-autonomos · https://declarando.es/impuestos/declaraciones-trimestrales-autonomos
- Holded: https://www.holded.com/es/escaner · https://www.capterra.es/software/153384/holded
- Quipu: https://getquipu.com/blog/mejores-apps-para-guardar-facturas/ · https://getquipu.com/es/digitalizacion-facturas
- Contasimple: https://www.guiadesoftware.com/software/contasimple
- QuickBooks: https://quickbooks.intuit.com/community/taxes-8/estimation-for-quarterly-tax-payment-16466
- Wave: https://support.waveapps.com/hc/en-us/articles/360059848112
- Lunch Money: https://www.retirebeforedad.com/lunch-money-review/ · https://petetheplanner.com/financial-app-review-lunch-money/
- W3C WCAG 2.2: https://www.w3.org/WAI/standards-guidelines/wcag/new-in-22/
- Comisión Europea, EN 301 549: https://digital-strategy.ec.europa.eu/en/policies/web-accessibility-directive-standards-and-harmonisation
- BOE, Ley 11/2023: https://www.boe.es/buscar/act.php?id=BOE-A-2023-11022
- Angular Material theming: https://github.com/angular/components/blob/main/guides/theming.md
- Máster: `D:\DessarolloIA\md_docs\071-usabilidad\01..04`, `045-diseno-visual-asistido-por-ia\01`, `046-mvp-con-ia\01`
