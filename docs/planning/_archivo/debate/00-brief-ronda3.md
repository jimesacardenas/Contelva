# Ronda 3 — Defensa y revisión

Lee en los 8 archivos `r2-*.md` las secciones dirigidas a ti (`### A <tu-clave>` y menciones a tu informe) y las contradicciones que te afecten.
Escribe SOLO `r3-<tu-clave>.md` con:

1. **Respuesta a cada objeción recibida**: tabla `ID objeción | Autor | Veredicto (ACEPTADA / ACEPTADA PARCIAL / RECHAZADA) | Justificación con evidencia | Cambio aplicado`. No aceptes por consenso: si rechazas, da evidencia; si aceptas, di qué cambia.
2. **Propuesta revisada y consolidada de tu área** (versión final de R3, autocontenida: es la que se usará para redactar los entregables). Incluye decisiones, alternativas descartadas y por qué.
3. **Puntos aún en conflicto** con otros expertos, con tu postura final y los criterios que deberían decidirlos en la Ronda 4.
4. **Decisiones para aprobación humana** (solo las de tu área, priorizadas).

Consenso emergente según el coordinador tras R2 (puedes discrepar con evidencia):
- E1 MVP opción (c): Contelva NO emite facturas en el MVP; registra facturas emitidas en otro sistema (subida de PDF + QR VERI*FACTU + OCR o manual). Abierto: ¿proformas sí (Legal, Arquitectura) o no (Producto, UX)? ¿Facturas registradas editables con auditoría mientras el periodo está abierto (Arquitectura) o solo corrección vía rectificativa registrada (Fiscal)?
- E2 Un único motor fiscal en `Taxation` (reglas + catálogo de tipos como datos versionados en el repo, cambios solo por PR con caso golden). Treasury compone la cifra principal llamando a una única función de reservas de Taxation. Sin módulo `FiscalRecords` en MVP.
- E3 Varios informes (Producto, UX, QA) señalan que la reserva de IVA de Fiscal cuenta dos veces el IVA de facturas no cobradas con criterio de devengo, y que "Tu dinero real" tiene tres fórmulas. Debe salir UNA fórmula con casos de prueba (Fiscal propone; UX nombra; Producto valida).
- E4 Se sube siempre el ticket ORIGINAL sin compresión en cliente; derivado para OCR (sin EXIF) en servidor; SHA-256 servidor.
- E5 Hitos: M1 "demo TFM" (datos sintéticos, OCR simulado por defecto, cuenta demo sin MFA documentada, sin AEAT) y M2 "puerta de producción" (EIPD, consulta AEAT/asesor, RLS, casos fiscales firmados por asesor colegiado, MFA obligatoria).
- E6 RLS: ¿M1 (Legal: obligatoria) o M2 (Arquitectura)?
- E7 Perfil fiscal MVP: contradicción viva — Fiscal ahora acepta excluir exentas; Producto ahora incluye un perfil totalmente exento y ED normal. Inversión del sujeto pasivo RECIBIDA (proveedores UE de software/publicidad) propuesta por Fiscal. Resolver.
- E8 Una sola cola de trabajos en PostgreSQL (SKIP LOCKED) para outbox/OCR/alertas/purgas; Hangfire descartado (LGPL/comercial); spike opcional Wolverine. Handlers propios o Mediator (MIT).
- E9 Retención: Legal revisó a "ejercicio N hasta 31/12 de N+7, ampliable a 10"; Fiscal propone cálculo por documento. Supresión RGPD = bloqueo; auditoría con referencias seudónimas.
- E10 Sesión: ASP.NET Core Identity + cookie HttpOnly mismo origen (BFF sin Duende), MFA TOTP/passkeys, reautenticación en acciones sensibles.
- E11 Concurrencia: 412 con If-Match/ETag (xmin); Idempotency-Key en POST con efecto económico; importes como string decimal en JSON; fechas fiscales YYYY-MM-DD.
- E12 Un solo extractor OCR en producción MVP (región UE + DPA + sin entrenamiento), benchmark offline con alternativa europea; respuestas grabadas en PR, evaluación real nocturna/manual.
- E13 Sin push en MVP; bandeja en Inicio + email de plazos fiscales; recordatorios de cobro los envía el usuario desde su correo.
- E14 Estimación: Producto ~545 h; Arquitectura dice que fundaciones necesitan 210–260 h; QA 78 h de infraestructura de calidad; UX pide épica de 40/60/90 h; Frontend 50/70/100 h de shell. Producto debe recalcular con hitos M1/M2.

Respuesta final al coordinador: ≤300 palabras: objeciones aceptadas/rechazadas clave y conflictos que quedan para R4.
