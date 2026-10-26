# Funcionalidad: documentacion-proyecto (Contelva)

## Objetivo
Consolidar la documentación de planificación existente en un conjunto claro de documentos del proyecto, alineado con la propuesta de documentación aprobada y sin incluir código de aplicación.

## Problema / Motivo
El repositorio contiene abundante evidencia de planificación, pero carece de un README de entrada y de una guía específica de despliegue. Los lectores necesitan una ruta intencionada desde la visión del producto hasta la evidencia técnica y los entregables del TFM.

## Alcance
- Crear un README en la raíz y una guía de despliegue/demo.
- Actualizar los documentos de planificación actuales solo cuando sea necesario para aclarar responsables, enlaces, alcance y decisiones vigentes.
- Conservar los documentos de debate, análisis comparativo e historia como evidencia; no reescribir la historia.
- Consolidar la documentación final y eliminar los documentos históricos seleccionados explícitamente por el usuario, preservando sus conclusiones en los documentos finales.

## Restricciones
- No añadir código de aplicación, dependencias, despliegues ni afirmaciones de cumplimiento legal.
- Conservar como fuente de decisiones vigente `docs/planning/16-decisiones-arquitectonicas.md`.
- El espacio de trabajo no es un repositorio Git independiente: `git rev-parse --show-toplevel` resuelve a `D:/`, cuyo estado ajeno no es seguro para crear ramas o commits. Por tanto, no están disponibles los commits por unidad de trabajo y debe dejarse constancia de ello con precisión.
- Réplica en Engram pendiente: el entorno de ejecución no proporcionó una identidad de sesión autorizada, por lo que no se permiten escrituras de memoria atribuidas.

## Estrategia de entrega
`exception-ok`: trabajo exclusivamente documental en un espacio de trabajo que no es un repositorio; no se autoriza ni es seguro crear ramas, commits, hacer push o abrir PR.

## Alcance autorizado
- README.md
- docs/planning/01-analisis-documentacion.md
- docs/planning/02-vision-producto.md
- docs/planning/06-arquitectura-propuesta.md
- docs/planning/08-modelo-dominio-datos.md
- docs/planning/11-ia-ocr-automatizacion.md
- docs/planning/12-seguridad-y-pruebas.md
- docs/planning/13-mvp-backlog.md
- docs/planning/14-roadmap-desarrollo-ia.md
- docs/planning/16-decisiones-arquitectonicas.md
- docs/planning/18-despliegue.md
- docs/planning/**/*.md
- odd/tasks/documentacion-proyecto.md

## Tareas
- [x] T1 — Añadir una entrada al proyecto y alinear la navegación del producto y el TFM. Ruta: delegada. Motivo: el mapeo documental y varios archivos no triviales requieren un escritor acotado.
- [x] T2 — Añadir la guía de despliegue y alinear las referencias técnicas, de seguridad, IA y pruebas, y las decisiones. Ruta: delegada. Motivo: varios archivos no triviales requieren un escritor acotado.
- [x] T3 — Traducir la documentación del proyecto al español sin cambiar el significado aprobado. Ruta: delegada. Motivo: una actualización documental de varios archivos, autorizada por el usuario, requiere un escritor acotado.
- [x] T4 — Consolidar la documentación final y eliminar los documentos históricos aprobados. Ruta: delegada. Motivo: la consolidación y eliminación segura de varios documentos requiere un escritor acotado.

## Criterios de aceptación
- El README ofrece la ruta de entrada documentada y no duplica el contenido detallado de planificación.
- La documentación distingue de forma coherente las decisiones aprobadas, la validación pendiente y el debate histórico.
- La guía de despliegue describe únicamente una demo con datos sintéticos y no afirma que el producto esté preparado para producción.
- Los enlaces relativos nuevos y actualizados resuelven a archivos locales.
- `git diff --check` no encuentra problemas dentro de las rutas documentales de Contelva.
- No quedan enlaces relativos internos hacia documentos eliminados.
- Los documentos finales conservan las conclusiones necesarias del análisis, benchmark, debate, estructura y diseño retirados.

## Progreso / Evidencia
- El explorador mapeó los documentos de planificación existentes y confirmó que no había un README raíz ni una guía de despliegue independiente.
- `16-decisiones-arquitectonicas.md` es la fuente de decisiones vigente; los documentos anteriores de análisis comparativo y debate conservan el contexto histórico.
- Evidencia de commits por unidad de trabajo: no disponible porque esta carpeta no es un repositorio independiente.
- T1 completada: se añadió la entrada en inglés para el proyecto y notas de navegación/estado a los documentos de planificación 01, 02, 13 y 14.
- Corrección de verificación de T1: el comando acotado `git diff --check` terminó con código 0 y sin salida, pero no revisa archivos sin seguimiento y, por tanto, no demuestra que el diff esté limpio en este espacio de trabajo. Se comprobaron los 20 enlaces Markdown relativos de `README.md` y todos resuelven a archivos locales.
- T2 completada: se añadió `18-despliegue.md` como guía limitada a planificación para una demo de solo lectura con datos sintéticos; se actualizaron las referencias de arquitectura, dominio/datos, IA/OCR, seguridad/pruebas y decisiones. Se corrigió el resumen de IA/OCR para aplazar el antivirus y KMS a M2 y reflejar que las subidas públicas en la demo están deshabilitadas.
- Verificación de T2: el escaneo de espacios finales de PowerShell no encontró ninguno en los 7 archivos Markdown autorizados; los 9 enlaces relativos de `18-despliegue.md` resuelven localmente. El `git diff --check` acotado terminó con código 0 y sin salida, pero no inspecciona archivos sin seguimiento y solo es una comprobación complementaria.
- T3 completada: se tradujeron al español profesional los textos documentales en inglés detectados, incluidos títulos, descripciones de enlaces y expresiones de estado/navegación, sin alterar el significado aprobado y preservando identificadores, URL, citas y bloques de código. Se detectó y tradujo contenido en inglés en `README.md`, `docs/planning/01-analisis-documentacion.md`, `docs/planning/07-estructura-repositorio.md`, `docs/planning/09-propuesta-gui-ux.md`, `docs/planning/10-design-system.md`, `docs/planning/14-roadmap-desarrollo-ia.md`, `docs/planning/17-referencias-verificadas.md`, `docs/planning/debate/r1-frontend-angular.md`, `docs/planning/debate/r1-ux-gui.md`, `docs/planning/debate/r1-qa-fiabilidad.md`, `docs/planning/debate/r3-frontend-angular.md` y `docs/planning/debate/r3-ux-gui.md`. Los bloques de código con propuestas de instrucciones para agentes en `07-estructura-repositorio.md` permanecen en inglés, tal como se solicitó.
- Verificación de T3: el escaneo de espacios finales encontró 0 líneas en los 12 archivos Markdown modificados en esa fase; los 14 enlaces relativos de los documentos modificados resuelven localmente, incluidos los 12 enlaces de `README.md`.
- Corrección de T3: se tradujeron también a español profesional `odd/tasks/documentacion-proyecto.md` y `odd/tasks/planificacion-inicial.md`, preservando identificadores de tareas, rutas, nombres de archivo, comandos y significado.
- Verificación de la corrección de T3: el escaneo de espacios finales encontró 0 líneas en ambos archivos; no quedan títulos ni texto descriptivo en inglés. Se excluyeron nombres de archivo, rutas, comandos e identificadores.
- T4 completada: se consolidó en `02-vision-producto.md` la hipótesis del benchmark (explicación de estimaciones, revisión OCR focalizada y exportación para gestorías), sus bandas de precio observadas como referencias no validadas y los huecos de investigación; en `09-propuesta-gui-ux.md` se incorporó el resumen del sistema de diseño (Material M3/CDK tras fachada UI, tokens, modo oscuro fuera de M1 y objetivo WCAG 2.2 AA); en `16-decisiones-arquitectonicas.md` se dejó explícita la trazabilidad consolidada D/R/E y la precedencia de ADR/resoluciones. README conserva el marco TFM y sus entregables; `06-arquitectura-propuesta.md` contiene la estructura propuesta de solución. La mayor parte del contenido de debate y sus conclusiones ya estaba recogida en los ADR, E-01..E-08 y R-01..R-16; el registro de rondas, propuestas superadas y duplicados era histórico. Se eliminaron los seis documentos seleccionados y `docs/planning/debate/`.
- Verificación de T4: los destinos eliminados no existen; búsqueda en README y `docs/planning/*.md` encontró 0 referencias/enlaces a los archivos o carpeta retirados; escaneo de espacios finales en los 13 archivos Markdown modificados encontró 0 líneas.
- No se creó commit según la restricción explícita del usuario y la nota de repositorio no independiente de este documento.
- Corrección de la verificación de T4 (2026-10-26): la búsqueda solo cubrió los nombres de los archivos retirados. Quedaban 71 citas a archivos de `docs/planning/debate/` (`rN-*.md`, `v1-verificacion-*.md`) en 10 de los 12 documentos vigentes, y `README.md` describía contenido inexistente. La referencia a `01-analisis-documentacion.md` del alcance autorizado de este documento se mantiene como registro histórico.
- T5 completada (2026-10-26, con autorización del usuario): se inicializó un repositorio Git propio en Contelva (commit `fa526a3`, estado tras T4); los 43 archivos eliminados en T4 se reconstruyeron desde las transcripciones de las sesiones en `docs/planning/_archivo/` (commit `68244f8`, detalle en `docs/planning/_archivo/RECUPERACION.md`); se añadió en `16-decisiones-arquitectonicas.md` y en `README.md` una nota que remite las citas `debate/...` a `_archivo/debate/`, y se corrigieron las filas de `README.md` que prometían contenido inexistente.
- Verificación de T5: los 71 nombres citados en los documentos vigentes existen en `docs/planning/_archivo/debate/`.

## Siguiente paso
T1–T5 están completas. El espacio de trabajo es ahora un repositorio Git independiente; las operaciones destructivas futuras deben partir de un commit y archivar en `docs/planning/_archivo/` en lugar de eliminar.
