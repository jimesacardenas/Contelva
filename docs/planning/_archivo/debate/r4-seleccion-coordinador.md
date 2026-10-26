# Ronda 4 — Selección arquitectónica y funcional (coordinador)

Fecha: 2026-10-23. Autor: coordinador (Claude Code, Opus). Entradas: `r3-*.md` de los 8 expertos.
Criterios de decisión del prompt maestro, en este orden de prioridad cuando chocan: **(1) cumplimiento legal, (2) corrección financiera, (3) seguridad, (4) simplicidad de uso, (5) complejidad de implementación, (6) mantenibilidad, (7) coste, (8) rendimiento**.
Escala: ++ claramente mejor, + mejor, = neutro, − peor, −− claramente peor. Ninguna decisión se toma solo por mayoría: cada una cita el criterio que la decide.

Estado: estas decisiones son **PROPUESTAS** del comité. Las marcadas **[HUMANA]** requieren aprobación explícita antes de implementar.

---

## D-01 · Alcance de facturación del MVP **[HUMANA · crítica legal]**

| Alternativa | Legal | Financiera | Seguridad | Simplicidad | Complejidad | Coste |
|---|---|---|---|---|---|---|
| (a) Emitir con VERI*FACTU desde M1 | − (Contelva = SIF; declaración responsable; sanción art. 201 bis LGT hasta 150.000 €/ejercicio) | = | − | = | −− (registro encadenado, QR, servicio web AEAT, certificado) | −− |
| (b) Emitir NO VERI*FACTU | −− (firma, registro de eventos, más requisitos) | = | − | = | −− | −− |
| **(c) Solo registro de facturas emitidas en otro sistema** | **+** (FAQ AEAT: software que no expide facturas queda fuera del RRSIF; pendiente consulta escrita) | = | + | + (subir PDF/QR) | ++ | ++ |
| (d) Emisión vía proveedor certificado externo | + | = | = | = | − | − (coste por factura, dependencia) |

**Decisión:** opción (c). Sin numeración legal, sin `IssueInvoice`, sin cadena hash ni envío AEAT en el MVP. Emisión VERI*FACTU = fase 2 (diseñada, no construida), con (d) como contingencia.
**Decide:** criterio legal + complejidad. Unanimidad de los 8 expertos tras R2, pero la decisión se sostiene por la evidencia (FAQ AEAT + art. 201 bis LGT), no por el consenso.
**Condiciones:** (1) consulta escrita a la AEAT o asesor colegiado que confirme que el registro no convierte a Contelva en SIF — bloquea M2, no M1; (2) la UI nunca muestra "Emitir"; (3) planificar la emisión para el 1S‑2028 por la factura electrónica B2B obligatoria (RD 238/2026 / Orden HAC/1028/2026: 06/10/2028 recepción/emisión autónomos).

## D-02 · Proformas / presupuestos en el MVP
**Decisión:** FUERA de M1. Reevaluar tras M2 con evidencia de entrevistas.
**Decide:** legal (riesgo de confusión con factura, señalado por Legal R3) + simplicidad (UX, Producto, Frontend). Coste evitado ≈15–25 h.

## D-03 · Corrección de facturas registradas **[HUMANA]**
**Decisión:** nunca se sobrescribe una fila. Mientras el usuario no marque el trimestre como "Ya lo he presentado", un error de transcripción se corrige creando una **nueva revisión** con motivo obligatorio (la anterior queda conservada y auditada). Tras marcarlo presentado, solo **rectificativa registrada** o anulación registrada.
**Decide:** legal (art. 29.2.j LGT: trazabilidad/inalterabilidad — se anota, no se sobrescribe) + corrección financiera (los trimestres presentados no cambian en silencio). Concilia Fiscal (rectificativa), Arquitectura (revisiones), QA (sin UPDATE) y UX (corrección sencilla).

## D-04 · Perfil fiscal soportado en el MVP **[HUMANA]**
**Dentro:** persona física, territorio común, IVA régimen general (devengo), IRPF estimación directa normal y simplificada, tipos 21/10/4/0 % en gastos, retenciones 15 % / 7 % en facturas emitidas, inversión del sujeto pasivo **recibida** de proveedores UE (efecto neutro en 303 + aviso de obligaciones ROI/349), proveedores en criterio de caja (deducción al pago).
**Fuera, bloqueado en el alta con mensaje "aún no" / "no":** actividad exenta (art. 20 LIVA) y prorrata, módulos, recargo de equivalencia, REAGP, criterio de caja como emisor, emisión intracomunitaria/OSS, bienes de inversión/amortizaciones, moneda extranjera, Canarias/Ceuta/Melilla, forales, empleados, sociedades.
**Decide:** corrección financiera (cada perfil exige batería de casos firmada) + legal (no calcular mal en silencio). Exentas: Producto las propuso en R2 y las retiró en R3; Fiscal, UX y Arquitectura las rechazan por el juicio de encaje y riesgo de prorrata. Primera ampliación tras M2.

## D-05 · Motor fiscal y cifra principal
**Decisión:** un único motor en el módulo `Taxation` (reglas y catálogo de tipos como **datos versionados en el repositorio**, cambios solo por PR con caso golden; sin edición en caliente). Una única función de reservas: `reservas = IVA (Σ resultados positivos 303 de trimestres no presentados) + 130 (por casillas) + colchón Renta opcional (20/25/30 %) + retenciones practicadas pendientes`. `Treasury` compone: `Disponible = cashBase − reservas − compromisos (RETA no registrada como pago)`. Casos TC-25..TC-34 + 6 invariantes (`r3-fiscal.md`).
**Decide:** corrección financiera (elimina la doble cuenta de IVA detectada por Producto, UX y QA; una sola fuente) + mantenibilidad (no duplicar lógica fiscal).

## D-06 · Cifra principal sin integración bancaria **[HUMANA]**
**Decisión:** "Disponible para ti" **solo** se muestra cuando el usuario declara un saldo (opcional, con fecha). Sin saldo, la cifra principal es **"Impuestos a apartar"** (IVA + IRPF estimados) y en segundo plano **"Cobrado neto del trimestre"**. Nunca se etiqueta como "disponible" algo que no descuenta lo gastado.
**Decide:** corrección financiera + simplicidad (UX/Fiscal/Producto: llamar disponible a "cobrado − reservas" engaña). QA/Frontend preferían "cobrado − reservas" por testabilidad; se mantiene como cifra secundaria, igual de testeable. Validar comprensión con 5 usuarios.

## D-07 · Estructura del backend
**Decisión:** monolito modular .NET 10 LTS. 7 módulos: `Accounts`, `Contacts`, `Invoicing`, `Expenses`, `Treasury`, `Taxation`, `Notifications`. Dos proyectos por módulo (`Contelva.<Module>` con carpetas `Domain/Features/Infrastructure`, y `Contelva.<Module>.Contracts`). Vertical slices con Minimal APIs y **handlers propios** (sin MediatR — licencia RPL/comercial desde 07/2025; Mediator MIT no se necesita). Validación integrada de .NET 10. EF Core 10 + Npgsql, un `DbContext` y schema por módulo, sin repositorio genérico, sin FKs entre schemas (reconciliación nocturna). CQRS solo como lecturas `AsNoTracking`; cálculo de estimaciones **bajo demanda** (sin proyecciones ni consistencia eventual en el MVP).
**Hipótesis inicial:** **APROBADA CON MODIFICACIONES** — monolito modular + DDD pragmático (agregados solo donde hay invariantes: factura registrada, gasto, cobro, cuenta por cobrar, perfil fiscal) + vertical slices; Clean Architecture como regla de dependencias dentro del módulo, no como 4 proyectos por módulo.
**Decide:** complejidad + mantenibilidad (Arquitectura R3; Producto R2 O-9/O-10 recortó outbox/proyecciones al quitar la emisión).

## D-08 · Trabajos en segundo plano
**Decisión:** una sola tabla `jobs` en PostgreSQL (`FOR UPDATE SKIP LOCKED`) insertada en la misma transacción que el cambio, para OCR, alertas, purgas y reconciliación. Sin outbox de eventos, sin broker, sin Hangfire (LGPL/comercial), spike de Wolverine cancelado.
**Decide:** complejidad + coste.

## D-09 · Aislamiento multi-tenant (RLS) **[HUMANA]**
**Decisión:** `tenant_id` + filtros de EF Core en M1, con tests de acceso cruzado en cada endpoint. Spike de RLS de PostgreSQL ≤ 8 h en el sprint 1 con 4 criterios ejecutables (QA R2). Si pasa → RLS en M1; si no → ADR y RLS obligatoria en M2. **Nunca datos reales sin RLS.** M1 solo con datos sintéticos.
**Decide:** seguridad (Legal) equilibrada con complejidad (Arquitectura, QA, Producto). La condición "nunca datos reales sin RLS" hace aceptable el diferimiento.

## D-10 · Integridad e inmutabilidad
**Decisión:** el rol de la aplicación no tiene `UPDATE`/`DELETE` sobre tablas fiscales (facturas registradas y sus revisiones, gastos confirmados, cobros, auditoría); trigger sin excepciones; tests que esperan SQLSTATE `42501`. Estado mutable (cobros, conciliación) en tablas separadas. Concurrencia optimista `xmin` → `ETag`/`If-Match` → **412**. `Idempotency-Key` en POST con efecto económico. Cuenta por cobrar en `Treasury`, bloqueada en cada cobro. Auditoría append-only con referencias seudónimas, cadena hash segmentada por tenant y ejercicio, IP 12 meses.
**Decide:** legal + corrección financiera.

## D-11 · Conservación de datos **[HUMANA]**
**Decisión:** suelo fijo: datos del ejercicio N hasta el 31/12 de N+7; ampliaciones por documento (regularizaciones, compensaciones pendientes) hasta 10 años; bloqueo manual de purga ("legal hold"). Supresión RGPD durante el plazo = bloqueo, no borrado. Al darse de baja: exportación + bloqueo.
**Decide:** legal (LGT 4 años desde fin de plazo + Código de Comercio 6 años desde último asiento; Legal y Fiscal convergen en R3).

## D-12 · Documentos y OCR **[HUMANA: proveedor]**
**Decisión:** se sube el **original** sin compresión en cliente (límite 15 MB), por la API (multipart, antivirus, SHA-256 en servidor, idempotente ante duplicado). Original cifrado y de acceso restringido; derivado sin EXIF para OCR. Puerto `IDocumentDataExtractor`. **Un solo extractor** en producción; LLM solo en benchmark offline. M1/demo: extractor simulado por defecto. Proveedor de producción decidido en la puerta M2 por benchmark: candidato Azure AI Document Intelligence (región UE + DPA + sin entrenamiento) frente a una alternativa europea obligatoria en el benchmark. Lector QR VERI*FACTU local como acelerador. Tolerancia aritmética por tipo `max(0,01 €; 0,005 € × nº líneas)`, solo aviso; validador en `Taxation`. Ticket sin NIF del titular → IVA deducible 0 % con aviso. Aviso "Guarda el ticket en papel" (sin digitalización certificada).
**Decide:** legal (RGPD/EIPD, Orden EHA/962/2007) + corrección financiera + coste.

## D-13 · Frontend
**Decisión:** Angular 22 (standalone, zoneless, signals, OnPush), Angular CLI sin Nx, Sheriff para fronteras por feature, Angular Material M3 + CDK con tokens de UX como única fuente y capa `ui/` propia, Orval para cliente OpenAPI (importes string decimal, fechas `YYYY-MM-DD`, cabeceras declaradas), Vitest + Testing Library + Playwright contra backend real + axe. Sin SSR, sin service worker, sin cola offline, sin push en el MVP. Signal Forms solo si son estables oficialmente; si no, Reactive Forms.
**Decide:** simplicidad + mantenibilidad.

## D-14 · Sesión y autenticación
**Decisión:** ASP.NET Core Identity con cookie HttpOnly en el mismo origen (BFF sin Duende), `SameSite=Lax` + antiforgery, MFA TOTP/passkeys obligatoria en producción, reautenticación en acciones sensibles, 30 min inactividad / 12 h absoluta. Cuenta demo del TFM sin MFA como excepción documentada en un tenant aislado de datos sintéticos con reinicio nocturno.
**Decide:** seguridad + simplicidad.

## D-15 · Navegación y UX
**Decisión:** alternativa **A adaptativa** (centrada en tareas: Inicio · Ingresos · + · Gastos · Impuestos; barra inferior en móvil, lateral en desktop) frente a B (módulos clásicos). Sin push; bandeja de Inicio (máx. 3 tareas) + email de plazos fiscales. Recordatorios de cobro desde el correo del usuario (`mailto:`). Lenguaje llano con término oficial como subtítulo; toda cifra fiscal lleva "estimado". WCAG 2.2 AA voluntario. Sin modo oscuro en MVP.
**Decide:** simplicidad (A 4,40 vs B 3,40 en la evaluación ponderada de UX) + legal (sin afirmaciones de cumplimiento).

## D-16 · Hitos y estimación **[HUMANA: horas/semana]**
**Decisión:** M1 = demo TFM (≈710 h probables; "M1‑mínimo" ≈535 h), M2 = puerta de producción (≈167 h). Total ≈875 h probables (585–1.335). A 15 h/sem ≈ 58 semanas; a 25 h/sem ≈ 35 semanas. Las pruebas van dentro de cada épica. Requiere confirmar capacidad real.
**Decide:** coste/plazo; la estimación de R1 (500 h) quedó invalidada por los mínimos de QA, Legal, UX y Frontend.

## Conflictos que se trasladan a decisión humana o asesor (no los resuelve el comité)
- Imputación temporal de la retención en el modelo 130 (al emitir o al cobrar) → asesor fiscal.
- Porcentaje de gastos de difícil justificación en 2026, IVA de suministros en vivienda afecta, tickets como justificante en IRPF → asesor fiscal.
- RUM/Sentry en navegador sin consentimiento → criterio legal en la EIPD.
- Conservación de respuestas crudas del proveedor OCR (90 días vs plazo fiscal) → EIPD.
- Quién firma los casos fiscales (asesor colegiado) y presupuesto (1.500–5.000 € estimados).
