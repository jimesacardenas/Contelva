# R3 — Defensa y revisión · Agente 2: Angular y arquitectura frontend (`frontend-angular`)

Fecha: 2026-10-23. Marcas: **VERIFICADO** (fuente consultada, con URL o ruta), **SUPUESTO**, **PENDIENTE**. Referencias: `r1-*.md` y `r2-*.md` de esta carpeta.

---

## 1. Respuesta a las objeciones recibidas

| ID objeción | Autor | Veredicto | Justificación con evidencia | Cambio aplicado |
|---|---|---|---|---|
| O-arquitectura-dotnet-17 (compresión en cliente) | Arquitectura | ACEPTADA | La rechazan cinco expertos con argumentos coincidentes: original legal y probatorio (Legal D1/D2), hash estable (QA) y entrada de OCR sin degradar (Arquitectura). Yo ya había cambiado de postura en R2 (§3.2). | El cliente sube el original. Solo genera una miniatura local (`URL.createObjectURL`) para dar feedback inmediato. Límite duro de tamaño con aviso; nunca se recomprime en silencio. |
| O-arquitectura-dotnet-18 (BFF sin Duende, alcance) | Arquitectura | ACEPTADA | Arquitectura VERIFICÓ que .NET 10 trae passkeys y TOTP en Identity y que las API con cookie devuelven 401/403 sin redirigir (release notes de ASP.NET Core 10). Duende es comercial. Coincide con mi cambio de R2 (§3.4). | Auth = ASP.NET Core Identity con cookie en el mismo origen y sin IdP externo. Matiz sobre `SameSite` en la fila siguiente. |
| O-arquitectura-dotnet-18, punto 4 (`Strict` viable) | Arquitectura | ACEPTADA PARCIAL | Técnicamente `Strict` es viable sin IdP. Pero E13 prevé emails de plazos con enlaces a la app, y con `Strict` la cookie no viaja en la navegación de nivel superior desde otro sitio: el usuario llegaría "desconectado" desde su correo (comportamiento estándar de `SameSite=Strict`, SUPUESTO por la especificación RFC 6265bis; no releído hoy). La protección CSRF ya la da el antiforgery obligatorio, que Arquitectura exige. | **`SameSite=Lax`** más antiforgery (cookie `XSRF-TOKEN` → cabecera `X-XSRF-TOKEN`) en todos los métodos no seguros. Coincide con Legal (O-legal-25/C10). |
| O-arquitectura-dotnet-19 (importes y fechas) | Arquitectura | ACEPTADA | Era mi propia petición (R1 §2.6, R2 O-5). Arquitectura VERIFICÓ que el OpenAPI 3.1 viene de serie en .NET 10. | Contrato: importes `type: string, format: decimal, pattern ^-?\d+\.\d{2}$` (precios unitarios con 4 decimales); `DateOnly` → `format: date`. El test de contrato de QA falla si aparece un importe `number`. |
| O-fiscal-20 (conservar original byte a byte) | Fiscal | ACEPTADA | Sin digitalización certificada, el justificante legal es el papel, y la copia digital fiel es la evidencia de trabajo (Legal D1/D2, VERIFICADO: https://www.boe.es/buscar/act.php?id=BOE-A-2007-7866). | Original sin tocar, más un derivado generado en el servidor. |
| O-ia-ocr-18 (preprocesado en cliente válido; basta con el derivado) | IA/OCR | ACEPTADA PARCIAL | Acepto que los parámetros del derivado (resolución y calidad) se fijen con el benchmark, y que el servidor normalice siempre sin dar nada por hecho. **Rechazo** "basta con guardar el derivado": (1) QA demuestra que el hash del derivado no es estable entre dispositivos y rompe la deduplicación D3a; (2) Legal y Fiscal piden el fichero tal como lo entrega el dispositivo; (3) la recodificación en cliente no aporta privacidad adicional, porque el servidor ya elimina el EXIF en el derivado que va al OCR (Arquitectura O-9). | Sin preprocesado en cliente. Resolución y calidad del derivado: decisión de IA tras el benchmark, solo en el servidor. |
| O-legal-23 (original y hash sobre el original) | Legal | ACEPTADA | Ver las filas anteriores. | Límite de 15 MB (Legal, QA y Arquitectura coinciden; Producto proponía 10 MB). Ver el conflicto menor en §3. |
| O-legal-24 (requisitos de la cola en IndexedDB) | Legal | ACEPTADA PARCIAL | Los requisitos son correctos. Pero la cola persistente **sale del MVP** (Producto O-22, mi R2 §3.3), así que no aplican al MVP. | Si entra en una fase posterior: borrado al cerrar sesión y tras subir con éxito, caducidad de 7 días, aviso en la política de privacidad y test de QA (O-qa-25). |
| O-legal-25 (telemetría y consentimiento) | Legal | ACEPTADA | Analítica con identificadores en el terminal → consentimiento (art. 22.2 LSSI; SUPUESTO, no releído hoy). | Sentry en el navegador **sin cookies ni identificadores persistentes**: `sendDefaultPii: false`, sin `setUser`, sin seguimiento de sesiones (integración de sesiones de navegador desactivada), sin Session Replay, y `tunnel` por el BFF. Web Vitals agregados por ruta. PENDIENTE: Legal confirma si así queda exento. Si no lo está, el RUM se desactiva hasta añadir un banner de consentimiento; las métricas de laboratorio (Lighthouse CI) se mantienen. |
| O-producto-benchmark-20 (Identity en vez de OIDC) | Producto | ACEPTADA | Igual que O-arquitectura-dotnet-18. | Igual. |
| O-producto-benchmark-21 (subir el original) | Producto | ACEPTADA | Igual que O-arquitectura-dotnet-17. | Límite de 15 MB (no 10 MB). Motivo: las fotos de móviles recientes en máxima resolución pueden superar los 10 MB (SUPUESTO). Prefiero no rechazar capturas legítimas. |
| O-producto-benchmark-22 (cola offline = Should) | Producto | ACEPTADA | Coincide con mi R2 §3.3. Su coste (15–25 h) no compensa en M1. | MVP: reintento dentro de la página con la misma `Idempotency-Key` y estado "pendiente de subir" visible. Cola persistente: **Should en M2**. |
| O-producto-benchmark-24 (sin *push*) | Producto | ACEPTADA | El *push* web exige *service worker*, permisos y servidor de envío. El *service worker* de Angular solo recibe parches de seguridad (VERIFICADO: https://angular.dev/ecosystem/service-workers). | Sin *service worker* ni *push* en el MVP (E13). |
| O-qa-23 (el hash del cliente descuadra) | QA | ACEPTADA | Además, simplifico. | **Se elimina el SHA-256 en el cliente.** El servidor calcula el hash del original y, si ya existe, responde con el documento existente (idempotente). La UI muestra "Ya tenías este ticket [Ver]". Menos código y una única fuente de verdad. |
| O-qa-24 (E2E sin backend) | QA | ACEPTADA | Los E2E sobre mocks no detectan fallos de autorización, concurrencia ni integración (matriz R2-R8 de QA). | MSW solo en tests de componente o integración de Vitest. Los E2E de Playwright corren contra el backend real (Docker Compose en CI, PostgreSQL 18). |
| O-qa-25 (pruebas offline y de contrato) | QA | ACEPTADA PARCIAL | El test de contrato se acepta y aplica ya. El test offline con IndexedDB solo aplica si entra la cola (M2). | MVP: test Playwright `setOffline(true)` → la captura queda "pendiente" → `online` → reintento → un único documento en el servidor (sin IndexedDB, en la misma página). |
| O-ux-gui-16 (`useGrouping: true`) | UX | ACEPTADA | UX lo VERIFICÓ ejecutándolo en Node 24.22.1, y MDN documenta que `true` equivale a `"always"` (https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Intl/NumberFormat/NumberFormat). | Único `MoneyPipe`/formatter con `useGrouping: true` y tests (incluido fast-check). |
| O-ux-gui-17 (dos controles: foto y subir) | UX | ACEPTADA | MDN indica que `capture` tiene disponibilidad limitada y que el sistema puede mostrar su propio selector (VERIFICADO por UX: https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Attributes/capture). Un control por intención mejora además la etiqueta accesible. | «Hacer foto» (`accept="image/*" capture="environment"`) y «Subir archivo» (`accept="image/*,application/pdf" multiple`). En puntero fino (escritorio), «Subir archivo» es el botón primario. |
| O-ux-gui-18 (un solo lenguaje visual) | UX | ACEPTADA | UX VERIFICÓ que `mat.theme` genera variables CSS y `mat.theme-overrides` las redefine (https://github.com/angular/components/blob/main/guides/theming.md). Esto cierra mi SUPUESTO de R1. | Los tokens de UX son la fuente única. Material es la opción por defecto para todo control estándar; Angular Aria solo para patrones que Material no cubre (tab bar inferior, ConfidenceField). Una regla de stylelint prohíbe colores y medidas literales fuera de `tokens.css`. |
| O-ux-gui-22 (dirigida a QA: `disabled` frente a `aria-disabled`) | UX | ACEPTADA | Un `disabled` nativo saca el botón del orden de foco y el lector de pantalla no anuncia el estado. | Botones de envío: `aria-disabled="true"`, texto «Guardando…» anunciado por `aria-live="polite"` y segundo clic ignorado. La protección real es la `Idempotency-Key`. |
| O-ux-gui-23 (dirigida a QA: axe no basta) | UX | ACEPTADA | Las herramientas automáticas no cubren foco, anuncios ni 2.4.11/3.3.7. | Lista manual por pantalla clave en la Definition of Done de frontend (teclado y NVDA o VoiceOver), además del gate de axe. |
| X1 (Arquitectura), X10 (Legal), X6/X7 (UX): E2E y wireframes con emisión; original; 2.000 frente a 2.400 px | Varios | ACEPTADA | Ya cubierto en R2: O-4 y O-14 sobre emisión, y las filas anteriores sobre el original. La resolución deja de ser asunto del frontend. | Flujos de la opción (c) en §2.7. Resolución del derivado: la decide IA en el servidor. |

---

## 2. Propuesta consolidada del área frontend (versión final de R3)

Todo es **nueva recomendación** salvo lo marcado como [REQ], que corresponde al brief o al prompt maestro.

### 2.1 Plataforma y versiones

| Elemento | Decisión | Evidencia |
|---|---|---|
| Angular | **22.x**, la última minor (22.2.3 a 2026-10-14). Soporte activo hasta 2027-06 y LTS hasta 2028-06. Subida a 23 en el trimestre siguiente a su salida (~junio de 2027). | VERIFICADO: https://angular.dev/reference/releases · npm (QA R1) |
| TypeScript / Node | TS >=6.0 <6.1. Node 24 LTS en CI (24.22.1 en uso según UX). | VERIFICADO: https://angular.dev/reference/versions |
| Builder | `@angular/build` (esbuild). Webpack está deprecado en v22. | VERIFICADO (secundaria): https://infoq.com/news/2026/08/angular-v22-released |
| Paquetes | pnpm con lockfile. Toda dependencia nueva se justifica en el PR (necesidad, licencia, último release) [REQ]. | QA DoD §4.8 |

### 2.2 Modelo de programación

- Componentes solo *standalone*, **zoneless** (opción por defecto desde v21) y **OnPush** (opción por defecto en v22). Control flow `@if/@for/@switch`, `@defer` para bloques pesados y `inject()`/`@Service()`. VERIFICADO: https://angular.dev/guide/zoneless · https://blog.ninja-squad.com/2026/06/03/what-is-new-angular-22.0
- **Lecturas** con `httpResource` (estable en v22) desde el cliente generado. **Escrituras** con los servicios `HttpClient` generados.
- **Formularios:** Signal Forms, si el changelog oficial confirma que son estables en 22.x (hoy solo lo dicen fuentes secundarias). **Plan B:** Reactive Forms tipados. Validación al perder el foco y errores accionables (lección 071/02).
- **Sin SSR.** La app es autenticada y no necesita SEO, y SSR añade un servidor Node y complica la CSP.
- **Sin service worker y sin PWA instalable** en el MVP.

### 2.3 Estado

- Signals y **un servicio store por feature**. El estado del servidor vive en `httpResource` y no se copia a los stores.
- NgRx SignalStore solo si una feature lo justifica (por ejemplo, revisión por lotes). Se descarta NgRx Store.
- **El frontend no calcula impuestos ni totales fiscales** [REQ: no duplicar lógica fiscal]. Toda cifra fiscal o de reservas viene del backend con `calculatedAt` e `isStale`.

### 2.4 Interfaz de usuario y sistema de diseño

- **Angular Material + CDK** con los tokens de UX inyectados en `mat.theme(..., overrides)`. Angular Aria solo para patrones sin equivalente en Material. Capa `shared/ui` como fachada: las features no importan `@angular/material` directamente (regla de lint).
- Componentes propios: AppShell (tab bar <600 px, rail 600–1239 px, sidebar ≥1240 px), MoneyAmount, MoneyInput, ConfidenceField, DocumentViewer, TaskInboxItem, EmptyState, Skeleton, ConfirmDialog y SessionExpiryDialog.
- **Fuentes autoalojadas** (WOFF2, una sola familia y licencia OFL PENDIENTE de confirmar), sin CDN de terceros.
- **Accesibilidad:** objetivo WCAG 2.2 AA (UX §2.8) y `aria-disabled` con `aria-live` en los envíos.
- **Descartados:**
  - **PrimeNG:** el soporte de versiones antiguas es de pago (https://npmjs.com/package/primeng-lts) y añadiría un segundo lenguaje visual.
  - **Spartan:** obligaría a adoptar Tailwind v4 y a mantener el código copiado.
  - **Librería 100 % propia:** el mayor coste y el mayor riesgo de accesibilidad.

### 2.5 Estructura y límites

- **Angular CLI** en `apps/web` dentro del monorepo, **sin Nx**. Nx tardó unas 6 semanas en soportar Angular 22 (Nx 23.1.0, 2026-07-13; VERIFICADO: https://newreleases.io/project/npm/nx/release/23.1.0) y no aporta caché ni *affected* al código .NET.
- `core/` (sesión, interceptores, errores, layout), `shared/{ui,format,api}` y `features/` en espejo de los módulos backend: `accounts`, `contacts`, `invoicing` (ingresos registrados y, si se aprueba, proformas), `expenses` (incluida la revisión de OCR), `treasury`, `taxation` y `dashboard`. Notificaciones es solo la bandeja de Inicio.
- Cada feature es lazy por ruta, con `pages/` (contenedores), `components/` (presentacionales), `data/` (store y adaptador del cliente generado) y `model/`. Se aplica el patrón contenedor-presentacional y Clean Architecture **ligera**: sin capas domain/application en el cliente.
- Límites impuestos con **Sheriff** (MIT): una feature no importa otra feature y no hay *barrels* entre capas (lección 026/03). Plan B: `eslint-plugin-boundaries`. PENDIENTE: compatibilidad de Sheriff con TS 6.

### 2.6 Contrato API

- **Orval** (MIT, 8.44.0 en npm según QA) en modo `both` (`httpResource` para lecturas y servicios para escrituras), con esquemas Zod en desarrollo y tests. Se genera desde el OpenAPI 3.1 de `Contelva.Api`. El cliente se versiona y **CI falla si hay diferencias** con el regenerado.
- **Reglas del contrato, coordinadas con Arquitectura (E11):**
  - Importes como string decimal.
  - Fechas fiscales en formato `date` (`YYYY-MM-DD`). Se manejan como string en el cliente, nunca como `Date`.
  - Timestamps en UTC y mostrados en `Europe/Madrid`.
  - `If-Match` y `Idempotency-Key` declarados como parámetros, y `version` en los DTO de lectura.
  - Errores ProblemDetails con `type` estable.
  - Proyecciones con `calculatedAt`/`isStale`.
  - Coordenadas de OCR relativas (0..1) sobre la imagen derivada.
- **Idempotencia:** la clave es un UUID por intención del usuario. Se crea al abrir el formulario o la hoja, se reutiliza en los reintentos y se descarta tras un 2xx o un 422.
- **Concurrencia:** un 412/409 muestra "Este registro ha cambiado; revisa los datos actuales", con los valores del servidor y la opción de reaplicar los cambios del usuario.
- **Estado de procesos asíncronos** (OCR, proyecciones): *polling* con *backoff* (1, 2, 4 y 8 s, máximo 60 s) y refresco al volver el foco a la pestaña. Sin SSE ni WebSockets.

### 2.7 Flujos clave con la opción (c) (E1)

**Captura de gasto:**

1. «Hacer foto» o «Subir archivo».
2. Miniatura local inmediata.
3. Subida **multipart a la API** con XHR para ver el progreso (en v22 HttpClient usa Fetch por defecto y Fetch no da progreso de subida; se usa `withXhr()`). Límite de 15 MB, `Idempotency-Key` y reintento automático de red, con un máximo de 3.
4. Estados visibles: *Subiendo n %* → *Comprobando* (el servidor valida *magic bytes* y, en M2, antivirus) → *Leyendo el ticket* → *Por revisar*. Si tarda más de 3 s, el usuario puede seguir usando la app y le avisamos en la bandeja (lección 071/04).

Sin compresión ni hash en el cliente. El servidor responde de forma idempotente si el fichero es duplicado. La primera vez se muestra el aviso "Guarda el ticket original"; después, una línea fija bajo la miniatura.

**Revisión de OCR:**
- Formulario prerrellenado; solo se resaltan los campos dudosos (icono, texto y borde).
- El DocumentViewer muestra la imagen derivada con zoom sobre la región del campo.
- Siempre hay un paso de confirmación; nunca se confirma solo (IA, pregunta 6).
- Los PDF se muestran como imagen de la primera página (derivada del servidor) y el PDF completo se abre en una pestaña nueva. **Sin pdf.js** en el MVP.

**Ingresos:**
- «Registrar factura emitida»: subida del PDF (QR/OCR o entrada manual), número y fecha de origen, base, tipo y retención. Los totales que se muestran **los devuelve el backend**.
- «Crear proforma», **solo si se aprueba**. PDF generado en el servidor con identificador `PRO-…` y la mención «Documento sin validez como factura». Sin acción «convertir en factura».

**Cobros:** la hoja «Marcar cobrada» recoge la fecha efectiva y el importe (cobro parcial editable), con `Idempotency-Key`.

**Dashboard:** una sola llamada al endpoint de composición (`Contelva.Api` llamando a interfaces `.Contracts`). «Disponible para ti» es `{amount, components[], excluded[], calculatedAt}` y no se calcula en el cliente (E3).

### 2.8 Dinero, fechas y locale

- `LOCALE_ID = 'es-ES'` y `DEFAULT_CURRENCY_CODE = 'EUR'`.
- Un único formatter `Intl.NumberFormat('es-ES', {style:'currency', currency:'EUR', useGrouping:true})` (VERIFICADO por UX), con cifras tabulares y signo «−» real.
- **MoneyInput:** `type="text" inputmode="decimal"`. Acepta coma o punto según es-ES, normaliza a string con 2 decimales y **no opera** con los valores. Tests con fast-check (ida y vuelta entre parseo y formato).
- **Previsualización de proformas:** endpoint del servidor con *debounce* de 300 ms (redondeo por tipo y por factura, Fiscal TC-05).
- **i18n:** solo español. No se marcan textos con `$localize` en el MVP (YAGNI). El microcopy se concentra en componentes de `ui/` y en ficheros de mensajes por feature para facilitar una extracción posterior.

### 2.9 Seguridad (E10)

- **Sesión:** ASP.NET Core Identity con cookie `HttpOnly; Secure; SameSite=Lax` en el mismo origen. **Ningún token en el navegador.**
  - MFA con TOTP o passkeys (obligatoria en M2; desactivada solo en el tenant demo de M1, E5).
  - *Step-up* para exportar todo, cambiar email o MFA y dar de baja la cuenta (Legal).
  - Inactividad de 30 min y máximo absoluto de 12 h. Aviso 2 minutos antes con «Seguir conectado» (WCAG 2.2.1) y autoguardado de borradores en el servidor.
  - Interceptor: un 401 lleva al login conservando la ruta.
- **XSRF:** el mecanismo nativo de HttpClient (cookie `XSRF-TOKEN` → cabecera `X-XSRF-TOKEN` en peticiones no GET al mismo origen), validado por el backend en todos los métodos no seguros (VERIFICADO: https://angular.dev/best-practices/security).
- **CSP** (cabecera emitida por `Contelva.Api`, que sirve `index.html`):

  ```
  default-src 'self'; script-src 'self'; style-src 'self' 'nonce-{n}';
  img-src 'self' blob: data:; font-src 'self'; connect-src 'self';
  frame-ancestors 'none'; object-src 'none'; base-uri 'self'; form-action 'self'
  ```

  - Sin scripts inline en el build (`optimization.styles.inlineCritical: false`).
  - Nonce de estilos inyectado por la API en `ngCspNonce`.
  - Se descarta `autoCsp`, porque tiene sentido con hosting estático puro y aquí `index.html` ya lo sirve la API. PENDIENTE: un spike confirma que Material y CDK funcionan con esta política.
- **Trusted Types** en modo *report-only* durante el MVP.
- `bypassSecurityTrust*` prohibido por regla de lint. El texto de OCR se muestra solo por interpolación.
- **Descargas** mediante URL prefirmada GET de corta duración, o por la API con `Content-Disposition` y `X-Content-Type-Options: nosniff`.

### 2.10 Rendimiento y observabilidad

- **Budgets en `angular.json`:** *initial* con aviso a 400 KB y error a 600 KB; *anyComponentStyle* de 4/8 KB; cada lazy chunk ≤ 150 KB, vigilado en CI.
- **Objetivos en el percentil 75, en móvil:** LCP ≤ 2,5 s, INP ≤ 200 ms y CLS ≤ 0,1 (VERIFICADO: https://web.dev/articles/vitals). Listas paginadas en el servidor.
- **Errores y RUM:** Sentry (o GlitchTip) sin PII ni identificadores persistentes, con `tunnel` por el BFF (O-legal-25). Lighthouse CI para ver tendencias, sin bloquear.

### 2.11 Pruebas frontend (alineadas con QA)

| Nivel | Herramienta | Gate |
|---|---|---|
| Unitario | Vitest (opción por defecto del CLI; Karma está deprecado: https://github.com/karma-runner/karma) y fast-check | `shared/format` y los stores con ≥ 95 % de ramas; resto solo informe (lección 067-02, QA) |
| Componente/integración | Vitest, @testing-library/angular (PENDIENTE: compatibilidad con v22 zoneless) y MSW con los mocks de Orval | Formularios: 100 % de las reglas de validación (lección 065/04) |
| Contrato | Diff del cliente generado; test "importe ≠ number" | Bloquea |
| E2E | Playwright 1.64 contra el **backend real** (Docker Compose). Journeys: alta → registrar factura emitida → cobro → IVA estimado y Disponible; gasto con foto y OCR revisado; proforma con marca de agua (si se aprueba); exportación; 412 de concurrencia; doble clic con la misma `Idempotency-Key`; offline → reintento | Smoke en PR, completo cada noche |
| Accesibilidad | @axe-core/playwright (MPL-2.0) para serious/critical, más una lista manual con teclado y lector de pantalla | Bloquea / DoD |
| Mutación | StrykerJS sobre `shared/format` | Bloquea el release |

### 2.12 Estimación de frontend (para E14)

- **Épica E0-FE de implementación**, 50/70/100 h: shell adaptativo, capa `ui/` con tokens, componentes propios, flujo del cliente OpenAPI, interceptores de sesión, errores e idempotencia, CSP y budgets.
- **No incluye** el trabajo de diseño ni los tests de usabilidad de UX (su épica de 40/60/90 h). Producto debe comprobar que no se cuentan dos veces.
- **Compensación:** quedan fuera del MVP la cola offline, el service worker, el encuadre guiado, el marcado i18n, Trusted Types en modo *enforce*, pdf.js y SSE. Ahorro estimado: 40–60 h (SUPUESTO).

---

## 3. Puntos aún en conflicto y criterios para la Ronda 4

| # | Conflicto | Mi postura final | Criterio de decisión en R4 |
|---|---|---|---|
| K1 | **Proformas en el MVP** (Legal y Arquitectura a favor; Producto y UX en contra) | **No en M1; Could en M2.** Cuestan unas 15–25 h entre frontend y backend (plantilla PDF, numeración `PRO-`, tests de marca de agua). Fiscal advierte del riesgo de que se copien en otra herramienta (r2-fiscal §C1). Además no validan la hipótesis H1 de Producto ("saber cuánto es mío"). | Validación de H1 con usuarios, coste en horas y riesgo legal residual. Si se incluyen, deben cumplirse todas las condiciones de Legal. |
| K2 | **Corrección de facturas registradas**: edición con auditoría mientras el periodo está abierto (Arquitectura) frente a rectificativa registrada (Fiscal) | **Edición con auditoría mientras el periodo está abierto** para errores de **transcripción** (el documento legal es el PDF externo, que no cambia), y bloqueo una vez cerrado. Una rectificativa solo procede si el **emisor** expidió otra factura. En la UI: «Corregir datos» en lugar de «Rectificar». | Que Legal confirme que la auditoría (antes y después) satisface la trazabilidad del art. 29.2.j LGT, y que Fiscal confirme que no se confunde corregir una transcripción con rectificar una factura. |
| K3 | **Guardar solo el derivado** (IA) frente a guardar el original (resto) | Original y derivado (§1). | Valor probatorio (Legal), estabilidad del hash (QA) y coste de almacenamiento, que es menor (Producto R1 §2.5). |
| K4 | **Límite de subida**: 10 MB (Producto) frente a 15 MB (Legal, QA, Arquitectura) | 15 MB. | Medir el tamaño real de las fotos de 3–4 móviles de referencia (spike de 1 h). |
| K5 | **Signal Forms** frente a Reactive Forms | Signal Forms si el changelog oficial los declara estables. | Una verificación en el CHANGELOG de `angular/angular` (PENDIENTE de R1). |
| K6 | **RUM sin consentimiento** | Sentry sin identificadores, con exención PENDIENTE de Legal. | Criterio de la AEPD sobre la exención; si no se aplica, banner de consentimiento o RUM desactivado. |
| K7 | **Recuento de esfuerzo de frontend y UX** (E14) | E0-FE solo de implementación; la épica de UX es de diseño. | Que Producto lo recalcule sin duplicar horas y con los recortes de §2.12. |

No me pronuncio sobre E2, E6, E7, E8, E9 ni E12 más allá de su impacto en la UI: una sola fuente de cifras fiscales, y que el bloqueo de perfiles no soportados se muestre en el *onboarding*.

---

## 4. Decisiones para aprobación humana (área frontend, por prioridad)

1. **Proformas en M1** (K1): recomiendo que no.
2. **Corrección de facturas registradas** (K2): recomiendo edición con auditoría mientras el periodo está abierto, pendiente de validación legal y fiscal.
3. **Alcance del MVP sin offline** (sin cola persistente ni service worker) y **sin encuadre guiado**: recomiendo aceptarlo.
4. **Observabilidad del navegador**: Sentry SaaS en la UE frente a GlitchTip autoalojado, y si se acepta un RUM sin consentimiento (K6).
5. **Límite de 15 MB por fichero** (K4).
6. **Lenguas cooficiales:** ¿hay fecha? Si no la hay, no se marcan los textos en el MVP.
7. **Signal Forms** frente a Reactive Forms tipados, si no hay confirmación oficial de estabilidad (K5).
