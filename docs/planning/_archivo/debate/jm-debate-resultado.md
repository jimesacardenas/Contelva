# Debate /jm-debate sobre los ADR — Resultado (2026-10-23)

Participantes: Defensor, Detractor, Alternativo, Pragmático y Usuario final. Apertura más 2 réplicas.
Archivos: `jm-debate-brief.md`, `jm-debate-r0-apertura.md`, `jm-debate-r1-replicas.md`.

## Veredicto del moderador
Aprobar con enmiendas, no tal cual. Se rechaza la fusión total en Ledger.

Enmiendas propuestas (pendientes de aprobación humana):
- E-01. ADR-005 pasa a [HUMANA]. Los golden firmados por un asesor colegiado (en papel) son la condición de entrada de E7. El asesor se contrata en la semana 1.
- E-02. ADR-016: el orden de M1 pasa a ser fiscal primero.
  - Hito A (~280 h): E0 reducido + E1/E2 + alta manual + E7 + E13 + recorrido E2E (gasto manual → 303/130 → "Impuestos a apartar").
  - Punto de control para decidir si se sigue o se recorta, con la velocidad medida.
  - Después, E5a/E3/E4 y la interfaz.
- E-03. Diferir a M2: antivirus, ADR de KMS, tenant efímero (la demo queda solo con la cuenta de solo lectura), rol de purga y cadena hash segmentada. Se mantienen en M1 el solo-inserción, el ETag por revisión, la idempotencia y la unidad de trabajo.
  - Spike de RLS: el Pragmático propone diferirlo; el moderador lo mantiene en el sprint 1, porque son 8 h y desactivan el riesgo de M2.
- E-04. ADR-003: `TaxFiling` con el origen "presentado por mi gestoría" (resultado + fecha; que baste para la casilla 05 del 130 está PENDIENTE del asesor).
- E-05. ADR-004 / R-10: admitir la ISP de fuera de la UE con gasto 100 % afecto como caso golden. Lo no soportado se muestra como "estimación incompleta: N gastos no incluidos".
- E-06. ADR-007: fusión parcial de Invoicing + Treasury en un solo módulo (comparten la invariante Σ cobros ≤ total bajo el bloqueo `doc`). Contacts, Expenses y Taxation siguen separados. Quedan 6 módulos. La unidad de trabajo se mantiene, porque Taxation y `platform` siguen necesitándola.
- E-07. Validación con usuarios (T-UX-1) en paralelo al Hito A. Sus resultados son condición para cerrar E1/E8 y para iniciar E5a y la interfaz de Inicio (ADR-006 y ADR-015).
- E-08. Decisión humana previa: objetivo del proyecto (TFM, producto o ambos), presupuesto del asesor y política de revisión sin revisor humano (R-14).

Estimación resultante (SUPUESTO): ~613 h para M1-mínimo ajustado, unas 25 semanas a 25 h/sem.

## Decisiones humanas tomadas (2026-10-23)
- **Objetivo del proyecto: ambos, por fases.** M1 = demo del TFM con datos sintéticos; M2 = puerta de producción. Se mantienen los hitos y las enmiendas E-01..E-07.
- **Presupuesto de asesoramiento: 1.500–3.000 €.** Cubre al asesor fiscal colegiado para firmar los casos de prueba del 303, el 130 y las reservas antes de E7 (E-01), y la consulta escrita sobre si registrar facturas convierte a Contelva en SIF (ADR-001). El jurista y la EIPD quedan para antes de M2 con presupuesto aparte, aún por definir.
- Siguen pendientes: horas semanales reales (ADR-016) y la política de revisión sin revisor humano (R-14).
