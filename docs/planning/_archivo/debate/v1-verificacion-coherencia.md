# Verificación de coherencia entre entregables (revisor independiente, 2026-10-23)

30 hallazgos: 12 ALTA, 14 MEDIA, 4 BAJA. Fuente de verdad: resolución R-01..R-16 al final de `16-decisiones-arquitectonicas.md` > ADR-001..016 > resto.

## ALTA
1. `12:349` FIS-TC-47 dice que los periodos vencidos "se presumen presentados" y salen de la reserva. R-06: siguen sumando como "Fuera de plazo – pendiente de registrar" hasta que exista TaxFiling o el usuario indique que no aplica. Reescribir FIS-TC-47 y añadir el caso nuevo que pide R-06 (FIS-TC-49, BORRADOR).
2. `13:300` (US-37), `08:187`, `08:377`, `02:74`: "Impuestos a apartar" solo suma periodos "no bloqueados ni declarados". Añadir la excepción y la etiqueta de R-06; cerrar la obs. 2 de 08.
3. `09:313`, `09:320`, §13 obs. 2 (`09:616`): lo que pasa tras "Aún no" queda "pendiente de definir por el coordinador". Aplicar el estado de R-06 en F-06 y cerrar la observación.
4. `08:153`, `08:183` (I-FIL-3), `13:316` (US-40), `13:320` (US-41), `04:312` (§9.3 punto 2): corregir/reabrir es siempre "autoliquidación rectificativa". R-09 fija la vía por modelo: 303 autoliquidación rectificativa; 130 complementaria si resulta más a ingresar, solicitud de rectificación en otro caso; 115 sin nombrar en la UI hasta que confirme el asesor. Añadir la fila del 115 como PENDIENTE en 04 §9.2.
5. `08:146-152`: `TaxPeriod` con clave (tenant, year, quarter) y un único estado Open→Locked al vencer el plazo del trimestre. ADR-003 punto 3 y US-40 ponen el bloqueo POR MODELO (303/130/115): estado derivado por (modelo, periodo) y bloqueo asesor por periodo.
6. `08:43` y `13:153` (US-08): `AccrualDate` por defecto = `IssueDate`. R-08: por defecto la fecha de operación si consta en el documento; si no, la de expedición, con aviso cuando caen en trimestres distintos.
7. HEIC sigue admitido en `06:266`, `07:403` (AGENTS.md backend), `11:18`, `11:188`, `13:183` y `09:410` (Hacer foto con `accept="image/*"`). R-01: en M1 solo JPEG, PNG y PDF, con `accept="image/jpeg,image/png,application/pdf"` en ambos controles.
8. URL prefirmadas de descarga en `06:272`, `11:196`, `12:82`, `12:110` (C11) y `12:575` (T-S04). R-02: descarga solo por la API (`GET /documents/{id}/content`, autorizada por tenant, `Content-Disposition: attachment`, `nosniff`); T-S04 pasa a probar que no existe ninguna URL prefirmada.
9. CAPTCHA en `11:330`, `12:121` (C22) y `12:513`. R-07: sin CAPTCHA de terceros; `AddRateLimiter` por IP + cuotas por tenant efímero.
10. `11:332` (banner "No subas documentos reales") y `13:379` (US-52 sin restricción de subida). R-03: la demo pública no admite ficheros propios, solo la galería de ejemplos sintéticos; criterio en US-52 y cambio del banner.
11. `13:203` (US-18) y `12:345` (FIS-TC-43): ISP con 50 % de afectación soportada. R-10: en M1 completo solo proveedores UE con 100 % de afectación (lo parcial se bloquea con explicación hasta M2); en M1-mínimo se bloquea toda la ISP recibida. Convertir ambos en casos de bloqueo.
12. `11:233` y `08:123` (I-EXP-5): ISP "efecto neutro en el 303" sin condición. Añadir la comprobación del 100 % y el bloqueo.

## MEDIA
13. En `16` el texto de los ADR no anota dónde manda R-xx: `16:114` (ADR-003 p5), `16:143` (ADR-004 ISP), `16:179` y `16:208` (reservas), `16:180` (devengo), `16:435` (HEIC), `16:443` (prefirmadas), `16:522` (CAPTCHA). Añadir "superado por R-xx" en cada punto.
14. `07:304-306`: la precedencia del AGENTS.md raíz no pone la resolución R-xx por encima del texto de los ADR. Añadirla.
15. `14:218-226`: cifras propias (M1 545/810/1.210, etc.). R-13: sustituir por una remisión a 13 §6.
16. `14:232` y `13:353`: "4 criterios" del spike de RLS; ADR-009 define 8, de (a) a (h).
17. Lista de paquetes prohibidos distinta en `06:126`, `12:168` y `07:203-208/:336`. Lista canónica en los tres: MediatR (cualquier versión), AutoMapper ≥15, FluentAssertions ≥8, Hangfire, NBomber, Duende BFF, iText, Moq.
18. `07:203`, `07:336` y `12:168` prohíben "MediatR ≥ 13". Prohibir MediatR en cualquier versión.
19. Nombres de proyecto: `06` y ADR-007 usan `Contelva.<Module>`; `07:96-106` y `07:175` usan `Contelva.Modules.<Module>`. Usar `Contelva.<Module>` y `Contelva.<Module>.Contracts`.
20. Adaptadores: `11:16/67/125/330` usan `FakeDocumentDataExtractor`; 06/07/13/14/ADR-012 usan `FakeExtractor`; el de Azure también difiere (`07:179`, `11:126`). Nombres canónicos: `FakeDocumentDataExtractor` y `AzureDocumentIntelligenceExtractor`.
21. Interfaz de reservas: `07:106` `IReserveCalculator` frente a `08:190` `ITaxReserveQueries.ComputeReserves`. Nombre canónico: `ITaxationReserveQueries.ComputeReserves` (convención `I<Module><Concept>Queries`).
22. IDs de casos fiscales: 13 usa `TC-nn` (`:132`, `:139`, `:172`, `:208`, `:234`, `:300`, `:544`). Pasar a `FIS-TC-*` (namespace de 12) y listar FIS-TC-42..49 en 17.
23. `07:471-474`: la lista de bloqueos del AGENTS.md de Taxation no incluye los de R-11 (casilla 16 del 130, criterio de cobros y pagos en IRPF, regla del 70 % al inicio) ni los de R-10 (ISP).
24. `07:338`: "no decir compliant sin CI verde" implica que se puede decir con CI verde y contradice `07:302`. Quitar "compliant" de la regla 11.
25. `12:569` (T-A12): `active_invoice_numbers` "por ejercicio y serie". Alinear con `08:253` (tenant, issuer_tax_id, fiscal_year, normalized_number, disambiguator), sin serie.
26. `17:305` (P-01), `17:308` (P-04), `17:321` (P-17) y `17:339` (obs. 2): pendientes ya cerrados por R-08, R-04 y R-09. Marcarlos como resueltos con su R-xx.

## BAJA
27. `09:173` y `09:615`: Q7 junta "móvil" y "desktop". Separar en dos preguntas y mantener la de presentación como pregunta extra.
28. Sprint del spike de RLS: `13:541/581` y `14` §7.2 dicen sprint 0; ADR-009 y `12` dicen sprint 1. Unificar en sprint 1.
29. `07:396`: precio unitario con 4 decimales; ADR-005 fija precio y cantidad en `numeric(18,6)`. Poner 6.
30. `09:216`: proformas en fase 2 "(diseño guardado)". ADR-002: solo se reevalúan tras M2. Poner "reevaluar tras M2".
