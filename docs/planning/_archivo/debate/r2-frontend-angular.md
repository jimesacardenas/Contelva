# R2 — Crítica cruzada · Agente 2: Angular y arquitectura frontend (`frontend-angular`)

Fecha: 2026-10-23. Marcas: **VERIFICADO** (fuente consultada, con URL o ruta), **SUPUESTO**, **PENDIENTE**. Las referencias a otros informes usan la ruta `r1-<clave>.md` de esta carpeta.

---

## 1. Objeciones dirigidas

### A ux-gui

**O-frontend-angular-1. La captura con encuadre asistido contradice el alcance técnico del MVP**

- **Afirmación criticada:** el wireframe "Captura de ticket" muestra un visor propio con marco, "⚡ Auto", "Bien encuadrado (aria-live)" y modo "Varios" (`r1-ux-gui.md` §2.5). En cambio, §2.9 del mismo informe dice "`<input type="file" … capture="environment">` como base".
- **Por qué es un riesgo:**
  - El feedback de encuadre en vivo exige `getUserMedia`, un `<video>` propio y detección de bordes en cliente: permisos, diferencias en iOS Safari, consumo de batería y una UI accesible propia.
  - Es la pieza de frontend más cara del MVP y Producto no la ha estimado (`r1-producto-benchmark.md` §2.6, E3 = 50 h probables).
  - Con `capture` se abre la cámara nativa del sistema, que ya es accesible, y el wireframe no aplica.
- **Propuesta:**
  - El MVP usa la cámara nativa (`<input capture>`) y un botón "Subir archivo".
  - "Varios" se implementa como selección múltiple (`multiple`) o como disparos sucesivos que se acumulan en la bandeja "por revisar".
  - El encuadre guiado pasa a post-MVP, condicionado a la métrica de OCR sin corrección (Producto §2.8).

**O-frontend-angular-2. El total "Recibirás 1.060,00 €" no puede calcularse en el navegador**

- **Afirmación criticada:** el wireframe "Nueva factura" muestra base, IVA, retención y total recalculados en vivo (`r1-ux-gui.md` §2.5). En §2.9 se pide "MoneyInput … cálculo con decimales exactos".
- **Por qué es un error:**
  - Fiscal fija el redondeo **por tipo y por factura, no por línea** (`r1-fiscal.md` §2.2.3, TC-05: tres líneas de 0,07 € dan cuota 0,04 € y no 0,03 €).
  - Replicar esa regla en TypeScript duplica la lógica fiscal, que es un requisito existente del brief: "no duplicar lógica fiscal".
  - La duplicación divergirá en cuanto cambie una regla versionada (TC-24).
- **Propuesta:**
  - Endpoint de previsualización (`POST /invoicing/drafts/preview` o equivalente) llamado con *debounce* de 300 ms y cancelable.
  - El cliente muestra "Calculando…" si tarda más de 300 ms (lección 071/04).
  - El MoneyInput solo **valida y normaliza** la entrada (coma decimal, máximo 2 decimales) y la envía como string. No suma.

**O-frontend-angular-3. Las fuentes deben ir autoalojadas**

- **Afirmación criticada:** "Inter (OFL) … o Roboto (ya usada por Angular Material)" (`r1-ux-gui.md` §2.7).
- **Por qué es un riesgo:** cargar fuentes desde Google Fonts obliga a ampliar la CSP (`font-src`/`style-src` a dominios de Google) y transfiere la IP del usuario a un tercero. Hay precedente judicial en la UE (sentencia del LG München, 2022; SUPUESTO, no consultada hoy).
- **Propuesta:** autoalojar una sola familia variable en WOFF2 dentro del bundle (licencia OFL, PENDIENTE de confirmar en el repositorio de la fuente), con `font-display: swap` y precarga de un único peso. Así se cuida también el LCP.

**O-frontend-angular-4. El wireframe "Emitir factura" choca con la opción (c) de Legal y Producto**

- **Afirmación criticada:** el flujo "Vista previa → [Emitir factura F-2026-0013]" (`r1-ux-gui.md` §2.5).
- **Por qué es un riesgo:** si se aprueba la opción (c), el MVP no puede generar ningún documento titulado "Factura" ni con numeración de serie (`r1-legal-seguridad.md` §2.1, condiciones de (c)).
- **Propuesta:** dos flujos distintos en la interfaz:
  - "Registrar factura emitida" (con número y fecha de origen y PDF adjunto).
  - "Crear proforma" (PDF generado en el servidor con marca de agua "Documento sin validez como factura").
  - El E2E verifica que ninguna plantilla contiene "Factura" sin la marca de agua (Legal §3).

### A arquitectura-dotnet

**O-frontend-angular-5. Hay que fijar en el contrato el tipo de dato de `Money`**

- **Afirmación criticada:** "`Money(decimal Amount, Currency Currency)`: solo `decimal`" (`r1-arquitectura-dotnet.md` §2.2). El informe no dice cómo se serializa.
- **Por qué es un riesgo:**
  - System.Text.Json serializa `decimal` como número JSON por defecto (SUPUESTO, conocido).
  - Al parsearlo en el navegador se convierte en `double`, se pierde la representación (`1234.50` → `1234.5`) y se abre la puerta a la aritmética en coma flotante. Fiscal lo prohíbe expresamente ("En Angular, solo cadenas o una librería decimal", `r1-fiscal.md` §2.2.1).
  - Además, el generador OpenAPI de ASP.NET Core probablemente emite `decimal` como `type: number` (SUPUESTO, PENDIENTE de comprobar en .NET 10).
- **Propuesta:**
  - Un `JsonConverter` global que escribe `Money` y los importes como **string decimal canónico** (`"1234.50"`).
  - Un *schema transformer* de OpenAPI que los declara `type: string, pattern: ^-?\d+\.\d{2}$`.
  - Un test de contrato (QA, capa "Contrato") que falla si aparece un importe como `number`.

**O-frontend-angular-6. Concurrencia optimista: hay que declarar `ETag`/`If-Match` en el OpenAPI y exponer la versión**

- **Afirmación criticada:** "se expone como `ETag` y se exige `If-Match` … 412/409" (`r1-arquitectura-dotnet.md` §2.8).
- **Por qué es un hueco:** si `If-Match` no aparece como parámetro de cabecera en el spec, el cliente generado (Orval) no lo tipa. Cada llamada tendría que añadirlo a mano, que es justo el tipo de deriva que el contrato debe impedir.
- **Propuesta:**
  - Declarar `If-Match` como parámetro *required* en los comandos de edición.
  - Devolver también `version` en el cuerpo del DTO de lectura, para no depender de leer cabeceras desde `httpResource`.
  - Usar ProblemDetails con un `type` estable para 409 y 412. La UI muestra "Alguien cambió este registro; revisa los datos actuales", con los valores del servidor.

**O-frontend-angular-7. La consistencia eventual necesita un marcador explícito en los DTO**

- **Afirmación criticada:** "La UI debe mostrar 'actualizando' si hay retardo (conflicto con Frontend)" (`r1-arquitectura-dotnet.md` §2.6).
- **Por qué es un hueco:** la UI no puede inferir el retardo. UX además exige "Calculado el 23/10/2026 10:14" (`r1-ux-gui.md`, IVA del trimestre).
- **Propuesta:**
  - Las proyecciones (estimaciones, saldo pendiente, dashboard) incluyen `calculatedAt` (UTC) y `isStale` o `pendingEvents`.
  - El frontend vuelve a consultar con *backoff* mientras `isStale = true` (máximo 3 veces) y luego muestra "Se actualizará en breve".
  - No me opongo a la consistencia eventual. Respondo además a la previsión de Arquitectura: **no pido** un endpoint "guardar y emitir", pero sí **un endpoint de composición del dashboard** en `Contelva.Api`, como ya proponen ellos.

**O-frontend-angular-8. `Idempotency-Key`: falta definir quién la genera y cuándo**

- **Afirmación criticada:** "cabecera `Idempotency-Key` obligatoria en comandos con efectos no repetibles" (`r1-arquitectura-dotnet.md` §2.8; QA §2.5).
- **Por qué es un hueco:** si el cliente genera una clave nueva en cada reintento, la idempotencia no protege de nada.
- **Propuesta (contrato front):**
  - La clave es un UUID que se crea **por intención del usuario**: al abrir el formulario o la hoja "Marcar cobrada".
  - Se reutiliza en todos los reintentos de esa intención y se descarta tras un 2xx o un 422.
  - La cabecera se declara en el OpenAPI para que Orval la tipe.
  - Si llega un 409 "en curso", el cliente reintenta con la misma clave tras 1 s.

### A legal-seguridad

**O-frontend-angular-9 (C10). "Refresh token rotado" contradice el BFF; la MFA es compatible**

- **Afirmación criticada:** "OIDC … **MFA obligatoria** … Sesiones cortas con *refresh token* rotado" (`r1-legal-seguridad.md` §4.2).
- **Por qué es un error:** los *refresh tokens* en el navegador son el patrón de "cliente OAuth en el navegador", que el borrador IETF sitúa como el menos seguro. Para aplicaciones con datos personales o financieros recomienda un BFF, donde ningún token llega al navegador (VERIFICADO: https://www.ietf.org/archive/id/draft-ietf-oauth-browser-based-apps-26.html; trabajo en curso, versión -26).
- **Propuesta (respuesta a C10):** la MFA y el BFF **encajan sin conflicto**. La MFA se resuelve en el login, y después hay una cookie de sesión `HttpOnly; Secure; SameSite=Lax` en el mismo origen, con:
  - Caducidad por inactividad (p. ej. 30 min) y absoluta (p. ej. 12 h).
  - Reautenticación (*step-up*) para acciones sensibles, como cambiar el perfil fiscal o exportar todo.
  - Rotación del identificador de sesión al iniciar sesión.

  En el MVP ni siquiera hace falta un proveedor OIDC externo: ASP.NET Core Identity con autenticación por cookie y TOTP en el mismo origen **es** el BFF más simple posible. Hay que evitar el modo *bearer token* de los endpoints de Identity (SUPUESTO: `MapIdentityApi` admite modo cookie; PENDIENTE de comprobar en .NET 10).
- **Accesibilidad (WCAG 2.2.1, citado por UX):** la UI avisa 2 minutos antes de que caduque la sesión con "Seguir conectado", y los borradores se autoguardan en el servidor.

**O-frontend-angular-10. Escaneo antivirus y subida directa a URL prefirmada son incompatibles sin cuarentena**

- **Afirmación criticada:** "URL prefirmadas de corta duración, validación de tipo MIME y tamaño, escaneo antivirus, eliminación de EXIF" (`r1-legal-seguridad.md` §4.6). En mi propio R1 (§2.7) propuse una PUT directa al almacenamiento.
- **Por qué es un riesgo:**
  - Con subida directa, el fichero llega al almacenamiento sin pasar por la API.
  - El escaneo, la validación por *magic bytes* (IA D2.1) y el límite de tamaño solo se aplican después, lo que obliga a montar una cuarentena y un flujo "completar".
  - Además, la CSP tiene que abrir `connect-src` al origen del almacenamiento.
- **Propuesta (cambio de mi postura, §3):** en el MVP, **subida a través de la API**:
  - Multipart, con límite de 10–15 MB y XHR para mostrar progreso, ya que en Angular 22 Fetch no da progreso de subida (VERIFICADO, `r1-frontend-angular.md` §1.2).
  - Con unos 30 documentos por usuario y mes (Producto §2.5), el coste es irrelevante.
  - La URL prefirmada queda solo para **descargas** (GET de corta duración con `Content-Disposition: attachment` o con `inline` y `nosniff`).

**O-frontend-angular-11. "Conservar el ticket en papel": el aviso debe ir en el flujo, no solo en los términos de uso**

- **Afirmación criticada:** "Aviso en la interfaz al subir una foto. Texto en los términos de uso" (`r1-legal-seguridad.md` §3, fila Orden EHA/962/2007).
- **Riesgo:** un aviso modal en cada captura destruye el objetivo de registrar un gasto en 10 segundos (Producto §2.8) y genera ceguera a los avisos.
- **Propuesta:**
  - Mostrarlo la primera vez, con la casilla "Entendido".
  - Después, una línea fija bajo la miniatura: "Guarda el ticket original".
  - Un test E2E comprueba su presencia, tal como pide Legal.

### A producto-benchmark

**O-frontend-angular-12 (C8). La estimación no incluye el coste de base del frontend**

- **Afirmación criticada:** la tabla de épicas E0–E11 (`r1-producto-benchmark.md` §2.6). E0, de 70 h probables, cubre "repo, CI/CD, autenticación, multi-tenant, auditoría, despliegue".
- **Por qué es un hueco:** ninguna épica recoge:
  - El *shell* adaptativo de navegación (tab bar, rail y sidebar; Material no tiene *bottom navigation*, según UX §2.9).
  - La capa `ui/` con los componentes propios que exige UX: MoneyAmount, MoneyInput, ConfidenceField, DocumentViewer con zoom sobre la región del OCR, TaskInboxItem, EmptyState y Skeleton.
  - El flujo de generación del cliente OpenAPI.
  - La auditoría manual con lector de pantalla que pide UX §2.8.
  - Mi estimación es de **50–80 h probables** (SUPUESTO).
- **Propuesta:**
  - Añadir la épica "E0-FE: shell, design system y cliente API" con 50/70/100 h.
  - Compensarla recortando del MVP lo que propongo sacar en §3: cola offline, service worker, encuadre guiado, marcado i18n y Trusted Types en modo *enforce*.
  - Con esos recortes, el total probable queda cerca de las 500 h originales más 40–50 h. Las cifras son compatibles con los mínimos de QA solo si se aplican esos recortes.

**O-frontend-angular-13 (C5). La cifra "Tu dinero real" no puede salir de una fórmula en el cliente**

- **Afirmación criticada:** "cifra principal = saldo cobrado − IVA repercutido pendiente + IVA soportado deducible − pago fraccionado IRPF estimado − cuota RETA del periodo" (`r1-producto-benchmark.md` §2.3.1).
- **Por qué es un riesgo:**
  - La fórmula difiere de la de UX ("saldo − IVA a apartar − IRPF a apartar", §2.4) y de la reserva de Fiscal, que suma por prudencia el IVA de facturas pendientes de cobro (`r1-fiscal.md` §2.4.C). Hay tres fórmulas distintas para la cifra protagonista.
- **Propuesta:**
  - Una sola fórmula, propiedad de `Taxation`/`Treasury`, servida como `{amount, components[], excluded[], calculatedAt}`. El frontend solo la muestra.
  - Sobre C5, mi preferencia técnica es **"cobrado − reservas" sin saldo manual en el MVP**. Un saldo introducido a mano queda obsoleto con el primer pago no registrado, y obliga a gestionar "saldo a fecha X", lo que añade estado y estados de interfaz.
  - La RETA debe aparecer como **componente visible**, no oculta en la cifra. La decisión es humana.

### A qa-fiabilidad

**O-frontend-angular-14. El journey E2E "emitir factura" depende de C1**

- **Afirmación criticada:** "E2E: 5-8 journeys críticos: alta → emitir factura → cobrar → ver IVA estimado" (`r1-qa-fiabilidad.md` §2.1).
- **Propuesta:** si se aprueba (c), los journeys pasan a ser:
  - "registrar factura emitida → cobrar → IVA estimado";
  - "proforma sin validez" (con aserción de la marca de agua);
  - "gasto con OCR revisado";
  - "exportación".
- **Añadido:** un E2E que provoca un **409/412 de concurrencia** y otro que hace **doble clic con la misma `Idempotency-Key`**. Así se verifica el contrato de O-8 de extremo a extremo, no solo en el backend.

**O-frontend-angular-15. Sentry para RUM: de acuerdo, pero con condiciones de CSP**

- **Afirmación criticada:** "Sentry … tunnel contra bloqueadores … Session Replay desactivado" (`r1-qa-fiabilidad.md` §2.8).
- **Matiz:**
  - El *tunnel* de Sentry debe ir por una ruta del BFF, lo que mantiene `connect-src 'self'`.
  - El SDK también registra Web Vitals (SUPUESTO: confirmar con la versión 11.8 de `@sentry/angular`, que QA verificó en npm). Sustituiría mi propuesta de enviar `web-vitals` a un endpoint propio.
  - Condición: Sentry en la región UE con DPA (PENDIENTE, Legal). Si no es posible, GlitchTip autoalojado y la librería `web-vitals` como alternativa.

### A ia-ocr

**O-frontend-angular-16. Las coordenadas del OCR deben referirse a la imagen normalizada y venir normalizadas**

- **Afirmación criticada:** `ExtractedField{Value, Confidence, Source, BoundingBox?}` (`r1-ia-ocr.md` D1) y "reducción a ≤ 2.000 px" en D2.
- **Por qué es un hueco:** el DocumentViewer de UX hace zoom a la región de cada campo. Si `BoundingBox` viene en píxeles de una imagen distinta a la que se sirve, el resaltado sale desplazado.
- **Propuesta:**
  - `BoundingBox {page, x, y, w, h}` en coordenadas **relativas (0..1)** sobre la imagen normalizada.
  - El API sirve esa misma derivada para la vista de revisión.
  - El original solo se descarga bajo demanda.

**O-frontend-angular-17. Polling simple, no SSE, para el estado de extracción en el MVP**

- **Afirmación criticada:** "La UI … recibe el resultado por *polling* o SSE (decisión de Arquitectura/UX)" (`r1-ia-ocr.md` D2).
- **Propuesta:**
  - *Polling* con `httpResource` y *backoff* (1, 2, 4 y 8 s, con máximo de 60 s) solo mientras haya documentos en `Processing`.
  - Contador de la bandeja actualizado al volver al foco (`visibilitychange`).
  - SSE añade conexiones largas a través del BFF y del proxy, *timeouts* e interacción con la sesión, sin una ganancia perceptible: la UX ya acepta "Puedes seguir; te avisamos al terminar" (UX §2.5).

---

## 2. Contradicciones detectadas entre informes

| # | Contradicción | Informes | Comentario |
|---|---|---|---|
| X1 | Tres fórmulas distintas para "Disponible para ti" / "Tu dinero real" | UX §2.4 · Producto §2.3 · Fiscal §2.4.C | Ver O-13. Una fórmula y un propietario. |
| X2 | Eliminar EXIF/GPS frente a "guardar el original inmutable" | Legal §4.6 · IA D2.2 | Si el original se guarda tal cual, conserva el GPS. Propuesta: original cifrado y de acceso restringido, más una derivada sin EXIF para el OCR y la visualización. O bien eliminar solo el GPS al recibir el fichero (lo decide Legal). |
| X3 | Facturación como prioridad 3 (wireframes de emisión, journey E2E de emisión) frente a la opción (c) sin emisión | UX §2.5 · QA §2.1 · Legal §2.1 · Producto §2.4 | Depende de C1. |
| X4 | Regla "IVA de ticket sin NIF no deducible": VERIFICADA en Fiscal (F-FAC-02) y PENDIENTE en IA (D3) | Fiscal · IA | Que IA cite a Fiscal. |
| X5 | Catálogo de tipos: IA lo sitúa en el "módulo fiscal" (incluye IGIC/IPSI); Arquitectura y Fiscal excluyen IGIC/IPSI del MVP | IA D3 · Arquitectura §2.2 · Fiscal §2.1 | En el MVP, el catálogo solo de territorio común. IGIC solo como "documento fuera de ámbito". |
| X6 | Volumen: QA prueba con "10k facturas"; Arquitectura asume menos de 5.000 documentos al año por tenant | QA §2.1 · Arquitectura §2.9 | Compatibles si son varios ejercicios; conviene explicitarlo. |
| X7 | Tolerancias aritméticas: ±0,01 € por tipo (Fiscal §2.2.5) frente a ±0,01 € por línea y ±0,02 € en el total (IA D3) | Fiscal · IA | Debe prevalecer Fiscal. La UI muestra el mismo mensaje en ambos casos. |
| X8 | Granularidad del redondeo: Fiscal propone "por tipo y factura"; Arquitectura y QA lo dejan PENDIENTE | Fiscal · Arquitectura · QA | C2. Desde el frontend apoyo la propuesta de Fiscal, que además impone el *preview* en el servidor (O-2). |
| X9 | Sesión "corta" (Legal) frente a WCAG 2.2.1 y formularios largos (UX §4) | Legal · UX | Se resuelve con aviso de caducidad y autoguardado en el servidor (O-9). |

---

## 3. Cambios en mi propia postura

1. **Subida a través de la API, no a URL prefirmada, en el MVP.** Motivos: Legal (antivirus y validación previa), IA (validación por *magic bytes* en la subida) y una CSP más estricta (`connect-src 'self'`). Las prefirmadas quedan solo para descargas.
2. **Sin compresión en el cliente.** El servidor normaliza: rotación EXIF, HEIC→JPEG y ≤ 2.000 px (IA D2.2), y conserva el original (Legal D2; X2). Así el SHA-256 que calcula el cliente para el aviso previo de duplicado coincide con el del servidor (IA D3, nivel a). Con mi compresión no habría coincidido. La compresión en cliente se reconsiderará solo si las métricas muestran subidas lentas en móvil.
3. **Cola offline en IndexedDB y service worker fuera del MVP (pasan a *Could*).** En el MVP:
   - Banner de "sin conexión".
   - Reintento dentro de la sesión, con la misma `Idempotency-Key`.
   - Captura guardada en memoria hasta subirla, con el aviso "No cierres la app hasta que se suba".

   El service worker de Angular está en modo de mantenimiento ("basic caching utility…", VERIFICADO: https://angular.dev/ecosystem/service-workers) y cachear el *shell* introduce riesgo de versiones antiguas a cambio de poco valor. Esto responde a la pregunta abierta de UX §2.7 ("Offline").
4. **Autenticación:** ASP.NET Core Identity con cookie en el mismo origen y TOTP, en lugar de un OIDC externo con BFF (O-9). Mantengo el principio de que no haya tokens en el navegador.
5. **Formato de miles:** adopto `useGrouping: 'always'` (`1.234,50 €`). UX lo **VERIFICÓ** ejecutando Node 24.22.1 (`r1-ux-gui.md` §1.4), lo que cierra mi SUPUESTO de R1. Uso un único `MoneyPipe` en `shared/format` con tests.
6. **i18n:** dejo de marcar los textos con `$localize` en el MVP (YAGNI, para recuperar horas de C8). Mantengo `LOCALE_ID` es-ES y el formato centralizado, y concentro el microcopy en componentes de `ui/` para facilitar una extracción posterior. Se reabrirá si el humano fija fecha para catalán, gallego o euskera.
7. **RUM:** uso Sentry, siguiendo a QA, en lugar de un *beacon* propio de `web-vitals`, con la condición de que esté en la región UE (O-15).
8. **Versiones:** según QA (npm, 2026-10-14), la versión actual es **Angular 22.2.3** y Orval está en 8.44.0, lo que actualiza mi R1. Sigue PENDIENTE confirmar en el changelog oficial la estabilidad de Signal Forms.
9. **Trusted Types:** solo en modo *report-only* en el MVP; el modo *enforce* pasa a post-MVP, para no bloquear librerías como Material o el visor de PDF sin margen para corregirlo.
10. **Sin cambios:** Angular CLI sin Nx; signals con servicios por feature; Material y CDK envueltos en `ui/` (UX coincide, §2.9); Orval con validación Zod; Vitest, Testing Library, Playwright y axe; sin SSR.

---

## 4. Decisiones que deben subir a aprobación humana

1. **C1**: ¿el MVP emite facturas? Desde el frontend apoyo la opción (c). Afecta a los wireframes, a las plantillas PDF y a los E2E.
2. **C5**: ¿"Disponible para ti" se calcula como "cobrado − reservas" o con saldo manual? ¿La RETA aparece como componente? Recomiendo lo primero, con la RETA visible.
3. **C10 y C9**: ¿MFA obligatoria también en la demo pública del TFM? Opciones:
   - (a) La MFA se desactiva por configuración solo en `demo`.
   - (b) La semilla TOTP del usuario de demo se publica en el README.

   Recomiendo (a), con un banner de demo y un *tenant* aislado.
4. **Alcance offline**: ¿se acepta que el MVP no tenga cola offline persistente ni service worker?
5. **Captura**: ¿se acepta la cámara nativa sin encuadre guiado en el MVP?
6. **i18n**: ¿hay fecha para lenguas cooficiales? Si no la hay, no se marcan los textos en el MVP.
7. **Original frente a derivada sin EXIF** (X2): conservación, cifrado y acceso al original. Decide Legal y valida el humano.
8. **Proveedor de observabilidad frontend**: Sentry SaaS en la UE frente a GlitchTip autoalojado (coste y DPA).
9. **Signal Forms frente a Reactive Forms tipados**, si el changelog oficial no confirma que Signal Forms son estables en 22.x.
10. **Épica E0-FE** (50/70/100 h) en la estimación y los recortes que la compensan (O-12).
