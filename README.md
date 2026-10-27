# Contelva

Contelva es un concepto de producto en fase de planificación para ayudar a las personas autónomas en España a organizar sus registros empresariales y estimar sus reservas fiscales. Este repositorio contiene actualmente documentación de planificación y del proyecto, no una aplicación implementada. Las propuestas de producto, fiscales, de seguridad y técnicas no deben interpretarse como prueba de implementación ni de cumplimiento legal.

## Cómo leer la documentación

| Si quieres... | Empieza aquí |
|---|---|
| Entender el marco del TFM y sus entregables previstos | [Alcance y entregables previstos](#alcance-y-entregables-previstos); fuentes en [referencias verificadas](docs/planning/17-referencias-verificadas.md) |
| Entender al usuario objetivo, el problema y los límites propuestos del producto | [Visión del producto](docs/planning/02-vision-producto.md) |
| Consultar el alcance propuesto del MVP, las estimaciones y los puntos de decisión humana | [Backlog del MVP](docs/planning/13-mvp-backlog.md) |
| Seguir el proceso propuesto de desarrollo asistido por IA y sus hitos | [Hoja de ruta de desarrollo](docs/planning/14-roadmap-desarrollo-ia.md) |
| Encontrar el registro de decisiones arquitectónicas vigente y sus modificaciones aprobadas | [Decisiones arquitectónicas](docs/planning/16-decisiones-arquitectonicas.md) |
| Conocer el marco fiscal y legal que condiciona el producto | [Investigación normativa](docs/planning/04-investigacion-normativa.md) |
| Ver cómo se publicaría la demo del TFM | [Guía de despliegue de la demo](docs/planning/18-despliegue.md) |

## Índice de documentos

| Documento | Responde a |
|---|---|
| [02 · Visión de producto](docs/planning/02-vision-producto.md) | Problema, segmento objetivo, propuesta de valor y competidores |
| [04 · Investigación normativa](docs/planning/04-investigacion-normativa.md) | Calendario fiscal, facturación y VERI\*FACTU |
| [06 · Arquitectura propuesta](docs/planning/06-arquitectura-propuesta.md) | Contexto, módulos y estructura del repositorio |
| [08 · Modelo de dominio y datos](docs/planning/08-modelo-dominio-datos.md) | Entidades, agregados, invariantes y esquema |
| [09 · Propuesta de GUI y UX](docs/planning/09-propuesta-gui-ux.md) | Navegación, flujos, pantallas y sistema de diseño |
| [11 · IA, OCR y automatización](docs/planning/11-ia-ocr-automatizacion.md) | Extracción de datos de tickets y facturas, proveedores y evaluación |
| [12 · Seguridad y pruebas](docs/planning/12-seguridad-y-pruebas.md) | Amenazas, controles, estrategia de pruebas y *Definition of Done* |
| [13 · Backlog del MVP](docs/planning/13-mvp-backlog.md) | Épicas, historias de usuario y estimaciones vigentes |
| [14 · Hoja de ruta de desarrollo con IA](docs/planning/14-roadmap-desarrollo-ia.md) | Metodología de trabajo con agentes e incrementos |
| [16 · Decisiones arquitectónicas](docs/planning/16-decisiones-arquitectonicas.md) | Fuente de decisiones vigente (ADR y enmiendas E-01..E-08) |
| [17 · Referencias verificadas](docs/planning/17-referencias-verificadas.md) | Fuentes normativas y técnicas contrastadas |
| [18 · Despliegue de la demo](docs/planning/18-despliegue.md) | Alcance y pasos para publicar la demo M1 |

Los números que faltan (01, 03, 05, 07, 10 y 15) corresponden a documentos de análisis y debate que se consolidaron en los anteriores; se conservan como evidencia histórica en [`docs/planning/_archivo/`](docs/planning/_archivo/RECUPERACION.md).

La procedencia de las decisiones vigentes se resume en [decisiones arquitectónicas](docs/planning/16-decisiones-arquitectonicas.md).

## Cómo leer el estado del proyecto

- **Fase actual:** planificación; aquí no se documenta ninguna implementación de la aplicación.
- **Fuente de decisiones vigente:** `docs/planning/16-decisiones-arquitectonicas.md`. Sus modificaciones explícitamente aprobadas prevalecen cuando entran en conflicto con propuestas anteriores.
- **Estado de planificación:** la visión del producto, el backlog del MVP y la hoja de ruta siguen identificándose como pendientes de aprobación humana. Las modificaciones aprobadas dentro del backlog no aprueban todas las propuestas de esos documentos.
- **Validación pendiente:** la investigación con usuarios, la revisión fiscal/legal, los casos de prueba fiscal, las pruebas técnicas y los criterios para producción siguen sujetos a las evidencias y aprobaciones indicadas en los documentos de planificación.
- **Material histórico:** los documentos de análisis comparativo y debate están archivados en [`docs/planning/_archivo/`](docs/planning/_archivo/RECUPERACION.md). Las citas `debate/rN-*.md` y `v1-verificacion-*.md` de los documentos vigentes remiten a `docs/planning/_archivo/debate/`. Conservan alternativas y su contexto; no son la fuente de decisiones vigente, salvo cuando un registro de decisiones los cite.

## Alcance y entregables previstos

La planificación distingue entre la **demo M1 del TFM**, prevista con datos sintéticos y OCR simulado, y la **preparación para producción M2**, que es un criterio futuro e independiente previo al uso de datos reales. Son objetivos de planificación, no capacidades entregadas. El TFM prevé README completo, repositorio fuente, despliegue, diapositivas, vídeo explicativo y credenciales de prueba cuando corresponda; el [backlog del MVP](docs/planning/13-mvp-backlog.md) traduce esos entregables a planificación.

Esta documentación no afirma que exista un despliegue, preparación para producción, cálculo fiscal ni cumplimiento normativo. Las instrucciones de despliegue y los detalles de implementación solo deben añadirse cuando su alcance y evidencia estén establecidos.
