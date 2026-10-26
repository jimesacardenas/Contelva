# Brief de redacción de entregables

Carpeta de salida: `D:\DessarolloIA\_Repo\Contelva\docs\planning\` (los entregables van en esta carpeta, NO en `debate/`).
Ya existe: `01-analisis-documentacion.md` (léelo para el tono y las convenciones).

## Fuentes de verdad (en orden de prevalencia)
1. `debate/r5-resolucion-coordinador.md` — corrige y prevalece sobre todo lo anterior.
2. `debate/r4-seleccion-coordinador.md` — decisiones D-01..D-16.
3. `debate/r3-<clave>.md` — propuestas consolidadas de cada experto.
4. `debate/r5-auditoria-*.md`, `r2-*`, `r1-*` — evidencias y detalle.
Si tu r3 contradice r4/r5, manda r4/r5. Si detectas un error en r4/r5, NO lo corrijas en silencio: escríbelo en una sección final "Observaciones para el coordinador".

## Convenciones obligatorias
- Español neutro profesional. Identificadores de código, nombres de módulos, tipos y endpoints en inglés.
- Cabecera de cada documento:
  ```
  # NN · Título
  > Proyecto: **Contelva**. Fase: planificación (sin código). Fecha: 2026-10-23.
  > Autor: <agente> (comité). Estado: **pendiente de aprobación humana**.
  > Fuentes: <lista de r*.md usados>
  ```
- Marcar origen: **[TFM]**, **[PM]** (prompt maestro), **[REC]** (recomendación del comité), **[HUMANA]** (requiere aprobación).
- Marcar evidencia: VERIFICADO (con URL o ruta de lección), SUPUESTO, PENDIENTE. Nunca afirmar cumplimiento legal.
- Decisiones: referenciarlas como `ADR-0NN` donde NN es el número de D-NN (D-01 → ADR-001; las "bis" de r5 son la versión vigente del mismo ADR, p. ej. D-03 bis → ADR-003). `16-decisiones-arquitectonicas.md` contendrá todos los ADR.
- Cada decisión relevante: justificación + alternativas descartadas y por qué.
- Referencias cruzadas a otros entregables por nombre de archivo (`06-arquitectura-propuesta.md`).
- Sin relleno. Tablas cuando ayuden. Diagramas en Mermaid o ASCII cuando aporten.
- No crees código de producción, soluciones .NET, proyectos Angular ni migraciones. Fragmentos ilustrativos cortos (firmas, SQL de restricciones, JSON de contrato) están permitidos.

## Mapa de entregables y autores
| Archivo | Autor |
|---|---|
| 01-analisis-documentacion.md | coordinador (hecho) |
| 02-vision-producto.md | producto-benchmark |
| 03-benchmark-competidores.md | producto-benchmark |
| 04-investigacion-normativa.md | legal-seguridad (incluye la parte fiscal a partir de r3-fiscal; luego lo revisa fiscal) |
| 05-debate-arquitectura.md | arquitectura-dotnet |
| 06-arquitectura-propuesta.md | arquitectura-dotnet (incluye sección frontend resumida a partir de r3-frontend-angular) |
| 07-estructura-repositorio.md | frontend-angular (monorepo, convenciones, CODEOWNERS, propuestas de AGENTS.md raíz y por área) |
| 08-modelo-dominio-datos.md | arquitectura-dotnet |
| 09-propuesta-gui-ux.md | ux-gui |
| 10-design-system.md | ux-gui |
| 11-ia-ocr-automatizacion.md | ia-ocr |
| 12-seguridad-y-pruebas.md | qa-fiabilidad (incluye controles de seguridad de r3-legal-seguridad, matriz de riesgos con hallazgos R5, DoD, batería de casos fiscales corregida) |
| 13-mvp-backlog.md | producto-benchmark (épicas, historias pequeñas verificables con criterios de aceptación, alcance MVP/posterior/fuera, estimación recalculada con deltas de r5) |
| 14-roadmap-desarrollo-ia.md | frontend-angular (metodología de desarrollo con agentes basada en las lecciones del máster: 019, 060, 102, 052, 063, 082; flujo Especificación→…→Aprobación; reglas para agentes programadores; roadmap por hitos M1/M2/fase 2) |
| 15-registro-de-debate.md | coordinador |
| 16-decisiones-arquitectonicas.md | arquitectura-dotnet (todos los ADR-001..016 en formato: contexto, decisión, alternativas, consecuencias, estado, decisión humana requerida) |
| 17-referencias-verificadas.md | fiscal (recopila TODAS las URLs/lecciones citadas en r1–r5 y entregables, agrupadas, con estado VERIFICADO/PENDIENTE y fecha de consulta) |

Respuesta final al coordinador: ≤200 palabras: archivos escritos, palabras aproximadas, y observaciones.
