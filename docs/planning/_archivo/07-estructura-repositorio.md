# 07 · Estructura del repositorio

> Proyecto: **Contelva**. Fase: planificación (sin código). Fecha: 2026-10-23.
> Autor: frontend-angular (comité). Estado: **pendiente de aprobación humana**.
> Fuentes: `debate/r5-resolucion-coordinador.md`, `debate/r4-seleccion-coordinador.md`, `debate/r3-frontend-angular.md`, `debate/r3-arquitectura-dotnet.md`, `debate/r3-qa-fiabilidad.md`, `debate/r3-producto-benchmark.md`, `debate/r5-auditoria-tecnica.md` (I-01, L-01, A-16, S-05), lecciones del máster `060/03`, `060/04`, `060/05`, `060/09`, `026/03`, `102/04`, `102/06`.

Marcas de origen: **[TFM]** requisito del Trabajo Final · **[PM]** prompt maestro · **[REC]** recomendación del comité · **[HUMANA]** requiere aprobación. Marcas de evidencia: VERIFICADO (con URL o ruta), SUPUESTO, PENDIENTE.

Documentos relacionados:
- `06-arquitectura-propuesta.md`: módulos, capas y dependencias.
- `12-seguridad-y-pruebas.md`: *gates*, DoD y matriz de riesgos.
- `14-roadmap-desarrollo-ia.md`: metodología con agentes y hoja de ruta.
- `16-decisiones-arquitectonicas.md`: ADR-001..016.

---

## 1. Evaluación: ¿monorepo o varios repositorios?

### 1.1 Requisitos que condicionan la decisión

| Requisito | Origen | Implicación |
|---|---|---|
| Código en un repositorio público de GitHub (privado solo si se justifica) | [TFM] TFM-04 (`01-analisis-documentacion.md`) | Una única URL de entrega facilita la evaluación. |
| README con estructura del proyecto, instalación y usuario de prueba | [TFM] TFM-03 | Un solo README raíz describe todo el sistema. |
| El contrato OpenAPI es la fuente de verdad entre backend y frontend; el cliente se genera con Orval y CI falla si hay deriva | [REC] ADR-013, `r3-qa-fiabilidad.md` §2.12 | Un cambio de API y su cliente generado deben viajar en el **mismo PR**. |
| "No tocar módulos ajenos sin justificación", "no duplicar lógica fiscal", "cambios críticos no aprobados solo por el agente que los produjo" | [PM] | Hacen falta fronteras verificables por carpeta (CODEOWNERS, ArchUnitNET, reglas de lint) y propiedad clara. |
| Un único desarrollador humano asistido por agentes | [PM], `r3-producto-benchmark.md` §2.7 | El coste de coordinar varios repositorios recae en una sola persona. |

### 1.2 Alternativas

| Alternativa | Ventajas | Inconvenientes | Veredicto |
|---|---|---|---|
| **A. Monorepo único sin orquestador** (Angular CLI + `dotnet` + filtros de rutas en CI) | Un PR atómico para contrato, backend y cliente. Una sola URL para el TFM. CODEOWNERS y reglas de agentes en un solo sitio. Sin herramientas adicionales. | CI más largo si no se filtra por rutas. Historial mezclado. | **Elegida [REC]** |
| B. Dos repositorios (`contelva-api`, `contelva-web`) | Historiales y permisos separados. | Cada cambio de contrato exige dos PR coordinados y versionar el spec; la deriva aparece entre repos. Dos URLs y dos README para el TFM. Los agentes pierden el contexto cruzado. | Descartada |
| C. Monorepo con Nx | Caché y ejecución *affected*. Generadores. | Nx no aporta caché ni *affected* al código .NET. El soporte de Angular 22 llegó unas 6 semanas tarde (Nx 23.1.0, 2026-07-13, VERIFICADO: https://newreleases.io/project/npm/nx/release/23.1.0). Añade otra capa de configuración para los agentes. | Descartada (ADR-013) |
| D. Monorepo con Turborepo o pnpm *workspaces* múltiples | Caché de tareas JS. | Solo hay un proyecto JS (`apps/web`); no hay nada que orquestar. | Descartada (YAGNI) |

**Decisión [REC]:** monorepo único (A).
- **CI:** usa filtros de rutas por *job* (`src/**` y `tests/**` → backend; `apps/web/**` → frontend; `contracts/**` → ambos).
- **Riesgo aceptado:** CI largo. Mitigación: la suite de PR tiene como objetivo menos de 10 minutos (SUPUESTO, `r3-arquitectura-dotnet.md` O-qa-6) y lo lento corre por la noche (`12-seguridad-y-pruebas.md`).

---

## 2. Árbol de carpetas propuesto

El árbol refleja ADR-007 con E-06 (6 módulos, dos proyectos por módulo: 12 proyectos de producción; `Treasury` integrado en `Invoicing`), ADR-008 (tabla `jobs`), ADR-012 (documentos y OCR), ADR-013 (frontend) y ADR-003 (`TaxFiling`). No incluye código: es la forma que tendrá el repositorio.

```
contelva/
├── AGENTS.md                         # instrucciones para agentes (raíz) — texto en §5.1
├── CLAUDE.md                         # solo "@AGENTS.md" (060/09 L245-249)
├── README.md                         # [TFM] TFM-03: descripción, stack, instalación, estructura, usuario demo
├── LICENSE                           # [HUMANA] licencia pendiente (r3-producto §4)
├── .github/
│   ├── CODEOWNERS                    # §4
│   ├── pull_request_template.md      # checklist DoD (12-seguridad-y-pruebas.md)
│   ├── ISSUE_TEMPLATE/               # historia, bug, cambio fiscal, ADR
│   ├── dependabot.yml
│   └── workflows/
│       ├── backend.yml               # build, unit, slice (Testcontainers), arquitectura, golden, PBT, BOLA
│       ├── frontend.yml              # lint (Sheriff/boundaries), unit, build, budgets
│       ├── contract.yml              # snapshot OpenAPI + regeneración Orval sin diff + importes string
│       ├── e2e.yml                   # Playwright contra backend real (Docker Compose) + axe
│       ├── security.yml              # gitleaks, CodeQL, NuGetAudit, npm audit, listas de paquetes/licencias
│       └── nightly.yml               # Stryker, multinavegador, ZAP, evaluación OCR real (M2)
├── docs/
│   ├── planning/                     # entregables 01–17 de esta fase (este documento)
│   │   └── debate/                   # actas R1–R5 (solo lectura histórica)
│   ├── adr/                          # ADR-001-alcance-facturacion.md … ADR-016-hitos.md
│   ├── specs/                        # especificaciones por cambio (14-roadmap-desarrollo-ia.md §3)
│   │   └── <NNNN>-<slug>/            # proposal.md, requirements.md, design.md, tasks.md, verify.md
│   ├── architecture/                 # diagramas C4/Mermaid vivos, mapa de módulos
│   ├── runbooks/                     # restauración, brechas 72 h, purga, rotación de secretos
│   ├── legal/                        # textos de avisos, EIPD (enlace o resumen; sin datos personales)
│   └── tfm/                          # slides, guion del vídeo, URL del despliegue [TFM] TFM-06/07/08
├── contracts/
│   └── openapi/
│       └── contelva.v1.json          # snapshot del OpenAPI 3.1 generado por Contelva.Api (no se edita a mano)
├── skills/                           # skills neutrales al proveedor (060/09 L30, L42-43) — §5.5
│   ├── new-backend-slice/SKILL.md
│   ├── fiscal-rule-change/SKILL.md
│   ├── api-contract-change/SKILL.md
│   ├── angular-feature/SKILL.md
│   └── write-adr/SKILL.md
├── src/                              # backend .NET 10 (ADR-007)
│   ├── AGENTS.md                     # texto en §5.2
│   ├── Contelva.sln
│   ├── Directory.Build.props         # TreatWarningsAsErrors, Nullable, analizadores
│   ├── Directory.Packages.props      # versiones centralizadas + paquetes prohibidos (§3.4)
│   ├── Contelva.Api/                 # host: composition root, Identity + cookie (ADR-014), SPA estática, OpenAPI, CSP, dashboard
│   ├── Contelva.SharedKernel/        # Money, Percentage, TaxId, FiscalPeriod, TenantId, Result
│   ├── Contelva.BuildingBlocks/      # unidad de trabajo, jobs (SKIP LOCKED + lease), idempotencia, auditoría,
│   │                                 # tenant context, almacenamiento, purga y reconciliación (lista blanca A-16)
│   └── Modules/
│       ├── Accounts/
│       │   ├── Contelva.Accounts/            # internal: Domain/, Features/<Slice>/, Infrastructure/
│       │   └── Contelva.Accounts.Contracts/  # interfaces de consulta + DTO públicos
│       ├── Contacts/ …               # misma forma
│       ├── Invoicing/ …              # facturas emitidas REGISTRADAS, revisiones, cobros y cuentas por cobrar, composición de cifras (ADR-001, ADR-003, E-06)
│       ├── Expenses/ …               # gastos, documentos, OCR (IDocumentDataExtractor, FakeDocumentDataExtractor, QR)
│       ├── Notifications/ …          # bandeja y email de plazos
│       └── Taxation/
│           ├── AGENTS.md             # texto en §5.4
│           ├── Contelva.Taxation/            # motor 303/130, reservas, TaxFiling, cierre de periodos, validador
│           ├── Contelva.Taxation.Contracts/  # ITaxRuleCatalog, ITaxDocumentValidator, ITaxationReserveQueries…
│           └── Rules/
│               └── <año>/*.json      # catálogo TaxRule versionado (validFrom/validTo/sourceUrl); sin edición en caliente
├── tests/
│   ├── Contelva.<Module>.UnitTests/   # uno por módulo
│   ├── Contelva.IntegrationTests/             # uno solo: Testcontainers + Respawn, carpetas por módulo
│   ├── Contelva.ArchitectureTests/            # ArchUnitNET
│   ├── fiscal-cases/
│   │   ├── schema.json               # JSON Schema de los casos
│   │   └── <dominio>/<ejercicio>/TC-<nn>-<slug>.yaml   # status: draft | expert-approved
│   └── ocr-eval/                     # arnés de evaluación; respuestas grabadas (sin PII); dataset FUERA del repo
├── apps/
│   ├── web/                          # Angular 22 (ADR-013)
│   │   ├── AGENTS.md                 # texto en §5.3
│   │   ├── angular.json · package.json · sheriff.config.ts · eslint.config.js · orval.config.ts
│   │   └── src/app/
│   │       ├── core/                 # sesión, interceptores (XSRF, 401, Idempotency-Key), errores, layout shell
│   │       ├── shared/
│   │       │   ├── ui/               # design system: tokens.css + componentes (MoneyAmount, ConfidenceField…)
│   │       │   ├── format/           # MoneyPipe/formatter es-ES, fechas, NIF
│   │       │   └── api/              # GENERADO por Orval — no editar
│   │       └── features/             # espejo de los módulos backend
│   │           ├── accounts/  contacts/  invoicing/  expenses/  taxation/  dashboard/
│   │           └── <feature>/ routes.ts · pages/ · components/ · data/ · model/
│   └── web-e2e/                      # Playwright + @axe-core/playwright; page objects
├── infra/
│   ├── docker/                       # Dockerfile api (sirve también la SPA), compose de desarrollo y CI
│   ├── compose/                      # postgres 18, almacenamiento S3-compatible local (antivirus en M2, E-03)
│   └── deploy/                       # IaC del entorno demo y, en M2, prod (proveedor PENDIENTE [HUMANA])
└── scripts/
    ├── api-generate.(sh|ps1)         # exporta OpenAPI → contracts/ → Orval → apps/web/src/app/shared/api
    ├── check-fiscal-change.(sh|ps1)  # gate fiscal-change-without-case
    ├── check-packages.(sh|ps1)       # paquetes prohibidos y licencias permitidas
    └── seed-demo.(sh|ps1)            # seeder determinista de datos sintéticos (ADR-014 bis)
```

**Decisiones del árbol y su justificación:**

| Decisión | Justificación | Alternativa descartada |
|---|---|---|
| `src/` solo para backend y `apps/web/` para el frontend | Arquitectura ya fijó `src/` y `tests/` para .NET (`r3-arquitectura-dotnet.md` §2.5). `apps/` deja sitio a una posible app de gestoría sin mover nada. | `frontend/` y `backend/` en la raíz: renombraría las rutas que vigilan los *gates* de QA (`src/Modules/Taxation/**`). |
| `contracts/openapi/` en la raíz | El contrato pertenece a los dos lados. El *diff* del spec se ve en el PR aunque el cambio venga del backend. | Guardarlo dentro de `src/Contelva.Api`: el frontend dependería de una ruta interna del backend. |
| `Rules/` dentro de `Modules/Taxation` | Las reglas son datos del único motor fiscal (ADR-005) y las vigila el *gate* `fiscal-change-without-case`. | Una carpeta `rules/` global: invitaría a otros módulos a leerla directamente y a duplicar lógica fiscal. |
| `tests/fiscal-cases/` fuera de los proyectos de test | Los casos son datos revisables por el asesor fiscal sin abrir código C#. Tienen CODEOWNERS propio. | Incrustarlos como `[InlineData]`: no los podría revisar un asesor no programador. |
| `skills/` neutral en la raíz | Evita depender de un proveedor de agentes (060/09 L30, L42-43, VERIFICADO: `D:\DessarolloIA\md_docs\060-reglas-bases-de-conocimiento-y-documentacion\09-taller-practico-gestor-de-finanzas.md`). | `.claude/skills/` u otra carpeta de un proveedor: ata la metodología a una herramienta. |
| `docs/specs/` con una carpeta por cambio | La spec es un artefacto vivo del repositorio (019/02 L60, `102/07`). | Specs en un wiki externo: los agentes no las leen y se desincronizan. |
| AGENTS.md raíz más uno por área | Un único fichero grande degrada al modelo (060/04 L23, L33). Los ficheros por área solo se cargan al trabajar en esa carpeta. | Un AGENTS.md monolítico. |
| `tests/ocr-eval/` sin el dataset | Los tickets reales contienen datos personales y el repositorio es público (ADR-012, `r5-auditoria-tecnica.md` S-05). | Dataset en el repositorio. |

---

## 3. Convenciones de nombres

### 3.1 Generales

| Elemento | Convención | Ejemplo |
|---|---|---|
| Idioma | Identificadores, código, commits y nombres de ficheros en **inglés**. Documentación y microcopy en **español** [REC]. | `RegisterIssuedInvoice`; "Registrar factura emitida" |
| Ramas | `<tipo>/<módulo>-<slug>`; tipos de Conventional Commits | `feat/expenses-upload-original`, `fix/taxation-130-box05` |
| Commits | Conventional Commits con el módulo como *scope* | `feat(expenses): reject files over 15 MB` |
| Specs | `docs/specs/<NNNN>-<slug>/` con numeración correlativa | `docs/specs/0007-tax-filing-closure/` |
| ADR | `docs/adr/ADR-0NN-<slug>.md` (NN = número de la decisión D-NN) | `ADR-003-cierre-periodos.md` |
| Casos fiscales | `TC-<nn>-<slug>.yaml` bajo `<dominio>/<ejercicio>/` | `tests/fiscal-cases/vat/2026/TC-07-quarter-result.yaml` |
| Reglas fiscales | `src/Modules/Taxation/Rules/<año>/<código>.json` | `Rules/2026/vat-rates.json` |

### 3.2 Backend (.NET 10)

| Elemento | Convención | Ejemplo |
|---|---|---|
| Proyectos | `Contelva.<Module>` y `Contelva.<Module>.Contracts` | `Contelva.Invoicing.Contracts` |
| *Slice* | Carpeta `Features/<VerbNoun>/` con `<VerbNoun>Endpoint`, `<VerbNoun>Request`, `<VerbNoun>Response` y `<VerbNoun>Handler` (`internal sealed`, método `HandleAsync`) | `Features/RegisterPayment/RegisterPaymentHandler.cs` |
| Interfaces públicas entre módulos | `I<Module><Concept>Queries` en `.Contracts` | `IContactsQueries` |
| Puertos | Nombre de negocio, no de proveedor (025/08) | `IDocumentDataExtractor`, no `IAzureOcr` |
| Adaptadores | Sufijo técnico | `AzureDocumentIntelligenceExtractor`, `FakeDocumentDataExtractor` |
| Rutas REST | `/api/v1/<recurso-plural-kebab>`; acciones de estado como sub-recurso POST | `POST /api/v1/registered-invoices/{id}/revisions` |
| Schemas de BD | Uno por módulo, en `snake_case` | `taxation.tax_filings` |
| Tablas y columnas | `snake_case`, tablas en plural | `registered_invoice_revisions.accrual_date` |
| Migraciones | `<yyyyMMddHHmm>_<Module>_<Change>` | `202611051030_Taxation_AddTaxFilings` |
| Tests | `<Clase>Tests`, método `<Escenario>_<Resultado>` | `RegisterPayment_WithSameIdempotencyKey_ReturnsSameResponse` |

### 3.3 Frontend (Angular 22)

| Elemento | Convención | Ejemplo |
|---|---|---|
| Ficheros | `kebab-case`, siguiendo la guía de estilo y los *schematics* de la versión de Angular en uso. SUPUESTO: desde v20 el CLI genera nombres sin sufijo `.component`; se adopta lo que genere el CLI de 22.x sin personalizarlo. | `expense-review-page.ts` |
| Selector | Prefijo `ctv-` | `<ctv-money-amount>` |
| Features | Carpeta igual al módulo backend en `kebab-case` | `features/invoicing/` |
| Contenedores y presentacionales | `pages/*-page` (inyectan el store) y `components/*` (solo `input()`/`output()`) | `pages/payments-page.ts`, `components/payment-sheet.ts` |
| Stores | `<feature>.store.ts` con `signal` privado y `computed` públicos | `expenses.store.ts` |
| Cliente generado | `shared/api/**`, nunca editado a mano (cabecera "GENERATED") | — |
| Tests | `*.spec.ts` junto al fichero; E2E en `apps/web-e2e/tests/<journey>.spec.ts` | `register-issued-invoice.spec.ts` |
| Tokens CSS | `--ctv-<categoría>-<rol>`, definidos solo en `shared/ui/tokens.css` | `--ctv-color-text-primary` |

### 3.4 Dependencias

- Versiones centralizadas en `src/Directory.Packages.props` y en `apps/web/package.json` con lockfile de pnpm.
- **Lista de paquetes prohibidos**, vigilada por `scripts/check-packages` y por ArchUnitNET:
  - MediatR (cualquier versión) y AutoMapper ≥ 15 (licencia RPL o comercial, ADR-007);
  - FluentAssertions ≥ 8 (comercial);
  - Hangfire (LGPL o comercial, ADR-008);
  - NBomber;
  - Duende BFF (comercial, ADR-014);
  - iText (AGPL, `r5-resolucion-coordinador.md` I-01);
  - Moq.
- **Licencias permitidas en el código que se ejecuta:** MIT, Apache-2.0, BSD y MPL-2.0. GPL y AGPL solo en herramientas de CI o en procesos separados que no se distribuyen (`r3-qa-fiabilidad.md` §2.12).

---

## 4. Propiedad del código (CODEOWNERS)

### 4.1 Problema

La regla del prompt maestro "**cambios críticos no aprobados solo por el agente que los produjo**" [PM] se hace cumplir en GitHub así:

- Los agentes trabajan con una identidad propia (cuenta *bot* o *token* de GitHub App) y abren PR.
- La **protección de rama** de `main` exige la aprobación de los propietarios de código.
- Un *bot* no puede aprobar su propio PR.

Con un único desarrollador humano, **el humano es el aprobador de todos los PR de agentes**. Si el propio humano escribe un cambio crítico, nadie más lo aprueba. Ver §4.3 y las observaciones.

### 4.2 Fichero propuesto [REC]

Los equipos son de GitHub. Hasta que exista una organización, todos resuelven al único mantenedor humano, salvo el asesor fiscal, si acepta cuenta en GitHub [HUMANA].

```
# .github/CODEOWNERS — la regla más específica gana; el último patrón que coincide prevalece
*                                         @contelva/maintainers

# Lógica fiscal: un único motor (ADR-005), reglas como datos, casos golden
/src/Modules/Taxation/                    @contelva/maintainers @contelva/fiscal-reviewers
/tests/fiscal-cases/                      @contelva/fiscal-reviewers @contelva/maintainers

# Inmutabilidad, periodos, auditoría, tenancy, sesión (ADR-003, ADR-009, ADR-010, ADR-014)
/src/Contelva.BuildingBlocks/             @contelva/maintainers @contelva/security
/src/Contelva.Api/Security/               @contelva/security
/src/**/Infrastructure/Migrations/        @contelva/maintainers @contelva/security
/tests/Contelva.ArchitectureTests/        @contelva/maintainers

# Contrato y snapshots
/contracts/                               @contelva/maintainers
/**/*.verified.*                          @contelva/maintainers

# Reglas de trabajo de los agentes y de la CI
/AGENTS.md                                @contelva/maintainers
/**/AGENTS.md                             @contelva/maintainers
/skills/                                  @contelva/maintainers
/.github/                                 @contelva/maintainers @contelva/security
/src/Directory.Packages.props             @contelva/maintainers @contelva/security

# Decisiones
/docs/adr/                                @contelva/maintainers
```

### 4.3 Reglas de protección de `main` [REC]

1. Solo se integra mediante PR, con los *checks* obligatorios de `12-seguridad-y-pruebas.md` en verde.
2. "Require review from Code Owners", y aprobación descartada si entran nuevos *commits*.
3. Los comentarios del revisor IA (CodeRabbit u otro) **no cuentan como aprobación** (052/06, `r3-qa-fiabilidad.md` §2.16.13).
4. Sin *force push* ni borrado de `main`. Historial lineal (*squash merge*), con el título del PR en formato Conventional Commit.
5. Los secretos van en *environments* protegidos y no están disponibles para PR de *forks* (`r3-qa-fiabilidad.md` §2.12).
6. **[HUMANA]** Cambios críticos escritos por el propio humano (Taxation, `fiscal-cases`, migraciones, seguridad):
   - **Opción (a):** revisión IA obligatoria más una revisión ciega de dos agentes independientes (102/09) documentada en el PR, sin aprobación humana adicional.
   - **Opción (b):** el asesor fiscal aprueba los cambios de `fiscal-cases`.

   Recomendación: (b) para los casos fiscales que pasen a `expert-approved` y (a) para el resto.

---

## 5. Instrucciones para agentes: texto propuesto

Este apartado contiene **propuestas de texto**, no ficheros creados. Siguen la estructura de la lección 060/09:

- *Resumen del proyecto*
- *Tecnologías*
- *Estructura del repositorio*
- *Reglas de trabajo*
- *Lista de comprobación de entrega*
- *Registro de skills*
- *Carencias actuales*

(VERIFICADO: `D:\DessarolloIA\md_docs\060-reglas-bases-de-conocimiento-y-documentacion\09-taller-practico-gestor-de-finanzas.md` L113-243.)

También siguen las recomendaciones de 060/03 (convenciones de nombres, protocolo de pruebas, rutas críticas y reglas de cumplimiento; L43-52) y de 063/02 (responsabilidades: qué hace y qué **no** hace el agente; L36-54).

Los bloques se mantienen en inglés porque son instrucciones técnicas propuestas para agentes. Las rutas de documentos en español se conservan.

### 5.1 `AGENTS.md` (raíz)

```markdown
# AGENTS.md — Contelva

## Project snapshot
Contelva is a web app (desktop/tablet/mobile) for Spanish self-employed workers (autónomos):
registered issued invoices, expenses and receipts with OCR + mandatory human review, payments,
VAT (303) and IRPF (130) ESTIMATES, tax reserves, CSV exports.
Contelva does NOT issue invoices in the MVP (ADR-001). Never add an "Issue invoice" flow,
invoice numbering, PDF invoice generation, VERI*FACTU records or AEAT submission.
Every tax figure is an ESTIMATE. Never write text claiming legal or tax compliance.

## Source of truth (precedence)
1. Coordinator resolution R-01..R-16 (final section of docs/planning/16-decisiones-arquitectonicas.md):
   it prevails over the ADR text on the points it covers
2. docs/adr/ADR-*.md (accepted)  3. docs/specs/<id>/ for the task at hand
4. docs/planning/01..17          5. docs/planning/debate/ (history only; superseded text is NOT a rule)
If two sources disagree, follow the higher one and report the conflict in the PR. Never resolve it silently.

## Tech stack (pinned majors)
Backend: .NET 10 LTS, ASP.NET Core Minimal APIs, EF Core 10 + Npgsql, PostgreSQL 18.
Frontend: Angular 22 (standalone, zoneless, signals, OnPush), Angular Material/CDK, Orval client.
Tests: xUnit v3, AwesomeAssertions, NSubstitute, CsCheck, Testcontainers, ArchUnitNET,
Vitest, Testing Library, Playwright, axe.

## Repo structure
src/ backend (6 modules: Accounts, Contacts, Invoicing (incl. payments), Expenses, Taxation, Notifications)
apps/web/ Angular · apps/web-e2e/ Playwright · contracts/openapi/ API snapshot
tests/ unit, integration, architecture, fiscal-cases · docs/ adr, specs, planning · skills/ · infra/ · scripts/
Area rules: src/AGENTS.md, apps/web/AGENTS.md, src/Modules/Taxation/AGENTS.md (read them when working there).

## Working rules (non-negotiable)
1. One task = one module (+ its tests and contract). Touching another module requires an explicit
   justification in the PR and a .Contracts interface — never its tables, DbContext or internals.
2. Spec before code for any medium/large change (docs/specs/<id>/). Small fixes: task + test only.
3. Test first: show the failing test (RED), then GREEN. Never change an expected value to make a test pass.
4. Tax logic lives ONLY in src/Modules/Taxation. No tax rates, percentages or tax formulas anywhere else,
   including the frontend. Rule changes = JSON in Taxation/Rules + a case in tests/fiscal-cases.
5. Money: decimal in C#, string decimal in JSON ("1234.50"), never float/double/number arithmetic.
   Fiscal dates: DateOnly / "YYYY-MM-DD".
6. Fiscal tables are insert-only. Never UPDATE/DELETE fiscal rows; corrections are new revisions or
   registered rectifications (ADR-003, ADR-010). Never weaken the immutability trigger or DB grants.
7. Every POST with economic effect requires Idempotency-Key; every editable resource uses ETag/If-Match (412).
8. Tenant isolation: never use IgnoreQueryFilters, FromSqlRaw, SqlQuery or ExecuteSqlRaw outside the
   allow-list in BuildingBlocks (Purge, Reconciliation). Every new endpoint ships a cross-tenant (BOLA) test.
9. New dependency = justification in the PR (need, license, last release, maintainers). Forbidden:
   MediatR (any version), AutoMapper>=15, FluentAssertions>=8, Hangfire, NBomber, Duende BFF, iText, Moq.
10. No secrets, real personal data or real receipts in the repo, fixtures, logs or prompts.
11. Do not claim "validated" or "tested" without a linked green CI run.
12. You never approve your own change. Critical paths (see .github/CODEOWNERS) need human approval.
13. Do not run with full access by default: ask before network calls outside package registries,
    before touching .github/, infra/, secrets, or any destructive git operation.

## Commands
Backend:  dotnet build src/Contelva.sln · dotnet test (Docker required for integration tests)
Frontend: pnpm --dir apps/web lint · test · build
Contract: scripts/api-generate  (must produce no diff after your change is committed)
E2E:      docker compose -f infra/compose/ci.yml up -d && pnpm --dir apps/web-e2e test

## Delivery checklist (= Definition of Done, see docs/planning/12-seguridad-y-pruebas.md)
[ ] linked spec/task and ADR  [ ] RED→GREEN evidence  [ ] CI green (link)  [ ] contract regenerated
[ ] fiscal case added if Taxation changed  [ ] BOLA test for new endpoint  [ ] Idempotency/412 tests if applicable
[ ] UI: loading/empty/error/conflict states, axe clean  [ ] no PII in logs  [ ] docs/ADR updated if behaviour changed
[ ] AI review comments resolved or refuted in writing

## Skills registry (load on trigger only)
| Skill | Trigger |
| skills/new-backend-slice | new endpoint, command, query, "slice" |
| skills/fiscal-rule-change | VAT/IRPF rate, tax rule, 303, 130, reserve, golden case |
| skills/api-contract-change | OpenAPI, DTO, Orval, breaking change |
| skills/angular-feature | new page, component, store, form in apps/web |
| skills/write-adr | architectural decision, new dependency, deviation from an ADR |

## Current gaps (keep updated)
RLS pending spike (ADR-009) · OCR production provider pending benchmark (ADR-012) ·
Signal Forms stability pending (ADR-013) · fiscal golden cases are DRAFT until signed by an advisor.
```

### 5.2 `src/AGENTS.md` (backend)

```markdown
# Backend rules (.NET 10) — read together with /AGENTS.md

## Shape of a module (ADR-007)
Contelva.<M>/ (everything internal): Domain/ (no EF, no ASP.NET), Features/<VerbNoun>/, Infrastructure/
Contelva.<M>.Contracts/: public query interfaces + DTOs only. No integration events, no outbox, no inbox (MVP).

## Slices
- Endpoint (Minimal API) + Request/Response records + internal sealed Handler with HandleAsync.
- Validation: built-in .NET 10 validation (AddValidation) for syntax; invariants in Domain.
- No MediatR, no generic IRepository<T>, no AutoMapper; manual ToResponse() mapping.
- Handlers use their own module DbContext only. Cross-module reads via <Other>.Contracts.

## Data and transactions (ADR-010 bis)
- One unit of work per request: all module DbContexts share the Npgsql connection and transaction.
  Retries run manually over the whole unit (no automatic EF retries with shared transactions).
- Jobs: insert into the `jobs` table in the SAME transaction as the business change (ADR-008 bis:
  lease, attempts, max_attempts, dead). Job handlers must be idempotent.
- ETag = document revision number; If-Match mandatory on edits → 412 on mismatch.
- Period-sensitive writes take pg_advisory_xact_lock(tenant, period) and validate old and new period (ADR-003 bis).
- Payments vs revisions take pg_advisory_xact_lock(tenant, document); check Σ payments ≤ current total inside it.
- Composite FKs include tenant_id inside a module; no FKs across schemas.
- Migrations: reviewed as SQL; expand/contract; destructive ops need the `migration-destructive-approved` label.

## API contract
- OpenAPI 3.1 from Contelva.Api is the source of truth; run scripts/api-generate after any DTO change.
- Amounts: string, format decimal, pattern ^-?\d+\.\d{2}$ (unit prices and quantities: 6 decimals, numeric(18,6)). Dates: format date.
- Declare If-Match and Idempotency-Key as header parameters. Errors: ProblemDetails with a stable `type`.
- Projections return calculatedAt (UTC).

## Security
- Identity + cookie (HttpOnly, Secure, SameSite=Lax), antiforgery validated EXPLICITLY on every
  unsafe method of cookie-authenticated endpoints (JSON and DELETE included).
- Uploads: multipart through the API only; allow-list JPEG/PNG/PDF by magic bytes (HEIC excluded in M1, R-01); 15 MB; pixel limit;
  antivirus from M2 (E-03); SHA-256 computed server-side; original stored encrypted, OCR uses the EXIF-free derivative.
- OCR/LLM output is untrusted data: schema-validated, never executed, never auto-confirmed.
- Logs: never NIF, IBAN, names, per-client amounts or OCR text.

## Tests you must add
Unit (Domain) · slice test against real PostgreSQL (Testcontainers) · BOLA cross-tenant test per endpoint ·
42501 test for insert-only tables · concurrency test for Idempotency-Key and 412 · ArchUnitNET stays green.
```

### 5.3 `apps/web/AGENTS.md` (frontend)

```markdown
# Frontend rules (Angular 22) — read together with /AGENTS.md

## Architecture (ADR-013)
- Standalone components only, zoneless, OnPush, signals, new control flow, inject().
- Folders: core/ · shared/{ui,format,api} · features/<module>/{routes.ts,pages,components,data,model}.
- A feature never imports another feature (Sheriff / eslint-plugin-boundaries). No barrels across layers.
- pages/ = containers (inject the feature store); components/ = presentational (input()/output() only).
- State: one signal-based store per feature; server state lives in httpResource, never copied.
- Features never import @angular/material directly: use shared/ui wrappers. Colors/sizes only from tokens.css.

## API
- shared/api is GENERATED by Orval. Never edit it; run scripts/api-generate.
- Reads: generated httpResource helpers. Writes: generated services.
- Idempotency-Key: create one UUID per user intent (when the form/sheet opens), reuse on retries,
  drop after 2xx/422. 412 → show "Este registro ha cambiado" with server values.
- Async status (OCR, estimates): polling with backoff 1-2-4-8 s (max 60 s). No SSE, no WebSockets.
- Uploads: two controls ("Hacer foto" with capture, "Subir archivo" with PDF). Send the ORIGINAL file via
  multipart with XHR progress. No client compression, no client hashing. Max 15 MB, checked before upload.

## Money, dates, tax
- NEVER compute taxes, totals or reserves in the browser. Display backend values only.
- Amounts are strings. Format only through shared/format MoneyPipe (es-ES, EUR, useGrouping: true).
- MoneyInput normalizes "1.234,5" → "1234.50"; it never adds or multiplies.
- Fiscal dates are "YYYY-MM-DD" strings; never `new Date()` on them.
- Every tax figure shows "Estimación" and calculatedAt.

## UX and accessibility (WCAG 2.2 AA target)
- Visible labels, validation on blur, actionable errors in plain Spanish (no HTTP codes).
- Submit buttons: aria-disabled + "Guardando…" announced via aria-live; ignore the second click.
- Never show "Emitir factura". Ingresos = "Registrar factura emitida". Show "Guarda el ticket en papel" on capture.
- States for every async view: loading (skeleton), empty, error, conflict.

## Security
- No tokens in the browser, no localStorage for data. No innerHTML / bypassSecurityTrust*. OCR text via interpolation.
- CSP is strict (script-src 'self'; style nonce): no inline scripts, no external fonts/CDNs.
- No service worker, no IndexedDB queue, no push in the MVP.

## Tests
Vitest + Testing Library (getByRole first) + MSW for components; 100% of form validation rules;
fast-check for MoneyInput/MoneyPipe; Playwright E2E against the REAL backend; axe serious/critical = 0.
```

### 5.4 `src/Modules/Taxation/AGENTS.md`

```markdown
# Taxation module — the ONLY tax engine (ADR-005 bis). Critical path: human approval required.

## What lives here
VAT 303 and IRPF 130 estimates, reserve function (single), TaxFiling (declared amounts, immutable),
period closure, tax document validator (tolerance max(0.01; 0.005 × lines) per rate, warning only),
retention dates (retainUntil), rule catalog loaded from Rules/<year>/*.json.

## What must NOT happen
- No tax rates or formulas in code constants: rates come from Rules/*.json (validFrom, validTo, sourceUrl).
- No hot editing of rules (no admin UI, no DB edits). Changes only by PR.
- Never recompute a declared period silently: declared values come from TaxFiling; differences produce
  a "differences" warning, never a rewrite (ADR-003 bis).
- No support for blocked profiles (exempt activity/prorrata, modules, equivalence surcharge, REAGP,
  cash-basis issuer, intra-EU issuing/OSS, investment goods, foreign currency, Canarias/Ceuta/Melilla,
  foral regimes, employees, companies) — reject in onboarding (ADR-004).
- Also blocked with an explanation (R-11): housing deduction in box 16 of the 130 and the cash-basis
  (cobros y pagos) criterion in IRPF; at the start of activity, ask for the 70 % withholding rule
  instead of assuming it (see 13-mvp-backlog.md US-02/US-03).
- Reverse charge received (R-10): in M1-minimum, blocked with an explanation; in full M1, only EU
  suppliers with a 100 % business-use expense; partial use and non-EU suppliers blocked until M2.
- No double/float. Rounding: per rate and per document, MidpointRounding.AwayFromZero, to the cent.

## Mandatory process for any change
1. Read docs/specs/<id> and the legal basis (official URL: boe.es / sede.agenciatributaria.gob.es).
2. Add/modify a case in tests/fiscal-cases/<domain>/<year>/ FIRST (status: draft), including
   intermediate boxes (303/130 casillas), legalBasis and validFrom/validTo.
3. Implement until the case passes; property tests for invariants stay green.
4. Never edit an `expert-approved` case or a snapshot: open an issue for the advisor instead.
5. Gate `fiscal-change-without-case` fails if src/Modules/Taxation/** changes without tests/fiscal-cases/**.
6. Coverage of branches ≥ 95 % here (ratchet). Mutation testing runs nightly.
All golden cases are DRAFT until signed by a registered tax advisor; production use of a profile requires
expert-approved cases for it.
```

### 5.5 Skills (índice)

Cada skill es una carpeta con `SKILL.md` (*frontmatter* con `name` y `description`, donde la descripción enuncia el *trigger*), `references/` opcional y `scripts/` solo para pasos deterministas (060/09 L223-231; 102/06 L33-37 y L61, que pide incluir los antipatrones).

| Skill | Propósito | Antipatrones que debe incluir |
|---|---|---|
| `new-backend-slice` | Crear un *slice* completo: endpoint, handler, validación, tests de slice y BOLA, regeneración del contrato | Repositorio genérico, MediatR, acceso a otro `DbContext` |
| `fiscal-rule-change` | Cambiar o añadir una regla: caso golden primero, JSON con `sourceUrl`, implementación, PBT | Literales de tipos, editar casos `expert-approved` |
| `api-contract-change` | Cambiar DTO o endpoint: snapshot, Orval, declaración de rupturas | `number` en importes, editar `shared/api` |
| `angular-feature` | Página o feature: contenedor y presentacional, store, estados, axe | Importar Material directamente, calcular impuestos |
| `write-adr` | Redactar ADR: contexto, decisión, alternativas, consecuencias, estado | ADR sin alternativas descartadas |

---

## 6. Observaciones para el coordinador

1. **Texto superado que leerán los agentes.** `r3-arquitectura-dotnet.md` §2.10 sigue diciendo `SameSite=Strict` y "PUT prefirmado + `CompleteUpload`", superados por ADR-014 (Lax) y ADR-012 / `r5-resolucion` I-01 (multipart por la API). Lo detectó `r5-auditoria-tecnica.md` I-01. Por eso el AGENTS.md raíz declara `docs/planning/debate/` como solo historia y fija la precedencia de los ADR. Recomiendo que `16-decisiones-arquitectonicas.md` marque esos párrafos como "superado por ADR-0NN".
2. **CODEOWNERS con un solo humano.** La regla del prompt maestro se cumple para los cambios de agentes, pero no para los cambios críticos escritos por el propio humano. La decisión queda en §4.3.6 [HUMANA].
3. **Sheriff.** El repositorio se ha trasladado a `github.com/sheriff-arch/sheriff`, la versión es 0.x y hay 2 mantenedores (`r5-auditoria-tecnica.md` L-01). El plan B (`eslint-plugin-boundaries`) debe decidirse con un test real en el incremento I0 (ver `14-roadmap-desarrollo-ia.md`).
4. **Nombres de ficheros en Angular.** Queda SUPUESTO que el CLI de 22.x genera nombres sin sufijo `.component`. Se adopta lo que genere el CLI, sin personalizar los *schematics*.
