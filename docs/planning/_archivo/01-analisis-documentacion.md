# 01 · Análisis de la documentación de referencia

> Proyecto: **Contelva** — gestión inteligente para autónomos en España.
> Fase: planificación (sin código). Fecha de análisis: 2026-10-23.
> Autor: coordinador del comité (Claude Code). Estado: **pendiente de aprobación humana**.

> **Ruta documental:** el [README de raíz](../../README.md) es la entrada al proyecto. Este análisis separa requisitos del TFM, instrucciones del prompt maestro y recomendaciones del comité; no convierte recomendaciones en requisitos aprobados.

## 1. Qué se ha analizado

| Fuente | Ubicación | Uso |
|---|---|---|
| `md_docs.zip` (568 entradas) | `D:\DessarolloIA\md_docs.zip` | Archivo original. Su contenido ya está extraído en `D:\DessarolloIA\md_docs\` (486 ficheros, índice en `INDEX.md`). Se trabajó sobre la carpeta extraída para no duplicarla. |
| Base de conocimiento del máster | `D:\DessarolloIA\md_docs\` | 60 módulos del "Máster en Desarrollo con IA" (The Big School), una página Markdown por lección. |
| Documento del Trabajo Final | `md_docs\113-proyecto-final\01-proyecto-final.md` (fuente: "Documentación TFM.pdf") | Referencia principal del proyecto. |
| Guía del repositorio de cursos | `D:\DessarolloIA\CLAUDE.md` | Cómo navegar la base de conocimiento. |
| Prompt maestro del usuario | conversación de 2026-10-23 | Define el dominio (autónomos), el stack y los entregables. |

## 2. El documento del Trabajo Final (TFM)

### 2.1 Lo que SÍ establece (requisitos existentes)

| ID | Requisito del TFM | Tipo |
|---|---|---|
| TFM-01 | Elaborar una **aplicación real**, original, adaptada al nivel del alumno, que demuestre lo aprendido en el máster y aporte valor personal. | Objetivo |
| TFM-02 | Tipo de software **libre** (web, app, utilidad, herramienta, juego…). El máster es agnóstico de tecnología. | Alcance |
| TFM-03 | `README.md` completo: descripción general, stack, instalación y ejecución, estructura del proyecto, funcionalidades principales y **usuario/contraseña de prueba** si hay login. | Entregable |
| TFM-04 | Código fuente en **repositorio público de GitHub** (privado solo si está justificado, con acceso para el revisor). | Entregable |
| TFM-05 | **Despliegue** funcionando con URL de acceso (recomendado siempre que sea posible). | Entregable |
| TFM-06 | **Slides** de presentación con URL pública o adjuntas. | Entregable |
| TFM-07 | **Vídeo** explicativo con captura de pantalla obligatoria (cámara opcional), URL pública. | Entregable |
| TFM-08 | En el directorio del código: documentación, información de despliegue y slides (o enlace). | Entregable |
| TFM-09 | Entrega mediante formulario (nombre, email, URL repo, URL despliegue, URL slides, URL vídeo, credenciales de prueba). | Proceso |
| TFM-10 | Fecha de entrega reflejada en el temario: **20/07/2026**. Se admite entrega posterior; los tiempos de corrección pueden variar. | Plazo |

### 2.2 Lo que NO establece (información ausente)

El documento del TFM **no define**: dominio de la aplicación, stack tecnológico, arquitectura, metodología de desarrollo, criterios de evaluación detallados (rúbrica), requisitos funcionales ni no funcionales, restricciones legales ni MVP. **No se ha inventado nada de esto**: todo procede del prompt maestro del usuario o de recomendaciones del comité, y así se marca en cada documento.

### 2.3 Discrepancias registradas

| ID | Discrepancia | Impacto | Propuesta |
|---|---|---|---|
| DIS-01 | El prompt maestro afirma que el documento del TFM contiene "objetivos, alcance, requisitos, tecnologías, arquitectura, criterios de evaluación, metodología". El documento real solo contiene objetivo genérico, entregables y fecha. | El stack, el dominio y la arquitectura **no** están respaldados por el TFM; son decisiones del usuario. | Tratar el stack del prompt maestro como restricción del propietario del producto, no del TFM. No hay decisiones del TFM que se estén sustituyendo. |
| DIS-02 | Fecha de entrega 20/07/2026 ya vencida a 2026-10-23. | La planificación no puede ajustarse a esa fecha. | Planificar por hitos (M1 demo TFM, M2 producción) y confirmar con la escuela el plazo real de corrección. **[Decisión humana]** |
| DIS-03 | TFM exige repositorio **público** y despliegue con **usuario de prueba**, mientras que el producto manejará datos fiscales y personales reales. | Riesgo de seguridad y de RGPD si demo y producción se mezclan. | Entorno `demo` separado con datos sintéticos, OCR simulado, sin conexión con la AEAT y cuenta de prueba aislada (ver `12-seguridad-y-pruebas.md`, D-14 en `16-decisiones-arquitectonicas.md`). |
| DIS-04 | El prompt maestro sitúa la **facturación** como prioridad 3 del MVP; el análisis legal concluye que emitir facturas convierte a Contelva en sistema informático de facturación (RD 1007/2023) con obligaciones ya exigibles al productor de software. | El MVP cambia de "emitir facturas" a "registrar facturas emitidas en otro sistema". | Decisión crítica D-01 para aprobación humana (ver `04-investigacion-normativa.md`). |
| DIS-05 | La lección del máster `060/09-taller-practico-gestor-de-finanzas.md` usa un `lib/money.ts` con coma flotante. | Antipatrón para importes fiscales. | Contelva usa `decimal` en backend e importes como cadena decimal en el contrato JSON; el frontend no calcula impuestos. |

## 3. Qué aporta la base de conocimiento del máster

El TFM pide demostrar lo aprendido; por eso el plan se apoya explícitamente en estas lecciones (ruta relativa a `D:\DessarolloIA\md_docs\`):

| Área | Lecciones | Aplicación en Contelva |
|---|---|---|
| Arquitectura | `025/06` monolito modular, `025/08` hexagonal, `025/09` clean, `025/10` EDA, `025/11` usar IA para comparar estilos, `026/*` clean architecture aplicada, `027/*` | Monolito modular con puertos solo en integraciones externas; comparación de estilos en `05-debate-arquitectura.md`. |
| Requisitos y SDD | `018/*`, `019/01–04` Spec Driven Development, `102/07–08` SDD fundamentos e implementación | Flujo Especificación → Debate → Decisión → Tarea → Implementación → Pruebas → Revisión → Aprobación (`14-roadmap-desarrollo-ia.md`). |
| Agentes y contexto | `060/02` carpeta context, `060/03` AGENTS.md, `060/04` skills, `060/05` subagentes, `102/02–06` ventana de contexto, orquestador, memoria, skills | `AGENTS.md` raíz + por área, orquestador con subagentes por fase, memoria persistente (`07-estructura-repositorio.md`). |
| Revisión adversarial | `102/09` skill del día del juicio, `052/*` revisión con CodeRabbit | Cambios críticos con revisión independiente; el agente autor nunca aprueba su propio cambio crítico. |
| Pruebas y calidad | `065/*`, `066/*`, `067/*`, `068/*` | Estrategia de pruebas, cobertura como señal, observabilidad (`12-seguridad-y-pruebas.md`). |
| Seguridad | `069/*`, `086`–`094` (OWASP Web 2025, API 2023, GenAI LLM 2026, desarrollo seguro) | ASVS 5.0 L2, prompt injection en OCR, controles mínimos. |
| UX | `071/*` usabilidad, formularios, microcopy, sensación de rapidez; `045/*`, `046/*` | Navegación por tareas, formularios mínimos, métricas de rapidez (`09`, `10`). |
| IA aplicada | `061/*`, `081/*` LLMOps, `036/*` IA responsable | Proveedor OCR desacoplado, evaluación con dataset, versiones fijadas de modelos (`11`). |
| DevOps | `076/*`, `077/*`, `078/*`, `079/*` | CI con GitHub Actions, contenedores, PostgreSQL. |
| Negocio | `107/*` emprendimiento y freelancing | Segmento objetivo y propuesta de valor (`02`, `03`). |

## 4. Requisitos existentes vs nuevas recomendaciones

Convención usada en todos los documentos:

- **[TFM]** requisito del documento del Trabajo Final.
- **[PM]** requisito del prompt maestro del usuario (dominio, stack, prioridades, entregables 01–17, reglas para agentes).
- **[REC]** recomendación del comité, con justificación y alternativas descartadas.
- **[HUMANA]** decisión que requiere aprobación explícita antes de implementar.

Requisitos [PM] de partida que el comité ha respetado: Angular + TypeScript, ASP.NET Core / .NET, PostgreSQL, monolito modular, REST, EF Core (evaluado y aceptado), almacenamiento de objetos, proveedores OCR/IA desacoplados, prioridad absoluta de simplicidad sin comprometer la precisión fiscal, no implementar código en esta fase.

## 5. Conclusiones del análisis

1. El TFM es un marco de entrega, no una especificación: los requisitos funcionales salen del prompt maestro y del debate.
2. Los entregables del TFM (README, repo público, demo, slides, vídeo, credenciales de prueba) se convierten en el hito **M1**, separado del hito de producción **M2**.
3. La fecha del TFM ya pasó; la estimación se rehace desde cero (`13-mvp-backlog.md`).
4. La normativa española (VERI*FACTU, factura electrónica B2B 2028, RGPD) condiciona el alcance más que cualquier decisión técnica.
