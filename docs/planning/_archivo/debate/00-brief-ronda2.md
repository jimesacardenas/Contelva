# Ronda 2 — Crítica cruzada

Lee los 8 informes `r1-*.md` de esta carpeta (los de los otros 7 expertos con detalle; el tuyo como referencia).
Escribe SOLO `r2-<tu-clave>.md` (misma clave que tu r1) con:

1. **Objeciones dirigidas**: para cada experto relevante, sección `### A <clave-del-experto>` con objeciones numeradas `O-<tuclave>-<n>`: afirmación criticada (cita breve + archivo), por qué es un error/riesgo/contradicción (evidencia: URL oficial o lección del máster), y propuesta alternativa. Prioriza errores factuales, contradicciones entre informes, riesgos fiscales/legales, complejidad injustificada y huecos.
2. **Contradicciones detectadas entre informes** (aunque no te afecten).
3. **Puntos donde cambias tu propia postura** tras leer a los demás.
4. **Lista de decisiones que deben subir a aprobación humana**.

Conflictos ya identificados por el coordinador (pronúnciate sobre los que te tocan):
- C1 ¿El MVP emite facturas? Legal y Producto proponen opción (c): sin emisión, solo registro de facturas emitidas en otro sistema + proformas "NO ES FACTURA". Fiscal deja la decisión abierta. El prompt maestro pone facturación como prioridad 3 "condicionada al cumplimiento". ¿Registrar facturas emitidas en otro sistema convierte a Contelva en SIF (RD 1007/2023)? Hay un anuncio (05/10/2026) de aplazar VERI*FACTU a oct-2028 no publicado en BOE.
- C2 Redondeo: Fiscal propone cuota por tipo y por factura (no por línea); Arquitectura lo dejó abierto.
- C3 Módulos: Arquitectura propone 7 (Accounts, Contacts, Invoicing, Expenses, Treasury, Taxation, Notifications); Legal pide un área `FiscalRecords` append-only; Producto pide un único motor fiscal versionado. ¿Dónde vive el motor de reglas fiscales y el catálogo de tipos?
- C4 Proveedor OCR: IA propone Azure Document Intelligence (EE. UU. con región UE) + LLM en endpoint UE; Legal exige EEE y no entrenamiento. ¿Basta región UE + DPA, o hace falta proveedor europeo?
- C5 Cifra "Disponible para ti": sin integración bancaria en el MVP, ¿saldo manual o "cobrado − reservas"? ¿Incluye cuota RETA?
- C6 Handlers propios vs Wolverine vs Mediator source generator; cola en PostgreSQL (SKIP LOCKED) vs Hangfire/Wolverine.
- C7 Retención de datos: 6 años por defecto ampliable a 10 (Legal) vs 4/6 (Fiscal) vs supresión RGPD.
- C8 Estimación temporal (Producto: 500 h probables sin emisión) vs coste de fundaciones (Arquitectura: numeración, RLS, outbox, inmutabilidad) y mínimos de QA. ¿Son compatibles?
- C9 Demo pública del TFM con repo público vs controles de seguridad de producción.
- C10 Seguridad de sesión: BFF + cookie HttpOnly (Frontend) — ¿encaja con el backend y MFA obligatorio (Legal)?

Respuesta final al coordinador: ≤350 palabras con tus objeciones más fuertes y los cambios de postura.
