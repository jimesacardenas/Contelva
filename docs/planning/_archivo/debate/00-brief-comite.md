# Brief común del comité (Ronda 1)

Fecha de referencia: 2026-10-23. Coordinador: Claude Code (Opus) actuando como arquitecto principal.

## Producto
Aplicación web (responsive desktop/tablet/móvil) para autónomos en España: facturas emitidas y recibidas, clientes y proveedores, gastos y tickets, captura con cámara + OCR con revisión humana, clasificación de gastos deducibles, cobros y pagos, estimación de IVA e IRPF, tesorería y reservas fiscales, libros registro e informes, alertas, integraciones bancarias futuras.
Prioridad absoluta: SIMPLICIDAD para un usuario sin conocimientos contables, sin comprometer la precisión fiscal.

## Stack de partida (respetar; verificar versiones estables y soporte oficial a fecha de hoy)
Angular + TypeScript · ASP.NET Core / .NET · PostgreSQL · monolito modular · REST · EF Core (sujeto a evaluación) · almacenamiento de objetos para documentos · proveedores OCR/IA desacoplados.

## Hipótesis arquitectónica a evaluar (puede aprobarse, modificarse o rechazarse)
Monolito modular + DDD pragmático + Vertical Slices, aplicando Clean Architecture donde aporte valor. No imponer 4 proyectos por módulo sin justificar. No CQRS complejo por defecto.

## Restricciones de la fase
- NO implementar código: solo investigación, debate, requisitos, diseño y planificación.
- No afirmar cumplimiento legal sin validación suficiente. Citar fuentes oficiales (sede.agenciatributaria.gob.es, boe.es, eur-lex.europa.eu, aepd.es, incibe.es) con URL.
- Distinguir: requisito existente (de la documentación) vs. nueva recomendación.
- Marcar cada afirmación como VERIFICADO (con URL/fuente consultada hoy), SUPUESTO o PENDIENTE.

## Documentación de referencia (ya analizada por el coordinador)
- Base de conocimiento del máster: `D:\DessarolloIA\md_docs\` (índice en `INDEX.md`). Es la extracción de `md_docs.zip`.
- Documento del Trabajo Final: `D:\DessarolloIA\md_docs\113-proyecto-final\01-proyecto-final.md`.
  Hallazgo del coordinador: el TFM es GENÉRICO. Tema libre; NO fija dominio, stack, arquitectura ni metodología. Exige: README completo (descripción, stack, instalación/ejecución, estructura, funcionalidades, usuario/contraseña de prueba), repositorio GitHub público (privado solo justificado), despliegue funcionando (recomendado), slides públicas, vídeo con captura de pantalla. Fecha de entrega 20/07/2026 (ya pasada; se admiten entregas posteriores con tiempos de corrección variables).
  Por tanto, el dominio "autónomos" y el stack vienen del prompt maestro del usuario, no del TFM.
- Lecciones del máster útiles por área (leer las relevantes a tu especialidad, son Markdown):
  - Arquitectura: `025-introduccion-a-la-arquitectura-de-software/*` (monolito modular, hexagonal, clean, EDA), `026-aplicando-clean-architecture-con-typescript/*`, `027-arquitecturas-distribuidas-y-comunicacion-entre/*`, `021-buenas-practicas-y-principios-de-diseno/*`
  - Requisitos/SDD: `018-analisis-de-requisitos/*`, `019-spec-driven-development/*`, `102-practica-desarrollo-moderno-con-ia/07-sdd-fundamentos.md`, `08-sdd-implementacion.md`
  - Desarrollo con IA/agentes: `060-reglas-bases-de-conocimiento-y-documentacion/*` (AGENTS.md, carpeta context, skills, subagentes; incluye `09-taller-practico-gestor-de-finanzas.md`), `063-directos-flujo-de-desarrollo-con-ia/*`, `048-codex/01-codex-cli.md`, `082-multi-agents/*`, `102-practica-desarrollo-moderno-con-ia/*`, `052-revision-de-codigo-con-ia-usando-coderabbit/*`
  - UX/diseño: `071-usabilidad/*`, `045-diseno-visual-asistido-por-ia/*`, `046-mvp-con-ia/*`
  - Testing/calidad: `065-testing/*`, `066-code-smells-refactor-y-deuda/*`, `067-metricas-coverage-y-complejidad/*`, `068-observabilidad-con-sentry/*`
  - Seguridad: `069-seguridad-env-owasp-top-10/*`, `086`..`094` (OWASP Web 2025, API 2023, GenAI LLM 2026, desarrollo seguro)
  - IA/LLMOps: `061-integracion-de-apis-y-plataformas-ia-populares/*`, `081-llmops/*`, `036-ia-responsable/*`
  - DevOps/datos: `076-devops-y-ci-cd/*`, `077-cloud-computing/*`, `078-bases-de-datos/*`, `079-contenerizacion/*`
  - Producto/negocio: `107-emprendimiento-y-freelancing/*`, `105-productividad-metodologias-agiles-y-gestion-de/*`
  Búsqueda rápida: `rg -il "término" D:\DessarolloIA\md_docs -g "!_catalog.json"`.

## Prompt maestro original (resumen fiel de lo que se pide al comité)
Debate en hasta 5 rondas: R1 investigación independiente con evidencias; R2 crítica cruzada; R3 defensa y revisión; R4 selección arquitectónica y funcional (criterios: cumplimiento legal, simplicidad de uso, corrección financiera, seguridad, rendimiento, mantenibilidad, coste, complejidad de implementación); R5 auditoría adversarial (errores fiscales, facturas duplicadas, modificaciones indebidas, inconsistencias financieras, concurrencia, pérdida de documentos, vulnerabilidades, rendimiento, cambios normativos). No se acepta una decisión solo por consenso.
Entregables finales (los redactará el coordinador con vuestras aportaciones): 01-analisis-documentacion, 02-vision-producto, 03-benchmark-competidores, 04-investigacion-normativa, 05-debate-arquitectura, 06-arquitectura-propuesta, 07-estructura-repositorio, 08-modelo-dominio-datos, 09-propuesta-gui-ux, 10-design-system, 11-ia-ocr-automatizacion, 12-seguridad-y-pruebas, 13-mvp-backlog, 14-roadmap-desarrollo-ia, 15-registro-de-debate, 16-decisiones-arquitectonicas, 17-referencias-verificadas.
MVP priorizado: 1 configuración del autónomo, 2 clientes/proveedores, 3 facturación (condicionada al cumplimiento), 4 captura/registro de gastos, 5 OCR con revisión humana, 6 cobros/pagos, 7 IVA estimado con reglas validadas, 8 dashboard, 9 exportaciones, 10 seguridad/auditoría/pruebas. Recalcular la estimación temporal desde cero.
Reglas para agentes programadores futuros: no tocar módulos ajenos sin justificación, no dependencias innecesarias, no duplicar lógica fiscal, no cambiar reglas sin actualizar pruebas, no modificar facturas emitidas de forma no conforme, no complejidad injustificada, revisar mantenimiento/licencia de librerías, no presentar código como validado sin ejecutar pruebas, cambios críticos no aprobados solo por el agente que los produjo.
Flujo: Especificación → Debate → Decisión → Tarea → Implementación → Pruebas → Revisión → Aprobación.

## Formato de salida de cada experto (Ronda 1)
Escribe tu informe en `D:\DessarolloIA\_Repo\Contelva\docs\planning\debate\r1-<tu-clave>.md`, en español neutro profesional (identificadores de código en inglés), con:
1. Hallazgos con evidencia (URL oficial o ruta de lección del máster; marca VERIFICADO/SUPUESTO/PENDIENTE).
2. Propuesta concreta para tu área (decisiones + alternativas descartadas + por qué).
3. Riesgos y preguntas abiertas que requieren decisión humana.
4. Qué necesitas de otros expertos / dónde prevés conflicto con ellos.
Extensión orientativa: 1.500–3.500 palabras. Sin relleno.
Tu respuesta final al coordinador: un resumen de máximo 500 palabras con tus 5–10 decisiones clave y los conflictos previstos.
