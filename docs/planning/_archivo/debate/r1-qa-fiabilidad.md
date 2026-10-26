# R1 — Agente 7: QA y fiabilidad

Fecha de referencia: 2026-10-23. Área: pruebas automatizadas, integridad financiera, seguridad (vista de pruebas), concurrencia, datos, resiliencia y observabilidad.

Convención: **[V]** = VERIFICADO hoy (fuente indicada) · **[S]** = SUPUESTO · **[P]** = PENDIENTE. "Existente" = requisito que ya está en la documentación (brief/TFM); "Nueva" = recomendación de este agente.

---

## 1. Hallazgos con evidencia

### 1.1 Plataforma y estado de herramientas (consultado en NuGet, npm y GitHub API el 2026-10-23)

| Herramienta | Versión estable | Publicada | Licencia | Estado | Marca |
|---|---|---|---|---|---|
| .NET 10 (LTS) | 10.0.13 | — | MIT | Soporte activo hasta 2028-11-14; .NET 11 está en RC2 (no adoptar) | [V] releases-index.json de dotnetcli |
| xUnit v3 | 4.0.2 | 2026-10-09 | Apache-2.0 | Activo | [V] nuget.org/packages/xunit.v3 |
| NUnit | 5.0.0 | 2026-09-27 | MIT | Activo (versión mayor reciente) | [V] nuget.org |
| MSTest | 4.5.1 | 2026-10-07 | MIT | Activo | [V] nuget.org |
| TUnit | 1.76.0 | 2026-10-20 | MIT | Muy activo, ecosistema menor | [V] nuget.org |
| FluentAssertions | 8.11.0 | 2026-09-14 | **Comercial Xceed** (gratis solo OSS/no comercial; v7 sigue Apache-2.0) | Activo | [V] nuspec: "commercial use requires a paid license"; https://devclass.com/development/2025/01/16/another-open-source-project-shifts-to-restrictive-license-fluent-assertions-following-xceed-partnership/1621343 |
| AwesomeAssertions | 9.6.0 | 2026-08-20 | Apache-2.0 | Fork comunitario activo (último push 2026-10-16) | [V] nuget.org, GitHub API |
| Shouldly | 4.3.0 | 2025-01-23 | BSD-3-Clause | Repo activo, sin release en 21 meses | [V] nuget.org, GitHub API |
| Moq | 4.21.0 | 2026-09-24 | BSD-3-Clause | Activo; dependencias actuales solo Castle.Core (sin SponsorLink en el nuspec) | [V] nuspec 4.21.0; polémica 2023: https://devclass.com/2023/08/10/moq-testing-framework-under-fire-for-phone-home-sponsorlink-monetization/ |
| NSubstitute | 6.2.0 | 2026-08-11 | BSD-3-Clause | Activo | [V] nuget.org |
| Testcontainers.PostgreSql | 4.16.0 | 2026-10-08 | MIT | Activo | [V] nuget.org |
| Microsoft.AspNetCore.Mvc.Testing (WebApplicationFactory) | 10.0.13 | — | MIT | Activo | [V] nuget.org |
| Respawn (reset de BD entre tests) | 7.0.0 | 2025-11-30 | Apache-2.0 | Mantenido | [V] nuget.org |
| TngTech.ArchUnitNET | 0.13.4 | 2026-08-20 | Apache-2.0 | Activo (push hoy) | [V] nuget.org, GitHub API |
| NetArchTest.Rules | 1.3.2 | **2021-05-23** | MIT | Sin release desde 2021 | [V] nuget.org |
| NetArchTest.eNhancedEdition | 1.4.5 | 2025-06-04 | MIT | Fork, actividad baja | [V] nuget.org |
| CsCheck | 4.9.1 | 2026-09-17 | Apache-2.0 | Activo | [V] nuget.org |
| FsCheck | 3.6.0 | 2026-10-21 | BSD-3-Clause | Activo | [V] nuget.org |
| fast-check (frontend) | 4.10.2 | 2026-09-19 | MIT | Activo | [V] npm |
| Verify.XunitV3 (snapshots) | 33.3.4 | 2026-10-16 | MIT | Activo | [V] nuget.org |
| Stryker.NET (dotnet-stryker) | 5.0.0 | 2026-09-11 | Apache-2.0 | Activo | [V] nuget.org, GitHub API |
| StrykerJS | 10.0.0 | 2026-08-14 | Apache-2.0 | Activo | [V] npm |
| Playwright (@playwright/test) | 1.64.1 | 2026-10-14 | Apache-2.0 | Activo | [V] npm |
| @axe-core/playwright | 4.14.0 | 2026-10-15 | MPL-2.0 | Activo | [V] npm |
| k6 | v2.3.0 | 2026-09-21 | AGPL-3.0 | Activo | [V] GitHub API grafana/k6 |
| NBomber | 6.7.1 | 2026-10-16 | **No gratuito para uso organizacional** | Activo | [V] http://nbomber.com/docs/getting-started/license/ |
| OWASP ZAP | 2.17.0 | 2025-12-15 | Apache-2.0 | Activo; action-baseline v0.15.0 | [V] GitHub API |
| Microsoft.Extensions.Http.Resilience | 10.11.0 | 2026-10-14 | MIT | Activo (sobre Polly v8) | [V] nuget.org |
| Polly.Core | 8.8.0 | 2026-09-14 | BSD-3-Clause | Activo | [V] nuget.org |
| OpenTelemetry .NET | 1.20.1 | 2026-10-20 | Apache-2.0 | Activo | [V] nuget.org |
| Sentry.AspNetCore / @sentry/angular | 6.12.1 / 11.8.0 | 2026-10 | MIT (SDK) | Activo | [V] nuget.org, npm |
| Orval / openapi-typescript | 8.44.0 / 7.13.0 | 2026-10-21 / 2026-02-11 | MIT | Activos | [V] npm |
| Angular | 22.2.3 | 2026-10-14 | MIT | Activo | [V] npm |
| Vitest | 5.0.5 | 2026-10-15 | MIT | Activo | [V] npm |
| Renovate | — | — | AGPL-3.0 (app alojada gratuita) | Activo | [V] GitHub API |

### 1.2 Hallazgos técnicos relevantes para la integridad financiera

- **Las secuencias de PostgreSQL no sirven para numeración sin huecos.** La documentación oficial (PostgreSQL 18.6, versión actual) dice que un `nextval` no se recupera si la transacción aborta y que las secuencias "cannot be used to obtain 'gapless' sequences". [V] https://www.postgresql.org/docs/current/functions-sequence.html
- **La numeración debe ser correlativa dentro de cada serie, y las rectificativas van obligatoriamente en serie específica** (RD 1619/2012, art. 6.1.a). [V] https://www.boe.es/buscar/act.php?id=BOE-A-2012-14696. La validación jurídica completa corresponde al agente de normativa.
- **Veri\*factu exige una huella SHA-256 encadenada**: cada registro incluye la huella del anterior, y antes de generar uno nuevo se comprueba el encadenamiento. [V] https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/huella-hash.html ; Orden HAC/1177/2024, art. 13: https://www.boe.es/diario_boe/txt.php?id=BOE-A-2024-22138. La entrada en vigor para autónomos sería el 1-7-2027 (RDL 15/2025), pero solo la he visto en fuentes secundarias: [P] confirmar en BOE (agente de normativa).
- **Concurrencia optimista en Npgsql**: se mapea una propiedad `uint` a la columna de sistema `xmin` con `[Timestamp]` / `IsRowVersion()`. La documentación indica que a partir de Npgsql EF 11.0 los errores `40001`/`40P01` se exponen como `DbUpdateConcurrencyException`. El proveedor estable hoy es 10.0.3, así que no podemos contar con eso todavía. [V] https://www.npgsql.org/efcore/modeling/concurrency.html ; https://learn.microsoft.com/en-us/ef/core/saving/concurrency
- **El handler de resiliencia estándar reintenta por defecto TODOS los métodos HTTP, POST incluido**, y Microsoft avisa de que eso puede duplicar datos. Existe `DisableForUnsafeHttpMethods()`. Valores por defecto: timeout total 30 s, 3 reintentos exponenciales con jitter, circuit breaker al 10 % de fallos, timeout por intento 10 s. [V] https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience
- **ZAP baseline es pasivo** (spider + escaneo pasivo, sin ataques), tarda unos minutos y es apto para CI. Cada regla se configura como FAIL/WARN/IGNORE y el código de salida 1 significa "hay FAIL". [V] https://www.zaproxy.org/docs/docker/baseline-scan/

### 1.3 Lecciones del máster aplicables

- **065-02 (Setup y mapa de pruebas)**: pirámide unit > integración (20-30 %) > e2e pocos y centrados en flujos críticos. Herramientas: Vitest, Testing Library (selectores por rol accesible) y Playwright. Lo aplicamos tal cual en el frontend. Ruta: `D:\DessarolloIA\md_docs\065-testing\02-setup-mapa-de-pruebas-front-vs-back.md`.
- **065-03 (TDD con IA)**: "fake it" + triangulación. Que la IA proponga los casos límite y el humano los valide. Encaja con las tablas fiscales firmadas por un experto (§2.4).
- **065-05 (E2E asistido)**: Page Object Model, `getByRole`, `trace: 'on-first-retry'`, `retries` solo en CI.
- **067-02 (Coverage honesto 100/80/0)**: la cobertura se estratifica por riesgo. CORE al 100 % ("¿si falla, perdemos dinero?"), UI al 80 %, tipos/constantes al 0 %. Avisa contra la "coverage inflation" y el exceso de mocks. Es la base de nuestros umbrales por carpeta y de que la cobertura se use como señal y no como objetivo.
- **067-04 (Quality gates con Husky)**: comprobaciones rápidas en pre-commit y lentas en pre-push. Aquí las movemos a CI como autoridad, con hooks locales opcionales: un agente puede saltarse un hook con `--no-verify`, pero no puede saltarse CI.
- **068-01 (Testear menos vs observar más)**: lo que tiene un comportamiento conocido y un coste de fallo alto (cálculo financiero, normativa estable) se testea de forma exhaustiva. Lo que es exploratorio (UX, adopción) se observa. Es justo nuestra frontera entre el dominio fiscal y la UI.
- **068-02/03 (Sentry)**: `tracesSampleRate` 1.0 en desarrollo y 0.1 en producción, `beforeSend` para filtrar eventos, tunnel contra bloqueadores, release health por versión para hacer rollback.
- **052-06 (CodeRabbit)**: la revisión por IA rinde más en el PR que en local, en paralelo con la revisión humana. Su coste se justifica cuando la revisión manual exhaustiva no es viable. En nuestro caso sirve como primer filtro, nunca como aprobación.

---

## 2. Propuesta concreta

### 2.1 Estrategia de pruebas por capa ("trofeo" con base de dominio)

| Capa | Qué cubre | Herramienta | Cuándo corre | Bloquea merge |
|---|---|---|---|---|
| Unit de dominio | `Money`, redondeo, IVA/IRPF/recargo, reglas de deducibilidad, máquina de estados de factura, generación de huella | xUnit v3 + AwesomeAssertions + CsCheck + tablas golden | Cada push | Sí |
| Slice/integración | Endpoint → handler → EF Core → PostgreSQL real; restricciones de BD; concurrencia; idempotencia; migraciones | WebApplicationFactory + Testcontainers.PostgreSql + Respawn | Cada PR | Sí |
| Contrato | OpenAPI generado vs snapshot versionado; cliente TS generado compila; detección de breaking changes | ASP.NET Core OpenAPI + Verify + Orval + oasdiff [S] | Cada PR | Sí (si hay ruptura no declarada) |
| Arquitectura | Fronteras de módulos, sin dependencias dominio → infraestructura, un único módulo fiscal | ArchUnitNET | Cada PR | Sí |
| Frontend unit/componente | Pipes de importes, validadores (NIF, IBAN), formularios críticos | Vitest + Angular Testing Library + fast-check | Cada PR | Sí |
| E2E | 5-8 journeys críticos: alta → emitir factura → cobrar → ver IVA estimado; gasto con OCR revisado; exportación | Playwright (Chromium en PR; Firefox/WebKit nocturno) | Cada PR (smoke) / nocturno (completo) | Smoke sí |
| Accesibilidad | axe en las pantallas de los journeys; WCAG 2.2 AA como objetivo | @axe-core/playwright | Cada PR | Sí, para violaciones `serious`/`critical` |
| Mutación | Módulo fiscal y `Money` (backend); utilidades de importes (frontend) | Stryker.NET 5 / StrykerJS 10 | Nocturno + antes de release | Bloquea release, no PR |
| Rendimiento | Listados con 10k facturas, cálculo trimestral, subida de tickets | k6 | Semanal + antes de release | Bloquea release si se rompen los SLO |
| Seguridad | SAST, dependencias, secretos, DAST pasivo | CodeQL [S], NuGetAudit, `npm audit`, gitleaks [S], ZAP baseline | Cada PR (ZAP: nocturno contra el entorno efímero) | Sí para High/Critical |

Alternativas descartadas:
- **EF Core InMemory/SQLite para integración**: no reproduce `xmin`, CHECK, UNIQUE parcial, `numeric` ni el aislamiento de PostgreSQL. Generaría falsos verdes justo en los riesgos financieros.
- **NBomber**: exige licencia de pago para uso organizacional [V]. k6 es AGPL-3.0, pero lo usamos como herramienta de CI, no lo distribuimos ni lo enlazamos con el producto, así que no nos impone obligaciones [S, confirmar con quien lleve las licencias].
- **NetArchTest.Rules**: sin release desde 2021 [V].
- **E2E masivo**: contradice la 065-02 y produce tests inestables (flaky). Las reglas se prueban abajo y el E2E solo comprueba que todo está cableado.

### 2.2 Framework .NET, aserciones y mocks

- **Framework: xUnit v3 (Apache-2.0)** sobre Microsoft Testing Platform. Es el más usado en el ecosistema ASP.NET Core, encaja con las fixtures de Testcontainers y tiene Verify.XunitV3. La rama 4.x salió en agosto de 2026 [S: según un blog de terceros; NuGet confirma 4.0.2, 2026-10-09 [V]]. NUnit 5 y MSTest 4 son igual de válidos (MIT). Se descartan porque no aportan una ventaja diferencial, y porque la v5 de NUnit es muy reciente. TUnit se descarta por la madurez de su ecosistema (soporte en Stryker.NET y cobertura: [P]).
- **Aserciones: AwesomeAssertions (Apache-2.0)**. FluentAssertions ≥ 8 requiere licencia comercial de Xceed para uso comercial [V]. Contelva es un producto con vocación comercial, así que queda excluido. Alternativa aceptable: Shouldly (BSD-3), descartado por llevar 21 meses sin release. Riesgo: AwesomeAssertions conserva el namespace `FluentAssertions`, y un agente podría añadir por error el paquete comercial sin que nada falle al compilar. Control: regla en CI que prohíbe el package id `FluentAssertions` (lista de denegación en `Directory.Packages.props` + script).
- **Mocks: NSubstitute (BSD-3)**, con la norma de **preferir fakes escritos a mano para los puertos** (`IClock`, `IOcrProvider`, `IAeatGateway`, `IObjectStorage`). Moq 4.21 hoy no incluye SponsorLink [V], pero el precedente de 2023 supone un riesgo de gobernanza de la cadena de suministro que podemos evitar sin coste. Mockear el `DbContext` está prohibido: para eso existe el test de slice.

### 2.3 Pruebas basadas en propiedades (CsCheck en backend, fast-check en frontend)

Elijo CsCheck por su API C# nativa y su shrinking eficiente, y porque permite pruebas de linealizabilidad paralela [S: verificar `SampleParallel` en la versión 4.9]. FsCheck 3 es válido pero está orientado a F#. Invariantes mínimas:

1. `base + cuota_iva + recargo − retención_irpf = total`, a nivel de factura y con el redondeo definido (por línea o por total: **decisión fiscal [P]**, agente de normativa).
2. `Σ líneas = base` por tipo impositivo; desglose por tipo estable ante la permutación de líneas.
3. `Money`: sin `double`/`float` (test de arquitectura que lo prohíba en Domain); suma asociativa y conmutativa; redondeo half-away-from-zero o banker's según decida normativa [P]; error si se mezclan monedas.
4. Cobros: la suma de cobros nunca supera el total (ni el pendiente ≥ 0) salvo que se modele el sobrecobro de forma explícita; aplicar el mismo comando dos veces con la misma clave = aplicarlo una vez (idempotencia).
5. Numeración: para cualquier secuencia generada de {emitir, fallar tras asignar número, rollback, emitir en otra serie}, los números confirmados en cada (tenant, serie, ejercicio) son exactamente 1..n sin huecos ni duplicados.
6. Rectificativa: original + rectificativas = efecto económico neto esperado; la factura original nunca se muta.
7. Cadena hash: alterar cualquier campo incluido en la huella de cualquier registro hace que el verificador detecte la ruptura en ese índice.

### 2.4 Golden tests fiscales (tablas validadas por un experto)

- Ubicación: `tests/fiscal-cases/<dominio>/<ejercicio>/*.yaml` (por ejemplo `iva/2026/regimen-general.yaml`). Cada caso lleva: `id`, `description`, `inputs`, `expected`, `legalBasis` (URL del BOE/AEAT), `validFrom`/`validTo`, `validatedBy`, `validatedOn` y `status` (`draft` | `expert-approved`).
- Un JSON Schema valida los fixtures en CI. **Solo los casos `expert-approved` bloquean**; los `draft` se ejecutan como informativos.
- Un único runner xUnit (`[Theory]` + `MemberData` que lee los YAML) ejecuta todos los casos contra la API pública del dominio fiscal, no contra detalles internos.
- Para salidas estructuradas (registro Veri\*factu, CSV/Excel de libros registro, texto del PDF) se usan snapshots con Verify; un cambio de snapshot exige aprobación de CODEOWNERS.
- Cambiar una regla fiscal sin tocar su fixture hace fallar el job "fiscal-change-without-case" (diff de rutas `src/**/Fiscal/**` sin cambios en `tests/fiscal-cases/**`). Así se aplica la regla existente "no cambiar reglas sin actualizar pruebas".

### 2.5 Concurrencia (diseño + prueba)

| Escenario | Control propuesto | Prueba |
|---|---|---|
| Numeración correlativa con 2+ emisiones simultáneas | El número se asigna **solo al emitir**, nunca en borrador. Tabla `invoice_number_counters(tenant_id, series_id, fiscal_year, next_value)` con `UPDATE … SET next_value = next_value + 1 RETURNING` **en la misma transacción** que el INSERT de la factura; el bloqueo de fila serializa. Además `UNIQUE (tenant_id, series_id, fiscal_year, number)` como red de seguridad. Sin `SEQUENCE` [V: postgresql.org] | Testcontainers: 50 `Task.WhenAll` de emisiones → números {1..50}, sin duplicados; inyectar un fallo después de asignar el número → contador revertido |
| Doble emisión de la misma factura | Máquina de estados `Draft → Issued` con `xmin` como token de concurrencia; un UPDATE condicional por estado | 2 emisiones paralelas de la misma factura → una 200, otra 409; un único número consumido |
| Doble clic en "registrar cobro" | Cabecera `Idempotency-Key` obligatoria en los POST con efecto económico. Tabla `idempotency_records(tenant_id, key, request_hash, status, response, created_at)` con UNIQUE (tenant_id, key). Misma clave y otro payload → 422. El frontend además deshabilita el botón (defensa en profundidad, no control) | 2 POST concurrentes con la misma clave → 1 cobro y respuestas idénticas; el estado `in-progress` devuelve 409 con reintento |
| Ediciones concurrentes (cliente, gasto, borrador) | `xmin` (`uint` + `IsRowVersion`) [V] → 409 con datos actuales para que la UI resuelva | Test de slice que modifica la fila por SQL entre la lectura y el guardado |
| Reintentos de envío a AEAT | Outbox transaccional: el registro de facturación y su mensaje se guardan juntos. El worker envía; **retry del handler HTTP desactivado para POST** (`DisableForUnsafeHttpMethods`) [V]; reintento a nivel de outbox con backoff. Ante un resultado ambiguo (timeout después de enviar), **consultar antes de reenviar** [P: confirmar el servicio de consulta y el tratamiento de duplicados en las especificaciones AEAT, agente de normativa] | WireMock.Net [S: licencia Apache-2.0] que simula 500, timeout antes y después de la aceptación y respuesta duplicada; se comprueba que no hay doble alta y que la cadena hash sigue íntegra |
| Cadena hash bajo concurrencia | Generar el registro de facturación en la misma transacción que la emisión, con bloqueo del "último registro" por obligado/serie [S: el alcance de la cadena lo concreta normativa] | Emisiones paralelas → el verificador recorre la cadena sin rupturas |

### 2.6 Integridad de datos

- **Restricciones en BD (nueva, defensa en profundidad)**: `numeric(18,2)` para importes (`numeric(9,4)` para tipos); `CHECK (total = base + vat + surcharge - withholding)`; `CHECK (status IN (...))`; `UNIQUE (tenant_id, series_id, fiscal_year, number)` parcial `WHERE number IS NOT NULL`; FKs con `ON DELETE RESTRICT` en todo lo fiscal; **sin borrado físico** de facturas emitidas ni de registros de facturación.
- **Inmutabilidad de lo emitido**: trigger `BEFORE UPDATE/DELETE` que rechaza cambios en facturas `Issued` salvo en las columnas de estado de cobro y envío. Las correcciones se hacen siempre con rectificativa. Se prueba con un test de slice que lanza SQL directo y espera la excepción.
- **Auditoría**: tabla append-only (`audit_events`) con actor, tenant, acción, entidad, diff sin datos personales sensibles y `correlation_id`. El rol de la aplicación no tiene `UPDATE/DELETE` sobre ella [S: diseño de roles con el agente de seguridad].
- **Verificador de cadena hash**: un job diario y un endpoint de administración recalculan las huellas y comparan; cualquier ruptura genera una alerta P1. También se ejecuta como test tras restaurar un backup.
- **Migraciones seguras**: solo EF migrations generadas como script SQL idempotente revisado en el PR; patrón expand/contract; prohibido en CI `DropColumn`/`DropTable` sobre tablas fiscales sin la etiqueta `migration-destructive-approved`. Test: aplicar todas las migraciones desde cero y desde el snapshot de la versión anterior con datos sintéticos, y verificar que el modelo coincide (`HasPendingModelChanges`) [S: API disponible desde EF Core 8].
- **Backups con restauración probada** (nueva): PITR del proveedor gestionado + `pg_dump` lógico diario cifrado fuera de la región principal [P: proveedor, lo decide DevOps]. **Job mensual automático de restauración** en un contenedor efímero que ejecuta: conteos por tabla, verificador de cadena hash, muestreo de checksums de documentos y smoke de la API. Un backup sin restauración probada no cuenta como backup.
- **Pérdida de documentos**: SHA-256 calculado en la subida y guardado en BD; el almacenamiento de objetos con versionado y, si el proveedor lo permite, object lock/WORM [S] durante el plazo de conservación (el plazo lo fija normativa [P]). Job semanal de "scrubbing" que verifica una muestra rotatoria (100 % en un ciclo mensual) y detecta huérfanos en ambos sentidos (BD sin objeto y objeto sin BD).

### 2.7 Resiliencia

- **HTTP saliente** (OCR/IA, AEAT, bancos futuros): `Microsoft.Extensions.Http.Resilience` con un pipeline por dependencia. OCR: el estándar con timeout total ajustado (p. ej. 20 s). AEAT: un pipeline propio **sin retry HTTP para POST** y con reintento gestionado por la outbox [V para la API; S para los valores].
- **Outbox + worker in-process** (`BackgroundService`) sobre PostgreSQL para el MVP. Sin broker externo: menos piezas y cumple la simplicidad del brief. La migración a un broker solo se plantea con evidencia de carga.
- **Degradación del OCR**: si el circuito está abierto o el proveedor cae, el ticket se guarda (documento + checksum) en estado `PendingExtraction` y el usuario puede **registrar el gasto a mano en ese momento**. Cuando el servicio vuelve, se reprocesa. Nunca se pierde una captura. Se prueba con las estrategias de caos de Polly v8 [S: disponibles desde Polly 8.3] o con un fake que falla.
- **Health checks** de BD, almacenamiento y outbox atascada (antigüedad del mensaje más viejo > umbral), separados en liveness y readiness.

### 2.8 Observabilidad

- **OpenTelemetry .NET 1.20** para trazas, métricas y logs, exportando por OTLP al backend que elija DevOps. Logs estructurados con `ILogger` y plantillas de mensaje; **política de datos personales**: nunca registrar NIF, IBAN, nombres, importes por cliente ni contenido OCR. Se usa redacción por clasificación de datos (`Microsoft.Extensions.Compliance.Redaction` [S]) y un test que hace fallar CI si un log de los tests de integración contiene un patrón de NIF/IBAN (canario).
- **Errores: Sentry** (SDK MIT), en línea con la lección 068: release health por versión, `tracesSampleRate` 0.1 en producción, `sendDefaultPii=false`, `beforeSend` que limpia los datos, Session Replay **desactivado** o con enmascarado total (pantallas con datos fiscales). Región de datos en la UE: [P] verificar la oferta y el DPA (agente de seguridad/RGPD). Alternativa: GlitchTip autoalojado, compatible con los SDK de Sentry [S].
- **Métricas de negocio con alerta**: emisiones fallidas, rupturas de la cadena hash (P1), antigüedad de la outbox, tasa de OCR rechazado por el usuario, 409 de concurrencia por minuto (detecta bucles de reintento).

### 2.9 Quality gates en CI (GitHub Actions)

**Bloquean el merge a `main`:**
1. Build + analizadores con `TreatWarningsAsErrors` en Domain/Application.
2. Unit + slice + contrato + arquitectura (backend); unit + lint + build (frontend).
3. Golden fiscales `expert-approved` y el job "fiscal-change-without-case".
4. Cobertura **por niveles (067-02)**: módulo fiscal/`Money` ≥ 95 % de ramas y sin bajar respecto a `main` (ratchet). Resto: solo informe. La cobertura global no bloquea.
5. Smoke E2E + axe (serious/critical).
6. Seguridad: NuGetAudit (`dotnet restore` con avisos de vulnerabilidad como error para High/Critical) y `dotnet list package --vulnerable --include-transitive` como informe; `npm audit --audit-level=high`; secretos (gitleaks [S]); CodeQL C#/TS [S: gratuito en repos públicos, confirmar si el repo es privado].
7. Denylist de paquetes (FluentAssertions ≥ 8, Moq si se decide, NBomber) y comprobación de licencias permitidas (MIT/Apache/BSD/MPL; GPL/AGPL solo en herramientas CI, no en runtime).
8. **Revisión**: un reviewer automático de IA (CodeRabbit u otro; 052) comenta pero **no cuenta como aprobación**. CODEOWNERS exige **aprobación humana** en `**/Fiscal/**`, numeración, cadena hash, migraciones, auth/tenancy, `tests/fiscal-cases/**` y snapshots. Regla existente: el agente que produce el cambio no lo aprueba.

**Nocturno / antes de release (bloquean el release, no el PR):** Stryker (mutation score ≥ 80 % en el módulo fiscal [S: umbral inicial que se ajustará]), E2E multi-navegador, ZAP baseline contra el entorno efímero, k6 frente a los SLO, restauración de backup (mensual).

**Dependencias**: Dependabot (nativo y sin instalación extra) con agrupación semanal. Renovate se descarta por simplicidad, aunque es mejor agrupando.

### 2.10 Datos sintéticos y entorno de demo

- Generadores propios (Bogus, MIT [S]) de NIF/NIE/CIF **con dígito de control válido pero ficticios**, IBAN válidos de prueba y tickets sintéticos (imágenes generadas) para el OCR. **Nunca datos reales** fuera de producción; si alguna vez se usan para depurar OCR, deben estar anonimizados y con consentimiento [P: agente de seguridad/RGPD].
- Entorno **demo** (requisito existente del TFM: usuario/contraseña de prueba en el README): tenant `demo` con datos sembrados por un seeder determinista; **reset nocturno**; envío a AEAT apuntando solo al entorno de pruebas de la AEAT o deshabilitado [P]; límites de subida; banner "entorno de demostración". Las credenciales de demo dan acceso solo a ese tenant y se vigilan con alertas de abuso.

---

## 3. Matriz de riesgos

P = probabilidad, I = impacto (A/M/B).

| # | Riesgo | P | I | Control | Prueba |
|---|---|---|---|---|---|
| R1 | Cálculo erróneo de IVA/IRPF/recargo por redondeo o regla mal implementada | M | A | Módulo fiscal único; `Money` decimal; reglas versionadas por vigencia | Golden firmados + PBT invariantes 1-3 + Stryker ≥ 80 % |
| R2 | Números de factura duplicados o con huecos | M | A | Contador en transacción + UNIQUE; número solo al emitir | Test concurrente de 50 emisiones + PBT 5 + fallo inyectado |
| R3 | Doble emisión de la misma factura | M | A | Máquina de estados + `xmin` | Test paralelo → 200/409 |
| R4 | Cobro duplicado por doble clic o reintento de red | A | M | Idempotency-Key + UNIQUE | 2 POST concurrentes con la misma clave |
| R5 | Modificación indebida de una factura emitida | M | A | Dominio inmutable + trigger BD + rectificativas | SQL directo espera la excepción; test de API → 409/422 |
| R6 | Duplicado o pérdida en el envío a AEAT por reintentos | M | A | Outbox; sin retry HTTP en POST; consulta antes de reenviar | WireMock con timeout después de la aceptación |
| R7 | Ruptura de la cadena hash (bug, concurrencia, restauración) | B | A | Generación transaccional; verificador diario | PBT 7 + verificador tras restaurar |
| R8 | Fuga entre tenants | M | A | Filtro global por tenant + RLS en PostgreSQL [S, decide seguridad/arquitectura] | Slice: usuario A pide un recurso de B → 404; test de arquitectura que exige el filtro |
| R9 | Pérdida o corrupción de un documento | B | A | SHA-256 + versionado/object lock + scrubbing | Job de scrubbing; test de subida con checksum incorrecto |
| R10 | Backup inservible | M | A | Restauración mensual automatizada | Job de restore + verificador |
| R11 | Migración destructiva o bloqueante | M | A | Expand/contract; etiqueta obligatoria; script revisado | Migración desde cero y desde la versión anterior con datos |
| R12 | Caída del OCR bloquea el registro de gastos | A | M | Circuit breaker + `PendingExtraction` + entrada manual | Fake que falla / caos Polly |
| R13 | Datos personales en logs o en Sentry | M | A | Redacción, `sendDefaultPii=false`, Replay desactivado | Test canario de NIF/IBAN en logs |
| R14 | Dependencia vulnerable o con licencia incompatible | M | M | NuGetAudit, npm audit, Dependabot, denylist y allowlist de licencias | Gate de CI |
| R15 | El agente de IA "arregla" un test cambiando lo esperado | A | A | CODEOWNERS en fixtures/snapshots; job fiscal-change-without-case; revisión humana | Gate de CI + revisión |
| R16 | Contrato front/back roto | M | M | OpenAPI snapshot + cliente generado | Diff de OpenAPI + compilación del front |
| R17 | Tests inestables (flaky) que erosionan la confianza | M | M | Testcontainers con imagen fijada; reloj inyectado (`TimeProvider`); sin `sleep` | Cuarentena + issue obligatoria; retries solo en E2E de CI |
| R18 | Cambio normativo no reflejado | M | A | Reglas con `validFrom/validTo`; fixtures por ejercicio | Golden por ejercicio + revisión trimestral |
| R19 | Rendimiento degradado (listados, cierre trimestral) | B | M | Índices por (tenant, fecha); paginación | k6 con SLO p95 [S: p95 < 500 ms en lectura] |
| R20 | Accesibilidad insuficiente | M | M | Componentes accesibles + axe | Gate axe serious/critical |

---

## 4. Definition of Done para tareas implementadas por agentes de IA

Una tarea solo está **Done** si se cumple todo lo siguiente (cada punto con evidencia en el PR):

1. **Trazabilidad**: el PR enlaza la tarea/especificación y la decisión (ADR) aplicable, y explica qué cambia y qué no.
2. **Tests primero cuando aplica**: si la tarea toca comportamiento, hay un test que fallaba antes (RED observado y pegado en el PR) y pasa ahora. Si no aplica (documentación, configuración), se justifica.
3. **Pruebas ejecutadas de verdad**: salida real de `dotnet test` / `npm test` / Playwright adjunta o enlazada al run de CI. **Prohibido declarar "validado" sin ejecución** (regla existente).
4. **Lógica fiscal**: no se duplica (lo comprueba el test de arquitectura); todo cambio de regla incluye un caso en `tests/fiscal-cases` (en `draft` si falta el experto, y entonces no se despliega a producción); ningún fixture `expert-approved` se modifica sin aprobación humana.
5. **Datos**: las migraciones nuevas se revisan como SQL, sin operaciones destructivas no etiquetadas, y con el test de migración en verde.
6. **Concurrencia/idempotencia**: si el endpoint tiene efecto económico, lleva Idempotency-Key y un test concurrente.
7. **Seguridad**: sin secretos, sin datos personales en logs, filtro por tenant presente; gates de seguridad en verde.
8. **Dependencias**: cualquier paquete nuevo justificado (necesidad, licencia, último release, mantenedores) en la descripción del PR. Si no hay justificación, se rechaza (regla existente).
9. **Alcance**: no toca módulos ajenos sin justificación explícita (regla existente); diff acotado (unas 400 líneas como referencia, no como límite).
10. **Contrato**: si cambia la API, se actualizan el snapshot OpenAPI y el cliente generado; las rupturas se declaran como tales.
11. **Revisión**: comentarios del reviewer IA resueltos o refutados por escrito; **aprobación humana** obligatoria en las rutas críticas (CODEOWNERS); el agente autor no aprueba.
12. **Observabilidad**: los errores nuevos tienen un log estructurado con `correlation_id`, y los flujos de dinero tienen métrica o traza.
13. **Documentación**: README/ADR/feature doc actualizados si cambia el comportamiento visible o la operación.

---

## 5. Riesgos y preguntas abiertas que requieren decisión humana

1. **¿Quién valida los casos fiscales?** Sin un asesor fiscal colegiado que firme los `expert-approved`, la facturación del MVP no debería pasar a producción real (solo demo).
2. **Política de redondeo** (por línea o por total; método): depende de normativa y bloquea los golden de IVA.
3. **¿Repo público o privado?** El TFM pide público. Esto afecta al coste de CodeQL y de los minutos de CI, y a la exposición de los fixtures.
4. **Presupuesto para el reviewer IA** (CodeRabbit u otro) y para Sentry SaaS frente a autoalojado.
5. **Proveedor de hosting/almacenamiento**: condiciona object lock, PITR y región UE.
6. **Envío real a AEAT en el MVP o solo generación del registro** (con la fecha de obligatoriedad de 2027 [P], se puede aplazar el envío y probarlo en el entorno de pruebas de la AEAT).

---

## 6. Qué necesito de otros expertos y dónde preveo conflicto

- **Arquitectura/backend**: preveo conflicto si se defiende que "la regla vive solo en el dominio". Mi postura: dominio **y** restricciones/trigger en BD para las invariantes financieras (defensa en profundidad). También necesito que el módulo fiscal sea un único punto (para el test de arquitectura) y que se acepte el contador transaccional en lugar de `SEQUENCE`.
- **Normativa fiscal**: redondeo, alcance de la cadena hash (por obligado o por serie), servicio de consulta/duplicados de AEAT, plazos de conservación y confirmación del RDL 15/2025 en el BOE. Sin esto, varios controles quedan en [S].
- **Seguridad/RGPD**: RLS en PostgreSQL, roles de BD (auditoría sin UPDATE/DELETE), DPA y región de Sentry, anonimización. Posible solape en SAST/DAST: propongo que seguridad defina las reglas y QA las cablee en CI.
- **DevOps**: el entorno efímero para ZAP/E2E, el coste en minutos de CI con Testcontainers y la automatización del restore. Posible conflicto por el coste y el tiempo del pipeline; lo mitigo con la separación PR / nocturno.
- **Frontend/UX**: cliente generado desde OpenAPI (Orval o equivalente) y manejo de 409/422 en la UI. El doble clic se resuelve en el backend; la UI solo lo complementa.
- **IA/OCR**: dataset de evaluación sintético y versionado con métricas de extracción, y el estado `PendingExtraction` como contrato.
- **Producto/planificación**: el coste de los gates (mutación, golden, restore) debe entrar en la estimación. Preveo presión para recortarlos. Mi mínimo no negociable para el MVP es: golden + PBT de dinero/numeración, slice con PostgreSQL real, concurrencia de numeración e idempotencia, y aprobación humana en las rutas críticas.
