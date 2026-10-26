# Funcionalidad: planificacion-inicial (Contelva)

## Objetivo
Elaborar la documentación de la fase de planificación (`docs/planning/01..17`) para una aplicación web que ayude a las personas autónomas en España a gestionar facturas y gastos, estimaciones de IVA/IRPF y tesorería. En esta fase no se crea código de producción.

## Problema / Motivo
El prompt maestro solicita investigación, un debate multiagente, arquitectura, UX, análisis legal y un plan de desarrollo basado en IA antes de cualquier implementación, sujeta a aprobación humana.

## Alcance
- Analizar `D:\DessarolloIA\md_docs` (desde md_docs.zip), especialmente `113-proyecto-final`.
- Convocar un comité de especialistas (subagentes reales) durante un máximo de 5 rondas y registrar la participación.
- Redactar 17 entregables Markdown en español (solicitado explícitamente) e identificadores de código en inglés.

## Restricciones
- No crear la solución .NET, el proyecto Angular, migraciones ni código de producción.
- Tecnologías de referencia: Angular + TS, ASP.NET Core, PostgreSQL, monolito modular, REST, EF Core (por evaluar), almacenamiento de objetos y OCR/IA desacoplados.
- No afirmar cumplimiento legal sin validación suficiente; citar fuentes oficiales.
- Aún no hay repositorio Git (no se ha inicializado; las decisiones de entrega corresponden al usuario).

## Alcance autorizado (superficies de edición)
docs/planning/**, odd/tasks/planificacion-inicial.md

## Tareas
- [x] T1 Analizar los documentos de referencia (TFM y metodología del curso) — ruta: en línea.
- [x] T2 Realizar la primera ronda de investigación independiente con 8 especialistas — ruta: delegada (8 agentes en paralelo).
- [x] T3 Realizar las rondas 2–3 de crítica cruzada y defensa — ruta: delegada (los mismos agentes).
- [x] T4 Llevar a cabo las rondas 4–5 de selección y auditoría adversarial — ruta: delegada.
- [x] T5 Redactar los entregables 01–17 — ruta: escritores delegados.
- [x] T6 Verificar estructuralmente los entregables — ruta: en línea.

## Progreso / Evidencia
- La persona usuaria estableció la carpeta del proyecto: `D:/DessarolloIA/_Repo/Contelva` (nombre del producto: Contelva).
- T1: el documento del TFM (`113-proyecto-final/01-proyecto-final.md`) es genérico: permite elegir tema libre, no prescribe tecnologías ni arquitectura; exige README, repositorio público en GitHub, despliegue, diapositivas y vídeo; la fecha límite era el 20/07/2026 (ya había pasado el 23/10/2026; aun así se revisan entregas tardías).
- T2–T4: 8 subagentes especialistas realizaron las rondas R1–R3 (`debate/r1..r3-*.md`); el coordinador realizó R4 (`r4-seleccion-coordinador.md`); 2 auditores adversariales independientes identificaron 60 hallazgos en R5, 3 de ellos críticos, que se resolvieron en `r5-resolucion-coordinador.md`.
- T5: se redactaron los entregables 01–17 (~83.000 palabras); las observaciones de los escritores se resolvieron como R-01..R-16 al final del documento 16.
- T6: una revisión independiente de coherencia entre documentos (`debate/v1-verificacion-coherencia.md`, 30 hallazgos) dio lugar a la aplicación de los 30 hallazgos por un escritor; comprobación puntual del coordinador (`rg` no encontró nombres obsoletos: 0 coincidencias; FIS-TC-49 está presente).
- Pendiente: no se ha inicializado un repositorio Git; no hay aprobación humana; falta validación profesional (asesor fiscal/abogado).

## Siguiente paso
Aprobación humana de las decisiones marcadas [HUMANA] (ADR-001, 003, 004, 006, 009, 011, 012, 014, 016) antes de cualquier implementación.
