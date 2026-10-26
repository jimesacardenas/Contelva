# 15 · Registro de debate

> Proyecto: **Contelva**. Fase: planificación (sin código). Fecha: 2026-10-23.
> Autor: coordinador del comité (Claude Code). Estado: **pendiente de aprobación humana**.
> Fuentes: todos los archivos de `docs/planning/debate/`.

> **Nota de vigencia (2026-10-23):** tras las enmiendas E-01..E-08 (final de `16-decisiones-arquitectonicas.md`), `Treasury` se integra en `Invoicing` (6 módulos), el antivirus y el ADR de KMS pasan a M2, la demo usa solo la cuenta de solo lectura (sin tenant efímero) y el motor fiscal va primero. Donde este documento diga otra cosa, prevalece `16`.


## 1. Participación real

El prompt maestro pedía registrar qué agentes participaron **realmente**. Todos los participantes fueron procesos de subagente independientes lanzados por el coordinador, cada uno con su propio contexto, acceso a la web (WebSearch/WebFetch) y lectura de la base de conocimiento del máster.

| Agente | Rol | Rondas | Archivos de debate | Entregables redactados |
|---|---|---|---|---|
| Coordinador | Arquitecto principal, moderador, Ronda 4 y resolución de Ronda 5 | 4, 5 | `00-brief-*.md`, `r4-seleccion-coordinador.md`, `r5-resolucion-coordinador.md` | 01, 15 |
| Agente 1 | Arquitectura .NET y DDD | 1–3 | `r1/r2/r3-arquitectura-dotnet.md` | 05, 06, 08, 16 |
| Agente 2 | Angular y arquitectura frontend | 1–3 | `r1/r2/r3-frontend-angular.md` | 07, 14 |
| Agente 3 | Diseño GUI/UX | 1–3 | `r1/r2/r3-ux-gui.md` | 09, 10 |
| Agente 4 | Fiscalidad española | 1–3 | `r1/r2/r3-fiscal.md` | 17, revisión de 04 |
| Agente 5 | Legislación y seguridad | 1–3 | `r1/r2/r3-legal-seguridad.md` | 04 |
| Agente 6 | IA y automatizaciones | 1–3 | `r1/r2/r3-ia-ocr.md` | 11 |
| Agente 7 | QA y fiabilidad | 1–3 | `r1/r2/r3-qa-fiabilidad.md` | 12 |
| Agente 8 | Producto y benchmarking | 1–3 | `r1/r2/r3-producto-benchmark.md` | 02, 03, 13 |
| Auditor A | Auditoría adversarial fiscal-legal (sin contexto previo del debate) | 5 | `r5-auditoria-fiscal-legal.md` | — |
| Auditor B | Auditoría adversarial técnica (sin contexto previo del debate) | 5 | `r5-auditoria-tecnica.md` | — |

**Limitación de independencia (declarada):** todos los agentes son instancias del mismo modelo (Claude Opus 5.5) con instrucciones de rol distintas. Su independencia es de contexto y de rol, no de modelo: pueden compartir sesgos. Para mitigarlo, los auditores de la Ronda 5 se lanzaron sin contexto del debate y con el mandato explícito de romper la propuesta, y todas las afirmaciones normativas exigen URL oficial. **Ninguno de ellos sustituye a un asesor fiscal colegiado ni a un jurista**, cuya revisión es requisito de la puerta M2.

Volumen: ≈124.000 palabras de debate en 28 archivos (R1 ≈38.000, R2 ≈31.500, R3 ≈35.800, R4 ≈1.800, R5 ≈16.800).

## 2. Ronda 1 — Investigación independiente

Brief: `debate/00-brief-comite.md`. Cada experto investigó por separado con fuentes oficiales y lecciones del máster.

Hallazgos que condicionaron todo el debate:
- **TFM genérico** (coordinador): sin stack ni dominio; el alcance procede del prompt maestro.
- **Plazos VERI*FACTU vigentes** (Legal, VERIFICADO en BOE): 01/01/2027 contribuyentes del IS y 01/07/2027 resto, incluidos autónomos (RDL 15/2025). La obligación del **productor** de software ya está en vigor desde el 29/07/2025; sanción art. 201 bis LGT de hasta 150.000 € por ejercicio. Anuncio de aplazamiento a octubre de 2028 (05/10/2026) **no publicado** en BOE.
- **Factura electrónica B2B** (Legal, VERIFICADO): RD 238/2026 y Orden HAC/1028/2026; autónomos desde 06/10/2028.
- **Versiones** (Arquitectura, Frontend, QA): .NET 10 LTS (soporte hasta 11/2028), EF Core 10, PostgreSQL 18, Angular 22.
- **Licencias** (Arquitectura, QA): MediatR (RPL/comercial desde 07/2025), FluentAssertions v8 (comercial), Hangfire (LGPL/comercial), Duende BFF (comercial) y NBomber (pago en empresa) quedan descartados.
- **Modelo 037 suprimido** desde 03/02/2025; la franquicia de IVA de la Directiva 2020/285 sigue sin transponer (Fiscal).
- **Formato es-ES:** `Intl.NumberFormat` no agrupa miles en cifras de 4 dígitos; hace falta `useGrouping` (UX, comprobado ejecutándolo).

Propuestas iniciales enfrentadas: Producto y Legal querían un MVP **sin emisión** de facturas; Arquitectura, QA y UX diseñaron la **emisión** (numeración, cadena hash, botón "Emitir").

## 3. Ronda 2 — Crítica cruzada

Brief: `debate/00-brief-ronda2.md`, con 10 conflictos planteados por el coordinador (C1–C10). Unas 200 objeciones dirigidas en total.

Objeciones de mayor impacto:
- **Doble cuenta del IVA** en la reserva de Fiscal: con criterio de devengo, el IVA de facturas no cobradas ya está en el resultado del trimestre. La detectaron tres expertos por separado (Producto, UX y QA).
- **Tres fórmulas distintas** de "Disponible para ti" (Producto, UX, Fiscal) → hay que unificarlas.
- **Cadena hash por serie es un error**: según la FAQ de trazabilidad de la AEAT, hay una cadena por obligado y sistema (Legal → QA).
- **Compresión del ticket en el cliente** destruye el original legal y rompe el hash de duplicados (Arquitectura, Fiscal, Legal, Producto, QA → Frontend).
- **Casos TC-07 y TC-11 mal construidos** (QA → Fiscal).
- **Reglas fiscales editables sin desplegar** son incompatibles con los casos golden y la inalterabilidad (Arquitectura → Fiscal).
- **Si el MVP no emite**, sobran numeración, outbox y proyecciones (Producto → Arquitectura).
- **Dataset de tickets reales** sin base jurídica (Legal → IA).

Cambios de postura relevantes: los 8 expertos aceptaron la opción (c), sin emisión en el MVP; Arquitectura retiró `BillingRecord` y la numeración; Frontend retiró la compresión y la cola offline; IA retiró Hangfire y el LLM en producción.

## 4. Ronda 3 — Defensa y revisión

Brief: `debate/00-brief-ronda3.md`, con 14 puntos de consenso emergente (E1–E14). Cada experto respondió a cada objeción con veredicto y evidencia. Balance aproximado: unas 165 aceptadas, 25 aceptadas en parte y ninguna rechazada en bloque; hubo rechazos puntuales con argumentos, por ejemplo Fiscal frente a incluir exentas en M1, o Arquitectura frente a derivar la cuenta por cobrar de eventos.

Resultados consolidados:
- Fórmula única de reservas y "Disponible" con casos TC-25..TC-34 (Fiscal).
- Proformas fuera de M1 (Legal cambia de postura).
- Revisiones de facturas registradas sin sobrescribir (concilia a Arquitectura, Fiscal, Legal, QA y UX).
- Cálculo bajo demanda, sin consistencia eventual en el dashboard.
- Hitos M1 (demo TFM) y M2 (puerta de producción); estimación ≈710 h + ≈167 h.

Conflictos que pasaron a la Ronda 4: proformas, RLS en M1 o M2, actividad exenta, cifra sin saldo, retención, estimación.

## 5. Ronda 4 — Selección

Documento: `debate/r4-seleccion-coordinador.md`. Dieciséis decisiones (D-01..D-16) evaluadas con los criterios del prompt maestro priorizados: cumplimiento legal, corrección financiera, seguridad, simplicidad, complejidad, mantenibilidad, coste y rendimiento. Cada decisión cita el criterio que la decide; ninguna se tomó solo por mayoría.

**Hipótesis inicial** (monolito modular + DDD pragmático + Vertical Slices + Clean Architecture donde aporte): **aprobada con modificaciones**. Dos proyectos por módulo en lugar de cuatro, sin MediatR, sin outbox ni proyecciones en el MVP, DDD táctico solo donde hay invariantes.

## 6. Ronda 5 — Auditoría adversarial

Dos auditores sin contexto previo: 60 hallazgos (3 críticos, 23 altos).

| Hallazgo crítico | Origen | Resolución (`r5-resolucion-coordinador.md`) |
|---|---|---|
| El motor recalcula trimestres ya declarados; la casilla 05 del 130 debe usar lo consignado | Auditor fiscal-legal | `TaxFiling` inmutable con importes declarados por modelo y periodo; aviso de diferencias (ADR-003 bis, ADR-005 bis) |
| La marca "presentado" es opcional y reversible, y no protege | Auditor fiscal-legal | Cierre automático de periodos al vencer el plazo, por modelo; sin desbloqueo en el MVP |
| Un trimestre presentado puede cambiar al mover fechas o por carreras entre transacciones | Auditor técnico | Validación del periodo origen y destino + `pg_advisory_xact_lock(tenant, period)` |

Otros hallazgos altos que cambiaron decisiones:
- **Alcance legal de la opción (c):** el art. 201 bis LGT alcanza también el software contable o de gestión, así que la opción (c) no elimina el riesgo (ADR-001 bis).
- **Baja del autónomo:** al darse de baja, Contelva debe devolver y suprimir los datos (art. 28.3.g RGPD; ADR-011 bis, pendiente de jurista).
- **Datos y concurrencia:** unidad de trabajo por petición para que el cambio sea atómico con `jobs`, auditoría e idempotencia; ETag por número de revisión; rol de purga; FKs con `tenant_id`.
- **Demo y subidas:** demo con tenant efímero por visitante; subidas endurecidas con antivirus en M1; cifrado con KMS.

La TC-30 de Fiscal estaba mal y se corrigió: la cuota RETA de octubre también cuenta. El auditor recalculó a mano 22 casos de prueba; 21 eran correctos.

## 7. Qué queda abierto

- **Decisiones [HUMANA]:** ver la lista consolidada en `16-decisiones-arquitectonicas.md` y en el resumen final de la planificación.
- **Validación profesional obligatoria antes de M2:**
  - asesor fiscal colegiado: firma de la batería de casos, criterio de devengo, retención en el 130, gastos de difícil justificación 2026;
  - jurista: opción (c), baja y conservación;
  - EIPD.
- **Afirmaciones PLAUSIBLES o PENDIENTES:** listadas en `17-referencias-verificadas.md`.
