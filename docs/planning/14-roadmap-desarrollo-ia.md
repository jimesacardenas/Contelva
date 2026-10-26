# 14 · Hoja de ruta y metodología de desarrollo con IA

> Proyecto: **Contelva**. Fase: planificación (sin código). Fecha: 2026-10-23.
> Autor: frontend-angular (comité). Estado: **pendiente de aprobación humana**.
> Fuentes de planificación: alcance y visión en `02-vision-producto.md`, decisiones vigentes en `16-decisiones-arquitectonicas.md` y referencias verificadas en `17-referencias-verificadas.md`. Lecciones del máster: `019`, `060` (03, 04, 05, 09), `102` (02–09), `052`, `063`, `082`, `048`.

> **Estado y navegación:** consulta el [README de raíz](../../README.md) para la ruta y la jerarquía documental. Esta hoja de ruta describe metodología e hitos propuestos durante la planificación; no acredita trabajo implementado. Las decisiones vigentes se consultan en `16-decisiones-arquitectonicas.md`; las tareas y estimaciones permanecen sujetas a los estados y aprobaciones indicados en cada documento.

> **Nota de vigencia (2026-10-23):** tras las enmiendas E-01..E-08 (final de `16-decisiones-arquitectonicas.md`), `Treasury` se integra en `Invoicing` (6 módulos), el antivirus y el ADR de KMS pasan a M2, la demo usa solo la cuenta de solo lectura (sin tenant efímero) y el motor fiscal va primero. Donde este documento diga otra cosa, prevalece `16`.


Marcas de origen: **[TFM]** · **[PM]** prompt maestro · **[REC]** recomendación del comité · **[HUMANA]** requiere aprobación. Marcas de evidencia: VERIFICADO (con ruta de lección o URL), SUPUESTO, PENDIENTE.

Todas las rutas de lección son relativas a `D:\DessarolloIA\md_docs\`. Se consultaron el 2026-10-23 y sus líneas se citan como `Lnn`.

---

## 1. Por qué una metodología explícita

Contelva la construirá **un único desarrollador humano con agentes de IA** [PM]. Los riesgos dominantes no son de velocidad de escritura, sino:

1. **Código plausible pero incorrecto** en zonas donde un error cuesta dinero o tiene consecuencias legales: cálculo fiscal, inmutabilidad, aislamiento entre *tenants*.
2. **Deriva de contexto.** Al compactar, el agente olvida convenciones y decisiones, y la compactación no se puede deshacer (`102-practica-desarrollo-moderno-con-ia/02-context-window.md` L35-43, VERIFICADO).
3. **Contradicciones entre documentos que el agente obedece literalmente.** Por ejemplo, `SameSite=Strict` frente a `Lax` (`r5-auditoria-tecnica.md` I-01, CONFIRMADO).
4. **"Bytecode trap"**: pedir funcionalidades por chat, sin criterios de aceptación, produce código inconsistente (`019-spec-driven-development/01-introduccion-a-spec-driven-development.md` L24, L50, VERIFICADO).

La metodología responde a esos cuatro riesgos con:
- especificaciones antes del código;
- tareas pequeñas acotadas a un módulo;
- contratos generados;
- pruebas primero;
- revisión cruzada;
- ADR como única fuente de decisiones;
- validación continua en CI;
- puntos de aprobación humana en las rutas críticas.

---

## 2. Principios (con su base en el máster)

| # | Principio [REC] | Base |
|---|---|---|
| P1 | **Spec Anchored**: la especificación existe antes del código y se actualiza durante el cambio. No se adopta *Spec as Source*: el código sigue siendo editable y revisable. | Tres niveles de madurez: `019/01` L30-40 y L88-103. La spec como fuente de verdad: L74. |
| P2 | **Proporcionalidad**: SDD solo para cambios medianos o grandes. Los cambios triviales van en "modo código" (tarea y test), para no crear documentación muerta. | `019/01` L44-46, L56 y L113; los dos modos de `019/02` L33-37. |
| P3 | **Requisitos verificables**: cada historia tiene criterios en formato EARS ("CUANDO … EL Sistema DEBERÁ …") y requisitos no funcionales con cifras. | `019/04` L170-197 y L285-311; `019/03` L26. |
| P4 | **Test primero**: rojo → verde → refactor; SDD recupera el TDD. | `102/07` L25 y L66; `102/08` L25-29 y L35. |
| P5 | **Quien implementa no se autoaprueba**: un agente por fase y otro agente (o el humano) revisa. | `102/07` L45 y L69; `048-codex/01-codex-cli.md` L216-222; `060/05` L41. |
| P6 | **Contexto mínimo y por demanda**: AGENTS.md breve, *skills* con carga diferida y subagentes para explorar. | `060/04` L23 y L33; `102/04` L23-38; `102/06` L25 y L58. |
| P7 | **Fases con punto de recuperación**: plan por hitos, nunca la aplicación entera en un prompt, y *commit* al cerrar cada fase. | `060/09` L32, L36-41. |
| P8 | **La IA revisa y la persona aprueba**: el revisor IA es un primer filtro y nunca la aprobación. | `052/06` L39-47; `052/04` L25-27 y L43; `102/08` L40 y L43. |
| P9 | **Evaluaciones como *gate*** para lo no determinista (OCR): no se despliega si la evaluación no pasa. | `082-multi-agents/03-manos-a-la-obra.md` L36 y L40; `082/01` L36 y L45. |
| P10 | **Agnosticismo de herramienta**: reglas y *skills* en ficheros neutrales del repositorio, válidos para Claude Code, Codex u otros. | `060/03` L35-37 y L53; `060/09` L30 y L245-249; `082/04` L47. |

---

## 3. Artefactos

La estructura propuesta del backend se describe en `06-arquitectura-propuesta.md` §4.

| Artefacto | Ubicación | Contenido | Base |
|---|---|---|---|
| Propuesta | `docs/specs/<NNNN>-<slug>/proposal.md` | Problema, objetivo, alcance, fuera de alcance, módulos afectados, riesgos, ADR relacionados | `102/07` L33 y L67 (la propuesta es obligatoria) |
| Requisitos | `…/requirements.md` | Actores (incluido "Sistema"), glosario, dudas con impacto y opciones, historias con criterios EARS y requisitos no funcionales numéricos | `019/04` L34, L62 y L87-311 |
| Diseño | `…/design.md` | Cambios de contrato (OpenAPI), modelo de datos, diagrama Mermaid, *slices*, tests previstos | `019/02` L45-47 |
| Tareas | `…/tasks.md` | Lista ordenada de tareas acotadas (§5.3), cada una con módulo, criterios y tests | `019/02` L49-51 |
| Verificación | `…/verify.md` | Contraste entre código y spec: hallazgos *Critical*, *Warning* y *Suggestion*, y enlace a la CI | `102/08` L29 |
| ADR | `docs/adr/ADR-0NN-*.md` | Contexto, decisión, alternativas, consecuencias, estado | `16-decisiones-arquitectonicas.md` |
| Casos fiscales | `tests/fiscal-cases/**` | Casos golden `draft` o `expert-approved` | `r3-qa-fiabilidad.md` §2.4 |
| Instrucciones de agentes | `AGENTS.md` raíz, por área y `skills/` | Ver las reglas de trabajo descritas en esta hoja de ruta y los detalles de arquitectura en `06-arquitectura-propuesta.md` | `060/03`, `060/09` |
| Memoria del proyecto | Memoria externa opcional (p. ej. Engram) para decisiones, *bugs* y patrones, **nunca** como sustituto de los ADR | Guardar señales, no conversaciones; sobrevive a la compactación | `102/05` L25-41 |

---

## 4. Flujo: Especificación → Debate → Decisión → Tarea → Implementación → Pruebas → Revisión → Aprobación [PM]

```mermaid
flowchart LR
  E[1 Especificación] --> D[2 Debate]
  D --> DC[3 Decisión]
  DC --> T[4 Tarea]
  T --> I[5 Implementación]
  I --> P[6 Pruebas]
  P --> R[7 Revisión]
  R --> A[8 Aprobación]
  R -- hallazgo Critical --> I
  P -- rojo inesperado --> I
  DC -- cambia arquitectura --> ADR[(ADR)]
  A --> M[(merge a main)]
```

| Fase | Quién | Entrada | Salida (criterio para avanzar) | Punto humano |
|---|---|---|---|---|
| 1. Especificación | Agente explorador (solo lectura) más el humano | Historia del backlog (`13-mvp-backlog.md`) | `proposal.md` y `requirements.md` con criterios EARS y dudas explícitas. Ninguna ambigüedad sin registrar (`019/03` L40). | El humano valida el alcance |
| 2. Debate | 1–2 agentes revisores independientes (lectura de la spec, no del código) | Spec en borrador | Lista de objeciones con evidencia: casos límite, conflicto con un ADR, riesgo fiscal o legal. En cambios críticos, revisión ciega doble (`102/09` L23-33). | — |
| 3. Decisión | Humano | Spec más objeciones | Spec aprobada. Si cambia la arquitectura o una dependencia: ADR nuevo o enmienda. | **Sí, siempre** |
| 4. Tarea | Orquestador | Spec aprobada | `design.md` y `tasks.md` con tareas acotadas (§5.3) | El humano revisa el modelo de datos antes de cualquier migración (`060/09` L36, L40) |
| 5. Implementación | **Un solo agente escritor** por tarea | Tarea, AGENTS.md del área y *skill* | Rama `feat/<módulo>-<slug>` con RED → GREEN observado. Contrato regenerado si aplica. | Aprobación de comandos sensibles (red, secretos, git destructivo) |
| 6. Pruebas | CI más un agente verificador | PR abierto | *Gates* en verde (`12-seguridad-y-pruebas.md`), `verify.md` sin *Critical* | — |
| 7. Revisión | Revisor IA del PR más un agente revisor distinto del autor; doble ciego en rutas críticas | PR en verde | Comentarios resueltos o refutados por escrito (`r3-qa-fiabilidad.md` §2.16.13) | — |
| 8. Aprobación | Humano (CODEOWNERS) y asesor fiscal para casos `expert-approved` | PR revisado | *Squash merge* con título en Conventional Commit; spec archivada como "implementada" | **Sí, siempre** |

**Modo rápido** (P2): erratas, cambios de texto que no son legales, *refactors* locales sin cambio de comportamiento y actualizaciones de dependencias *patch*. Se saltan las fases 1–4: tarea en un *issue*, test si hay comportamiento, PR y aprobación humana. **No se permite** en Taxation, migraciones, seguridad, contrato ni textos legales.

---

## 5. Prácticas concretas

### 5.1 Roles de agentes

Se usa el patrón supervisor: investigador → programador → revisor, cada uno con solo las herramientas que necesita (`082/02` L39). Se evita la sobreespecialización: un agente puede llevar 2–3 tareas relacionadas (`082/02` L55).

| Rol | Herramientas | Prohibido |
|---|---|---|
| **Orquestador** (sesión principal) | Lectura, planificación, delegación, git de estado | Escribir en varios módulos a la vez; aprobar |
| **Explorador** (subagente) | Solo lectura; devuelve un resumen breve con rutas y líneas (`060/05` L23-29; `102/04` L29-31) | Escribir |
| **Implementador** | Escritura en la superficie autorizada por la tarea; tests | Tocar otros módulos, `.github/`, `infra/` o secretos sin autorización |
| **Verificador** | Ejecutar tests y la CI local; contrastar con la spec | Modificar el código bajo verificación |
| **Revisores** (IA de PR y agentes ciegos) | Lectura del *diff*; comentarios con gravedad, fichero y propuesta (`102/09` L29, L56) | Aprobar o hacer *merge* |
| **Humano mantenedor** | Todo; aprueba | — |
| **Asesor fiscal colegiado** [HUMANA] | Revisa y firma `tests/fiscal-cases` | — |

### 5.2 Gestión del contexto

- AGENTS.md raíz breve, con índice de *skills* por *trigger* (`060/04` L39, L49; `060/09` L223-231). Los ficheros por área se cargan solo al trabajar en su carpeta.
- Exploración amplia delegada en subagentes que devuelven un resumen (`102/04` L29-31, L38). Más contexto no significa mejor resultado (`102/04` L23, L35).
- Compactar de forma preventiva por encima del ~60 % del contexto, y *fork* para probar alternativas (`048/01` L58-60, L76). Antes de compactar, se persisten las decisiones en la spec, el ADR o la memoria, porque las instrucciones dadas justo antes pueden perderse (`102/02` L44, L47).
- *Plan mode* antes de ejecutar cambios (`060/09` L36; `048/01` L40-46, con `/plan` para los casos límite).

### 5.3 Tamaño de historias y tareas

- **Historia**: entregable en 1–3 días de trabajo humano (incluida la revisión), con 3–7 criterios EARS. Si no cabe, se divide por criterio de aceptación.
- **Tarea**: **un módulo** (más su contrato y sus tests), un único objetivo verificable y un *diff* orientativo de unas 400 líneas. Es referencia, no límite (`r3-qa-fiabilidad.md` DoD §9).
- Orden dentro de una historia:
  1. contrato y tests de contrato;
  2. dominio y *slice* backend con tests;
  3. cliente regenerado;
  4. UI con tests de componente;
  5. E2E si es un *journey* crítico.
- Una historia que cruza módulos se parte en tareas por módulo, conectadas solo mediante `.Contracts` (ADR-007).

### 5.4 Contratos primero

- Todo cambio de API empieza en `design.md` con el fragmento OpenAPI esperado. El PR incluye el *snapshot* actualizado en `contracts/openapi/` y el cliente Orval regenerado.
- La CI falla si hay deriva o si un importe aparece como `number` (ADR-013, `r3-qa-fiabilidad.md` §2.12).
- Las rupturas se declaran en el PR. Mientras no haya clientes externos, no se versiona la API más allá de `v1`.

### 5.5 Pruebas

- Test primero (P4). En el PR se pega el RED y después el enlace al GREEN de la CI. Está prohibido cambiar un valor esperado para que el test pase. En casos golden y *snapshots* lo impide CODEOWNERS propuesto para los cambios críticos.
- La pirámide y los *gates* están en `12-seguridad-y-pruebas.md`. Las pruebas van **dentro de cada épica**, no en una épica final (`r3-producto-benchmark.md` §2.7, O-qa-20).
- OCR: respuestas grabadas en cada PR; evaluación real nocturna o al cambiar de proveedor, modelo o umbrales, como *gate* de *release* (P9, ADR-012).

### 5.6 Revisión cruzada

| Nivel | Cuándo | Mecanismo |
|---|---|---|
| R-1 Revisor IA de PR | Todos los PR | CodeRabbit u otro equivalente. Aporta resumen del *diff*, comentarios por línea y estimación del esfuerzo de revisión (`052/02` L31-39). En equipos pequeños, revisión IA y humana del PR **en paralelo**, no en local (`052/06` L39-47). PENDIENTE [HUMANA]: coste y licencia, que según la lección solo se justifica a escala (`052/06` L50). Alternativa sin coste: un agente revisor distinto del autor (`048/01` L216-222). |
| R-2 Agente revisor independiente | PR de comportamiento | Otro agente u otro modelo lee spec y *diff*, y emite *Critical*, *Warning* o *Suggestion* (`102/08` L29). |
| R-3 Revisión ciega doble | Taxation, inmutabilidad, tenancy, sesión, migraciones | Dos jueces sin conocer el veredicto del otro. Solo se aplica lo confirmado por ambos. Es caro, así que se reserva para lo crítico (`102/09` L23-55). |
| R-4 Humano | Todos los PR (CODEOWNERS) | Se centra en lógica de negocio y arquitectura; lo mecánico lo filtra la IA (`052/04` L43). |

### 5.7 ADR y control de cambios

| Tipo de cambio | Artefacto obligatorio | Aprobación |
|---|---|---|
| Regla o fórmula fiscal | Caso en `tests/fiscal-cases` (primero), JSON en `Taxation/Rules` con `sourceUrl`, *gate* `fiscal-change-without-case` | Humano; asesor para pasar a `expert-approved` |
| Contrato API | *Snapshot* OpenAPI, cliente regenerado, declaración de rupturas | Humano |
| Migración de BD | SQL revisado, expand/contract, etiqueta si es destructiva, test desde cero y desde la versión anterior | Humano con revisión R-3 |
| Dependencia nueva | Justificación: necesidad, licencia, último release, mantenedores. Pasa las listas de CI. | Humano |
| Desviación de un ADR | ADR nuevo o enmienda, **antes** del código | Humano |
| Seguridad (sesión, CSP, subida, RLS) | Spec con amenazas, tests negativos | Humano con revisión R-3 |
| Texto legal o fiscal en la UI ("estimación", "no expide facturas", "guarda el ticket") | Texto en la spec; revisión legal en M2 | Humano |
| Reglas de agentes (`AGENTS.md`, `skills/`) | PR propio, nunca mezclado con código | Humano |

Los ADR enmiendan explícitamente el texto anterior que contradicen, con la marca "superado por ADR-0NN", para que los agentes no lo obedezcan (`r5-auditoria-tecnica.md` I-01).

### 5.8 Validación continua

- **En cada PR:** los *gates* de M1 de `12-seguridad-y-pruebas.md` (unit, slice con PostgreSQL, contrato, arquitectura, BOLA, golden, PBT, E2E de humo, axe, secretos y dependencias). La CI es la autoridad: un agente puede saltarse un *hook* local con `--no-verify`, pero no la CI (`r1-qa-fiabilidad.md` §1.3, lección 067-04).
- **Cada noche:** E2E completo y Stryker (informativo en M1). A partir de M2: multinavegador, ZAP y evaluación OCR real.
- **Revisión normativa trimestral** como tarea fija del backlog: vigencias de reglas y novedades del BOE y la AEAT (`r3-fiscal.md`, R18 de QA).

### 5.9 Permisos de las herramientas de agentes

- **Sin acceso total por defecto.** Hay que revisar los permisos del agente (`048/01` L75, L122). Se aprueban explícitamente:
  - las llamadas de red fuera de los registros de paquetes;
  - la escritura en `.github/` e `infra/`;
  - el uso de secretos;
  - `git push --force`, `reset --hard` y los borrados.
- Las tareas programadas de agentes (`048/01` L281-296) pueden **preaprobar o rechazar** contra criterios de aceptación, pero nunca hacen *merge*.

---

## 6. Reglas del prompt maestro para agentes programadores, hechas operativas [PM]

| Regla [PM] | Prevención | Detección automática | Evidencia en el PR |
|---|---|---|---|
| No tocar módulos ajenos sin justificación | Tarea de un solo módulo; AGENTS.md regla 1; superficie de edición autorizada en la tarea | ArchUnitNET (solo `.Contracts` ajenos, ningún `DbContext` fuera de su módulo); Sheriff o *boundaries* en el frontend; CODEOWNERS | Sección "Módulos tocados y justificación" |
| No añadir dependencias innecesarias | AGENTS.md regla 9; *skill* `write-adr` | `scripts/check-packages` (prohibidos y licencias); Dependabot; NuGetAudit, `npm audit` | Ficha de la dependencia |
| No duplicar lógica fiscal | Motor único en Taxation (ADR-005); el frontend no calcula | ArchUnitNET: tipos fiscales y literales de tipo solo en Taxation o SharedKernel; lint en el frontend contra literales de tipos | — |
| No cambiar reglas sin actualizar pruebas | *Skill* `fiscal-rule-change` (caso primero) | *Gate* `fiscal-change-without-case`; cobertura de ramas ≥ 95 % en Taxation con *ratchet* | Caso nuevo o modificado enlazado |
| No modificar facturas de forma no conforme (en el MVP: facturas **registradas** y `TaxFiling`) | Revisiones en lugar de *updates* (ADR-003 bis); rectificativa registrada en periodo bloqueado | Rol de BD sin `UPDATE`/`DELETE` y trigger, con test `42501` (ADR-010); test de periodo bloqueado | Test de inmutabilidad en verde |
| No introducir complejidad injustificada | Proporcionalidad (P2); ADR para cualquier patrón nuevo (bus, *outbox*, CQRS) | Revisión R-2 y R-4; lista de prohibidos (MediatR, Hangfire…) | — |
| Revisar mantenimiento y licencia de librerías | Ficha obligatoria | Lista de licencias permitidas en CI | Ficha (licencia, último release, mantenedores) |
| No presentar código como validado sin ejecutar pruebas | AGENTS.md regla 11 | Protección de rama: *checks* obligatorios | Enlace al *run* de CI; RED → GREEN pegado |
| Cambios críticos no aprobados solo por el agente que los produjo | Identidad *bot* para agentes; AGENTS.md regla 12 | CODEOWNERS y *review from code owners*; el *bot* no puede aprobar | Aprobación humana registrada |

Reglas añadidas por la auditoría (`r5-auditoria-tecnica.md` A-16, S-05):
- Prohibidos `IgnoreQueryFilters`, `FromSqlRaw`, `SqlQuery` y `ExecuteSqlRaw` fuera de la lista blanca, verificado con ArchUnitNET o un analizador.
- Ni datos reales ni *fixtures* con PII en el repositorio público.
- gitleaks en *pre-commit* y en la CI.

---

## 7. Hoja de ruta por hitos

> Alineado con las enmiendas aprobadas E-01..E-08 (`16-decisiones-arquitectonicas.md`, sección final) y con el orden de entrega de `13-mvp-backlog.md` §7, que prevalece si hay diferencias.

### 7.1 Estimación

Este documento no mantiene cifras propias (R-13). Las cifras oficiales, recalculadas tras las enmiendas, están en `13-mvp-backlog.md` §6: Hito A en §6.2, M1 y M1-mínimo en §6.1, M2 en §6.3, y la conversión a semanas y fechas de fin (15 h/semana desde el 2026-11-02, con sensibilidad a 10 y 25 h/semana y el escenario de riesgo de velocidad) en §6.5. El antivirus ya solo figura en M2 (E-03), así que no hay doble cómputo.

### 7.2 Sprint 0 y *spikes* (antes de las funcionalidades)

| *Spike* | Límite | Criterio de salida | Decide |
|---|---|---|---|
| RLS de PostgreSQL con *pooling* de Npgsql (sprint 1, US-47; se mantiene en M1 por E-03) | ≤ 8 h | Los 8 criterios (a)–(h) de ADR-009, entre ellos tenants intercalados sin fuga, *fail-closed*, rol sin `BYPASSRLS` y sin arrastre tras un error | ADR-009: RLS en M1 o como bloqueante de M2 |
| Fronteras del frontend: Sheriff con TS 6 / Angular 22 | ≤ 3 h | Una violación entre *features* hace fallar el lint | Sheriff o `eslint-plugin-boundaries` (ADR-013) |
| CSP con nonce de estilos y Material/CDK | ≤ 4 h | La app funciona sin `unsafe-inline` en `script-src` | Política final o excepción documentada |
| Signal Forms en 22.x | ≤ 1 h | CHANGELOG oficial: estable / no estable | Signal Forms o Reactive Forms tipados |
| Tamaño real de las fotos (3–4 móviles) | ≤ 1 h | Confirma o ajusta el límite de 15 MB | ADR-012 |
| ~~Cifrado de originales con KMS y *envelope encryption*~~ | — | *→ Pasa a M2 por E-03* | ADR de KMS en M2 |
| ~~Antivirus en M1 (contenedor separado)~~ | — | *→ Pasa a M2 por E-03* | Imagen y límites en M2 |

### 7.3 M1 — Demo del TFM (incrementos)

El orden es **"motor fiscal primero"** (E-02): el núcleo fiscal se demuestra de punta a punta antes de construir la captura documental y la interfaz. Cada incremento cierra con *commit*, *tag* y demo navegable (P7).

| Inc. | Contenido | Criterio de salida |
|---|---|---|
| **I0 Base reducida** (sprint 0) | E0 (Identity + cookie, tenant, auditoría de solo inserción, unidad de trabajo, idempotencia, `jobs` con *lease*, almacenamiento, despliegue demo; sin antivirus, KMS, rol de purga ni cadena hash: E-03), E10 (CI, Testcontainers, ArchUnitNET, *runner* golden, PBT), E0-FE (*shell* con navegación única, `ui/` con tokens, cliente OpenAPI), AGENTS.md y `skills/`. **Contratación del asesor** en la semana 1 (E-01) y arranque de **T-UX-1** (E-07) | Una página autenticada de punta a punta; *gates* de M1 activos y en verde; test BOLA plantilla; encargo al asesor firmado |
| **I1 Perfil y contactos** (sprint 1) | *Spike* de RLS (US-47), E1 (*onboarding* con bloqueo de perfiles, ADR-004), E2 (contactos con NIF), catálogo inicial de `Taxation/Rules` | Perfiles no soportados bloqueados con mensaje; ADR de resultado del *spike* |
| **I2 Hito A: núcleo fiscal** | Alta manual de gastos e ingresos; E7 (303, 130, reservas, "Estimación incompleta") **tras la firma de los golden** (E-01); E13 (`TaxFiling` con origen "presentado por mi gestoría", cierre automático, aviso de diferencias); tarjeta "Impuestos a apartar" | Recorrido E2E "gasto manual → 303/130 → Impuestos a apartar" en verde; batería golden **firmada** en verde; invariantes PBT |
| **Punto de control [HUMANA]** | Velocidad medida frente a `13` §6.2; resultados de T-UX-1 | Decisión: seguir con M1 completo o recortar a M1-mínimo |
| **I3 Ingresos, cobros y gastos** | E5a (factura emitida **registrada**: manual o PDF + QR, revisiones, rectificativas, duplicados) y E6 dentro de `Invoicing` (E-06); E3 completo (subida endurecida, SHA-256, duplicados, ISP según R-10 y E-05) | Sin "Emitir" en la UI (test); 412 e idempotencia en E2E. Requiere T-UX-1 cerrado (E-07) |
| **I4 OCR reducido** | E4 (~30 h en M1-mínimo: *pipeline* `jobs`, `FakeDocumentDataExtractor`, QR local, revisión con campos dudosos; adaptador real en M2) | Gasto con foto → revisión → confirmado, en E2E contra el backend real |
| **I5 Inicio y exportación** | E8 (interfaz de Inicio: "Impuestos a apartar", "Cobrado neto del trimestre", bandeja de 3 tareas; requiere T-UX-1, E-07), E9 (CSV de libros) | Cifras con "Estimación" y `calculatedAt`; prueba de comprensión con 5 usuarios (T-UX-2) |
| **I6 Demo y entrega TFM** | E11 (cuenta de solo lectura con reinicio nocturno, sin tenant efímero: E-03; *seeder*, README, *slides*, vídeo), T-UX-4 y T-UX-5 | Entregables [TFM] TFM-03..09 completos; demo separada de producción |

### 7.4 M1.5 (si se elige M1-mínimo en el punto de control)

Se recupera lo recortado en M1-mínimo (`13-mvp-backlog.md` §6.1):
- E2E completos y deriva de contrato;
- segunda ronda de test de UX;
- dataset OCR hasta 100 documentos;
- OCR del desglose en ingresos;
- motor completo (directa simplificada, colchón a elegir, ISP recibida, RECC, 115).

### 7.5 M2 — Puerta de producción (antes del primer dato real)

**Bloqueantes [HUMANA] (ninguno es solo técnico):**
1. Respuesta escrita del asesor colegiado (encargada en la semana 1, E-01) o de la AEAT sobre la opción (c) y los riesgos del art. 29.2.j / 201 bis LGT (ADR-001 bis).
2. EIPD aprobada, registro de actividades, contrato de encargo y lista de subencargados (jurista y EIPD con presupuesto por definir, E-08).
3. Casos golden `expert-approved` para cada perfil habilitado, firmados por un asesor colegiado (los del 303, el 130 y las reservas ya se firman antes de E7, E-01).
4. Revisión por jurista de la conservación y la baja (ADR-011 bis).
5. Elección del proveedor OCR por *benchmark*, con alternativa europea obligatoria (ADR-012).

**Técnico:**
- RLS (si no entró en M1).
- MFA obligatoria y *step-up*.
- Diferido desde M1 por E-03: antivirus, ADR de KMS, rol de purga y cadena hash segmentada; tenant efímero de la demo solo si se mantiene una demo pública.
- Adaptador OCR real con bandera y cuota (E-02) y navegación adaptativa.
- KMS, WORM o *object lock*, PITR y restauración probada en los últimos 31 días.
- ZAP con reglas FAIL.
- Sentry en la UE (o GlitchTip) con el criterio de consentimiento de la EIPD.
- Stryker ≥ 80 % en Taxation.
- E2E multinavegador.
- k6 contra los SLO.
- Importación CSV de ingresos.
- Excel y ZIP de justificantes.
- Correo de plazos.
- "Disponible para ti" con saldo declarado y su antigüedad visible (ADR-006 bis).

**Criterio de salida:** todos los *gates* de *release* de `12-seguridad-y-pruebas.md` en verde y los cinco bloqueantes cerrados con evidencia archivada en `docs/`.

### 7.6 Fase 2 y posteriores

| Bloque | Cuándo | Motivo / dependencia |
|---|---|---|
| Importación UBL/Facturae de facturas recibidas | Primera prioridad tras M2 | La recepción de factura electrónica B2B será obligatoria para autónomos el 06/10/2028 (Orden HAC/1028/2026, `r3-legal-seguridad.md`) |
| Ampliación de perfiles (primero, actividades exentas) | Tras M2 | ADR-004: cada perfil exige batería firmada |
| Presupuestos | M2 o posterior, si las entrevistas lo piden | ADR-002 |
| **Emisión de facturas** (VERI*FACTU o su sucesor convergente, más UBL/SPFE, propia o mediante proveedor certificado) | Decisión en el 1S-2028; diseñada, no construida | ADR-001: seguimiento del aplazamiento anunciado a octubre de 2028, sin publicar en el BOE a 2026-10-23 |
| Integración bancaria AISP y conciliación | Posterior | Agregador con licencia y EIPD ampliada |
| Cola offline persistente, *service worker*, *push*, encuadre guiado, i18n de lenguas cooficiales, modo oscuro | Posterior, según métricas | ADR-013, ADR-015 |

### 7.7 Calendario de decisiones humanas que bloquean la hoja de ruta

| Decisión [HUMANA] | Bloquea | Cuándo debe tomarse |
|---|---|---|
| ~~Objetivo: solo TFM o TFM + producto~~ | Alcance de M1 | **Decidido (E-08):** ambos, por fases |
| Horas por semana reales | Fechas | **Decidido:** 15 h/semana; se confirman con la velocidad medida en el punto de control del Hito A |
| Asesor fiscal colegiado y presupuesto | **E7** (E-01) | **Decidido:** 1.500–3.000 €; contratación en la semana 1 |
| Seguir con M1 completo o recortar a M1-mínimo | I3–I6 | Punto de control tras el Hito A |
| Licencia del repositorio público | Primer *commit* público | Antes del sprint 0 |
| Revisor IA de PR (coste) frente a un agente revisor | Flujo R-1 | Sprint 0 |
| Cambios críticos del propio humano (protección de rama propuesta; R-14) | Protección de rama | Sprint 0 (**PENDIENTE**, E-08) |
| Proveedor *cloud* y región UE (almacenamiento; KMS y antivirus en M2) | I0 | Sprint 0 |
| Opción (c), perfil fiscal, cifra principal, corrección de registradas, conservación | I1–I5 | Antes de I1 (ya propuestas en ADR-001, 003, 004, 006, 011) |
| Jurista y EIPD (presupuesto) | M2 | Durante M1 |

---

## 8. Métricas del proceso [REC]

| Métrica | Uso | Objetivo inicial (SUPUESTO) |
|---|---|---|
| PR que pasan la CI al primer intento | Calidad de las tareas y de las *skills* | ≥ 70 % |
| *Critical* de R-2/R-3 que llegan a la aprobación humana | Eficacia de la revisión | 0 |
| Reversiones en `main` | Estabilidad | ≤ 1 por incremento |
| Horas reales frente a estimadas por épica | Recalibrar `13-mvp-backlog.md` | Desviación revisada en cada incremento |
| Tests inestables (*flaky*) en cuarentena | Confianza en la CI | 0 sin *issue* abierto |
| Tasa de aceptación de comentarios del revisor IA | Ajustar o retirar el revisor (`052/01` L44) | Revisar tras I1 |

---

## 9. Observaciones para el coordinador

1. **Cifra de M1.** `r5-resolucion-coordinador.md` §4 da deltas pero no recalcula, y `r4` (ADR-016) dice "M1 ≈ 710 h". Con los deltas, M1 probable ronda las **810 h** y M1 + M2 las **975 h** (cálculo de §7.1). Debe fijarse en `13-mvp-backlog.md` y actualizarse en ADR-016. *→ Resuelta por R-13: las cifras oficiales son las de `13-mvp-backlog.md` §6; §7.1 remite a ellas.*
2. **Antivirus contado dos veces.** R5 lo mueve a M1 (+10–15 h), pero la partida de M2 de `r3-producto-benchmark.md` ("Antivirus, KMS, WORM…", 30 h) lo sigue incluyendo. Al recalcular, hay que restarlo de M2. Además, el KMS necesita su ADR antes de M1 (D-12 bis), así que parte de esa partida también se adelanta.
3. **M1-mínimo sin ajustar.** Las 535 h no incorporan los deltas de R5. Mi orden de magnitud (600–670 h) es SUPUESTO. *→ Resuelta por R-13: M1-mínimo 455/677/1.029 h según `13-mvp-backlog.md` §6; superadas tras E-01..E-08: 406/626/984 h.*
4. **Discrepancia sobre el antivirus en la auditoría técnica.** `r5-auditoria-tecnica.md` S-02 proponía "en M1, sin antivirus" y `r5-resolucion` D-12 bis dice "antivirus en M1". Prevalece la resolución y así lo refleja este documento. Conviene que `12-seguridad-y-pruebas.md` no herede el texto de S-02.
5. **Revisor IA.** La lección 052 no documenta configuración por fichero ni precio para repositorios públicos. Coste y licencia quedan PENDIENTE y se proponen como decisión humana.
