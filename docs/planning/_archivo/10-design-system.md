# 10 · Sistema de diseño

> Proyecto: **Contelva**. Fase: planificación (sin código). Fecha: 2026-10-23.
> Autor: ux-gui (comité). Estado: **pendiente de aprobación humana**.
> Fuentes: `debate/r5-resolucion-coordinador.md`, `debate/r4-seleccion-coordinador.md`, `debate/r3-ux-gui.md`, `debate/r3-frontend-angular.md`, `debate/r2-ux-gui.md`, `debate/r1-ux-gui.md`, `debate/r5-auditoria-fiscal-legal.md` (§3, afirmaciones prohibidas), `debate/r2-fiscal.md` y `debate/r2-legal-seguridad.md` (glosario y textos).

Leyenda: **[REC]** recomendación del comité · **[HUMANA]** requiere aprobación · **VERIFICADO / SUPUESTO / PENDIENTE**. Las pantallas y los flujos están en `09-propuesta-gui-ux.md`. La implementación técnica corresponde a `06-arquitectura-propuesta.md` (sección frontend) y `07-estructura-repositorio.md` (`shared/ui`).

---

## 1. Principios

1. **Una sola fuente de tokens.** Los tokens de este documento se inyectan en Angular Material M3 mediante `mat.theme(..., $overrides)`. Los componentes propios de `ui/` y las directivas de Angular Aria usan esas mismas variables CSS. `mat.theme` genera variables con `light-dark()` y `mat.theme-overrides` las redefine (VERIFICADO: https://github.com/angular/components/blob/main/guides/theming.md). ADR-013.
2. **El significado nunca depende solo del color** (WCAG 1.4.1). Todo estado lleva además un icono y un texto.
3. **Las cifras son lo primero**: dígitos tabulares, alineación a la derecha, un único formateador y la palabra «estimado» en toda cifra fiscal.
4. **Una única forma de hacer cada cosa**: un botón primario por pantalla y un patrón por estado (lección `071-usabilidad/01`, VERIFICADO).
5. **Sin modo oscuro en el MVP**, pero los tokens son semánticos y ya están preparados para tenerlo (§2.6).

---

## 2. Tokens

### 2.1 Color: modo claro

Los contrastes se calcularon el 2026-10-23 con la fórmula de luminancia relativa de WCAG (VERIFICADO por cálculo; script en `debate/r1-ux-gui.md`).

| Token | Valor | Uso | Contraste |
|---|---|---|---|
| `color.text.primary` | #1B1F24 | Texto principal, cifras | 16,56:1 sobre #FFFFFF |
| `color.text.secondary` | #57606A | Texto secundario, metadatos | 6,39:1 sobre #FFFFFF · 6,00:1 sobre #F6F8FA |
| `color.bg.surface` | #FFFFFF | Fondo de tarjetas y páginas | — |
| `color.bg.subtle` | #F6F8FA | Fondos de sección | — |
| `color.border.control` | #8C959F | Bordes de inputs y controles | 3,04:1 (≥3:1 para componentes, WCAG 1.4.11) |
| `color.border.divider` | #D0D7DE | Separadores **solo decorativos** | 1,45:1 (no transmite información) |
| `color.primary` | #0B5FA5 | Acción primaria, enlaces, foco | 6,57:1; texto blanco sobre él: 6,57:1 |
| `color.positive` | #1A7F37 | Cobrado, confirmado, éxito | 5,08:1 · sobre `positive.bg` #EAF7EE: 4,60:1 |
| `color.negative` | #B42318 | Vencido, error, diferencia | 6,57:1 · sobre `negative.bg` #FEF3F2: 6,05:1 |
| `color.warning.text` | #7A4E00 | Campo dudoso, estimación pendiente | 6,78:1 sobre `warning.bg` #FFF8E1 |
| `color.warning.strong` | #9A6700 | Icono o texto de aviso sobre blanco | 4,87:1 |
| `color.info.bg` | #EAF2FB | Ayudas, avisos legales | `color.primary` sobre él: 5,82:1 |
| `color.focus.ring` | #0B5FA5, anillo de 2 px y separación de 2 px | Foco visible | ≥3:1 frente al fondo adyacente |

Reglas:
- Los verdes y rojos siempre van con icono y texto («Cobrada», «Vencida hace 45 días»), por accesibilidad para personas con daltonismo.
- Los importes negativos usan el signo menos U+2212 («−») y llevan un texto accesible («menos 640 euros»).
- No se usan colores escritos a mano: una regla de lint en CI prohíbe hex o rgb fuera del fichero de tokens (coordinado con `12-seguridad-y-pruebas.md`).

### 2.2 Tipografía

| Token | Tamaño / interlineado | Uso |
|---|---|---|
| `type.display` | 32 / 40, peso 600 | Cifra principal («Impuestos a apartar») |
| `type.title` | 24 / 32, 600 | Título de pantalla |
| `type.heading` | 20 / 28, 600 | Encabezado de sección o tarjeta |
| `type.body` | **16 / 24**, 400 | Texto base e inputs (≥16 px evita el zoom de iOS al enfocar; lección `071-usabilidad/02`, VERIFICADO) |
| `type.body-sm` | 14 / 20, 400 | Texto secundario |
| `type.caption` | 12 / 16, 400 | Solo metadatos («Calculado hace 5 s»); nunca contenido esencial |

- **Familia [HUMANA]:** Inter variable **autoalojada** en WOFF2, en un único fichero, con `font-display: swap` y precarga. La licencia OFL está PENDIENTE de confirmar en el repositorio oficial de la fuente.
  - Alternativa: la pila del sistema (`system-ui, -apple-system, "Segoe UI", Roboto, sans-serif`), sin descarga.
  - Descartado: cargarla desde un CDN de terceros, porque amplía la CSP y transfiere la IP del usuario a un tercero (Frontend R2, O-3).
- **Cifras:** `font-variant-numeric: tabular-nums` en todos los importes, tablas, KPIs y totales, alineados a la derecha.
- Zoom al 200 % sin pérdida (WCAG 1.4.4); *reflow* a 320 px (1.4.10); respetar el espaciado de texto de 1.4.12.

### 2.3 Espaciado, radios, elevación y movimiento

| Grupo | Tokens |
|---|---|
| Espaciado (base 4, rejilla de 8; lección `045-.../01`, VERIFICADO) | `space.1`=4 · `space.2`=8 · `space.3`=12 · `space.4`=16 · `space.6`=24 · `space.8`=32 · `space.12`=48. Margen lateral en móvil: 16 |
| Radios | `radius.sm`=4 (inputs) · `radius.md`=8 (botones, chips) · `radius.lg`=12 (tarjetas) · `radius.xl`=16 (hojas inferiores) · `radius.full` (botón «+», avatar) |
| Elevación | `elev.0` plano (por defecto) · `elev.1` tarjetas · `elev.2` menús y hojas · `elev.3` diálogos. Se prefieren bordes a sombras |
| Áreas táctiles | Objetivo de 44×44 px en móvil (lección 045-01); nunca por debajo de 24×24 px (WCAG 2.5.8) |
| Movimiento | 150–250 ms con *ease-out*; con `prefers-reduced-motion` no hay desplazamientos ni animaciones de cifras |
| Densidad | Material: 0 en móvil, −1 en tablas de desktop |
| Puntos de ruptura | `bp.compact` < 600 · `bp.medium` 600–1239 · `bp.expanded` ≥ 1240 (barra inferior, *rail* o barra lateral; ver `09-propuesta-gui-ux.md` §3.4) |

### 2.4 Formato de datos

| Dato | Regla | Evidencia |
|---|---|---|
| Moneda | Un solo pipe `money`: `Intl.NumberFormat('es-ES', {style:'currency', currency:'EUR', useGrouping:'always'})` → «1.234,50 €». `true` equivale a `'always'` | VERIFICADO: con `auto` (el valor por defecto) es-ES da «1234,50 €» y con `'always'` o `true` da «1.234,50 €» (Node 24.22.1); MDN: https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Intl/NumberFormat/NumberFormat |
| Importes en la API | Cadena decimal (`"1234.50"`); el cliente no hace aritmética fiscal | ADR-013, `06-arquitectura-propuesta.md` |
| Entrada de importes | `type="text" inputmode="decimal"`. Se acepta coma decimal y se normaliza a cadena con 2 decimales. El componente no suma | Frontend R2 O-2 |
| Fechas fiscales | `DD/MM/AAAA` en pantalla; `YYYY-MM-DD` en la API; hora de auditoría en `Europe/Madrid` | ADR-013 |
| Porcentajes | «21 %» (con espacio fino no separable) | SUPUESTO (norma tipográfica española) |
| NIF | En mayúsculas y sin espacios; se valida el dígito de control al salir del campo | Fiscal R1 |

### 2.5 Iconografía

Un único set de iconos de línea (Material Symbols, autoalojado; licencia Apache-2.0 PENDIENTE de confirmar). Los iconos decorativos llevan `aria-hidden="true"`; los que transmiten estado van siempre acompañados de texto visible.

### 2.6 Modo oscuro (fuera del MVP)

Paleta oscura preliminar ya comprobada: #E6EDF3 sobre #0D1117 da 16,02:1; los acentos #58A6FF, #3FB950, #FF7B72 y #D29922 dan entre 7,45 y 7,51:1 (VERIFICADO por cálculo). Se activará con `color-scheme: light dark` en una fase posterior. Requiere duplicar la revisión de contraste y las capturas de pantalla.

---

## 3. Componentes

### 3.1 Base: Angular Material, CDK y Aria, envueltos en `ui/` (ADR-013)

| Necesidad | Librería | Notas |
|---|---|---|
| Datepicker | Material | Locale es-ES, semana que empieza en lunes |
| Tabla, ordenación y paginación | Material | Cabeceras `<th scope>`; importes alineados a la derecha |
| Dialog, BottomSheet, Snackbar | Material | El snackbar solo muestra «Deshacer» en acciones no fiscales |
| Combobox, Listbox, Menu | Angular Aria | ContactPicker y menú «+» |
| FocusTrap, LiveAnnouncer, BreakpointObserver, Overlay | CDK | — |

Las features nunca importan `@angular/material` directamente: lo hacen a través de `ui/`. Sin *barrels* que reexporten todo Material, porque romperían el *tree-shaking* (`r5-auditoria-tecnica.md`).

### 3.2 Componentes propios de `ui/`

| Componente | Responsabilidad | Accesibilidad |
|---|---|---|
| `AppShell` | Barra inferior, *rail* o barra lateral según el punto de ruptura; botón «+» | `nav` con `aria-label`; el foco no queda oculto por la barra fija (WCAG 2.4.11, `scroll-padding-bottom`) |
| `QuickAddMenu` («+») | Hacer foto · Subir gasto · Gasto sin ticket · Registrar factura emitida · Registrar cobro | Menú accesible por teclado |
| `MoneyAmount` | Muestra un importe con el pipe `money`, el signo «−» y `tabular-nums`; variante `estimated` que añade la etiqueta | Texto accesible del importe y del signo |
| `MoneyInput` | Valida y normaliza; no calcula | Etiqueta visible; `inputmode="decimal"`; errores con `aria-describedby` |
| `KpiCard` | Cifra, etiqueta, desglose, `calculatedAt` y botón [ⓘ] | Encabezado semántico; el desglose también como texto |
| `BreakdownList` | Sumandos con signo y enlace a sus documentos (IVA, impuestos a apartar) | Lista; el total se anuncia al final |
| `TaskInboxItem` | Tarea de la bandeja con acción directa (como máximo 3 visibles) | Botones con nombre explícito («Registrar presentación del 303 del 3T») |
| `ConfidenceField` | Campo de OCR con estado `ok` / `doubtful` / `fromQr` / `fromAi`, el valor leído y «Ver zona» | Icono, texto y borde; el foco va al primer campo dudoso |
| `TaxLinesField` | N filas {tipo, base, cuota} y comprobación de coherencia visible; plegado cuando hay un solo tipo | Tabla editable con etiquetas por fila |
| `DocumentViewer` | Imagen o PDF con zoom; resalta la región (`boundingBox` relativa 0..1) o muestra la imagen completa si no hay región | Botones +/− como alternativa al gesto de pellizco y al arrastre (WCAG 2.5.7) |
| `CaptureButtons` | «Hacer foto» (`capture`) y «Subir archivo» (sin `capture`, `multiple`) | Dos controles con su propia etiqueta |
| `ContactPicker` | Recientes, búsqueda y alta por NIF | Combobox de Aria |
| `StatusBadge` | Estado de documento (registrada, pendiente, vencida, cobrada, rectificada, anulada) | Siempre con texto visible |
| `ConfirmDialog` | Acciones que no se pueden revertir (registrar presentación, anular) | `alertdialog`; el verbo del botón coincide con la acción |
| `Banner` | Sin conexión, demo, «pendiente de actualización normativa», «en revisión» | `role="status"` o `alert` según la urgencia; no tapa el foco |
| `EmptyState`, `Skeleton`, `Toast`, `FilterChips`, `DataTable` | Ver §4 | — |

### 3.3 Botones y acciones

- **Primario**: uno por pantalla, con un verbo concreto («Confirmar gasto», «Registrar factura», «Guardar presentación»).
- **Secundario** y **terciario** (enlace).
- **Destructivo**: solo para anulaciones y siempre con motivo.
- Mientras se procesa, el botón pasa a `aria-disabled="true"`, muestra «Guardando…» y lo anuncia con `aria-live="polite"`. Los clics repetidos se ignoran. No se usa `disabled` nativo porque saca el botón del orden de foco y no explica qué ocurre (QA R2, O-ux-gui-22). La protección real frente a dobles envíos es la `Idempotency-Key` (ADR-010).
- **«Emitir» no existe en el MVP** (ADR-001).

---

## 4. Estados

| Estado | Patrón | Ejemplo de texto |
|---|---|---|
| **Carga** | *Skeleton* con la forma del contenido. Indicador si tarda más de 300 ms; a partir de 3 s, mensaje y opción de seguir (lección `071-usabilidad/04`, VERIFICADO) | «Leyendo el documento…» → «Puedes seguir; lo tendrás en Por revisar» |
| **Vacío** | Explica qué irá ahí y propone la siguiente acción | «Aún no tienes gastos. [Hacer foto de un ticket]» · Ingresos: «Registra aquí las facturas que emites con tu programa. Contelva no emite facturas en esta versión.» |
| **Error** | Qué ha pasado, qué hacer y que los datos no se han perdido; sin códigos técnicos. Errores de campo al salir de él; resumen enfocable al enviar | «No se ha guardado. Revisa tu conexión y vuelve a intentarlo. Tus datos siguen aquí.» |
| **Éxito** | Confirma qué se ha hecho y ofrece el siguiente paso | «Gasto confirmado. Ya cuenta en tu IVA estimado. [Ver]» |
| **Sin conexión** | Banner fijo; reintento dentro de la sesión con la misma `Idempotency-Key`; sin cola persistente ni *service worker* (ADR-013) | «Sin conexión. No cierres la app hasta que se suba el ticket.» |
| **Conflicto (412)** | Diálogo con la versión actual del servidor | «Esto cambió en otro dispositivo. [Ver la versión actual]» |
| **Duplicado** | Hash idéntico: abre el existente. Factura registrada con el mismo NIF emisor y número: bloqueo con «Es otra factura». Gasto probable: aviso antes de confirmar (ADR-012 bis) | «Parece que ya registraste este gasto el 03/05. [Ver] [Es otro distinto]» |
| **Estimación desactualizada** | Banner en las cifras afectadas | «Estimación pendiente de actualización normativa.» |
| **En revisión** | Cifra marcada cuando la reconciliación detecta una incoherencia | «Estamos revisando este dato.» |
| **Periodo cerrado con cambios** | Aviso de diferencias (`09-propuesta-gui-ux.md` F-07) | «Tus datos del 2T han cambiado desde que lo presentaste…» |
| **Demo** | Banner fijo que no tapa el foco | «Entorno de demostración · datos ficticios · se borra en 24 h · sin validez fiscal» |

Interfaz optimista: **solo** en acciones no fiscales (filtros, ocultar una tarea, marcar un aviso como visto). Nunca en cobros, gastos confirmados, registros de facturas ni presentaciones (lección `071-usabilidad/04`).

---

## 5. Accesibilidad: WCAG 2.2 AA

### 5.1 Marco

- **Objetivo voluntario WCAG 2.2 AA [REC]** (ADR-015).
- Nuevos criterios A/AA de la 2.2: 2.4.11, 2.5.7, 2.5.8, 3.2.6, 3.3.7 y 3.3.8 (VERIFICADO: https://www.w3.org/WAI/standards-guidelines/wcag/new-in-22/).
- **Ley 11/2023** (transpone la Directiva (UE) 2019/882): su art. 2.2 limita el ámbito a determinados servicios para consumidores y su art. 3.3 exime a las microempresas que prestan servicios (VERIFICADO: https://www.boe.es/buscar/act.php?id=BOE-A-2023-11022). La conclusión de que **probablemente no obliga** a Contelva es SUPUESTO compartido con Legal (`04-investigacion-normativa.md`). Se reevalúa si Contelva deja de ser microempresa.
- **EN 301 549**: la versión armonizada es la v3.2.1, basada en WCAG 2.1. La revisión con WCAG 2.2 está PENDIENTE (VERIFICADO: https://digital-strategy.ec.europa.eu/en/policies/web-accessibility-directive-standards-and-harmonisation).
- No se afirma cumplimiento en ningún material.

### 5.2 Requisitos por criterio

| Criterio | Aplicación en Contelva |
|---|---|
| 1.1.1 Contenido no textual | La imagen del ticket tiene un texto alternativo con proveedor y fecha; los gráficos de barras tienen su equivalente en texto |
| 1.3.1 Información y relaciones | Encabezados, listas, tablas con `<th scope>`; etiquetas asociadas |
| 1.4.1 Uso del color | Estados con icono y texto |
| 1.4.3 / 1.4.11 Contraste | Tokens de §2.1 |
| 1.4.4 / 1.4.10 / 1.4.12 | Zoom al 200 %, *reflow* a 320 px, espaciado de texto |
| 2.1.1 Teclado | Todo es operable con teclado, incluidos el `DocumentViewer` y el menú «+» |
| 2.2.1 Tiempo ajustable | Sesión de 30 min de inactividad y 12 h absolutas (ADR-014); aviso 2 min antes con «Seguir conectado»; borradores guardados en el servidor |
| 2.4.3 / 2.4.7 Orden y foco visible | Anillo de foco del token; foco inicial en el primer campo dudoso de la revisión |
| **2.4.11 Foco no oculto** | La barra inferior, los banners y la hoja inferior no tapan el elemento con foco |
| **2.5.7 Movimientos de arrastre** | La subida por arrastre siempre tiene botón; el zoom tiene botones |
| **2.5.8 Tamaño de objetivo** | 44 px como objetivo, 24 px como mínimo |
| **3.2.6 Ayuda consistente** | «Ayuda» siempre en el mismo sitio (menú del avatar o Más) |
| 3.3.1 / 3.3.3 Errores | Mensajes accionables enlazados con `aria-describedby`; resumen enfocable al enviar |
| **3.3.7 Entrada redundante** | No se piden dos veces datos ya conocidos (QR, OCR, perfil, último uso) |
| **3.3.8 Autenticación accesible** | *Passkey* primero; campo TOTP que admite pegar, con `autocomplete="one-time-code"`; se pueden pegar contraseñas y usar gestores; sin pruebas cognitivas ni CAPTCHA de reconocimiento en el acceso ni en la demo |
| 4.1.3 Mensajes de estado | «Guardando…», «Gasto confirmado» y el cambio de cifras se anuncian con `aria-live` |

### 5.3 Verificación

- **Cada PR**: axe con `@axe-core/playwright`. Las violaciones *serious* o *critical* bloquean (`12-seguridad-y-pruebas.md`).
- **Cada release**: pasada manual con NVDA (Windows) y TalkBack (Android) sobre los 5 recorridos principales, con un checklist versionado que cubra 2.4.11, 3.3.7, el anuncio de importes y el orden de foco en la revisión OCR. VoiceOver cuando haya dispositivo disponible (PENDIENTE).
- Pruebas con usuarios: ver `09-propuesta-gui-ux.md` §11.

---

## 6. Checklist de accesibilidad por pantalla (plantilla)

```
[ ] Un único h1 por pantalla y encabezados en orden
[ ] Todos los controles tienen nombre accesible y etiqueta visible
[ ] Orden de foco lógico; el foco no queda bajo la barra o el banner
[ ] Importes leídos como "1.460 euros"; los negativos, con "menos"
[ ] Estados con texto (no solo color)
[ ] Mensajes de estado anunciados (aria-live)
[ ] Funciona a 320 px y con zoom al 200 %
[ ] Áreas táctiles ≥ 24 px (objetivo 44 px)
[ ] Sin arrastre obligatorio
[ ] axe sin violaciones serious/critical
```

---

## 7. Tono, microcopy y glosario

### 7.1 Tono

- **Tuteo**, frases cortas y lenguaje llano. El término oficial va como subtítulo la primera vez («IVA estimado a pagar · modelo 303»).
- Verbos concretos en los botones; nada de «Aceptar» u «OK» en acciones importantes (lección `071-usabilidad/03`, VERIFICADO).
- Nunca se culpa al usuario: «No hemos podido leer el NIF» y no «NIF inválido».
- Formal y prudente cuando se habla de dinero: «puede que necesites», «consulta a tu gestoría», nunca «debes presentar».
- Los errores, en menos de 15 palabras cuando sea posible (lección 071-02).

### 7.2 Glosario de lenguaje llano (controlado; lo revisa Fiscal)

| Término en la UI | Significado | Término técnico o oficial | Nota |
|---|---|---|---|
| **Facturado** | Suma de las facturas emitidas que has registrado, cobradas o no | Ingresos devengados | — |
| **Cobrado** | Dinero que has recibido | Cobros | — |
| **Te deben** | Lo que te falta por cobrar: total − retención − cobros | Cuentas por cobrar | — |
| **Recibirás** | Lo que cobrarás de una factura | Líquido a percibir | — |
| **Retención** | Parte que tu cliente ingresa a Hacienda por ti; es un pago a cuenta de tu IRPF | Retención IRPF | «No la pierdes» |
| **IVA de tus facturas** | IVA del trimestre, aunque no las hayas cobrado | IVA devengado o repercutido | Criterio de devengo |
| **IVA de tus gastos deducibles** | IVA que puedes restar | IVA soportado deducible | — |
| **IVA estimado a pagar** | Resultado positivo del 303 estimado | Resultado de la autoliquidación (303) | Siempre con «estimado» |
| **A compensar** | Resultado negativo del 303 que se resta en el siguiente trimestre | Cuota a compensar | En el 4T: «a compensar o a devolver» |
| **IRPF estimado (pago a cuenta)** | El 130 estimado | Pago fraccionado (modelo 130) | Solo si estás obligado |
| **Colchón para la Renta** | Lo que conviene apartar para la declaración anual | Reserva (no es un impuesto) | Opcional: 20/25/30 %; se calcula por ejercicio |
| **Impuestos a apartar** | IVA + IRPF + colchón + retenciones pendientes de periodos sin presentar | Reservas fiscales | Cifra principal de M1 |
| **Cobrado neto del trimestre** | Cobros − pagos registrados del trimestre, **sin** restar impuestos | — | No es dinero disponible (ver `09` §13.3) |
| **Disponible para ti** (M2) | Saldo declarado − impuestos a apartar − compromisos | — | Siempre con «estimado» y la fecha del saldo; aviso si el saldo tiene más de 7 días |
| **Pendiente de pago** | Importe ya presentado que aún no se ha cargado | Deuda tributaria declarada | Desaparece tras la fecha de cargo |
| **Deducible · Deducible en parte (x %) · No deducible · Por revisar** | Estados de un gasto | `deducible`, `parcial`, `no_deducible`, `pendiente_revision` | El usuario confirma; la app propone |
| **Factura registrada** | Copia de una factura que emitiste con otro programa | Factura emitida (registro) | Nunca «emitir» |
| **Corregir datos copiados** | Arreglar un error de transcripción mientras el periodo está abierto | Revisión con motivo | Se guarda el historial |
| **Rectificativa registrada** | Factura que corrige otra, emitida con tu programa | Factura rectificativa | Por diferencias o por sustitución |
| **Registrar presentación** | Anotar lo que presentaste a Hacienda | `TaxFiling` | Por modelo |
| **Periodo cerrado** | Trimestre cuyo plazo venció o que ya presentaste | Periodo bloqueado | — |
| **Aviso de diferencias** | Tus datos cambiaron después de presentar | Diferencia entre lo declarado y el recálculo | 303: «autoliquidación rectificativa»; 130: «complementaria» si sube o «solicitud de rectificación» si baja (`r5-auditoria-fiscal-legal.md` A-14; URL PENDIENTE en `17-referencias-verificadas.md`) |
| **Estimado** | Cálculo orientativo con tus datos y las reglas vigentes | Estimación | No sustituye a la autoliquidación ni a un asesor |

### 7.3 Textos prohibidos y textos obligatorios

**Prohibidos** en la UI y en el marketing (`r5-auditoria-fiscal-legal.md` §3; ADR-001, ADR-015):
- «Cumple VERI*FACTU», «homologado», «certificado por Hacienda», «software verificado».
- «Libros oficiales», «listo para presentar», «presenta tus impuestos», «sin errores».
- «Tira tus tickets», «digitaliza y olvídate del papel».
- «Evita sanciones», «garantizado», «tu gestor ya no hace falta».
- «Emitir factura» (en el MVP).
- «Disponible» sin «estimado» ni la fecha del saldo; cualquier «a pagar» sin «estimado».
- «Cumple WCAG» o «accesible certificado».

**Obligatorios:**
- En Ingresos: «Contelva no emite facturas en esta versión».
- En la captura: «Guarda el ticket en papel: la foto es una copia».
- En toda cifra fiscal: «Estimado» y «¿Por qué es una estimación?», con la versión de las reglas.
- En la demo: «Entorno de demostración · datos ficticios · sin validez fiscal».

### 7.4 Plantillas de microcopy

| Situación | Texto |
|---|---|
| Ticket sin NIF del titular | «Ticket sin tus datos: cuenta como gasto, pero su IVA no se deduce. [Cómo pedir factura]» |
| Inversión del sujeto pasivo | «Este IVA se suma y se resta a la vez. El efecto es neutro solo si el gasto es 100 % deducible.» |
| Perfil no soportado | «Contelva aún no calcula tu caso (actividad exenta de IVA). Te avisaremos cuando lo haga.» / «Contelva no está pensado para sociedades.» |
| Duplicado de factura registrada | «Ya registraste la factura A-2026-013 de este cliente. [Ver] [Es otra factura]» |
| Plazo cercano (email P1) | «El plazo del 303 del 4T termina el 30 de enero. IVA estimado a pagar: 1.460,00 €. [Ver desglose]» |
| Tras el vencimiento | «¿Presentaste el 130 del 3T? [Sí, registrar] [Aún no]» |
| Reclamar cobro (plantilla editable) | «Hola, [nombre]: te escribo por la factura [número] de [fecha], de [importe], que venció el [fecha]. ¿Podrías confirmarme cuándo se realizará el pago? Gracias.» |

---

## 8. Qué necesita UX de Frontend (coordinación)

- Implementar `ui/` con los componentes de §3.2 sobre Material M3, CDK y Aria; los tokens se inyectan con `mat.theme-overrides`.
- Un pipe `money` único con tests que fijen la salida «1.234,50 €».
- Un lint de tokens: sin colores ni tamaños escritos a mano.
- Tipografía autoalojada.
- Estados de §4 como componentes reutilizables.
- axe en CI y una cobertura E2E de los 5 recorridos (`12-seguridad-y-pruebas.md`).

## 9. Decisiones para aprobación humana

1. Paleta y tokens de §2 (contrastes verificados por cálculo).
2. Tipografía: Inter autoalojada (tras verificar la licencia) o la pila del sistema.
3. Glosario de §7.2, que debe revisar Fiscal antes de M1.
4. Sin modo oscuro en el MVP.

## 10. Observaciones para el coordinador

- La fórmula de «Cobrado neto del trimestre» del glosario (sin restar impuestos) debe coincidir con `08-modelo-dominio-datos.md`; ver `09-propuesta-gui-ux.md` §13.3.
- Las licencias de Inter (OFL) y de Material Symbols (Apache-2.0) están PENDIENTES de confirmar en sus repositorios. Deben añadirse a `17-referencias-verificadas.md`.
