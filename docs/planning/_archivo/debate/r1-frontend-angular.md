# R1 — Agente 2: Angular y arquitectura frontend

Fecha de consulta de fuentes: 2026-10-23. Leyenda: **VERIFICADO** (fuente consultada hoy, con URL), **SUPUESTO** (conocimiento previo o inferencia no contrastada hoy), **PENDIENTE** (requiere comprobación o decisión).

Todo lo que sigue es **nueva recomendación** del área frontend. Ni el TFM ni la documentación del máster fijan stack frontend (hallazgo del coordinador en `00-brief-comite.md`). El uso de Angular viene del prompt maestro.

---

## 1. Hallazgos con evidencia

### 1.1 Versión, soporte y toolchain

| Hecho | Estado | Fuente |
|---|---|---|
| Angular **22.x** está en soporte *Active* (publicado el 2026-06-03). El soporte activo termina en 2027-06 y el LTS en 2028-06. | VERIFICADO | https://angular.dev/reference/releases |
| Angular 21.x está en LTS hasta 2027-06 y Angular 20.x hasta 2026-11-28. Las versiones 2–19 ya no tienen soporte. | VERIFICADO | ídem |
| Calendario: 22.3 hacia noviembre de 2026, 22.4 hacia enero de 2027 y **23.0 hacia junio de 2027**. Sale una major cada ~12 meses. `ng update` solo avanza una major cada vez. | VERIFICADO | ídem |
| Angular 22.0 exige **TypeScript >=6.0 <6.1** y **Node ^22.22.3, ^24.15.0 o ^26.0.0**, con RxJS ^7.4. | VERIFICADO | https://angular.dev/reference/versions |
| Node 24 es la línea LTS adecuada para CI y desarrollo. | SUPUESTO, PENDIENTE de confirmar en https://nodejs.org/en/about/previous-releases |
| Angular 22 deja de soportar Node 20 y deprecia el soporte de Webpack. | VERIFICADO (fuentes secundarias) | https://blog.ninja-squad.com/2026/06/03/what-is-new-angular-22.0 · https://infoq.com/news/2026/08/angular-v22-released |

### 1.2 Modelo de programación en Angular 22

- **Zoneless es el comportamiento por defecto en apps nuevas desde v21.** La guía dice textualmente: "Zoneless is the default in Angular v21+". VERIFICADO: https://angular.dev/guide/zoneless
- **OnPush pasa a ser la estrategia por defecto en v22.** La antigua `Default` se llama ahora `Eager`. VERIFICADO (secundaria): ninja-squad e InfoQ (URLs arriba).
- **Signal Forms son estables en v22**, con soporte en Angular Material y Angular Aria. **`resource`, `rxResource` y `httpResource` también son estables** e incorporan `chain()` para peticiones dependientes. VERIFICADO (secundaria): InfoQ y ninja-squad. La página oficial https://angular.dev/guide/forms/signals/overview **no indica el nivel de estabilidad**. Queda PENDIENTE confirmar en el changelog oficial de `angular/angular` antes de fijar Signal Forms en el ADR.
- **`HttpClient` usa Fetch por defecto en v22**, y `withFetch()` queda deprecado. **Con Fetch no hay progreso de subida**, porque `reportProgress` se divide en `reportUploadProgress` y `reportDownloadProgress`. Hace falta `withXhr()` o un XHR directo para mostrar progreso. VERIFICADO (secundaria): ninja-squad. Esto afecta directamente a la subida de tickets (§2.7).
- **`strictTemplates` está activo por defecto en v22.** Hay un nuevo decorador `@Service()`, equivalente a `@Injectable({providedIn:'root'})` y solo compatible con `inject()`. VERIFICADO (secundaria): ninja-squad.
- **Angular Aria** (`@angular/aria`) es un conjunto de directivas *headless* y accesibles para patrones WAI-ARIA: Listbox, Combobox, Menu, Tabs, Tree, Grid y otros. VERIFICADO: https://angular.dev/guide/aria/overview. Su disponibilidad general (GA) en v22 está VERIFICADA (secundaria) en ninja-squad.
- **Service Worker de Angular (`@angular/service-worker`):** la documentación oficial lo describe como "a basic caching utility for simple offline support with a limited featureset". El equipo solo aceptará correcciones de seguridad y recomienda usar APIs nativas del navegador para necesidades avanzadas. La página no menciona Background Sync. VERIFICADO: https://angular.dev/ecosystem/service-workers

### 1.3 Pruebas

- **Vitest es el runner por defecto en proyectos nuevos de Angular CLI**, con jsdom incluido. Karma "is still supported". VERIFICADO: https://angular.dev/guide/testing
- **Karma está deprecado aguas arriba:** "Karma is deprecated and is not accepting new features or general bug fixes". VERIFICADO: https://github.com/karma-runner/karma
- Angular 22 incluye la migración `migrate-karma-to-vitest` y la opción `--isolate`, solo para Vitest. VERIFICADO (secundaria): ninja-squad.
- Lección 065-testing (`D:\DessarolloIA\md_docs\065-testing\02-setup-mapa-de-pruebas-front-vs-back.md`, `04-integracion-front.md`, `05-e2e-asistido-por-ia.md`):
  - Recomienda Vitest, Testing Library y Playwright.
  - Prioriza las consultas `getByRole` > `getByLabelText` > `getByText` > `getByTestId`.
  - Fija objetivos de cobertura del 100 % de funciones en lógica crítica, del 80 % en líneas y ramas, del 100 % en validaciones de formularios y del 90 % en flujos críticos.
  - Propone simular el modo offline con Playwright.

### 1.4 Ecosistema

| Herramienta | Hallazgo | Estado |
|---|---|---|
| **Orval** | Licencia MIT, unas 6,6k estrellas. Cliente Angular con los modos `httpClient`, `httpResource` y `both`; en `both`, las lecturas van por resource y las escrituras por servicio. `httpResource` requiere Angular ≥19.2. Genera Zod con validación en tiempo de ejecución opcional y mocks MSW. | VERIFICADO: https://orval.dev/docs/guides/angular · https://github.com/orval-labs/orval |
| **ng-openapi-gen** | Licencia MIT; genera código "compatible with Angular 16+". No consta soporte de `httpResource`. | VERIFICADO: https://github.com/cyclosproject/ng-openapi-gen |
| **openapi-generator (typescript-angular)** y **NSwag** | No consultados hoy. openapi-generator requiere JVM. La plantilla Angular de NSwag va por detrás en las APIs modernas. | SUPUESTO |
| **Nx** | El soporte de Angular 22 llegó en **Nx 23.1.0 (2026-07-13)**, unas 6 semanas después de la salida de Angular 22, y el de 22.1 en Nx 23.2.0 (2026-09-02). | VERIFICADO (mirror del changelog): https://newreleases.io/project/npm/nx/release/23.1.0 |
| **Sheriff** (softarc) | Licencia MIT. Impone límites de módulo en TypeScript sin dependencias, con CLI propio o mediante el plugin de ESLint. | VERIFICADO: https://github.com/softarc-consulting/sheriff. La compatibilidad con TypeScript 6 está PENDIENTE. |
| **PrimeNG** | El modelo "LTS" es de pago, con licencia anual por desarrollador para usar versiones antiguas parcheadas. La página oficial de LTS da 404 tras la redirección a primeng.dev. | VERIFICADO (parcial): https://npmjs.com/package/primeng-lts. Las condiciones actuales están PENDIENTES. |
| **Spartan/ui** | Llegó a la 1.0 estable con más de 55 componentes y semver; usa una capa *helm* que se copia al proyecto y requiere Tailwind v4. El rango de peers (Angular 21–22) procede de una fuente terciaria. | VERIFICADO (secundaria): https://github.com/spartan-ng/spartan · https://angularindepth.com/article/announcing-spartan-ui-1-0/ |
| **Angular Material/CDK** | No pude confirmar hoy su versión ni su modelo de tokens: la home de material.angular.dev no lo muestra. | SUPUESTO: versiona en paralelo a Angular y su theming M3 se basa en variables CSS. PENDIENTE. |

### 1.5 Seguridad y rendimiento

- **CSP en Angular:** `security.autoCsp` calcula en el build los hashes de los scripts inline y genera una política con `'strict-dynamic'`. Encaja con el hosting estático, pero **solo cubre scripts y no funciona con SSR**. `frame-ancestors` debe ir en una cabecera HTTP. Trusted Types usa las políticas `angular` y `angular#bundler`. La protección XSRF de `HttpClient` usa el patrón cookie `XSRF-TOKEN` → cabecera `X-XSRF-TOKEN`, y el backend debe validarla. VERIFICADO: https://angular.dev/best-practices/security
- **OAuth en apps de navegador:** el borrador IETF ordena los patrones de más a menos seguro: BFF, *token-mediating backend* y cliente OAuth en el navegador. Para aplicaciones sensibles y con datos personales dice que el BFF "is strongly recommended". Su estado es *Internet-Draft* (versión -26 del 2025-12-04, BCP prevista) y debe citarse como trabajo en curso. VERIFICADO: https://www.ietf.org/archive/id/draft-ietf-oauth-browser-based-apps-26.html
- **Core Web Vitals:** el umbral "bueno" en el percentil 75 es **LCP ≤ 2,5 s, INP ≤ 200 ms y CLS ≤ 0,1**. VERIFICADO: https://web.dev/articles/vitals
- Lección 071-usabilidad/04 (`medir-sensacion-de-rapidez.md`):
  - Por debajo de 100 ms la respuesta se percibe instantánea; entre 300 ms y 1 s el retraso es notable y conviene un indicador.
  - Recomienda *skeletons* e interfaz optimista, pero **nunca en procesos críticos**, y siempre con *rollback*.
  - Esto es relevante para emitir facturas: la emisión **no** puede ser optimista.
- Lección 071/02 (`formularios-que-no-pegan.md`) recomienda:
  - Etiquetas siempre visibles y nunca usar el *placeholder* como etiqueta.
  - Validar al perder el foco (*blur*).
  - Mensajes de error accionables y `autocomplete`.
- Lección 098 (`098-.../01-...md`):
  - Aplica la *Scope Rule*: lo transversal va en shared y lo específico en la feature, lo que favorece el lazy loading.
  - Usa *quality gates* con Husky: pre-commit con lint y typecheck, pre-push con tests y build.
  - Fija umbrales de cobertura que bloquean.
- Lección 026/03 (`03-estructura-de-carpetas-en-un-proyecto-clean.md`):
  - El dominio no importa nada de fuera.
  - Evitar *barrels* que crucen capas.
  - Revisar las barreras de import.
  - Aplica al frontend en versión ligera (§2.5).

---

## 2. Propuesta concreta

### 2.1 Versión y toolchain

- **Decisión:** Angular **22.x** (la última minor estable al iniciar), TypeScript 6.0.x, Node 24 LTS en CI (PENDIENTE de confirmar la LTS), pnpm y builder `@angular/build` (esbuild/Vite).
- **Política:** subir de minor cada mes y a **Angular 23 en el trimestre siguiente a su salida (~T3 2027)**, siempre dentro de la ventana de soporte activo.
- **Descartado:** Angular 21. Ya está en LTS, solo recibe parches críticos y su soporte acaba en 2027-06, antes de que el producto madure.

### 2.2 Modelo de componentes y reactividad

- **Decisión:**
  - Solo *standalone*, sin NgModules.
  - Zoneless, el valor por defecto; no instalar `zone.js`.
  - OnPush por defecto.
  - Control flow `@if`/`@for`/`@switch` y `@defer` para bloques pesados (gráficas del dashboard).
  - `inject()` y `@Service()`.
  - Signals para el estado local y derivado.
- **Signal Forms** para los formularios nuevos (alta de gasto, cliente, factura), a condición de cerrar el PENDIENTE de §1.2 sobre su estabilidad oficial. Plan B: Reactive Forms tipados.
- **`httpResource`/`resource`** para lecturas. Las escrituras irán por servicios generados con `HttpClient` (§2.6).
- **SSR/hydration: NO.** La app está detrás de autenticación y no necesita SEO. SSR añade un servidor Node, complejidad de despliegue y riesgo de fuga de datos entre peticiones, además de ser incompatible con `autoCsp`. La landing pública, si existe, irá en un sitio estático aparte.
- **Descartado:** RxJS como modelo principal. RxJS se reserva para flujos de eventos genuinos, como la cola de subidas y los reintentos.

### 2.3 Gestión de estado: lo más simple suficiente

- **Decisión:** **signals y un servicio "store" por feature** (`ExpensesStore` con `signal` privado, `computed` públicos y métodos de comando). El estado del servidor vive en `httpResource`, que actúa como caché por consulta, y no se duplica en stores.
- **Escalado previsto:** introducir `@ngrx/signals` (SignalStore) solo en la feature que lo justifique, por ejemplo una bandeja de revisión OCR con edición por lotes, deshacer y estado compartido entre rutas.
- **Descartado:** NgRx Store (Redux). Su ceremonia (acciones, reducers, efectos) no se justifica en una app CRUD con cálculo fiscal en backend. Además, la lógica de dominio no debe vivir en el cliente.
- **Regla:** el frontend **no calcula impuestos**. Solo muestra los importes que devuelve el backend y, como mucho, previsualizaciones marcadas como "estimación" calculadas por un endpoint del servidor.

### 2.4 Librería de componentes

- **Decisión:** **Angular CDK + Angular Aria como base de comportamiento accesible, Angular Material solo para los componentes complejos** (datepicker, table/sort/paginator, dialog, snackbar) y una capa propia `ui/` (*atoms/molecules* según atomic design) que los envuelve. Los estilos usan **design tokens como variables CSS** que define UX.
  - Las features nunca importan `@angular/material` directamente; usan `ui/`. Así cambiar de librería afecta a un solo sitio.
  - Licencia MIT, mantenida por el equipo de Angular y con versiones alineadas con el framework (SUPUESTO para Material, VERIFICADO para Aria).
  - Accesibilidad trabajada de serie.
- **Descartados:**
  - **PrimeNG:** catálogo amplio, pero su modelo de soporte de pago para versiones antiguas obliga a subir de versión al ritmo de PrimeTek o pagar. Pesa más y su accesibilidad es irregular (SUPUESTO).
  - **Spartan/ui:** es una 1.0 reciente (junio de 2026) y obliga a adoptar Tailwind v4. Con el modelo *copy-in* el mantenimiento del código copiado pasa a ser nuestro. Es una alternativa razonable **si UX elige Tailwind**.
  - **Librería 100 % propia:** es el mayor coste y el mayor riesgo de accesibilidad para un MVP.
- PENDIENTE: medir el coste en bundle de los componentes de Material usados frente a Aria con estilo propio.

### 2.5 Estructura, lazy loading y límites

- **Decisión: Angular CLI dentro del monorepo, sin Nx.** Motivos:
  - El monorepo es mayoritariamente .NET, y Nx no aporta *affected* ni caché útiles para `dotnet`.
  - Nx tardó unas 6 semanas en soportar Angular 22 (VERIFICADO §1.4), lo que añade una dependencia de calendario.
  - Una sola app no necesita librerías publicables.
- Los límites se imponen con **Sheriff** (`@softarc/eslint-plugin-sheriff`, MIT) y angular-eslint. Si Sheriff no soporta TypeScript 6, se usa `eslint-plugin-boundaries` como plan B (PENDIENTE).

```
apps/web/src/app/
  core/            auth (BFF session), http interceptors, error handling, layout shell, config
  shared/
    ui/            design-system wrappers (atoms, molecules), tokens.css
    format/        money, date, NIF pipes (pure, tested)
    api/           GENERATED OpenAPI client (do not edit)
  features/        1:1 with backend modules
    onboarding/    (autónomo profile)
    parties/       (clientes/proveedores)
    invoicing/     (facturas emitidas)
    expenses/      (gastos, tickets, captura)
    ocr-review/
    payments/      (cobros/pagos)
    taxes/         (IVA/IRPF estimados)
    dashboard/
    reports/       (exportaciones)
      <feature>/
        routes.ts            lazy entry (loadChildren)
        pages/               container components (route-level, inject stores)
        components/          presentational (inputs/outputs only)
        data/                <feature>.store.ts, adapters over generated api
        model/               view models, mappers
```

- Reglas de Sheriff (*tags*):
  - `feature:*` puede importar `shared:*` y `core:*` (solo su API pública), pero **nunca otra feature**. La composición entre features se hace por rutas o por eventos del backend.
  - `shared:ui` no importa `shared:api`.
  - `pages` → `data` → `shared/api`. Los `components` presentacionales no inyectan servicios, aplicando el patrón contenedor-presentacional.
  - Sin *barrels* entre capas (lección 026/03).
- **Clean Architecture en el frontend: ligera.** No crear capas domain/application/infrastructure por feature: la lógica de negocio está en backend y triplicar capas en el cliente es complejidad injustificada. La única "inversión" útil es que las páginas dependan del store de la feature y no del cliente generado, para aislar cambios del contrato.
- Todas las features se cargan en lazy por ruta. `@defer` en gráficas y visores PDF.

### 2.6 Cliente API: el contrato como fuente de verdad

- **Decisión: Orval** (MIT) en modo **`both`**: `httpResource` para lecturas y servicios `HttpClient` para escrituras.
  - Genera desde el `openapi.json` que produce el backend.
  - Los esquemas **Zod** validan las respuestas en desarrollo y en tests, para detectar deriva del contrato. En producción la validación es opcional, PENDIENTE de medir su coste.
  - Los **mocks MSW** sirven para tests de integración y para Playwright sin backend.
- **Flujo:**
  1. El backend publica el spec en el build.
  2. `pnpm api:generate` regenera el cliente.
  3. CI falla si el cliente regenerado difiere del versionado (*contract drift check*).
  - El código generado se versiona para que sea revisable y nunca se edita a mano.
- **Descartados:**
  - **ng-openapi-gen:** sencillo y MIT, pero sin soporte de `httpResource` constatado ni de Zod/MSW.
  - **openapi-generator:** requiere JVM y produce código verboso.
  - **NSwag:** acopla la generación al tooling .NET y su plantilla Angular va por detrás (SUPUESTO).
- **Requisito para Backend:** los importes viajan como **string decimal** (por ejemplo `"1234.50"`) o como entero de céntimos, nunca como `number` con decimales. Las fechas fiscales se envían como `"YYYY-MM-DD"` (`format: date`), no como `date-time`. Los `operationId` deben ser estables.

### 2.7 Captura de tickets desde el móvil

- **Captura (MVP):** `<input type="file" accept="image/*,application/pdf" capture="environment">`. Abre la cámara nativa en móvil y el selector de archivos en escritorio. No pide permisos de la app, es accesible y sin dependencias.
  - `getUserMedia` con visor propio (encuadre o detección de bordes) queda **descartado para el MVP** por el coste de permisos, la UI de cámara, las diferencias de iOS Safari y su accesibilidad. Se reevaluará si la tasa de error de OCR lo justifica.
- **Preprocesado en cliente, sin dependencias:**
  - `createImageBitmap` respeta la orientación EXIF (SUPUESTO).
  - Se redimensiona a ~2400 px en el lado largo y se genera un `canvas.toBlob('image/jpeg', 0.85)`.
  - Se calcula un **hash SHA-256** con `crypto.subtle.digest` para detectar duplicados antes de subir.
  - HEIC de iOS: Safari suele entregar JPEG al usar `<input>` (SUPUESTO, PENDIENTE de probar en dispositivo).
  - **Conflicto normativo:** la compresión altera el documento. PENDIENTE de que el agente normativo decida si debe conservarse el **original byte a byte** junto al derivado para OCR. La digitalización certificada que permite destruir el papel exige software homologado (Orden EHA/962/2007, PENDIENTE de verificar en boe.es). La UI no debe afirmar que la foto sustituye al original.
- **Subida directa a almacenamiento de objetos:**
  1. `POST /expenses/uploads` con una `Idempotency-Key` (UUID del cliente) y el hash devuelve una **URL prefirmada PUT** de corta duración, restringida a content-type y tamaño.
  2. El cliente hace PUT con **XHR**, porque con Fetch no hay progreso de subida (§1.2).
  3. `POST /expenses/uploads/{id}/complete` confirma la subida.
  - No se usa subida reanudable (tus/multipart): con ficheros de 1 a 5 MB, reintentar la subida entera es más simple.
- **Cola offline parcial:**
  - Las capturas pendientes se guardan en **IndexedDB**: blob, metadatos y clave de idempotencia.
  - Se reintentan al recibir el evento `online` y al abrir la app.
  - La UI muestra el estado "pendiente de subir / subiendo / en revisión OCR".
  - No se usa Background Sync, porque no está en todos los navegadores (SUPUESTO) y el Service Worker de Angular no lo cubre.
  - El Service Worker de Angular se usa **solo para cachear el app shell**, por estar en mantenimiento mínimo. Si se necesita más, se valora Workbox (PENDIENTE de comprobar su mantenimiento).
- **Estados optimistas:** sí para "ticket capturado" (aparece en la lista como pendiente), con *rollback* visible. **No** para emitir o rectificar facturas ni para confirmar pagos (lección 071/04).

### 2.8 Dinero, fechas y localización es-ES

- `LOCALE_ID = 'es-ES'`, `registerLocaleData(localeEs)` y `DEFAULT_CURRENCY_CODE = 'EUR'`.
- **Importes:**
  - El cliente nunca hace aritmética con `number` para importes que se persisten o declaran.
  - Los totales que se muestran vienen del backend.
  - Para la vista previa al editar líneas de factura, se llama a un endpoint de cálculo con *debounce* o se usa una utilidad decimal en céntimos `bigint` que solo sirve para mostrar y siempre se recalcula en servidor.
  - El formato usa `Intl.NumberFormat('es-ES', {style:'currency', currency:'EUR'})`.
  - Ojo: según CLDR, es-ES no agrupa los miles en números de 4 cifras (`1234,50 €`) (SUPUESTO, cubrir con test). Si UX quiere `1.234,50 €`, se necesita un pipe propio con `useGrouping:'always'`, PENDIENTE de comprobar el soporte en navegadores.
- **Entrada de importes:** `type="text" inputmode="decimal"`, aceptando coma decimal, con normalización a string decimal y validación de 2 decimales.
- **Fechas:** las fechas fiscales (fecha de expedición, de devengo, trimestre) son **`LocalDate` como string ISO**, nunca `Date`, para evitar desfases de zona horaria. Solo los *timestamps* de auditoría usan `date-time` en UTC y se muestran en `Europe/Madrid`. No depender de `Temporal` hasta verificar su soporte (PENDIENTE).
- **i18n:** solo español al inicio. Se prepara a coste bajo:
  - Textos con marcadores `i18n`/`$localize` e IDs explícitos desde el día 1, con `@angular/localize`.
  - Sin ficheros de traducción hasta que exista demanda.
  - Catalán, gallego y euskera se servirían como builds por locale (`/ca/`, `/gl/`, `/eu/`), que es el modelo de compilación por locale de Angular (SUPUESTO: Angular localiza en build; la página consultada no detalla el cambio de idioma en tiempo de ejecución, PENDIENTE).
  - Descartado Transloco u otras soluciones runtime mientras no haya requisito de cambio de idioma en caliente.
  - La terminología fiscal en lenguas cooficiales requiere revisión experta: no es una tarea de traducción automática.

### 2.9 Rendimiento: presupuestos y medición

- **Budgets en `angular.json`** (bytes en bruto, no gzip):
  - *Initial*: aviso a 400 KB y error a 600 KB.
  - *anyComponentStyle*: aviso a 4 KB y error a 8 KB.
  - Cada lazy chunk de feature: ≤ 150 KB, vigilado en CI con un informe de `source-map-explorer` o equivalente.
- **Objetivos de RUM en p75 y móvil** (web.dev): LCP ≤ 2,5 s, INP ≤ 200 ms y CLS ≤ 0,1. Objetivo interno de INP ≤ 150 ms en listas de gastos de hasta 500 filas, con paginación en servidor y sin cargar 5.000 filas.
- **Medición:**
  - Librería `web-vitals` (Google), con *beacon* al backend y exportación por OpenTelemetry o Sentry (lección 068).
  - Lighthouse CI en PR solo como tendencia, sin bloquear por ruido.
  - PENDIENTE de comprobar la licencia y el mantenimiento de `web-vitals`.

### 2.10 Pruebas de frontend

| Nivel | Herramienta | Alcance |
|---|---|---|
| Unitario | **Vitest** (por defecto en CLI) | Pipes de formato (dinero, fecha, NIF), mappers, stores |
| Componente/integración | Vitest + **@testing-library/angular** + MSW (mocks de Orval) | Formularios (100 % de las reglas de validación), flujos de feature con `getByRole` (lección 065/04) |
| Accesibilidad | **axe-core** (en integración y con `@axe-core/playwright`) | 0 violaciones *serious* o *critical* en CI |
| E2E | **Playwright** | 5–8 flujos críticos: alta de gasto con foto, revisión OCR, emisión de factura, cobro, exportación; además, offline y reintento de subida (lección 065/05) |
| Contrato | Drift check del cliente generado y validación Zod en tests | Deriva del API |

- **Descartados:**
  - Karma/Jasmine, deprecado aguas arriba (VERIFICADO).
  - Jest, que no es la opción por defecto del CLI y supondría configurar dos runners.
- Compatibilidad de `@testing-library/angular` con Angular 22 y zoneless: PENDIENTE.
- *Quality gates* (lección 098): pre-commit con lint y typecheck, pre-push con tests y build; en CI, cobertura ≥ 80 % de líneas y ramas en `shared/format` y en los stores.

### 2.11 Seguridad frontend

- **Decisión: patrón BFF.** ASP.NET Core actúa como cliente OIDC confidencial y expone la SPA y la API **en el mismo origen**, con una cookie de sesión `HttpOnly; Secure; SameSite=Lax` (o Strict, a decidir con Seguridad). **Ningún token en el navegador**: ni en `localStorage` ni en memoria.
  - Se apoya en el borrador IETF (§1.5) y en que la app maneja datos fiscales y personales.
  - XSRF con el mecanismo nativo de `HttpClient` y antiforgery de ASP.NET Core.
- **CSP:**
  - `autoCsp` (hash y `'strict-dynamic'`) más cabeceras HTTP para `frame-ancestors 'none'`, `object-src 'none'` y `base-uri 'self'`.
  - `connect-src` incluye el origen del almacenamiento de objetos, por la subida directa.
  - `img-src` admite `blob:` para las previsualizaciones.
  - `style-src`: decidir entre nonce (requiere servir `index.html` dinámico) y `'unsafe-inline'` acotado (PENDIENTE con Seguridad).
- **Trusted Types** se aplican en modo *report-only* y luego en modo *enforce*.
- **Prohibido `bypassSecurityTrust*`**, con regla de lint.
- El texto devuelto por OCR o por IA se trata como no confiable: solo se muestra por interpolación y nunca con `innerHTML`.
- Las previsualizaciones de PDF y de imagen se sirven con `Content-Disposition` y `X-Content-Type-Options: nosniff` desde URLs prefirmadas GET de corta duración.

---

## 3. Riesgos y preguntas abiertas (decisión humana)

1. **Estabilidad oficial de Signal Forms.** Solo la confirman fuentes secundarias. Si resulta ser *developer preview*, ¿aceptamos el riesgo o usamos Reactive Forms tipados? Recomiendo Signal Forms si el changelog oficial confirma que son estables.
2. **Original frente a imagen comprimida del ticket.** Afecta al valor probatorio y al almacenamiento. Lo decide el agente normativo y lo confirma el humano.
3. **Aspecto visual: Material frente a Tailwind/Spartan.** Lo decide UX según el design system. Mi recomendación técnica es CDK/Aria/Material envuelto en `ui/`.
4. **Alcance offline.** Propongo "captura offline + cola" y nada más, sin edición de facturas sin conexión. ¿Se acepta?
5. **Lenguas cooficiales:** ¿en el roadmap con fecha o solo como preparación? Cambia el coste de marcar textos.
6. **Formato de miles en 4 cifras** (`1234,50 €` frente a `1.234,50 €`): decisión de UX con impacto en un pipe propio.
7. **Riesgo de calendario:** Angular 23 (~junio de 2027) traerá *breaking changes*. Hay que reservar capacidad de subida en el roadmap.
8. **Riesgo de dependencia de Orval:** es un proyecto comunitario. Plan B: ng-openapi-gen, con el mismo spec y coste de migración acotado gracias a la capa `data/`.

## 4. Qué necesito de otros expertos / conflictos previstos

- **Backend:**
  - Spec OpenAPI generado en el build con `operationId` estables.
  - Importes como string decimal o céntimos, fechas fiscales como `date`.
  - Problem Details (RFC 9457) con códigos de error estables para mapear a mensajes en español.
  - Endpoint de previsualización de cálculo para que el cliente no duplique la lógica fiscal.
  - Endpoints de subida prefirmada con `Idempotency-Key` y detección de duplicados por hash.
  - Hosting del BFF en el mismo origen.
  - **Conflicto probable:** si Backend prefiere JWT bearer con la SPA en otro origen, me opondré por motivos de seguridad (§2.11).
- **Seguridad:**
  - Validar BFF y cookie `SameSite`, la política CSP para estilos y Trusted Types, y la caducidad y restricciones de las URLs prefirmadas.
  - **Conflicto posible:** una CSP de estilos con nonce obliga a servir `index.html` de forma dinámica, en lugar de estática con CDN.
- **UX/Design system:**
  - Tokens como variables CSS (color, espaciado, tipografía, radios) y librería base.
  - **Conflicto previsto** si UX apuesta por Tailwind/shadcn (Spartan) en lugar de Material/CDK. Es aceptable si se asume el mantenimiento del código copiado.
  - Patrones de error y vacío, formato de importes y uso de optimismo solo en la captura.
- **Normativo/fiscal:** conservación del original del ticket, textos legales en la UI y pantallas que no deben dar a entender que algo "cumple" sin validación.
- **IA/OCR:** contrato del resultado de OCR (campos, confianza por campo) para la UI de revisión humana, con resaltado de campos de baja confianza.
- **DevOps:** Node 24 en CI, pnpm, cachés, Lighthouse CI y despliegue estático del bundle detrás del BFF.
