# R2 — Crítica cruzada · Agente 3 (UX/GUI) · clave `ux-gui`

Fecha: 2026-10-23. Marcas: **VERIFICADO** (fuente o ejecución de hoy), **SUPUESTO**, **PENDIENTE**. Referencia propia: `r1-ux-gui.md`.

Resumen de postura: apoyo la opción (c) de C1 desde UX y **retiro** mi pantalla "Nueva factura → Emitir" del MVP. Las objeciones más graves que encuentro son una **posible doble contabilización del IVA** en la fórmula de reservas (Fiscal), la **ausencia de horas de UX/accesibilidad** en la estimación (Producto) y varias **contradicciones entre informes** que cambian pantallas: alertas, envío de recordatorios, conservación del original del ticket y alcance de las exenciones.

---

## 1. Objeciones dirigidas

### A fiscal

**O-ux-gui-1 · Posible doble contabilización en `reservaIVA`.**
- Afirmación criticada: «reservaIVA = max(0, resultado(T_actual)) + IVA de facturas emitidas pendientes de cobro (prudencia)» (`r1-fiscal.md` §2.4.C).
- Problema: con criterio de devengo, el IVA de una factura emitida en T **ya está** dentro de `ivaDevengado(T)` y, por tanto, de `resultado(T)`. Sumarlo otra vez lo cuenta dos veces.
  - Ejemplo: en T se emite una sola factura con base 1.000 € e IVA 210 €, todavía sin cobrar, y no hay gastos. `resultado(T)` = 210 €; la fórmula da `reservaIVA` = 210 + 210 = 420 €.
  - La cifra principal del dashboard ("Disponible para ti") quedaría infravalorada en 210 € y el usuario perdería la confianza en ella. Es un error de corrección financiera.
- Propuesta:
  - La prudencia está en **no contar como disponible el dinero no cobrado**, no en reservar dos veces. El saldo solo incluye lo cobrado, y la reserva es el `resultado(T)` completo, que ya incluye el IVA de lo no cobrado. Eso ya es prudente por sí mismo.
  - Si la intención era cubrir facturas de **trimestres ya declarados y aún no cobradas**, ese IVA ya se pagó en un 303 anterior y no debe reservarse de nuevo.
  - Pido a Fiscal que confirme o corrija la fórmula con un caso de prueba `TC-25` (el ejemplo de arriba → reserva 210,00 €).

**O-ux-gui-2 · Alcance de las exenciones (contradicción con Producto).**
- Afirmación: el MVP admite operaciones «exentas por el art. 20 (solo si toda su actividad está exenta, sin prorrata)» (`r1-fiscal.md` §2.1). Producto, en cambio, deja **fuera** las «Actividades exentas (art. 20 LIVA: sanitarias, educativas) y prorrata» (`r1-producto-benchmark.md` §2.1).
- Impacto UX: el *onboarding* necesita una regla única para decidir qué perfiles se bloquean. Mientras no la haya, no puedo cerrar sus pantallas ni sus textos.
- Propuesta: excluir del MVP también la actividad 100 % exenta, por coherencia con el segmento P1 y porque obliga a otra variante de pantallas (sin 303, con una mención legal en cada factura). Decisión humana (§4).

**O-ux-gui-3 · Lenguaje de la cifra fiscal.**
- No es un error, es un refuerzo: acepto la regla «nunca la palabra «a pagar» sin el calificativo «estimado»» (`r1-fiscal.md` §3 R1). Mi wireframe del IVA tenía la línea «= 1.460,00 € a pagar a Hacienda» sin ese calificativo; queda corregida (§3).
- Pido además que el **glosario de UI** (Facturado, Cobrado, IVA estimado, Disponible para ti, Deducible / Deducible en parte / No deducible / Por revisar) sea un artefacto compartido que Fiscal revise. Así los cuatro estados técnicos (`deducible`, `parcial`, `no_deducible`, `pendiente_revision`) se traducen siempre igual.

### A producto-benchmark

**O-ux-gui-4 · Fórmula y nombre de la cifra principal (C5).**
- Afirmación: «"Tu dinero real": una cifra principal = saldo cobrado − IVA repercutido pendiente + IVA soportado deducible − pago fraccionado IRPF estimado − cuota RETA del periodo» (`r1-producto-benchmark.md` §2.3).
- Problemas:
  1. Coexisten tres nombres para la misma idea: «Tu dinero real» (Producto), «Disponible para ti» (yo) y la «reserva» de Fiscal. Esto viola la consistencia de lenguaje de `071-usabilidad/01-heuristicas-rapidas-a11y.md`.
  2. «Saldo cobrado» no es un saldo: sin banca en el MVP, la suma de cobros no descuenta lo que ya has gastado. La cifra puede salir muy por encima del dinero real de la cuenta.
  3. RETA: si el saldo es real (introducido por el usuario), las cuotas ya cargadas ya están descontadas. Restar «la cuota del periodo» completa la descuenta dos veces.
- Propuesta:
  - **Saldo manual opcional** («¿Cuánto tienes hoy en la cuenta del negocio?», con fecha). La app lo actualiza con los cobros y pagos registrados después de esa fecha.
  - `Disponible para ti = saldo − reserva IVA (Fiscal, corregida en O-ux-gui-1) − reserva IRPF − próximas cuotas RETA no cargadas hasta el fin del trimestre (si el usuario configuró su cuota)`.
  - Si no hay saldo manual, **no se muestra la cifra principal**. En su lugar aparece «Impuestos a apartar este trimestre: X €» y una tarea en la bandeja: «Añade tu saldo para ver lo que es tuyo de verdad». Mostrar «cobrado − reservas» con la etiqueta de "disponible" sería engañoso.
  - Nombre único: «Disponible para ti», sujeto a un test con 5 usuarios (lo propongo en R1 §3).

**O-ux-gui-5 · Error factual en el *job* J3.**
- Afirmación: «Antes del día 20 de abril, julio, octubre o enero» (`r1-producto-benchmark.md` §2.1).
- El 4T se presenta del 1 al 30 de enero. VERIFICADO por Fiscal F-IVA-04 y F-IRPF-06 (https://sede.agenciatributaria.gob.es/Sede/todas-gestiones/impuestos-tasas/iva/modelo-303-iva-autoliquidacion_/instrucciones-2026.html).
- Riesgo: este texto acabaría copiado en el microcopy de las alertas. Propuesta: que las fechas salgan **siempre** del calendario versionado del módulo fiscal y nunca se escriban a mano en los textos.

**O-ux-gui-6 · Campos que se confirman tras el OCR.**
- Afirmación: «confirmación de cuatro campos (fecha, proveedor/NIF, total, tipo de IVA)» (`r1-producto-benchmark.md` §2.3).
- Problema: Fiscal establece que sin **NIF del destinatario** y **cuota desglosada** el IVA no es deducible (`r1-fiscal.md` F-FAC-02, R3; RD 1619/2012 art. 7.2). Con solo esos cuatro campos, la app podría deducir IVA de tickets que no lo permiten.
- Propuesta: el usuario sigue revisando 4 campos visibles. El OCR **detecta además** si el documento lleva el NIF del titular. Si no lo lleva, aparece una línea informativa que no exige ningún toque extra: «Ticket sin tus datos: cuenta como gasto, pero su IVA no se deduce. [Cómo pedir factura]». Con esto la métrica de «≤10 s» sigue siendo alcanzable.

**O-ux-gui-7 · La métrica de 10 s debe separar interacción y proceso.**
- Afirmación: «Desde abrir la cámara hasta guardar: Mediana ≤ 10 s» (`r1-producto-benchmark.md` §2.8).
- Con el pipeline asíncrono de IA (`r1-ia-ocr.md` D2), la latencia del proveedor entra en ese tiempo y no depende de la UX.
- Propuesta: dos métricas.
  - **Tiempo de interacción** (toques y edición), con mediana ≤ 10 s.
  - **Latencia de extracción**, con p95 ≤ 8 s (SUPUESTO, a pactar con IA). Por encima de ese umbral, la UI pasa automáticamente a «te avisamos al terminar» y deja seguir usando la app.

**O-ux-gui-8 · Faltan horas de UX en la estimación (C8).**
- La tabla E0–E11 (`r1-producto-benchmark.md` §2.6) no incluye ni el design system, ni los wireframes de alta fidelidad, ni los tests de usabilidad, ni la auditoría manual de accesibilidad. Sin embargo, la diferenciación declarada por el propio Producto es «de experiencia, no de funcionalidad» (§2.3).
- Propuesta: añadir **E12 UX y accesibilidad: 40 / 60 / 90 h** (SUPUESTO):
  - Tokens y la capa `ui/`: ~25 h.
  - Diseño de 8 pantallas clave: ~15 h.
  - 2 rondas de test con 5 usuarios: ~15 h.
  - Auditoría manual con lector de pantalla: ~8 h.

  Las 10–15 h de entrevistas de §2.2 pueden compartirse con la primera ronda.

### A legal-seguridad

**O-ux-gui-9 · Aviso de «conserve el original»: necesario, pero sin fatiga.**
- Afirmación: «Aviso en la interfaz al subir una foto … Test de la presencia del aviso» (`r1-legal-seguridad.md` §3, D2).
- Riesgo: un aviso modal en cada captura se acaba ignorando (ceguera a los banners) y añade un toque al flujo más frecuente.
- Propuesta:
  - Una explicación única en el primer uso de la cámara, con el botón «Entendido».
  - Después, un texto auxiliar fijo y discreto en la pantalla de captura: «Guarda el ticket en papel: la foto es una copia».
  - El mismo texto en los términos de uso y en la ayuda.

  El test de presencia sigue siendo válido porque el texto está siempre en pantalla.

**O-ux-gui-10 · Opción (c): proformas fuera del MVP y registro con QR.**
- Afirmación: la opción (c) «permite … 2) generar **proformas o presupuestos** marcados … "NO ES FACTURA"» (`r1-legal-seguridad.md` §2.1).
- Problemas:
  - Las proformas son una fuente directa del riesgo que Legal reconoce en §5.7 (confundir proforma con factura).
  - Además, en la opción (c) obligan al usuario a escribir la factura **dos veces**: una en la app de la AEAT y otra aquí. Eso va contra WCAG 3.3.7 Entrada redundante (https://www.w3.org/WAI/standards-guidelines/wcag/new-in-22/).
- Propuesta para el MVP:
  - **Sin proformas.**
  - El flujo de Ingresos pasa a ser «Registrar factura emitida»: el usuario sube el PDF generado en su sistema de facturación y se reutiliza el pipeline de IA.
  - Si la factura trae el QR VERI*FACTU, ese QR fija con certeza el NIF, el número, la fecha y el total (`r1-ia-ocr.md` §1.3, D2). La base y el IVA se extraen o se confirman.
  - Toques: «+» → «Factura emitida» → elegir PDF → revisar → Confirmar = **5 toques**.
  - PENDIENTE: verificar que la app gratuita de la AEAT permite descargar el PDF de cada factura. Producto confirma que no exporta datos (`r1-producto-benchmark.md` §1.2).

**O-ux-gui-11 · MFA obligatoria y autenticación accesible (C10).**
- Afirmación: «MFA obligatoria (TOTP o passkeys) … Sesiones cortas con refresh token rotado» (`r1-legal-seguridad.md` §4.2).
- Compatible con WCAG 3.3.8 (VERIFICADO, W3C), con condiciones:
  - Las *passkeys* son el primer método ofrecido.
  - El campo TOTP permite pegar y usa `autocomplete="one-time-code"`.
  - No hay pruebas cognitivas ni CAPTCHA de imágenes.
- «Sesiones cortas» choca con WCAG 2.2.1 (tiempo ajustable) en formularios largos, como el *onboarding* y la revisión del trimestre. Propuesta:
  - Aviso 2 minutos antes de expirar, con «Seguir conectado».
  - Borradores con autoguardado.
  - Valores SUPUESTO: 30 minutos de inactividad y 12 horas de sesión absoluta.
- Con BFF (`r1-frontend-angular.md` §2.11) no hay *refresh token* en el navegador: la duración de la sesión es una política del servidor. Legal debería reformular «refresh token rotado» como «sesión de servidor con rotación del identificador».

**O-ux-gui-12 · Fecha efectiva de pago.**
- Afirmación: el módulo de cobros debe guardar la «fecha efectiva de pago» (RD 238/2026 art. 10; `r1-legal-seguridad.md` §2.3).
- Lo acepto y lo traslado a la UI: la hoja «Marcar cobrada» pregunta «¿Qué día recibiste el dinero?», con hoy por defecto. No se usa «fecha de cobro» a secas, que el usuario podría confundir con el vencimiento.

### A ia-ocr

**O-ux-gui-13 · `BoundingBox` opcional: definir qué hace la UI cuando falta.**
- Afirmación: `ExtractedField{Value, Confidence, Source, BoundingBox?}` (`r1-ia-ocr.md` D1).
- Mi diseño de revisión amplía la zona del ticket de la que sale cada dato. Con `Source=Llm` o `FiscalQr` la caja no existirá.
- Propuesta:
  - Cuando haya caja: Azure siempre la devuelve, y el LLM debería pedirla en el *schema* si el coste lo permite (PENDIENTE).
  - Cuando no la haya: se muestra la imagen completa con zoom por pellizco o por botones (los botones son la alternativa de WCAG 2.5.7) y la etiqueta «Leído del código QR» o «Leído por IA».

**O-ux-gui-14 · Envío automático de recordatorios de cobro.**
- Afirmación: «(b) recordatorios de cobro de facturas vencidas, con envío solo tras activación explícita del usuario» (`r1-ia-ocr.md` D8).
- Que Contelva envíe correos a los **clientes del autónomo** abre varios frentes:
  - Entregabilidad y suplantación: hace falta un dominio remitente y SPF/DKIM.
  - RGPD: son datos de terceros, con Contelva como encargado (`r1-legal-seguridad.md` R3).
  - Coste de E10.
- Choca además con Producto, que deja las alertas por email «después» (§2.4).
- Propuesta MVP: «Reclamar» genera un texto editable y lo abre con `mailto:` o permite copiarlo. **El usuario lo envía** desde su correo. El envío desde Contelva queda para después del MVP.

**O-ux-gui-15 · Duplicado idéntico: «bloquear» sin culpar.**
- Afirmación: «(a) SHA-256 idéntico → se bloquea» (`r1-ia-ocr.md` D3).
- De acuerdo en no crear el duplicado, pero la UI no debe mostrarlo como un error. El texto será «Ya subiste este archivo el 21/10. [Ver gasto]», con navegación al gasto existente (071-03: no culpar al usuario).

**Acuerdo explícito, no objeción:** la IA anticipaba que UX querría auto-confirmar. No es así. Mi R1 ya exige **siempre un toque de confirmación** y resalta solo los campos dudosos. No hay conflicto.

### A frontend-angular

**O-ux-gui-16 · Formato de miles: dejarlo de SUPUESTO y usar `useGrouping: true`.**
- Afirmación: el formato es «SUPUESTO, cubrir con test … `useGrouping:'always'`, PENDIENTE de comprobar el soporte en navegadores» (`r1-frontend-angular.md` §2.8).
- Lo he ejecutado hoy en Node 24.22.1 (V8): `auto` → «1234,50 €»; `true` y `"always"` → «1.234,50 €» (VERIFICADO). MDN documenta que `true` equivale a `"always"` (https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Intl/NumberFormat/NumberFormat).
- Propuesta: decisión de UX **`useGrouping: true`** (booleano, de compatibilidad más amplia que la cadena) en un único pipe `money`, con test. En motores antiguos, el peor caso es volver al formato sin agrupar, que es correcto según la RAE (SUPUESTO).

**O-ux-gui-17 · `capture` en un solo input no garantiza «Foto» frente a «Subir».**
- Afirmación: `<input type="file" accept="image/*,application/pdf" capture="environment">` como único punto de captura (`r1-frontend-angular.md` §2.7).
- MDN marca `capture` como de «disponibilidad limitada», no Baseline. Además, el sistema puede mostrar su propio selector (VERIFICADO: https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Attributes/capture). Combinar `capture` con PDF mezcla dos intenciones distintas en un mismo control.
- Propuesta: **dos controles visibles**.
  - «Hacer foto»: `accept="image/*" capture="environment"`.
  - «Subir archivo»: `accept="image/*,application/pdf"`, sin `capture`.

  Así cada botón tiene una sola intención y una etiqueta clara.

**O-ux-gui-18 · Librería: un único lenguaje visual.**
- Afirmación: «CDK + Angular Aria como base … Angular Material solo para los componentes complejos … capa propia `ui/`» (`r1-frontend-angular.md` §2.4).
- Acepto la capa `ui/` (cambio de postura, §3). El riesgo es mezclar componentes Aria con estilo propio y componentes Material con estilo M3, y acabar con dos sistemas visuales (071-01: «3 estilos diferentes de botones» es justo el antipatrón).
- Frontend marcó como SUPUESTO el modelo de tokens de Material. Lo he consultado en la guía oficial: `mat.theme` genera variables CSS con `light-dark()` y `mat.theme-overrides` las redefine (VERIFICADO: https://github.com/angular/components/blob/main/guides/theming.md).
- Propuesta: mis tokens (`r1-ux-gui.md` §2.7) son la **fuente única**. Se inyectan en `mat.theme(..., $overrides)` y los componentes Aria propios consumen esas mismas variables. Un test visual o de tokens en CI comprueba que no hay colores a mano.

### A arquitectura-dotnet

**O-ux-gui-19 · La consistencia eventual en el dashboard rompe la confianza.**
- Afirmación: se acepta consistencia eventual para «libros registro y estimaciones (`Taxation`), saldo pendiente de facturas, notificaciones y dashboard. La UI debe mostrar "actualizando"» (`r1-arquitectura-dotnet.md` §2.6).
- Problema de UX: si confirmo un gasto y vuelvo al Inicio, espero ver el IVA estimado ya cambiado. Mostrar una cifra antigua en una app financiera se percibe como un error, y la percepción de rapidez depende del feedback inmediato (`071-usabilidad/04`: <100 ms instantáneo; 300 ms–1 s requiere indicador).
- Propuesta:
  - **Leer lo propio tras escribir** (*read-your-writes*): el comando que confirma un gasto, un ingreso o un cobro devuelve la estimación recalculada o un `estimateVersion`, y el dashboard espera a ese valor.
  - Si no es viable, cada cifra fiscal muestra «Calculado hace X s» y un indicador mientras haya eventos pendientes, con un objetivo de retardo p95 ≤ 2 s (SUPUESTO).

**O-ux-gui-20 · `Invoicing` con `Draft → Issued` en el MVP.**
- Afirmación: agregado `Invoice` con «Estado `Draft → Issued` … al emitir se asigna número» (`r1-arquitectura-dotnet.md` §2.2).
- Con la opción (c), el MVP no emite. El módulo de ingresos del MVP registra **documentos externos** con su número y fecha de origen (Legal §2.1). La UI de Ingresos no tendrá «Emitir», solo «Registrar».
- Pido que el backlog separe `RegisterIssuedInvoice` (MVP) de `IssueInvoice` (fase 2). Así la numeración, la cadena de *hash* y el contador transaccional no entran en el camino crítico del MVP. Esto afecta a C8.

### A qa-fiabilidad

**O-ux-gui-21 · El *journey* E2E incluye la emisión.**
- Afirmación: los E2E cubren «alta → emitir factura → cobrar → ver IVA estimado» (`r1-qa-fiabilidad.md` §2.1).
- Debe pasar a ser «alta → registrar factura emitida (PDF/QR) → registrar cobro → ver IVA estimado y Disponible para ti», en coherencia con la opción (c).

**O-ux-gui-22 · El botón deshabilitado como defensa contra el doble clic.**
- Afirmación: «El frontend además deshabilita el botón» (`r1-qa-fiabilidad.md` §2.5).
- Un `disabled` nativo saca el botón del orden de foco y el lector de pantalla no anuncia lo que está pasando.
- Propuesta: usar `aria-disabled="true"` con un estado «Guardando…» anunciado por `aria-live` e ignorar el segundo clic. La protección real sigue siendo la `Idempotency-Key`, de acuerdo con QA.

**O-ux-gui-23 · axe no basta como gate de accesibilidad.**
- Afirmación: el gate de accesibilidad es «axe … serious/critical» (`r1-qa-fiabilidad.md` §2.1).
- Las pruebas automáticas solo detectan una parte de los fallos de WCAG (SUPUESTO; la cobertura exacta varía según la fuente). Los criterios clave de este producto, como el orden de foco, el anuncio de importes, 2.4.11 (foco no oculto bajo la barra inferior) y 3.3.7, requieren revisión manual.
- Propuesta: mantener axe en CI y añadir una **revisión manual antes de cada release** con NVDA y TalkBack sobre T1–T8, más la comprobación de 2.4.11.

**O-ux-gui-24 · Falta un patrón de UI para los 409/412.**
- QA y Arquitectura definen 409/412 por concurrencia, pero no cómo los ve el usuario.
- Propuesta: un diálogo que diga «Esto cambió en otro dispositivo», con las opciones [Ver la versión actual] y [Mantener mis cambios]. La segunda solo aparece en entidades editables (contactos, borradores, gastos no confirmados), nunca en documentos fiscales cerrados.

---

## 2. Contradicciones detectadas entre informes

| # | Contradicción | Informes | Comentario |
|---|---|---|---|
| X1 | Emisión de facturas en el MVP: Arquitectura y QA diseñan y prueban `IssueInvoice`; Legal y Producto proponen (c) | arquitectura §2.2/2.8, qa §2.1/2.5, legal §2.1, producto §2.4 | Es C1. Los backlogs deben separar registro y emisión (O-ux-gui-20/21) |
| X2 | Actividades exentas del art. 20 dentro (Fiscal) o fuera (Producto) del MVP | fiscal §2.1, producto §2.1 | O-ux-gui-2 |
| X3 | Operaciones intracomunitarias: «Fase 2 con prioridad alta» (Fiscal) frente a «Fuera» (Producto) | fiscal §2.1, producto §2.4 | Afecta al mensaje de bloqueo del *onboarding* («aún no» frente a «no») |
| X4 | Alertas en el MVP: «Could, solo dentro de la app» (Producto); *jobs* de plazos y recordatorios de cobro (IA D8); yo propuse push y email | producto §2.4, ia-ocr D8, ux R1 §2.10 | Cambio mi postura (§3.2) |
| X5 | Envío de recordatorios a clientes: desde Contelva (IA) o por el usuario (yo) | ia-ocr D8, ux R1 | O-ux-gui-14 |
| X6 | Conservación del original: Frontend recomprime en el cliente (~2.400 px, JPEG 0,85), mientras IA y QA «guardan el original inmutable» con SHA-256 | frontend §2.7, ia-ocr D2, qa §2.6 | Si el cliente recomprime, el servidor nunca recibe el original. Hay que decidir si se sube el original (más MB y más tiempo en 4G) o se acepta la copia comprimida, que en cualquier caso no sustituye al papel (Legal D2) |
| X7 | Resolución de la imagen: ≤2.000 px (IA) frente a ~2.400 px (Frontend) | ia-ocr D2, frontend §2.7 | Menor; fijar un solo valor |
| X8 | Fórmula del disponible: Producto resta la RETA del periodo y usa el «saldo cobrado»; Fiscal suma el IVA de lo pendiente de cobro | producto §2.3, fiscal §2.4.C | O-ux-gui-1 y O-ux-gui-4 |
| X9 | Sesión: «refresh token rotado» (Legal) frente a BFF sin tokens en el navegador (Frontend) | legal §4.2, frontend §2.11 | O-ux-gui-11, C10 |
| X10 | Plazos de conservación: 6 años por defecto ampliables a 10 (Legal) frente a 4 o 6 años (Fiscal) | legal §2.4, fiscal F-FAC-08 | C7. La UI de baja de cuenta necesita una sola cifra |
| X11 | Precio de Azure DI: Producto lo cita como dato de terceros con decisión tomada; IA lo marca como no confirmado | producto §2.5, ia-ocr §3.1 | Coherente si se trata como SUPUESTO en ambos |

---

## 3. Cambios en mi postura

1. **Retiro «Nueva factura → Emitir» del MVP.** La sustituyo por «Registrar factura emitida» (PDF o QR, o manual) y quito las proformas. En la tarea T3 de mi comparativa, el flujo pasa de 7 toques + importe a **5 toques** (`r1-ux-gui.md` §2.2). El mapa de pantallas cambia: «Ingresos → Registrar factura emitida».
2. **No habrá web push en el MVP.** Los avisos quedan así:
   - P1 (plazo fiscal): por email.
   - El resto: solo en la bandeja de Inicio.
   - El presupuesto pasa a «1 email/semana como máximo más los P1».

   El motivo es alinearme con Producto (alertas *Could*) y evitar el coste del push en iOS, que requiere una PWA instalada (SUPUESTO).
3. **La revisión OCR incluye la detección del NIF del titular** y la línea informativa sobre el IVA no deducible (O-ux-gui-6). Los «4 toques» de T1 siguen valiendo para facturas completas; los tickets sin NIF no suman toques, pero se registran sin deducir el IVA.
4. **Añado el texto fijo «Guarda el ticket en papel: la foto es una copia»** en la pantalla de captura (O-ux-gui-9).
5. **«Disponible para ti» solo se muestra con saldo manual.** Sin saldo, aparece «Impuestos a apartar» (O-ux-gui-4). Incluye las cuotas RETA futuras si el usuario las configura. Es mi respuesta a C5.
6. **Corrijo el microcopy:** «IVA estimado a pagar» en todas las cifras (O-ux-gui-3).
7. **Librería:** acepto la capa `ui/` y Angular Aria de Frontend, con los tokens de UX como fuente única inyectada en Material (O-ux-gui-18).
8. **Formato de dinero:** `useGrouping: true` en lugar de `'always'` (O-ux-gui-16).
9. **Captura:** dos controles en lugar de uno (O-ux-gui-17), coherente con mi R1, que ya mostraba [Subir archivo] aparte.

## 4. Posición sobre los conflictos del coordinador

- **C1:** apoyo (c) desde UX, **sin proformas**, con el registro de facturas por PDF y QR para no duplicar el trabajo. Que esto no convierta a Contelva en SIF sigue PENDIENTE de consulta (Legal H12 es una FAQ, no un criterio vinculante). El anuncio del aplazamiento a 2028 no está en el BOE (Legal P4), así que no cambia nada mientras no se publique.
- **C2:** no es de mi área. Requisito UX: la vista previa y el desglose que ve el usuario deben coincidir al céntimo con el backend, sin cálculo en el cliente (de acuerdo con Frontend §2.3).
- **C3:** un único motor en `Taxation` (catálogo de tipos, calendario y reservas). `Treasury` aporta el saldo; el dashboard compone ambos con un endpoint que devuelve el desglose y `calculatedAt`.
- **C4:** neutral; lo deciden Legal y el benchmark. Requisito UX: medir la «tasa de documentos sin corrección» por proveedor, porque más correcciones suponen más fricción.
- **C5:** ver §3.5 y O-ux-gui-4.
- **C7:** la UI de baja de cuenta necesita **una** cifra y un texto: «Conservaremos tus datos fiscales bloqueados durante N años por obligación legal. Puedes descargarlos ahora».
- **C8:** añadir E12 UX y accesibilidad (40/60/90 h) y quitar `IssueInvoice` del camino crítico (O-ux-gui-8 y O-ux-gui-20).
- **C9:**
  - El usuario demo con credenciales públicas **no puede tener MFA**. Propongo eximirlo: aislado en su tenant, sin datos reales, con reinicio diario y con un banner que no tape el foco (2.4.11).
  - La demo debe arrancar con datos sembrados para que el vídeo del TFM no muestre estados vacíos, aunque esos estados también se diseñan.
- **C10:** BFF + cookie + MFA son compatibles. Condiciones UX: *passkey* primero, campo TOTP que permita pegar, aviso antes de que expire la sesión y autoguardado (O-ux-gui-11).

## 5. Decisiones que deben subir a aprobación humana

1. C1: ¿se aprueba la opción (c) **sin proformas** y con registro de facturas por PDF y QR?
2. C5: ¿la cifra «Disponible para ti» solo aparece con saldo manual, o se acepta otra alternativa?
3. Nombre definitivo de la cifra principal, tras un test con 5 usuarios.
4. ¿Se excluye del MVP la actividad 100 % exenta (art. 20)? (X2)
5. Recordatorios de cobro: ¿los envía el usuario (MVP) o Contelva? (X5)
6. Alertas del MVP: ¿solo bandeja + email P1, sin push? (X4)
7. Original del ticket: ¿se sube el original o la copia comprimida? (X6)
8. ¿Se añade E12 UX y accesibilidad a la estimación?
9. ¿Se exime de MFA al usuario demo del TFM? (C9)
10. Modo oscuro fuera del MVP (mantengo la postura de R1; confirmar).
