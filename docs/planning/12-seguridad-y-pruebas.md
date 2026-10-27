# 12 · Seguridad y pruebas

> Proyecto: **Contelva**. Fase: planificación (sin código). Fecha: 2026-10-23.
> Autor: qa-fiabilidad (comité). Estado: **pendiente de aprobación humana**.
> Fuentes de planificación: decisiones vigentes y trazabilidad en `16-decisiones-arquitectonicas.md`; fuentes externas verificadas en `17-referencias-verificadas.md`.

> **Enmiendas E-01..E-08 (2026-10-23):** prevalecen sobre este documento (`16-decisiones-arquitectonicas.md`, sección final). En particular, E-03 difiere a M2 el antivirus, el ADR de KMS, el rol de purga y la cadena hash segmentada, y elimina el tenant efímero de la demo; E-06 integra `Treasury` en `Invoicing`.

> **Ruta documental y estado:** empieza por el [README](../../README.md); la [guía de demo TFM](18-despliegue.md) resume el alcance operativo propuesto. Las enmiendas E-01..E-08 son los cambios aprobados que prevalecen en los puntos que cubren; el resto de este plan de seguridad y pruebas sigue sujeto al estado y evidencia indicados en cada sección. Las referencias de debate son contexto histórico, no un estado de decisión más reciente.

**Marcas de origen:**
- **[TFM]**: exigencia del Trabajo Final.
- **[PM]**: prompt maestro.
- **[REC]**: recomendación del comité.
- **[HUMANA]**: requiere aprobación.

**Marcas de evidencia:**
- **VERIFICADO**: con URL o ruta de lección.
- **SUPUESTO**.
- **PENDIENTE**.

Ningún apartado de este documento afirma que Contelva cumpla la normativa. Solo describe controles y cómo se prueban.

Identificadores de hallazgos de la Ronda 5 (R5):
- `T-xx`: auditoría técnica (`A-`, `S-`, `K-`, `E-`, `I-`, `P-` y `L-` en su archivo).
- `FL-xx`: auditoría fiscal-legal (`A-xx` en su archivo).

---

## 1. Alcance, hitos y principios

| Hito | Qué es | Datos | Exigencia de seguridad y pruebas |
|---|---|---|---|
| **M1 · demo TFM** [TFM] | Demo pública desplegada, con repositorio público y vídeo | Solo sintéticos (ADR-009, ADR-014) | Controles de §3, columna M1. *Gates* de PR de §8.1 |
| **M2 · puerta de producción** [REC] | Primer uso con datos reales | Reales | Todo lo de M1, más ASVS 5.0 nivel 2, RLS, MFA obligatoria, EIPD, consulta escrita a la AEAT o al asesor, casos fiscales **firmados** y *gates* de release (§8.2) |
| **Fase 2 · emisión** | Emisión VERI*FACTU o su sucesor, y UBL | Reales | Pruebas de numeración, cadena *hash* por (SIF, obligado), envío a la AEAT (§5.6) |

Principios [REC]:
1. **El riesgo decide el esfuerzo.** Lo que mueve dinero o cifras fiscales se prueba de forma exhaustiva (casos *golden*, PBT, mutación). La interfaz se prueba por comportamiento. Los tipos y las constantes no se prueban. Fuente: lecciones 067-02 y 068-01, VERIFICADO: `D:\DessarolloIA\md_docs\067-metricas-coverage-y-complejidad\02-coverage-honesto-100-80.md`, `D:\DessarolloIA\md_docs\068-observabilidad-con-sentry\01-estrategia-testear-menos-vs-observar-mas.md`.
2. **La cobertura es una señal, no un objetivo.** Solo bloquea en `Taxation` y `Money`. La calidad de los tests la mide la mutación.
3. **La autoridad es CI**, no los *hooks* locales (lección 067-04), porque los *hooks* se saltan con `--no-verify`.
4. **PostgreSQL real** (Testcontainers) en toda prueba de integración. Nunca InMemory ni SQLite.
5. **Defensa en profundidad:** las invariantes financieras se protegen en el dominio **y** en la base de datos (permisos, *triggers*, restricciones).
6. **Ningún cambio crítico se aprueba solo por el agente que lo produjo** [PM]. La revisión por IA comenta (lección 052, VERIFICADO: `D:\DessarolloIA\md_docs\052-revision-de-codigo-con-ia-usando-coderabbit\06-conclusiones-y-proximos-pasos.md`); la aprobación es humana.
7. **Las pruebas van dentro de cada épica** (ADR-016), no en una épica final.

---

## 2. Modelo de amenazas resumido

### 2.1 Activos y fronteras de confianza

```
 Navegador (Angular, mismo origen)                     Proveedor OCR (UE, DPA)   [M2: real · M1: simulado]
        │  cookie HttpOnly + antiforgery                         ▲ derivado sin EXIF
        ▼                                                        │
 ┌──────────────── API ASP.NET Core (monolito modular) ──────────┴──────────┐
 │ Accounts · Contacts · Invoicing (+cobros) · Expenses · Taxation · Notif.  │
 │ Unidad de trabajo por petición (1 conexión + 1 transacción)  [ADR-010]    │
 └──────┬──────────────────────────┬───────────────────────────────┬────────┘
        │ rol app (sin UPDATE/DELETE│ en tablas fiscales)          │ worker de jobs (scope de tenant)
        ▼                          ▼                               ▼
   PostgreSQL 18            Almacenamiento de objetos           Email (plazos fiscales)
   (roles: app, migrator,   original/ (cifrado SSE/KMS)
    purge, jobs)            derived/ (sin EXIF)
```

**Activos críticos:**
- documentos originales (justificantes que el autónomo debe conservar);
- cifras fiscales estimadas y `TaxFiling` (importes declarados);
- datos personales de terceros (NIF, nombres);
- integridad de la auditoría;
- credenciales y sesión;
- secretos de CI.

### 2.2 Amenazas por categoría (STRIDE) y control principal

| STRIDE | Amenaza | Vector concreto en Contelva | Control principal (§) | Hallazgo |
|---|---|---|---|---|
| Suplantación (S) | Robo de la sesión o de la cuenta | *Phishing*, contraseña reutilizada, cuenta demo pública | MFA en M2, cookie `HttpOnly`/`Secure`/`SameSite=Lax`, reautenticación, cuenta demo de solo lectura (§3) | T-S01 |
| Manipulación (T) | Alterar facturas registradas, gastos o periodos declarados | `UPDATE` directo, revisión en un periodo bloqueado, carrera "presentar" frente a revisión | `REVOKE` + *trigger*; revisiones de solo inserción; bloqueo asesor por periodo; `TaxFiling` inmutable (§5) | FL-A01, FL-A02, T-A01 |
| Manipulación (T) | Inyección en la extracción | Texto adversarial en el ticket (*prompt injection*) | Esquema estricto, validador determinista, revisión humana; casos adversariales en la selección de proveedor (§7) | T-S07 |
| Repudio (R) | Negar un cambio | Corrección sin rastro | Auditoría *append-only* seudónima con cadena por tenant y ejercicio; motivo obligatorio en cada revisión (§5) | — |
| Divulgación (I) | Fuga entre tenants | IDOR/BOLA de lectura y escritura, `IgnoreQueryFilters`, SQL crudo, *jobs* sin tenant | Filtro con nombre, FK compuestas con `tenant_id`, BOLA de escritura, lista blanca de SQL crudo, RLS (spike en M1 / obligatoria en M2) (§5.5) | T-A09, T-A13, T-A16 |
| Divulgación (I) | Datos personales en logs, Sentry, *fixtures* o un repositorio público | *Fixtures* grabadas desde documentos reales, secretos subidos | Canario de NIF/IBAN, *push protection*, *fixtures* solo desde `eval-synthetic` (§8, §9) | T-S05 |
| Divulgación (I) | Enlaces de descarga reenviados | URL prefirmada compartida | Sin URL prefirmadas en el MVP: descarga solo por la API (`GET /documents/{id}/content`, autorizada por tenant) (§3; R-02) | T-S04 |
| Denegación de servicio (D) | Caída del monolito | Bomba de descompresión, PDF malicioso, trabajo *poison* en bucle, abuso de la demo | Límite de píxeles y páginas antes de decodificar, *worker* con límites, `attempts` al tomar el trabajo, `dead`, cuotas y *rate limiting* (§3, §5) | T-S02, T-A08 |
| Elevación de privilegios (E) | El rol de la aplicación con DDL o con `UPDATE` en tablas fiscales | `GRANT ALL` "para que funcione", `Migrate()` al arrancar | Migraciones como *bundle* con `contelva_migrator`; test de catálogo de permisos (§5.4) | T-A14 |

---

## 3. Controles de seguridad por hito

Objetivo para M2: **OWASP ASVS 5.0.0, nivel 2**. VERIFICADO: https://asvs.owasp.org/ (versión estable 5.0.0, 30/05/2025, según `r1-legal-seguridad.md`). El nivel 3 se descarta por desproporcionado. Las referencias de la columna ASVS son la **familia de requisitos**, de forma orientativa: SUPUESTO; la correspondencia exacta por requisito se cierra en E0 contra la lista oficial.

Referencias complementarias:
- OWASP Top 10:2025 (https://top10.owasp.org/2025, VERIFICADO en R1);
- API Security Top 10 2023;
- GenAI/LLM Top 10;
- lecciones 086–094 del máster (`r3-legal-seguridad.md` §2.6).

| # | Control | Familia ASVS (orient.) | M1 demo | M2 producción | ADR |
|---|---|---|---|---|---|
| C1 | Aislamiento de tenant: filtro EF con nombre, `tenant_id` automático y FK compuestas `(tenant_id, id)` | Autorización | ✔ | ✔ | ADR-009, ADR-010 |
| C2 | Test BOLA de **lectura y escritura** por endpoint y por cada campo `*Id` | Autorización | ✔ | ✔ | ADR-009 |
| C3 | RLS en PostgreSQL (rol `app` sin `BYPASSRLS` ni propiedad de tablas, `FORCE ROW LEVEL SECURITY`) | Autorización / Arquitectura | Spike ≤ 8 h en el sprint 1: si pasa, se aplica en M1 | **Obligatoria** | ADR-009 |
| C4 | Autenticación ASP.NET Core Identity, cookie de mismo origen, *rate limit* de login | Autenticación / Sesión | ✔ | ✔ | ADR-014 |
| C5 | MFA (*passkeys* primero, TOTP) y reautenticación en acciones sensibles (exportación completa, cambio de email o MFA, baja) | Autenticación | Opcional; la cuenta demo es de solo lectura y sin MFA | **Obligatoria** | ADR-014 |
| C6 | Sesión: 30 min de inactividad y 12 h absolutas; rotación del identificador al iniciar sesión; pertenencia N:M revalidada en cada petición | Sesión | ✔ | ✔ | ADR-014; T-A16 |
| C7 | Antiforgery **explícito** en un grupo de endpoints para todo método no seguro (incluido DELETE), `HeaderName = X-XSRF-TOKEN`, token renovado tras el login, `Content-Type: application/json` obligatorio | Frontend web / API | ✔ | ✔ | ADR-014; T-S03 |
| C8 | TLS, HSTS, cabeceras de seguridad, CORS restringido | Comunicaciones / Configuración | ✔ | ✔ | — |
| C9 | CSP (`autoCsp`), Trusted Types, prohibido `bypassSecurityTrust*`, salida de OCR tratada como no confiable | Frontend web / Codificación | ✔ | ✔ | ADR-013 |
| C10 | Subida multipart por la API: lista cerrada de formatos, *magic bytes*, `RequestSizeLimit` de 15 MB y `MultipartBodyLengthLimit`, límite de megapíxeles y de páginas **antes** de decodificar, *worker* con límites de memoria y tiempo, PDF sin JavaScript ni adjuntos (detectado con PdfPig), **antivirus** (ClamAV en proceso aparte, *fail-closed*) | Gestión de ficheros | ✔ (sin antivirus: pasa a M2 por E-03) | ✔ (con antivirus) | ADR-012, E-03; T-S02 |
| C11 | Descarga solo por la API (`GET /documents/{id}/content`, autorizada por tenant), con `Content-Disposition: attachment`, `X-Content-Type-Options: nosniff` y CSP `sandbox`; sin URL prefirmadas en el MVP (R-02) | Gestión de ficheros | ✔ | ✔ | ADR-012 (I-01, R-02); T-S04 |
| C12 | Cifrado en reposo de la BD y de los objetos: SSE con claves del proveedor (KMS) y *envelope encryption*; la aplicación no gestiona claves; ADR de claves **en M2** (E-03) | Criptografía / Protección de datos | ✔ | ✔ | ADR-012; T-K01 |
| C13 | Secretos en *vault* o variables del entorno; *push protection* de GitHub; gitleaks en *pre-commit* (recomendado) y en CI; rotación de todo secreto que llegue a un *push* | Configuración | ✔ | ✔ y KMS | T-S05 |
| C14 | Inmutabilidad: `REVOKE UPDATE, DELETE` al rol `app` en las tablas fiscales y *trigger* con **una única excepción**, el rol `contelva_purge` sobre filas con `retain_until` vencido y sin `legal_hold` | Protección de datos / Lógica de negocio | ✔ (solo inserción; rol de purga en M2, E-03) | ✔ | ADR-010, ADR-011, E-03; T-A05 |
| C15 | Auditoría *append-only* seudónima, con cadena *hash* por tenant y ejercicio. Los valores van como **HMAC con clave por tenant guardada fuera de la tabla**. IP y *user agent* en `security_events`, fuera de la cadena, con TTL de 12 meses | Registro de seguridad | ✔ (solo inserción y `security_events`; cadena *hash* segmentada en M2, E-03) | ✔ y exportación WORM en modo *governance* | ADR-010, ADR-011, E-03; T-A06, T-S06 |
| C16 | Un NIF = un tenant (único entre tenants activos, inmutable); el conflicto responde con un mensaje genérico | Lógica de negocio | ✔ | ✔ | ADR-001 bis; T-E01, FL-A10 |
| C17 | LLM y OCR: salida con esquema estricto, sin herramientas, revisión humana obligatoria, cuotas por tenant, minimización en dos pasos | Codificación / Lógica de negocio | ✔ (OCR simulado) | ✔ | ADR-012 |
| C18 | Cadena de suministro: Dependabot, NuGetAudit, `npm audit`, lista de paquetes prohibidos y de licencias permitidas, SBOM | Configuración / Arquitectura | ✔ | ✔ | — |
| C19 | SAST (CodeQL) en PR; DAST con ZAP baseline | Configuración | ✔ (ZAP informativo) | ✔ (ZAP con reglas FAIL y DAST autenticado antes del release) | — |
| C20 | Logs sin datos personales (canario NIF/IBAN); Sentry con `sendDefaultPii=false`, *replay* desactivado y región UE con DPA, o GlitchTip autoalojado | Registro de seguridad | ✔ | ✔ | — |
| C21 | Separación física de entornos; nunca datos reales fuera de producción | Configuración | ✔ | ✔ | ADR-009, ADR-014 |
| C22 | Demo: cuenta del TFM de solo lectura restaurada cada noche (sin tenant efímero, E-03), rol `demo` sin mutaciones de cuenta, OCR simulado fijo, galería de ejemplos sintéticos sin subida de ficheros propios (R-03), límite por IP (`AddRateLimiter`), sin CAPTCHA de terceros (R-07) | Lógica de negocio / Configuración | ✔ | n/a | ADR-014 bis, E-03; T-S01 |
| C23 | Migraciones como *bundle* con `contelva_migrator`, nunca al arrancar; historial por schema; `ALTER DEFAULT PRIVILEGES` | Configuración | ✔ | ✔ | T-A14 |
| C24 | Copias de seguridad y restauración (§10) | Protección de datos | Copia básica | ✔ completa | — |
| C25 | Requisitos de puerta: EIPD, contrato de encargo, política de privacidad, consulta escrita (AEAT o asesor), casos fiscales firmados por un asesor colegiado, revisión del jurista sobre la baja | — | — | ✔ | ADR-001, ADR-011 [HUMANA] |

Fragmento ilustrativo del *trigger* con una sola excepción (C14). No es código de producción:

```sql
-- Rechaza todo UPDATE; solo admite DELETE del rol de purga sobre filas vencidas y sin bloqueo legal.
IF TG_OP = 'UPDATE' THEN RAISE EXCEPTION 'immutable_fiscal_row'; END IF;
IF TG_OP = 'DELETE' AND NOT (current_user = 'contelva_purge'
     AND OLD.retain_until < current_date AND NOT OLD.legal_hold) THEN
  RAISE EXCEPTION 'purge_not_allowed';
END IF;
```

---

## 4. Estrategia de pruebas por capa

### 4.1 Herramientas y licencias

Versiones, licencias y estado consultados el 2026-10-23 en NuGet, npm y la API de GitHub (`r1-qa-fiabilidad.md` §1.1, `r2-qa-fiabilidad.md` y `r5-auditoria-tecnica.md` L-01). Todo VERIFICADO salvo donde se indica.

| Uso | Elegida | Versión | Licencia | Descartadas y por qué |
|---|---|---|---|---|
| Framework .NET | xUnit v3 | 4.0.2 | Apache-2.0 | NUnit 5 y MSTest 4: válidos, pero sin ventaja diferencial. TUnit: soporte en Stryker y en cobertura PENDIENTE |
| Aserciones | AwesomeAssertions | 9.6.0 | Apache-2.0 | FluentAssertions ≥ 8: licencia comercial de Xceed. Shouldly: 21 meses sin release |
| Dobles | Fakes escritos a mano para los puertos; NSubstitute | 6.2.0 | BSD-3-Clause | Moq: riesgo de gobernanza (episodio de SponsorLink en 2023) |
| Integración | Testcontainers.PostgreSql + Respawn + WebApplicationFactory | 4.16.0 / 7.0.0 / 10.0.x | MIT / Apache-2.0 / MIT | EF InMemory y SQLite: dan falsos verdes en restricciones, permisos y concurrencia |
| Arquitectura | TngTech.ArchUnitNET | 0.13.4 | Apache-2.0 | NetArchTest: sin release desde 2021 |
| Pruebas basadas en propiedades (.NET) | CsCheck, **fijada a 4.9.x** | 4.9.1 | Apache-2.0 | FsCheck 3.6: válido pero orientado a F#. CsCheck tiene un solo mantenedor; la 5.0 solo se adopta cuando sea GA (T-L01) |
| Pruebas basadas en propiedades (TS) | fast-check | 4.10.2 | MIT | — |
| *Snapshots* | Verify.XunitV3 | 33.3.4 | MIT | — |
| Mutación | Stryker.NET | 5.0.0 | Apache-2.0 | StrykerJS: el *frontend* no calcula importes |
| Simulación HTTP | WireMock.Net | 2.19.0 | Apache-2.0 | — |
| Datos sintéticos | Bogus + generadores propios de NIF/IBAN válidos y ficticios | 35.6.5 | MIT | — |
| Análisis de PDF | PdfPig | PENDIENTE de versión | Apache-2.0 (SUPUESTO; verificar en E0) | iText: AGPL-3.0 o comercial (lista de prohibidos) |
| Lector QR | ZXing.Net | 0.16.11 | Apache-2.0 | — |
| Antivirus | ClamAV en contenedor aparte | PENDIENTE | GPL-2.0, aceptable como proceso separado sin enlazado | — |
| *Frontend* | Vitest + @testing-library/angular + MSW (solo en componente) | 5.0.5 / PENDIENTE / — | MIT | Karma (deprecado), Jest (un segundo *runner*) |
| E2E y accesibilidad | Playwright + @axe-core/playwright | 1.64.1 / 4.14.0 | Apache-2.0 / MPL-2.0 | — |
| Carga (M2) | k6 | v2.3.0 | AGPL-3.0, solo como herramienta de CI (no se distribuye) | NBomber: de pago para uso organizacional |
| DAST | ZAP baseline | 2.17.0 | Apache-2.0 | — |
| SAST y SCA | CodeQL (SUPUESTO: gratuito en repositorio público), NuGetAudit, `npm audit`, Dependabot | — | — | Snyk: de pago en repositorio privado. Renovate: una pieza más |
| Observabilidad | OpenTelemetry .NET; Sentry (SDK) o GlitchTip | 1.20.1 / 6.12.1 | Apache-2.0 / MIT | — |

**Lista de paquetes prohibidos** (CI): `MediatR` (cualquier versión), `AutoMapper` ≥ 15, `FluentAssertions` ≥ 8, `Hangfire.*` (LGPL-3.0 o comercial), `NBomber`, Duende BFF, `itext*` (AGPL) y `Moq`.

**Licencias permitidas en *runtime*:** MIT, Apache-2.0, BSD, MPL-2.0 y PostgreSQL. AGPL y GPL solo en herramientas de CI o en procesos separados.

### 4.2 Capas, alcance y bloqueo

| Capa | Qué cubre | Herramienta | M1 | M2 |
|---|---|---|---|---|
| Unit de dominio | `Money` (`decimal`, `AwayFromZero` en un único punto), `CalculatedTaxBreakdown`, `DocumentArithmeticValidator`, máquinas de estados, normalización de números de factura | xUnit v3 + AwesomeAssertions | Bloquea el PR | Bloquea el PR |
| Casos fiscales *golden* | Batería de §6 sobre `Taxation.Contracts` | Runner YAML + JSON Schema | Bloquea como regresión (todo en `draft`) | Solo `expert-approved` habilita el perfil en producción |
| Pruebas basadas en propiedades | Invariantes de §6.4 y §5 | CsCheck / fast-check | Bloquea el PR | Bloquea el PR |
| Slice e integración | Endpoint → handler → EF → PostgreSQL. Permisos, *triggers*, restricciones, unidad de trabajo, bloqueos asesores, idempotencia | WebApplicationFactory + Testcontainers (un solo proyecto de integración y una sola instancia por ejecución) | Bloquea el PR | Bloquea el PR |
| Contrato | Captura (*snapshot*) de OpenAPI, deriva del cliente Orval, importes `type: string` y fechas `format: date` | Verify + regeneración de Orval | Bloquea el PR | Bloquea el PR |
| Arquitectura | Fronteras de módulo, `Domain` sin EF ni ASP.NET, sin literales de tipos impositivos fuera de `Taxation`, sin `double`/`float` en `Domain`, `Math.Round` sin modo prohibido fuera de `Money`, lista blanca de `IgnoreQueryFilters`, `SqlQuery`, `FromSqlRaw` y `ExecuteSqlRaw`, sin `MediatR` | ArchUnitNET (+ Sheriff en el *front*, con plan B `eslint-plugin-boundaries`) | Bloquea el PR | Bloquea el PR |
| Seguridad funcional | BOLA de lectura y escritura, antiforgery por método, cookie, rol `demo`, catálogo de permisos | xUnit + WebApplicationFactory | Bloquea el PR | Bloquea el PR |
| RLS | Criterios (a)–(h) de §5.5 | Testcontainers | Spike en el sprint 1 | Bloquea el PR |
| *Frontend* | Formato es-ES de importes, validadores (NIF), formularios, estados de error, vacío y conflicto | Vitest + Testing Library + MSW | Bloquea el PR | Bloquea el PR |
| E2E de humo | *Journeys* de §4.3 contra el *backend* real (Docker Compose) | Playwright (Chromium) | Bloquea el PR | Bloquea el PR |
| E2E multinavegador | Mismos *journeys* | Playwright (Firefox, WebKit) | — | Nocturno, bloquea el release |
| Accesibilidad automática | axe en cada *journey* | @axe-core/playwright | Bloquea (*serious* o *critical*) | Bloquea |
| Accesibilidad manual | T1–T8 con NVDA y TalkBack, WCAG 2.4.11 (foco no oculto) | Checklist versionada | Una vez antes de la demo | En cada release |
| Mutación | `Taxation` + `Money` | Stryker.NET | Informativa, nocturna | ≥ 80 % (SUPUESTO, se ajusta con la primera medición), bloquea el release |
| OCR | §7 | `eval-synthetic` / `eval-real` | `eval-synthetic` en PR | + `eval-real` v1, bloquea el release |
| Rendimiento | Listados, dashboard y estimaciones con 7 ejercicios de datos | k6 | — | Antes de usuarios reales (p95 de lectura < 500 ms, SUPUESTO) |
| DAST | ZAP baseline | ZAP | Informativo contra la demo | Reglas FAIL, bloquea el release |

### 4.3 *Journeys* E2E de humo (M1)

Todos con Page Object Model, selectores `getByRole` y `trace: on-first-retry`, siguiendo las lecciones 065-05 y 067-03 (VERIFICADO: `D:\DessarolloIA\md_docs\065-testing\05-e2e-asistido-por-ia.md`).

| ID | *Journey* | Aserciones clave |
|---|---|---|
| J1 | Alta → registrar una factura emitida en otro sistema (PDF + QR o manual, con adjunto o sistema de origen declarado) → registrar cobro → ver "Impuestos a apartar" y "Cobrado neto del trimestre" | La factura no tiene número sugerido por Contelva (ADR-001 bis); las cifras coinciden con el *golden* |
| J2 | Subir un documento de la galería → `Extracted` → revisar los campos dudosos → confirmar | La estimación cambia solo tras confirmar; aparece el aviso "Guarda el ticket en papel" |
| J3 | OCR caído (*fake*) → `ExtractionFailed` → entrada manual con la imagen guardada | No se pierde el original |
| J4 | Exportación del trimestre (ZIP con CSV, justificantes y manifiesto SHA-256) | El CSV coincide con el *golden*; incluye el anexo de borradores no confirmados (FL-A10) |
| J5 | Doble clic en "Registrar cobro" | Un solo cobro; patrón `aria-disabled` y "Guardando…" anunciado en `aria-live` |
| J6 | Conflicto: dos pestañas corrigen la misma factura | La segunda recibe 412 y el diálogo "Esto cambió en otro dispositivo"; en documentos cerrados no aparece "Mantener mis cambios" |
| J7 | Periodo bloqueado: corregir la transcripción de una factura del trimestre vencido | 409 y la propuesta de "rectificativa o anulación registrada"; un registro nuevo en ese periodo entra como *ajuste posterior* con aviso de diferencias |
| J8 | Demo: la cuenta de solo lectura (sin tenant efímero, E-03) no puede mutar datos ni cambiar email, contraseña ni MFA | 403 en las mutaciones |

No hay E2E *offline* ni de cola en IndexedDB: el MVP no los tiene (ADR-013, I-01 de R5).

---

## 5. Pruebas de concurrencia, idempotencia, inmutabilidad y periodos cerrados

Todas son tests de integración con PostgreSQL real, salvo que se indique otra cosa. Los IDs `PT-nn` se trasladan al backlog (`13-mvp-backlog.md`).

### 5.1 Atomicidad (ADR-010, T-A03)

| ID | Prueba | Resultado esperado |
|---|---|---|
| PT-01 | Lanzar una excepción después del primer `SaveChanges` y antes del *commit* en un slice que escribe negocio, auditoría, idempotencia y `jobs` | Ninguna fila en ninguna de las cuatro tablas |
| PT-02 | Configurar por error `EnableRetryOnFailure` implícito | Lo detecta un test de arquitectura o de arranque, que falla |
| PT-03 | Reintento en el borde: se repite el handler completo con la misma `Idempotency-Key` | Un solo efecto |

### 5.2 Concurrencia (ADR-003, ADR-010)

| ID | Escenario | Control | Resultado esperado |
|---|---|---|---|
| PT-10 | Dos revisiones concurrentes de la misma factura con el mismo `If-Match` | `ETag` = `revision_no`, `UNIQUE (tenant_id, document_id, revision_no)`, el error 23505 se traduce a 412 | Un 201 y un 412 (T-A04) |
| PT-11 | Cobro de 1.000 y revisión del total a 600, a la vez | `pg_advisory_xact_lock(tenant, document)` tomado antes de leer; la invariante se comprueba dentro del bloqueo | Uno de los dos se rechaza; Σ cobros ≤ total vigente (T-A02) |
| PT-12 | N cobros concurrentes por el pendiente completo | Cuenta por cobrar bloqueada | 1 éxito y N−1 respuestas 409 |
| PT-13 | "Registrar la presentación del 303 del 3T" y, a la vez, una revisión que mueve una factura al 3T | `pg_advisory_xact_lock(tenant, period)` en ambos | La revisión ve el periodo bloqueado → 409; nunca entra después del cierre (T-A01, FL-A24) |
| PT-14 | Una revisión cambia `accrualDate` de 10/04 (2T abierto) a 28/03 (1T bloqueado) | Se validan el periodo **anterior y el nuevo** | 409 |
| PT-15 | Cobro o pago de un proveedor en criterio de caja con `paymentDate` en un periodo bloqueado | Se valida el periodo de caja | Se marca como *ajuste posterior* y genera aviso de diferencias; nunca altera `TaxFiling` |
| PT-16 | Edición concurrente de una entidad mutable (contacto, perfil) | `xmin` → `ETag` → 412 | Un 200 y un 412 |

### 5.3 Idempotencia (ADR-010, T-A11)

| ID | Prueba | Resultado esperado |
|---|---|---|
| PT-20 | Dos POST concurrentes con la misma clave y el mismo cuerpo | Un efecto; respuestas idénticas (estado y cuerpo guardados) |
| PT-21 | Misma clave con otro cuerpo (huella SHA-256 del cuerpo canónico) | 422 |
| PT-22 | Misma clave en curso | 409 |
| PT-23 | Misma clave usada por otro usuario o en otra ruta | No colisiona: la clave es `(tenant_id, user_id, method, route_template, key)` |
| PT-24 | La clave caduca a las 24 h | La purga por `jobs` la elimina (tabla mutable, no fiscal) |
| PT-25 | Subir el mismo fichero dos veces (mismo SHA-256 calculado en el servidor) | Se devuelve el existente; si estaba `Discarded`, se reactiva por inserción de estado |
| PT-26 | El mismo ticket en dos fotos (SHA distinto) con NIF del emisor, fecha y total iguales | Aviso de duplicado probable antes de confirmar; la PBT verifica que sin "es otro distinto" no suma dos veces (T-A07) |
| PT-27 | Factura emitida registrada con el número "1/2026" a mano y "2026-001" desde el QR | La normalización (sin espacios, separadores ni ceros a la izquierda) + NIF del emisor + ejercicio **bloquea**, con la salida "es otra factura" (FL-A13) |
| PT-28 | Anular un registro y volver a registrar el mismo número | Se permite: la unicidad vive en `active_invoice_numbers` (tabla no fiscal con `DELETE` al anular) (T-A12) |
| PT-29 | Recibidas: mismo número de dos proveedores distintos | Se permite (clave `(NIF del proveedor, número normalizado)`) |

### 5.4 Inmutabilidad, permisos y purga (ADR-010, ADR-011)

| ID | Prueba | Resultado esperado |
|---|---|---|
| PT-30 | `UPDATE` o `DELETE` con el rol `app` sobre facturas registradas, revisiones, gastos confirmados, cobros, `TaxFiling` y auditoría | SQLSTATE `42501` |
| PT-31 | **Test de catálogo:** `information_schema.role_table_grants` comparado con la lista versionada de tablas mutables | Falla si una tabla fiscal tiene `UPDATE`/`DELETE` para `app` o si una tabla nueva no está clasificada (T-A14) |
| PT-32 | `contelva_purge` sobre una fila no vencida o con `legal_hold` | Excepción del *trigger* |
| PT-33 | `contelva_purge` sobre una fila vencida y sin bloqueo | DELETE OK y "lápida" en la auditoría |
| PT-34 | Purga del almacenamiento de objetos en un *bucket* versionado | `ListObjectVersions` sobre `original/` y `derived/` devuelve 0 (T-K02) |
| PT-35 | Verificador de la cadena de auditoría tras una purga | Sigue verificando; los valores no son recuperables, porque la clave HMAC del tenant se ha destruido (T-S06) |
| PT-36 | `security_events` con más de 12 meses | Purgado; la cadena no se ve afectada (T-A06) |
| PT-37 | Orden de escritura: el objeto se escribe antes de la fila y se simula una caída entre ambos | El resultado es un objeto huérfano, nunca una fila sin objeto; los huérfanos se limpian a las 24 h (T-K02) |
| PT-38 | Migraciones aplicadas con `contelva_migrator`; arranque de la API con `app` | La API no ejecuta `Migrate()`; las tablas nuevas heredan los permisos por defecto |

### 5.5 Multi-tenant (ADR-009)

| ID | Prueba | Resultado esperado |
|---|---|---|
| PT-40 | BOLA de lectura: GET o PUT sobre un recurso de otro tenant | 404 |
| PT-41 | BOLA de escritura: `POST /expenses` con el `supplierId` de otro tenant; `POST /settlements` con el `documentId` de otro tenant | 404 (FK compuesta y validación de las referencias entre módulos) (T-A09) |
| PT-42 | Handler de un *job* | Abre un *scope* con `ITenantContext = job.tenant_id`; sin él, falla (T-A16) |
| PT-43 | Pertenencia revocada | La siguiente petición ya no accede, sin esperar a las 12 h |
| PT-44 | NIF ya usado por otro tenant activo | Rechazo con un mensaje genérico, sin revelar la existencia (T-E01, T-A13 h) |
| RLS (a) | Dos tenants intercalados sobre la misma conexión física (`Max Pool Size=1`) | Ninguno ve filas del otro |
| RLS (b) | Consulta sin `app.tenant_id` | 0 filas (*fail-closed*) |
| RLS (c) | El rol `app` no es propietario, no tiene `BYPASSRLS` y la tabla tiene `FORCE` | Lo verifica una consulta a `pg_roles` y a `pg_class` |
| RLS (d) | Un `SaveChanges` que falla | No deja el `set_config` en la petición siguiente |
| RLS (e) | `set_config(..., true)` dentro de la transacción por petición | Toda consulta va dentro de esa transacción |
| RLS (f) | Prueba con el *pooler* real del entorno de destino | Sin fuga en modo transacción |
| RLS (g) | El rol técnico (*jobs*, reconciliación) | Usa otra cadena de conexión, cargada solo por el proceso de *jobs* |
| RLS (h) | Violación de una `UNIQUE` global | Respuesta genérica, sin canal encubierto |

Los criterios (a)–(d) proceden de QA (`r2-qa-fiabilidad.md`) y los (e)–(h) de T-A13. Si el spike falla, se redacta un ADR y RLS pasa a ser obligatoria en M2. **Nunca habrá datos reales sin RLS** (ADR-009).

### 5.6 Periodos cerrados y lo declarado (ADR-003 bis)

| ID | Prueba | Resultado esperado |
|---|---|---|
| PT-50 | Cierre automático: el 21/10 el 3T no está marcado | El 303, el 130 y el 115 del 3T quedan bloqueados por plazo vencido; aparece la tarea "¿Presentaste el 3T?" |
| PT-51 | Presentación por modelo: se registra el 303 del 3T, pero no el 130 | La reserva del 130 del 3T se mantiene (FL-A06) |
| PT-52 | `TaxFiling` registrado | Es inmutable (42501); una corrección es otra `TaxFiling` rectificativa vinculada |
| PT-53 | Gasto de febrero registrado en mayo con el 1T declarado | No altera `TaxFiling`; queda marcado como *ajuste posterior*; aviso de diferencias con importe; c05 del 2T = lo declarado (TC-35) |
| PT-54 | No existe operación de desbloqueo en el MVP | La API no expone ningún endpoint de desbloqueo; lo comprueba un test de contrato |
| PT-55 | Libros exportados de un periodo declarado | Contienen lo vigente y, aparte, la lista de *ajustes posteriores* |

**Fase 2 (archivados del MVP):**
- numeración 1..n sin huecos con 50 emisiones paralelas (`UPDATE … RETURNING` en la transacción);
- cadena *hash* por (SIF, obligado): altas y anulaciones en una sola cadena, verificado en https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/caracteristicas-requisitos-sif-trazabilidad.html;
- envío a la AEAT sin duplicados ante *timeout* ambiguo (WireMock.Net), con reintento HTTP desactivado para los POST (`DisableForUnsafeHttpMethods`; VERIFICADO: https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience).

---

## 6. Batería de casos fiscales (todos en **BORRADOR**)

**Estado:** ningún caso está firmado. Todos llevan `status: draft` y bloquean CI como regresión, pero **no habilitan el cálculo con datos reales** hasta que un asesor fiscal colegiado los firme (`expert-approved`), que es requisito de M2 [HUMANA].

### 6.1 Formato

- **Espacio de nombres único** `FIS-TC-nn` (FL-A18).
- Ubicación: `tests/fiscal-cases/<dominio>/<ejercicio>/*.yaml`, validados con un JSON Schema.
- Campos:
  - `id`, `description`, `inputs`;
  - `expected`, con las **casillas intermedias** del 303 y del 130, no solo el resultado;
  - `legalBasis` (URL);
  - `ruleScope` ∈ {`document`, `period`, `fiscalYear`} (FL-A19);
  - `validFrom` y `validTo`;
  - `status`, `validatedBy` y `validatedOn`;
  - `milestone` ∈ {M1, M2, phase2}.
- Las reglas son datos en `src/Modules/Taxation/Rules/<año>/*.json`. Solo cambian por PR, con su caso y la aprobación de CODEOWNERS (ADR-005). No hay edición en caliente.

**Reglas de diseño de casos:**
- Ningún importe parcial se repite entre conceptos distintos.
- Cada fórmula tiene al menos un caso límite.
- Cada regla tiene un caso dentro y otro fuera de su vigencia.

### 6.2 Resumen de la batería

Fuentes: `r3-fiscal.md` §2.10, con las correcciones de `r5-resolucion-coordinador.md` y `r5-auditoria-fiscal-legal.md`. Fixture F-D de `r3-fiscal.md` §2.6, salvo que se indique otra cosa.

| Grupo | Casos | Notas y correcciones |
|---|---|---|
| **-REG: coherencia de documentos registrados** (M1) | FIS-TC-04, 05, 05b, 06, 20 | Validador con tolerancia por tipo `max(0,01; 0,005 × n.º de líneas)` y 0,01 en el total; solo avisa (ADR-012). TC-05b: 0,50 × 21 % = **0,11** (`AwayFromZero`) |
| **-SIM: simulación de líquido y retención** (M1) | FIS-TC-01, 02, 03 | Sin documento emitido |
| **Rectificativas registradas** (M1) | FIS-TC-13-REG (por diferencias: −200 / −42 / +30 → **−212,00**). **FIS-TC-13S (nuevo):** original base 1.000 / IVA 210; rectificativa **por sustitución** base 1.200 / IVA 252 → devengado **252**, no 462; el 130 suma 1.200 de ingresos, no 2.200. **FIS-TC-13RR (nuevo):** rectificativa sobre rectificativa → efecto = último estado vigente de la cadena | ADR-005 bis; FL-A03. Una sustitución sin referencia a la original se rechaza |
| **Periodo de imputación de rectificativas** | **FIS-TC-45 (nuevo):** rectificativa de +100 € de IVA sobre una factura del 2T declarado, registrada en el 4T → aviso de diferencias en el 2T; una rectificativa que reduce el IVA se imputa en el periodo de la rectificación | FL-A21 (PLAUSIBLE, art. 89.Cinco LIVA, lo confirma el asesor) |
| **303** | FIS-TC-07 corregido (ticket base 45,00 / cuota 9,45 → deducible **220,50**; R303 **1.879,50**), FIS-TC-08 (**610,00**) | — |
| **130 por casillas** | FIS-TC-09 (600 / 500), 09b (**300**), 09c (**0**), 09d (**250**), 09e (**200**), FIS-TC-10 (no obligado si ≥ 70 % retenido) | Casillas según las instrucciones oficiales (VERIFICADO, URL en §6.3) |
| **Lo declarado frente al recálculo** (ADR-003 bis) | **FIS-TC-35:** gasto de 1.000 € de febrero registrado en mayo con el 1T declarado (c07 = 600) → c05 del 2T = **600** (lo declarado) y pago del 2T = **300**, no 500. **FIS-TC-36:** factura de base 2.000 / IVA 420 del 2T declarado, registrada en noviembre → aviso "+420 € de IVA" y reserva de la diferencia. **FIS-TC-37:** compensación declarada del 3T (−300) frente a la recalculada (−100) → se aplica **−300** y se avisa | FL-A01 |
| **4T y devolución** | **FIS-TC-38:** 4T a −800 con "devolución" → el 1T siguiente (devengado 1.000, deducible 200) reserva **800**, no 0 | FL-A04; solo la compensación se arrastra |
| **Colchón de la Renta** | **FIS-TC-39:** no obligado al 130, colchón al 25 %, RN 2026 = 30.000, retenciones 4.500 → reserva de **3.000** que **persiste** el 01/01/2027 hasta registrar la Renta de 2026 | FL-A05; ADR-005 bis |
| **Devengo** | **FIS-TC-40:** servicio prestado el 28/09 y facturado el 05/10 con `operationDate` informada → IVA en el **3T**; si no se informa, se toma la fecha de expedición y se avisa al cruzar trimestre | FL-A09 (PLAUSIBLE: criterio para servicios, lo confirma el asesor) |
| **Inicio de actividad** | **FIS-TC-41:** sin actividad el año anterior → c13 = **100**. **FIS-TC-10b:** inicio con todas las facturas retenidas → pregunta del alta sobre el 70 % | FL-A15; FL-A29 (PLAUSIBLE) |
| **Proveedor en criterio de caja** | FIS-TC-21 (deducible al pagar). **FIS-TC-21b:** pago parcial → `cuota × pagado / total`. **FIS-TC-21c:** sin pago → deducible el 31/12 del año siguiente | FL-A16 (PLAUSIBLE) |
| **Inversión del sujeto pasivo recibida** | **FIS-TC-43 (nuevo):** gasto UE de base 100 al 21 %, afecto al 50 % → **bloqueado con explicación** hasta M2 (devengaría 21 y deduciría 10,50: no neutro). En M1 completo solo se admite proveedor UE con gasto 100 % afecto; en M1-mínimo se bloquea toda la ISP recibida | FL-A22; R-10. Proveedor no UE: bloqueado con explicación hasta M2 (R-10) |
| **Total del QR** | **FIS-TC-42 (nuevo):** QR con total 1.210 en una factura con retención de 150 → `qrTotal` 1.210 ≠ `payableTotal` 1.060 sin aviso de incoherencia | FL-A20 (PLAUSIBLE, verificar en la especificación de la AEAT) |
| **Devoluciones a clientes** | **FIS-TC-44 (nuevo):** factura cobrada (1.060) + rectificativa de −212 + `refundToCustomer` de 212 → saldo de la cuenta = 0; libros sin un gasto ficticio | FL-A23 |
| **Periodo de alta** | **FIS-TC-46 (nuevo):** alta en octubre de 2026 con facturas de 2T y 3T → con `fiscalStartPeriod` = 4T no se reservan el 2T ni el 3T | FL-A17 |
| **Cierre y "Impuestos a apartar"** (ADR-006 bis) | **FIS-TC-47 (nuevo):** 6 trimestres vencidos y sin marcar → el trimestre en curso y el anterior si sigue en plazo se reservan como pendientes; los vencidos sin `TaxFiling` siguen sumando con la etiqueta "Fuera de plazo – pendiente de registrar" y generan la tarea "¿Presentaste…?" (R-06). **FIS-TC-48 (nuevo):** presentación por modelo (ver PT-51). **FIS-TC-49 (nuevo, BORRADOR):** 2T vencido sin `TaxFiling` con un 303 a ingresar de 400 → sigue sumando 400 en "Impuestos a apartar" con la etiqueta "Fuera de plazo – pendiente de registrar"; deja de sumar al registrar la `TaxFiling` o cuando el usuario indica que no aplica (pendiente de firma del asesor) | T-A10, FL-A06; R-06 |
| **Reservas y cifra principal** | FIS-TC-25 (**4.740,00**), 25b (**4.590,00**, variante "retención al cobro"; decide el asesor), 26 (**5.800,00**), 27 (**3.640,00**), 28 (antes **400,00** → después **100,00**, más el "pendiente de pago" de 300 hasta su cargo), 29 (**+605,00**), **30 corregido: 4.900,00 / 4.950,00** (la RETA de octubre también resta), 31 (**4.850,00**), 32 (**500,00 / 1.000,00**), 33 (**Impuestos a apartar = 260,00**: cifra principal de M1), 34 (sin cambios hasta confirmar) | ADR-005 bis y ADR-006 bis. En **M1** se prueban `reservas`, "Impuestos a apartar" y "Cobrado neto del trimestre" (cobros − pagos del trimestre, **sin** restar reservas: FL-A18). Los valores de "Disponible" de TC-25…31 son de **M2** |
| **Deducibilidad** | FIS-TC-11a (**7,26**, por defecto) y 11b (**1,26 / 6,00**, variante del asesor), 12 (RETA 900), 14 (347: 3.005,06 / 3.005,07), 15 (**500**), 16 (**1.500 / 2.000**, en 2025) | Porcentaje de 2026 PENDIENTE del asesor (FL-A27); `ruleScope = fiscalYear` |
| **Vigencias** | FIS-TC-24 (regla con `validTo` 30/06/2026 frente a una operación del 15/07 → 21 %) | — |
| **Bloqueos del alta** | FIS-TC-17 (emisión a la UE), 18 (exenta), **19 ampliado** (módulos, recargo de equivalencia, Canarias, prorrata, **casilla 16 por vivienda** y **criterio de cobros y pagos del IRPF**: FL-A28), 22 (moneda extranjera), 23 (borrado dentro de plazo) | Un perfil no soportado se bloquea; nunca se calcula en silencio |
| **Fase 2** (`phase2`, informativos) | Versión de emisión de TC-01 a TC-05b y TC-13 | — |

Los IDs FIS-TC-42 a FIS-TC-49 son una **propuesta de numeración** de este documento (ver la observación O-4).

### 6.3 Fuentes de los casos

- Instrucciones del modelo 130 (casillas 05, 07, 12–19), VERIFICADO: https://sede.agenciatributaria.gob.es/Sede/impuestos-tasas/impuesto-sobre-renta-personas-fisicas/modelo-130-irpf______esionales-estimacion-directa-fraccionado_/instrucciones.html
- Autoliquidación rectificativa del 303, VERIFICADO por FL (FL-A14): https://sede.agenciatributaria.gob.es/Sede/ayuda/manuales-videos-folletos/manuales-practicos/manual-iva-2025/capitulo-08-gestion-iva/modelo-303-autoliquidacion-rectificativa.html
- RD 1619/2012 (arts. 6, 7.2 y 15), VERIFICADO: https://www.boe.es/buscar/act.php?id=BOE-A-2012-14696
- Criterio de caja (AEAT), VERIFICADO en R3: https://sede.agenciatributaria.gob.es/Sede/iva/regimenes-tributacion-iva/criterio-caja/contenido-regimen.html

### 6.4 Invariantes (pruebas basadas en propiedades)

| ID | Invariante |
|---|---|
| I1 | Cada cuota aporta como mucho una vez a `reservaIVA` |
| I2 | Presentar y pagar un modelo por su importe estimado no cambia la cifra disponible (M2) ni duplica el "pendiente de pago" |
| I3 | Cada componente de `reservas` es ≥ 0 |
| I4 | Cobrar una factura del trimestre abierto aumenta el "Cobrado neto" exactamente en el líquido cobrado |
| I5 | Un documento sin confirmar no altera las reservas |
| I6 | Ningún pago resta a la vez en `cashBase` y en `compromisos` |
| I7 | Una cuota con cargo posterior a D resta exactamente una vez, registrada o no (FL-A08) |
| I8 | Para todo periodo con `TaxFiling`, las casillas que remiten a ese periodo usan lo declarado; el recálculo solo genera un aviso de diferencias (FL-A01) |
| I9 | Σ cobros − Σ devoluciones ≤ total vigente de la cadena de rectificativas (T-A02, FL-A23) |
| I10 | Un `CalculatedTaxBreakdown` no varía al permutar las líneas; la cuota por tipo se redondea una sola vez |
| I11 | El validador de documentos nunca modifica los importes de entrada |
| I12 | `retainUntil` ≥ 31/12 de N+7 para todo documento fiscal; con `legal_hold`, nunca se purga (ADR-011) |

---

## 7. Evaluación del OCR

Fuente: `r3-ia-ocr.md` §2.8 y ADR-012.

| Conjunto | Contenido | Dónde | Uso |
|---|---|---|---|
| `eval-synthetic` | Documentos sintéticos y respuestas **grabadas** del proveedor, más casos adversariales de inyección | Repositorio de evaluación | Cada PR, de forma determinista: *mapping*, validador, *scoring*, estados (`Uploaded → Queued → Extracting → Extracted \| ExtractionFailed → Confirmed \| Discarded`) |
| `eval-real v0` | 60–80 documentos reales con consentimiento | Cifrado en la UE, fuera del repositorio, con plazo de borrado y cubierto por la EIPD | Elección del proveedor en M1, con umbrales **provisionales** y su intervalo de confianza (±3,3 puntos con n = 70) |
| `eval-real v1` | ≥ 200 documentos | Ídem | Obligatorio antes de M2; bloquea el release |

**Reglas:**
- Las *fixtures* del repositorio **solo** se graban desde `eval-synthetic`. Un test canario de NIF e IBAN recorre `tests/**/fixtures` (T-S05).
- La evaluación en vivo es un *workflow* manual o nocturno en un entorno protegido, sin secretos para los PR de *forks*. Es obligatoria en todo PR que cambie proveedor, modelo, prompt o umbral.
- **Umbrales de M2:** total ≥ 98 %, fecha ≥ 97 %, NIF ≥ 95 %, desglose de IVA ≥ 90 %, errores con confianza alta ≤ 1 %, coste por documento y latencia P95. Son SUPUESTO y [HUMANA].
- **Defensas OWASP LLM en la puerta de selección** si el proveedor es generativo (por ejemplo, Mistral OCR con anotaciones) (T-S07):
  - esquema estricto;
  - un campo que contradice el QR o la aritmética nunca se muestra como "alta confianza";
  - casos adversariales en `eval-real` como criterio de aceptación.
- **Test de configuración:** *endpoint* en región UE, versión del modelo fijada (nunca `latest`), derivado sin EXIF, interruptor para desactivar el proveedor.

---

## 8. Quality gates en CI (GitHub Actions)

### 8.1 Bloquean el merge del PR (desde M1)

1. *Build* con analizadores (`TreatWarningsAsErrors` en `Domain` y `Features`).
2. Unit, slice e integración, contrato, arquitectura, seguridad funcional (§4.2).
3. Casos *golden* (en regresión) y gate `fiscal-change-without-case`: un *diff* en `src/Modules/Taxation/**` sin un *diff* en `tests/fiscal-cases/**` hace fallar el PR.
4. Pruebas basadas en propiedades.
5. Cobertura de **ramas ≥ 95 %** en `Taxation` y `Money`, con *ratchet* (no puede bajar). El resto es solo informe (lección 067-02).
6. E2E de humo + axe.
7. Seguridad:
   - *push protection* y escaneo de secretos;
   - NuGetAudit y `npm audit` (High/Critical);
   - CodeQL;
   - lista de paquetes prohibidos y de licencias permitidas;
   - canario de NIF/IBAN en logs y *fixtures*.
8. *Budgets* del *bundle* de Angular (T-P02).
9. **CODEOWNERS humano** en:
   - `src/Modules/Taxation/**` y `src/Modules/Taxation/Rules/**`;
   - `tests/fiscal-cases/**` y *snapshots*;
   - migraciones;
   - autenticación y tenancy;
   - permisos y *triggers*;
   - las listas blancas de SQL crudo y de `IgnoreQueryFilters`.

   El revisor IA (lección 052) comenta, pero no cuenta como aprobación.

### 8.2 Bloquean el release (M2)

- Stryker ≥ 80 % (SUPUESTO).
- E2E multinavegador.
- ZAP con reglas FAIL y DAST autenticado.
- `eval-real v1`.
- k6 frente a los SLO.
- Restauración en verde en los últimos 31 días.
- Revisión manual de accesibilidad.
- Casos `expert-approved` para todo perfil habilitado.
- RLS (a)–(h) en verde.

### 8.3 Solo informativos

Cobertura global, Lighthouse y Stryker en M1.

**Secretos de CI:** solo en *environments* protegidos; ninguno disponible para PR de *forks*. La semilla TOTP de los E2E se genera en el test o vive en un *environment* protegido, **nunca** en el *seed* del repositorio (T-S05).

**Coste de la infraestructura de calidad** (SUPUESTO, de `r3-qa-fiabilidad.md` §2.14): ≈ 75 h en M1 y ≈ 51 h en M2. Los tests de cada funcionalidad van dentro de su épica (ADR-016). Los deltas de R5 (unidad de trabajo, bloqueos, subida, demo efímera) los recalcula `13-mvp-backlog.md`.

---

## 9. Observabilidad

- **OpenTelemetry .NET** (trazas, métricas y logs) con exportación OTLP. Logs estructurados con `correlation_id`.
- **Sin datos personales en logs:**
  - redacción por clasificación de datos (`Microsoft.Extensions.Compliance.Redaction`, SUPUESTO);
  - canario de NIF/IBAN en CI;
  - EF Core 10 redacta las constantes del SQL en el log (VERIFICADO por Arquitectura: https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-10.0/whatsnew).
- **Errores:**
  - Sentry (SDK MIT) en región UE con DPA, o GlitchTip autoalojado en la UE;
  - `sendDefaultPii=false`, *replay* desactivado, `beforeSend` que limpia los datos;
  - *tunnel* a través de una ruta del BFF (lección 068-02, VERIFICADO: `D:\DessarolloIA\md_docs\068-observabilidad-con-sentry\02-implementacion-de-sentry.md`);
  - `tracesSampleRate` 0,1 en producción y *release health* por versión (lección 068-03).
  - RUM en el navegador sin consentimiento: PENDIENTE del criterio legal de la EIPD [HUMANA].
- **Métricas y alertas de negocio:**

  | Señal | Alerta |
  |---|---|
  | Ruptura de la cadena de auditoría | P1 |
  | Hallazgo en `integrity_findings` (reconciliación nocturna; un huérfano entre tenants es **incidente de seguridad**) | P1 |
  | Trabajos `dead` o con *lease* vencido (tablero mínimo) | P2 |
  | Antigüedad de la cola de trabajos | P2 |
  | Error 412/409 por minuto (detecta bucles de reintento) | P3 |
  | Tasa de `ExtractionFailed` | P3 |
  | Purgas ejecutadas (lápidas) | Informativa |
  | Fallos del antivirus (*fail-closed*; M2, E-03) | P2 |

- **Health checks** de BD, almacenamiento, cola y, desde M2, antivirus, separados en *liveness* y *readiness*.
- **Resiliencia HTTP saliente:**
  - `Microsoft.Extensions.Http.Resilience` 10.11;
  - para OCR, el handler estándar con timeouts ajustados;
  - para todo POST no idempotente, `DisableForUnsafeHttpMethods()`, porque por defecto el handler reintenta todos los métodos (VERIFICADO, URL en §5.6).

---

## 10. Copias de seguridad y restauración

| Elemento | M1 | M2 |
|---|---|---|
| BD | Copia lógica diaria cifrada | PITR + copia lógica diaria cifrada en **otra región del EEE** |
| Objetos | Versionado | Versionado + *object lock* en modo **governance** (la omisión del bloqueo solo con un rol separado con MFA y alerta) + **réplica entre regiones** con *object lock* también en el destino (T-K02). Proveedor S3 compatible en la UE: PENDIENTE |
| Claves | SSE/KMS del proveedor (ADR-012) | Ídem. Si en el futuro se cifra en el lado del cliente: KEK protegida contra el borrado durante 10 años, *escrow* documentado y *scrubbing* que **descifra** una muestra (T-K01) |
| Restauración | Prueba manual antes de la demo | **Mensual automatizada** en un contenedor: conteos, verificador de auditoría, *scrubbing* completo con lista de discrepancias objeto↔fila y smoke de la API. **Simulacro trimestral** con RTO/RPO medidos |
| *Scrubbing* | Semanal por muestreo | Semanal con rotación (100 % al mes), huérfanos en ambos sentidos; alimenta la métrica "justificantes perdidos = 0" |

El *runbook* de restauración PITR incluye un paso obligatorio de *scrubbing*. Al restaurar a T, los objetos posteriores quedan huérfanos y los purgados entre T y ahora quedan como referencias rotas que hay que listar (T-K02).

---

## 11. Datos de prueba y entorno de demo

- **Datos sintéticos:**
  - Bogus y generadores propios de NIF, NIE, CIF e IBAN con dígito de control válido pero ficticios;
  - *seed* determinista;
  - galería de documentos de ejemplo.
- **Nunca datos reales fuera de producción** (ADR-009). La única excepción es `eval-real`, con consentimiento, aislado y fuera del repositorio.
- **Demo** (ADR-014 bis, modificado por E-03):
  - ~~"Probar la demo" crea un **tenant efímero por visitante** (caduca a las 24 h) con datos sintéticos;~~ *→ Eliminado por E-03: la demo usa solo la cuenta de solo lectura.*
  - OCR simulado fijo, sin bandera de OCR real en el despliegue público (el vídeo se graba en local);
  - sin subida de ficheros propios: solo la galería de documentos de ejemplo sintéticos (R-03);
  - limitación de peticiones por IP (`AddRateLimiter`) en el inicio de sesión de la demo; sin CAPTCHA de terceros (R-07);
  - las credenciales que exige el TFM [TFM] corresponden a una **cuenta de solo lectura** con datos sintéticos, restaurada cada noche, sin MFA y con el rol `demo` sin mutaciones de cuenta;
  - infraestructura físicamente separada de producción;
  - banner fijo "Datos ficticios. Sin validez fiscal";
  - ninguna conexión con la AEAT.

---

## 12. Matriz de riesgos

P = probabilidad y I = impacto (A alto, M medio, B bajo).

### 12.1 Riesgos principales del MVP (incluye los críticos y altos de R5, ya resueltos en un ADR)

| # | Riesgo | P | I | Control | Prueba | Hito | Origen |
|---|---|---|---|---|---|---|---|
| R01 | Estimación de IVA o IRPF errónea (regla, redondeo o casillas) | M | A | Motor único en `Taxation`; reglas como datos por PR; `AwayFromZero` | *Golden* §6 + I1–I12 + Stryker | M1 (*draft*) / M2 (firmados) | ADR-005 |
| R02 | Trimestre declarado alterado en silencio | M | A | `TaxFiling`, cierre automático por modelo, bloqueo asesor por periodo, aviso de diferencias | PT-13/14/15/50–55, FIS-TC-35..37 | M1 | FL-A01, FL-A02, T-A01 |
| R03 | Rectificativa por sustitución contada dos veces | M | A | `correctionMethod` y cadena `correctsInvoiceId` | FIS-TC-13S y 13RR | M1 | FL-A03 |
| R04 | Devolución del 4T compensada además en el 1T | M | A | Opción guardada en `TaxFiling` | FIS-TC-38 | M1 | FL-A04 |
| R05 | El colchón de la Renta desaparece el 1 de enero | M | A | Colchón por ejercicio hasta registrar la Renta | FIS-TC-39 | M1 | FL-A05 |
| R06 | Reserva inflada por trimestres no marcados | A | A | Cierre automático; los vencidos sin `TaxFiling` siguen sumando como "Fuera de plazo – pendiente de registrar", con tarea (R-06) | FIS-TC-47, FIS-TC-49, PT-50 | M1 | T-A10 |
| R07 | Saldo declarado obsoleto que infla el "Disponible" | M | A | "Disponible" fuera de M1; en M2 con la antigüedad visible y aviso al superar 7 días | Test de UI de la antigüedad | M2 | FL-A07 |
| R08 | Oráculo de un caso *golden* erróneo | M | A | Recalculado independiente; firma del asesor | TC-30 corregido; revisión cruzada de los casos | M1/M2 | FL-A08 |
| R09 | IVA imputado al trimestre equivocado (devengo) | M | A | `accrualDate = operationDate ?? issueDate`, con aviso | FIS-TC-40 | M1 | FL-A09 |
| R10 | Contelva expuesta al art. 201 bis LGT aunque no emita | M | A | ADR-001 bis: inalterabilidad, trazabilidad, un NIF = un tenant, borradores visibles, sin numeración sugerida | PT-30/31/44, J1, J4 | M1 | FL-A10 |
| R11 | Contelva como SIF de hecho | M | A | Adjunto o sistema de origen obligatorio; `issueDate ≤ hoy`; sin PDF de factura; consulta escrita | Test de contrato: ninguna vista con formato de factura ni número generado | M1 / M2 (consulta) | FL-A11 |
| R12 | Conservación sin base tras la baja | M | A | Exportación, periodo de gracia, devolución y supresión salvo obligación propia; revisión del jurista | Test de la baja con `FakeTimeProvider` | M2 [HUMANA] | FL-A12, ADR-011 bis |
| R13 | Factura registrada dos veces | A | A | Número normalizado + NIF + ejercicio bloquea | PT-27/28/29 | M1 | FL-A13 |
| R14 | Atomicidad rota entre negocio, auditoría, idempotencia y trabajos | M | A | Unidad de trabajo por petición | PT-01/02/03 | M1 | T-A03 |
| R15 | Cobros que superan el total | M | M | Bloqueo asesor por documento | PT-11/12, I9 | M1 | T-A02 |
| R16 | Revisiones concurrentes que se pisan | M | M | `ETag` = `revision_no` → 412 | PT-10, J6 | M1 | T-A04 |
| R17 | Purga imposible o hecha a mano sin auditoría | M | A | Rol `contelva_purge` y *trigger* con una sola excepción | PT-32/33/34 | M2 | T-A05 |
| R18 | IP retenida 7–10 años en la cadena | A | M | `security_events` fuera de la cadena, TTL de 12 meses | PT-36 | M1 | T-A06 |
| R19 | El mismo ticket deducido dos veces | A | A | Aviso de duplicado probable antes de confirmar | PT-26 | M1 | T-A07 |
| R20 | Trabajos huérfanos, en bucle o duplicados | M | M | *Lease*, `attempts` al tomar, `dead`, deduplicación de efectos, corte del *polling* | Test que mata el *worker*; *poison* → `dead`; email único por (tenant, obligación, periodo) | M1 | T-A08 |
| R21 | BOLA de escritura | M | A | FK compuestas y validación con 404 | PT-41 | M1 | T-A09 |
| R22 | Demo secuestrada o con datos reales visibles | A | M | Cuenta de solo lectura restaurada cada noche (sin tenant efímero, E-03), rol `demo`, galería, límite por IP | J8, PT de rol `demo`, ZAP | M1 | T-S01 |
| R23 | Caída por un fichero malicioso | M | A | C10 | Bomba de 60.000 × 60.000 px rechazada sin decodificar; PDF con `/JavaScript` rechazado; EICAR rechazado (M2, con el antivirus, E-03) | M1/M2 | T-S02 |
| R24 | Pérdida de justificantes por las claves | B | A | SSE/KMS del proveedor y ADR de claves en M2 (E-03) | Restauración + *scrubbing* | M2 | T-K01 |
| R25 | Fuga entre tenants | M | A | C1–C3 | PT-40..44 y RLS (a)–(h) | M1/M2 | ADR-009 |
| R26 | Datos personales en logs, Sentry o el dataset | M | A | C15, C20, §7 | Canario; revisión de la EIPD | M1/M2 | — |
| R27 | El agente "arregla" un test cambiando el resultado esperado | A | A | CODEOWNERS en casos y *snapshots*; gate de rutas; mutación | Gate de CI + revisión humana | M1 | [PM] |
| R28 | OCR mal calibrado: el usuario confirma errores | M | A | Umbrales por campo; resaltado de campos dudosos; nada computa sin confirmar | `eval-real`, I5 | M2 | ADR-012 |
| R29 | Backup inservible | M | A | §10 | Restauración mensual | M2 | — |
| R30 | Cambio normativo no reflejado | M | A | Reglas con `ruleScope`, revisión trimestral, `pendingRegulatoryReview` | *Golden* por ejercicio | M2 | FL-A19 |

### 12.2 Hallazgos MEDIOS y BAJOS de R5: control y prueba

Todos se trasladan a `13-mvp-backlog.md` como tarea o prueba con su ID.

**Auditoría técnica (`r5-auditoria-tecnica.md`)**

| ID | Sev. | Hallazgo | Control | Prueba | Hito |
|---|---|---|---|---|---|
| T-A11 | MEDIA | Ámbito, TTL, huella y almacenamiento de la idempotencia sin definir | Clave `(tenant, user, method, route, key)`, SHA del cuerpo canónico, respuesta guardada, TTL de 24 h y misma transacción que el efecto | PT-20..25 | M1 |
| T-A12 | MEDIA | `UNIQUE` sobre el número impide anular y volver a registrar | Tabla no fiscal `active_invoice_numbers`, con `DELETE` al anular; clave `(tenant, issuer_tax_id, fiscal_year, normalized_number, disambiguator)`, sin serie (ver `08`) | PT-28 | M1 |
| T-A13 | MEDIA | RLS con *pooling* y canales encubiertos | Criterios (e)–(h) añadidos al spike | RLS (e)–(h) | M1 spike / M2 |
| T-A14 | MEDIA | Migraciones con un rol restringido | *Bundle* con `contelva_migrator`, `DEFAULT PRIVILEGES`, historial por schema | PT-31, PT-38 | M1 |
| T-A15 | MEDIA | La reconciliación no define qué hace con los huérfanos | `integrity_findings` + alerta al operador + cifra "en revisión" + *runbook*; un huérfano entre tenants es un incidente de seguridad | Siembra de una referencia rota → hallazgo y alerta | M1 |
| T-A16 | MEDIA | `IgnoreQueryFilters`, SQL crudo y *jobs* sin tenant | Lista blanca con CODEOWNERS; *scope* de tenant obligatorio en los *jobs*; pertenencia revalidada en cada petición | Regla ArchUnitNET, PT-42/43 | M1 |
| T-S03 | MEDIA | El antiforgery no cubre JSON ni DELETE | Filtro de grupo explícito, `HeaderName`, renovación tras el login, `Content-Type` obligatorio | Por cada método no seguro, incluido DELETE: sin token → 400; con token → OK | M1 |
| T-S04 | MEDIA | Las URL prefirmadas escapan a la revocación | Sin URL prefirmadas en el MVP: descarga solo por `GET /documents/{id}/content`, autorizada por tenant, con `Content-Disposition: attachment` y `nosniff` (R-02) | Test: no existe ninguna URL prefirmada; los documentos solo se sirven por la API autenticada y autorizada por tenant | M1 |
| T-S05 | MEDIA | Secretos y datos reales en el repositorio público | *Push protection*; *fixtures* solo desde `eval-synthetic`; semilla TOTP fuera del *seed* | Canario sobre `tests/**/fixtures`; escaneo de secretos | M1 |
| T-S06 | MEDIA | *Hash* con sal de valores de baja entropía, reversible | HMAC con clave por tenant fuera de la tabla, destruida al purgar | PT-35 | M1 |
| T-S07 | MEDIA | Inyección de prompt si el extractor es generativo | Defensas OWASP LLM en la puerta de selección | Casos adversariales en `eval-real` | M1 (selección) |
| T-K02 | MEDIA | Orden objeto↔fila, réplica, purga de versiones y restauración cruzada | Objeto primero y luego la fila; réplica con *object lock*; purga de todas las versiones; *scrubbing* tras PITR | PT-34, PT-37, *runbook* de restauración | M1/M2 |
| T-E01 | MEDIA | Tenant ≠ obligado tributario | NIF único entre tenants activos e inmutable; en la fase 2, cadena por `obligado_nif` | PT-44 | M1 |
| T-E02 | MEDIA | Factura electrónica B2B: XML firmado, XXE, estados de pago | Tipo de documento XML sin derivado ni OCR; parser con DTD y entidades externas desactivadas; `jobs` del tipo `ReportInvoiceStatus` | Test de XXE con una entidad externa → rechazo (cuando se importe UBL) | Fase 2 / importación UBL |
| T-I01 | MEDIA | Contradicciones entre documentos que llegan a los agentes | Cada ADR marca el texto de R3 "superado por ADR-0NN"; este documento ya aplica I-01 (sin *inbox*, sin IndexedDB, multipart, `SameSite=Lax`, antivirus en M1) | Revisión de la DoD (punto 1) | M1 |
| T-P01 | BAJA | Lectura de la "revisión vigente" y dashboard con N años | Índice `(tenant, document, revision_no DESC)`; tabla `current_revision`; una consulta por módulo y trimestre | k6 con 7 ejercicios de datos | M2 |
| T-P02 | BAJA | *Bundle* con Material M3; *polling* del OCR | *Budgets* de CI; sin *barrel* que reexporte Material; corte del *polling* | Gate de *budget*; E2E J3 | M1 |
| T-L01 | BAJA | Sheriff 0.x, CsCheck con un solo mantenedor, iText AGPL | Plan B `eslint-plugin-boundaries`; CsCheck fijado a 4.9.x; iText en la lista de prohibidos | Gate de la lista de prohibidos | M1 |

**Auditoría fiscal-legal (`r5-auditoria-fiscal-legal.md`)**

| ID | Sev. | Hallazgo | Control | Prueba | Hito |
|---|---|---|---|---|---|
| FL-A14 | MEDIA | Terminología de corrección desactualizada (303: autoliquidación rectificativa; 130: complementaria o solicitud de rectificación) | Textos por modelo en el glosario | Test de *snapshot* de los textos de aviso por modelo | M1 |
| FL-A15 | MEDIA | Minoración en el inicio de actividad | Pregunta en el alta; sin actividad previa → c13 = 100 | FIS-TC-41 | M1 |
| FL-A16 | MEDIA | Proveedor en criterio de caja: pagos parciales y fecha límite | Deducción proporcional y regla del 31/12 del año siguiente | FIS-TC-21b/21c | M1 |
| FL-A17 | MEDIA | Reservas fantasma de trimestres anteriores al alta | `fiscalStartPeriod` | FIS-TC-46 | M1 |
| FL-A18 | MEDIA | Varias fórmulas y casos con el mismo ID | Fuente única (`Taxation`); espacio de nombres `FIS-TC-nn`; "Cobrado neto" sin restar reservas | Gate de esquema: ID duplicado → fallo | M1 |
| FL-A19 | MEDIA | Versionado normativo: no todo va por devengo | `ruleScope`, `rulesetVersion` en `TaxFiling`, `pendingRegulatoryReview`, calendario de plazos sobrescribible por PR | *Golden* de un parámetro anual y de un plazo prorrogado | M1/M2 |
| FL-A20 | MEDIA | El total del QR no descuenta la retención | `qrTotal` ≠ `payableTotal`; validación según el origen | FIS-TC-42 | M1 |
| FL-A21 | MEDIA | Periodo de imputación de las rectificativas | `correctionReason`; los aumentos generan aviso de diferencias en el periodo original | FIS-TC-45 | M1 |
| FL-A22 | MEDIA | Inversión del sujeto pasivo "neutra" y proveedores de fuera de la UE | Texto corregido; en M1 completo solo proveedor UE con gasto 100 % afecto; afectación parcial bloqueada con explicación hasta M2 (R-10); proveedores no UE con gasto 100 % afecto admitidos como caso *golden* pendiente de firma (E-05); lo no soportado se muestra como "Estimación incompleta: N gastos no incluidos" | FIS-TC-43 | M1 |
| FL-A23 | MEDIA | Cobros parciales, abonos y devoluciones | `refundToCustomer` y `refundFromSupplier` en `Invoicing` (antes `Treasury`, E-06) | FIS-TC-44, I9 | M1 |
| FL-A24 | MEDIA | Concurrencia entre "presentado" y una revisión | Bloqueo asesor por periodo | PT-13 | M1 |
| FL-A25 | MEDIA | Doble tecleo y estimación optimista | Recálculo en `13-mvp-backlog.md`; importación CSV evaluada para M1.5 | Métrica de tiempo por registro (`02-vision-producto.md`) | M1 |
| FL-A26 | BAJA | Fórmulas de conservación inconsistentes | Una sola fórmula en ADR-011 | I12 con los límites N+7 y 10 años | M1 |
| FL-A27 | BAJA | Porcentaje de difícil justificación en 2026 | PENDIENTE del asesor; `ruleScope = fiscalYear`; `pendingRegulatoryReview` | FIS-TC-16 (2026) en `draft` | M2 |
| FL-A28 | BAJA | Casilla 16 y criterio de cobros y pagos sin bloquear | Dos preguntas de bloqueo en el alta | FIS-TC-19 ampliado | M1 |
| FL-A29 | BAJA | La regla del 70 % en el inicio de actividad | Pregunta en el alta (PLAUSIBLE, lo verifica el asesor) | FIS-TC-10b | M1 |
| FL-A30 | BAJA | El calendario sigue en 2027 mientras no haya BOE | Ningún texto da por hecho 2028; revisión normativa antes del 01/01/2027 | Lista de frases prohibidas en los textos de la UI (test de *snapshot* del catálogo de textos) | M1 |

---

## 13. Decisiones para aprobación humana (área de seguridad y pruebas, por prioridad)

1. **[HUMANA] Asesor fiscal colegiado** que firme la batería §6 (presupuesto estimado 1.500–5.000 €, SUPUESTO de Producto). Bloquea M2. Debe resolver:
   - la imputación de la retención en el 130 (TC-25 o TC-25b);
   - TC-11a o TC-11b;
   - el porcentaje de difícil justificación en 2026;
   - el devengo en servicios (TC-40);
   - la regla del 70 % en el inicio de actividad;
   - el criterio de caja parcial;
   - la imputación de las rectificativas;
   - el redondeo y las tolerancias.
2. **[HUMANA] Reparto de *gates* entre M1 y M2** (§8) y aceptación de los mínimos de M1.
3. **[HUMANA] Origen y consentimiento de `eval-real`** y umbrales del OCR (§7).
4. **[HUMANA] Umbrales iniciales:** mutación ≥ 80 % y cobertura de ramas ≥ 95 % en `Taxation`.
5. **[HUMANA] RUM y Sentry en el navegador**, con o sin consentimiento (EIPD).
6. **[HUMANA] Proveedores de fuera de la UE con inversión del sujeto pasivo** (FL-A22): admitirlos en EUR o bloquearlos con explicación.
7. **[HUMANA] Presupuesto:** minutos de CI si el repositorio es privado, Sentry UE o GlitchTip, revisor IA, proveedor de almacenamiento en la UE con *object lock* y réplica.

---

## 14. Definition of Done para tareas implementadas por agentes de IA

Una tarea está **Done** solo con evidencia en el PR de cada punto aplicable:

1. **Trazabilidad:**
   - enlace a la historia de `13-mvp-backlog.md` y al ADR aplicable;
   - alcance: qué cambia y qué no;
   - si el ADR enmienda texto de un R3, se cita la versión vigente.
2. **Test primero:** el RED observado se pega y después el GREEN (lección 065-03, VERIFICADO: `D:\DessarolloIA\md_docs\065-testing\03-tdd-con-ia.md`). Si no aplica, se justifica.
3. **Ejecución real:** enlace al *run* de CI en verde. Prohibido declarar "validado" sin haberlo ejecutado [PM].
4. **Lógica fiscal:**
   - solo en `src/Modules/Taxation/**`;
   - todo cambio de regla o fórmula lleva su caso `FIS-TC-nn`;
   - ningún caso `expert-approved` ni *snapshot* se modifica sin aprobación humana;
   - ningún literal de tipo impositivo fuera de `Taxation`.
5. **Dinero y fechas:** `decimal` y `Money` con `AwayFromZero`. Importes como `string` en JSON y fechas fiscales `YYYY-MM-DD`.
6. **Datos:**
   - la migración se revisa como SQL y se aplica como *bundle*;
   - la tabla nueva queda clasificada en la lista de tablas mutables (PT-31);
   - sin `UPDATE`/`DELETE` sobre tablas fiscales;
   - sin datos con TTL corto dentro de estructuras *append-only*.
7. **Atomicidad y concurrencia:**
   - la escritura usa la unidad de trabajo por petición;
   - todo POST con efecto económico lleva `Idempotency-Key` y su test concurrente;
   - toda escritura con efecto fiscal toma el bloqueo de documento o periodo y valida el periodo anterior y el nuevo;
   - toda corrección de documento usa `ETag` = `revision_no`.
8. **Tenancy:**
   - test BOLA de lectura **y escritura** del endpoint nuevo y de cada `*Id`;
   - sin `IgnoreQueryFilters` ni SQL crudo fuera de la lista blanca;
   - *jobs* con *scope* de tenant.
9. **Seguridad:**
   - antiforgery en los métodos no seguros;
   - sin secretos;
   - canario de NIF/IBAN en verde;
   - ficheros validados según C10.
10. **Dependencias:** todo paquete nuevo se justifica (necesidad, licencia, último release, mantenedores) y pasa las listas de prohibidos y de licencias [PM].
11. **Contrato:** *snapshot* OpenAPI y cliente Orval regenerados; las rupturas se declaran.
12. **Interfaz:**
    - estados de carga, vacío, error y conflicto (412/409);
    - `aria-disabled` en los envíos;
    - axe en verde;
    - textos fiscales con "estimado" y sin frases prohibidas (FL §3).
13. **Observabilidad:** los errores nuevos llevan log estructurado con `correlation_id`; los flujos de dinero, métrica o traza.
14. **Revisión:**
    - comentarios del revisor IA resueltos o refutados por escrito;
    - aprobación humana por CODEOWNERS en las rutas críticas;
    - **el agente autor no aprueba** [PM].
15. **Documentación:** README, ADR o el entregable correspondiente actualizados si cambia el comportamiento visible o la operación.

---

## 15. Observaciones para el coordinador

- **O-1 · HEIC en la lista cerrada (ADR-012 bis).** La resolución admite "JPEG, PNG, HEIC, PDF". La auditoría técnica (T-S02, T-L01) advierte de que decodificar HEIC en .NET exige libheif o Magick.NET, con complejidad de licencias (LGPL) y de patentes HEVC, y propone excluirlo y que el *front* lo convierta. Propongo marcar HEIC como PENDIENTE de un spike de licencia antes de E0, o pedir JPEG en `accept`. Aquí no lo he corregido. *→ Resuelta por R-01: HEIC excluido en M1 (solo JPEG, PNG y PDF); conversión en servidor pendiente de spike antes de M2.*
- **O-2 · Antivirus en M1 y coste del hosting.** *→ Resuelta por E-03: antivirus en M2.* ADR-012 bis lo fija en M1, cosa que respeto. T-S02 estima que ClamAV necesita entre 1 y 3 GB de RAM (PLAUSIBLE). Conviene reflejarlo en el coste de infraestructura de `13-mvp-backlog.md` / `02-vision-producto.md`.
- **O-3 · URL prefirmadas de descarga.** I-01 las mantiene "solo para descarga, de corta duración", y T-S04 recomienda la descarga por la API. He puesto como control un TTL corto y que nunca se usen para el original. Sugiero que ADR-012 decida explícitamente entre las dos opciones. *→ Resuelta por R-02: URL prefirmadas descartadas; descarga solo por la API.*
- **O-4 · Numeración de casos nuevos.** He asignado FIS-TC-42 a FIS-TC-48, además de 13S y 13RR, a los casos derivados de hallazgos que no tenían ID (FL-A20, FL-A22, FL-A23, FL-A21, FL-A17, T-A10, FL-A06). `17-referencias-verificadas.md` y `13-mvp-backlog.md` deben usar los mismos.
- **O-5 · "Disponible" en los casos TC-25…TC-31.** Con ADR-006 bis, el "Disponible" pasa a M2. En M1 esos casos validan `reservas` y "Cobrado neto"; los valores de "Disponible" quedan marcados `milestone: M2`.
- **O-6 · TC-28.** Con ADR-006 bis, lo declarado se muestra como "pendiente de pago" hasta su cargo. He añadido esa aserción al caso; Fiscal debe confirmar el importe que aparece en "pendiente de pago" (300).
- **O-7 · Bloqueo por periodo frente a presentación por modelo.** ADR-003 bis usa `pg_advisory_xact_lock(tenant, period)`, mientras que la presentación es por modelo (FL-A06). Un bloqueo por periodo, común a todos los modelos, es correcto y más simple. Lo dejo así; solo hay que hacerlo explícito en ADR-003.
