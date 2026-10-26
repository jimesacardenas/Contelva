# R2 — Crítica cruzada: Producto y benchmarking (Agente 8)

Fecha: 2026-10-23. Base: los ocho `r1-*.md` de esta carpeta. Leyenda: [V] verificado, [S] supuesto, [P] pendiente. Las citas apuntan a `archivo §sección` o a la línea aproximada.

Criterio de las objeciones: impacto en el valor para el usuario, el alcance, el coste y el plazo. No reviso detalles internos de cada especialidad salvo que alteren esas cuatro cosas.

---

## 1. Objeciones dirigidas

### A fiscal

**O-producto-benchmark-1. La reserva de IVA puede contar dos veces el IVA de las facturas no cobradas.**
- Cita: `reservaIVA = max(0, resultado(T_actual)) + IVA de facturas emitidas pendientes de cobro (prudencia)` (r1-fiscal §2.4.C).
- Problema: en criterio de devengo, `resultado(T)` ya incluye la cuota de las facturas emitidas con `accrualDate ∈ T`, se hayan cobrado o no (fórmula A del mismo informe). Sumarla otra vez infla la reserva y reduce sin motivo la cifra "Disponible para ti", que es la cifra protagonista del producto (r1-ux §2.4).
- Propuesta: que Fiscal aclare si esa suma solo afecta a facturas de trimestres ya presentados y todavía sin cobrar. Si no es así, debe eliminarse. En cualquier caso, hay que añadir un caso de referencia (p. ej. TC-25: factura de 1.000 € + 21 % emitida y no cobrada en el T actual → reserva de IVA 210 €, no 420 €).

**O-producto-benchmark-2. "Reglas versionadas que se cambian sin desplegar código" contradice el control de QA.**
- Cita: tabla `TaxRule(...)` editable "sin desplegar código" (r1-fiscal §2.2.7).
- Choca con QA, que bloquea los cambios de reglas que no van acompañados de un caso de referencia mediante un diff de rutas en `src/**/Fiscal/**` (r1-qa §2.4). Una regla editada en la BD de producción no pasa por ese control.
- Propuesta: las reglas son **datos versionados en el repositorio** (ficheros con su `sourceUrl`, cargados por migración o *seed*), no editables desde la interfaz en producción. Así se conserva el versionado por fecha y el control de CI. El coste de desplegar es bajo con CI/CD.

**O-producto-benchmark-3. El perfil del MVP es más amplio que el mío; acepto una parte y pido coste para otra.**
- Cita: el MVP incluye "estimación directa (normal o simplificada)", tipos 21/10/4/0, actividad totalmente exenta y retenciones de los modelos 111 y 115 (r1-fiscal §2.1).
- Acepto:
  - **Estimación directa normal**: el 130 es el mismo, solo cambia el 5 % de gastos de difícil justificación (F-IRPF-07).
  - **Tipos 10/4/0 en facturas recibidas**: son imprescindibles para registrar gastos (restauración, libros).
  - **Actividad 100 % exenta (art. 20)**: abre un segmento sanitario y formativo grande a coste bajo (sin 303, con 130).
- No acepto en el MVP la **retención del 115 por alquiler**: obliga a calcular, avisar y reservar otro modelo trimestral más el anual 180.
- Propuesta: en el MVP, detectar el alquiler sujeto a retención y avisar ("tienes una obligación del modelo 115 que Contelva aún no calcula"). Su cálculo, en la fase 2.

**O-producto-benchmark-4. El 20 % de reserva de IRPF fijado por defecto puede dar falsa seguridad.**
- Cita: `tasaReservaIRPF: configurable, 20 % por defecto` (§2.4.C).
- Problema: con los ingresos modales de la ENA (1.300–1.500 €/mes) el 20 % puede bastar, pero con 3.000–4.000 €/mes (mi persona P1) la Renta suele salir a pagar por encima de lo retenido [S]. Es el principal riesgo de "me dijeron que esto era mío" (O-UX).
- Propuesta: pedir el porcentaje en el *onboarding* con tres opciones explicadas (conservador, medio, a medida), mostrar en la ficha de la estimación el texto "la Renta puede salir a pagar" y medir la desviación como métrica.

### A legal-seguridad

**O-producto-benchmark-5. La opción (c) sí, pero las proformas no son necesarias en el MVP.**
- Cita: la opción (c) incluye "proformas o presupuestos marcados como NO ES FACTURA" (r1-legal §2.1). El propio informe lista el riesgo 7: "que el usuario confunda una proforma con una factura".
- Problema: un documento con aspecto de factura que no es factura es justo el riesgo que la opción (c) quiere evitar. Además no responde a ninguno de los *jobs* del segmento (J1–J4 de r1-producto §2.1).
- Propuesta: **presupuestos fuera del MVP** (MoSCoW: Could, fase posterior). El MVP solo **registra** facturas emitidas en otro sistema.

**O-producto-benchmark-6. Los controles de producción mezclan dos metas distintas: la demo del TFM y el producto real.**
- Cita: ASVS nivel 2, trece controles, EIPD "obligatoria antes de producción", WORM, antivirus, *object lock* y restauración trimestral (r1-legal §2.4 y §4).
- Problema: son correctos para manejar datos reales, pero no están presupuestados (mi E10 era de 70 h) y la entrega del TFM no los necesita.
- Propuesta: dos niveles de *Definition of Done* (ver C9).
  - **Demo-TFM**: aislamiento de *tenant* probado, secretos fuera del repositorio, TLS, *rate limit*, límites de subida, datos sintéticos, reinicio nocturno.
  - **Prod-ready**: todo lo de r1-legal §4, más la EIPD, el contrato de encargo y la consulta a la AEAT.
  - La EIPD y la consulta escrita **bloquean la producción comercial, no el TFM**.

**O-producto-benchmark-7. La consulta escrita a la AEAT no puede estar en el camino crítico.**
- Cita: "PENDIENTE: confirmar mediante consulta escrita a la AEAT" (r1-legal §2.1).
- Problema: el plazo de respuesta no lo controla el proyecto. H12 (FAQ de la AEAT sobre ámbito de aplicación) ya apoya la opción (c) con una fuente oficial [V según Legal: https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/cuestiones-generales-ambitos-aplicacion.html].
- Propuesta: planificar con H12 y enviar la consulta en paralelo. Es requisito previo solo para cobrar a usuarios reales.

**O-producto-benchmark-8. Falta prever en el roadmap la obligación de factura electrónica de 2028.**
- Cita: la factura electrónica B2B será obligatoria para autónomos el 06/10/2028 (Orden HAC/1028/2026, r1-legal F3). El aplazamiento de VERI*FACTU anunciado para octubre de 2028 (P3) no está aún en el BOE.
- Implicación de producto, que nadie ha planteado: a partir de esa fecha **todo autónomo tendrá que emitir y recibir facturas estructuradas**. Un producto que no emite pasará de ser "prudente" a ser "incompleto". Por otro lado, la **recepción en UBL** hará que el OCR pierda peso en las facturas (no en los tickets).
- Propuesta: hito de roadmap "emisión convergente (VERI*FACTU o su sucesor + UBL/SPFE)" en el primer semestre de 2028, decidiendo entonces entre desarrollo propio y proveedor (opción d). La importación UBL de facturas recibidas pasa a ser la primera prioridad posterior al MVP.

### A arquitectura-dotnet

**O-producto-benchmark-9. Si se aprueba (c), los cimientos más caros de E0 dejan de ser del MVP.**
- Cita: "numeración + inmutabilidad + RLS + outbox es la base técnica más cara del MVP; debe planificarse como primer incremento" (r1-arquitectura §3.8). También `InvoiceSeries`, `BillingRecord` y la transacción de `IssueInvoice` (§2.2, §2.6, §2.8).
- Problema: sin emisión no hay numeración correlativa, ni cadena de *hash*, ni series. Construirlos ahora es YAGNI (`021-buenas-practicas-y-principios-de-diseno/08-dry-kiss-yagni.md`) y alarga el plazo.
- Propuesta:
  - MVP **sin** `InvoiceSeries` ni `BillingRecord`. El modelo de datos solo reserva los campos necesarios (`issueDate`, `accrualDate`, número original de la factura externa).
  - Inmutabilidad = facturas registradas en **periodos cerrados**, más un *trigger*.

**O-producto-benchmark-10. Outbox, inbox y proyecciones son excesivos para el volumen del MVP.**
- Cita: *integration events* con outbox/inbox y proyecciones materializadas para libros y saldo (§2.6, §2.9); el propio informe estima "menos de 5.000 documentos/año" por *tenant*.
- Problema: a ese volumen, las estimaciones y los libros pueden **calcularse bajo demanda** con una consulta. Además, la consistencia eventual obliga a mostrar "actualizando…" en la cifra principal (r1-arquitectura §2.6), lo que empeora la UX justo donde está el valor.
- Propuesta: lectura síncrona entre módulos mediante interfaces `.Contracts`; cálculo bajo demanda; `TaxEstimate` guardado como *snapshot* solo al cerrar un trimestre (por trazabilidad). La única cola del MVP es `document_jobs` para el OCR (r1-ia D2). El outbox se introduce cuando aparezca el primer efecto externo que lo justifique (correo, envío a la AEAT).

**O-producto-benchmark-11. La RLS de PostgreSQL debe tener un tiempo máximo acotado.**
- Cita: "PENDIENTE (spike)" sobre RLS con el *pooling* de Npgsql (§2.7).
- Propuesta: *spike* de 8 h como máximo. Si no se resuelve, el MVP sale con filtro de EF y tests negativos obligatorios en cada *endpoint* (r1-legal §4.1), y la RLS pasa a "prod-ready".

**O-producto-benchmark-12. El acceso de la gestoría a varios *tenants* es de fase 2.**
- Cita: "PENDIENTE (Producto/Legal)" sobre el acceso multi-*tenant* (§2.7).
- Mi respuesta: fuera del MVP. El "puente con la gestoría" del MVP es la **exportación** (r1-producto §2.3). El modelo `usuario ↔ tenant` puede ser N:M desde el principio a coste bajo, pero sin interfaz.

### A qa-fiabilidad

**O-producto-benchmark-13. Los recorridos E2E y los riesgos incluyen la emisión.**
- Cita: E2E "alta → emitir factura → cobrar → ver IVA estimado"; riesgos R2, R3, R6 y R7 (r1-qa §2.1, §3).
- Problema: con la opción (c) esos riesgos no existen en el MVP.
- Propuesta: recorrido "alta → registrar factura emitida (importar PDF) → cobrar → ver IVA" y archivar R2/R3/R6/R7 hasta la fase de emisión.

**O-producto-benchmark-14. Los *quality gates* tienen un coste no estimado y cuyo valor depende de la fase.**
- Cita: Stryker ≥ 80 %, k6, ZAP nocturno, restauración mensual automatizada, E2E en varios navegadores, esquema JSON para los casos de referencia, CodeQL y comprobación de deriva del contrato (r1-qa §2.9). La lista de mínimos no negociables (§6) es razonable.
- Propuesta: el mínimo de QA es el *gate* del MVP; el resto, *gate* de "prod-ready". He corregido mi E10 al alza (§3).

**O-producto-benchmark-15. "Asesor fiscal colegiado que firme los casos" es un coste y un riesgo de plazo.**
- Cita: r1-qa §5.1.
- Propuesta: acepto que bloquee la **producción real**, no la demo del TFM. Presupuesto estimado: 1.500–5.000 € [S], ya incluido en mi r1. Se necesita la decisión humana de quién y cuándo.

### A ia-ocr

**O-producto-benchmark-16. Tres fuentes de IA en el MVP son demasiadas.**
- Cita: Azure DI como primario, un LLM como "segunda opinión", un LLM para sugerir la categoría y un lector de QR (r1-ia D2, D4, D9).
- Propuesta para el MVP:
  - **Un extractor**, elegido por *benchmark*.
  - **Lector de QR local**, que es barato y sin red.
  - **Categoría** por reglas del sistema y reglas aprendidas del usuario.
  - Segunda opinión con LLM y categoría sugerida por LLM, en fase posterior y solo si las métricas lo justifican.
- Motivo: cada proveedor añade un DPA, un subencargado, la evaluación y la región. La lección `046-mvp-con-ia/04-conclusiones.md` advierte contra adoptar IA "por FOMO".

**O-producto-benchmark-17. El conjunto de datos de 200–300 tickets reales está sin dueño y sin presupuesto.**
- Cita: r1-ia D5 y §3.4.
- Problema: etiquetar con doble revisión cuesta entre 20 y 40 h [S] y exige consentimiento. Esto no estaba en mi E4.
- Propuesta: versión v0 con 60–80 documentos (propios del desarrollador, de voluntarios con consentimiento y sintéticos) para elegir proveedor y fijar umbrales provisionales. Se amplía a 200–300 antes de producción. He corregido E4 (§3).

**O-producto-benchmark-18. Alineo métricas: unifico las de OCR.**
- Mis métricas eran "≥ 70 % de documentos sin corrección" y "≥ 90 % en el total". Las de IA son por campo: total ≥ 98 %, fecha ≥ 97 %, NIF ≥ 95 %, IVA ≥ 90 %, errores con confianza alta ≤ 1 % (D5).
- No se contradicen: unas miden documentos completos y otras campos. Propuesta: adoptar las de IA como **criterio de elección del proveedor** y la tasa *straight-through* (documentos sin corrección) como **métrica de producto**.

**O-producto-benchmark-19. El QR de VERI*FACTU como "fuente prioritaria" aporta poco en 2027.**
- Cita: r1-ia §1.3.
- Problema: con la obligación aplazada a julio de 2027 (y quizá a octubre de 2028), pocas facturas recibidas lo traerán.
- Uso nuevo que sí aporta valor: el **QR de las facturas que el propio usuario emite con la app gratuita de la AEAT**, que sí lo lleva. Leerlo al importar el PDF da NIF, número, fecha y total exactos (véase cambio de postura 1).

### A frontend-angular

**O-producto-benchmark-20. El BFF con OIDC es complejidad innecesaria si la autenticación vive en el mismo *host*.**
- Cita: "ASP.NET Core actúa como cliente OIDC confidencial... cookie de sesión" (r1-frontend §2.11). Arquitectura admite "OIDC con proveedor gestionado **o** ASP.NET Identity" (r1-legal §4.2).
- Propuesta (C10): **ASP.NET Core Identity con autenticación por *cookie*** en el mismo origen que la SPA. Se mantienen los objetivos del BFF (ningún *token* en el navegador, `HttpOnly`, antiforgery) sin un proveedor de identidad externo, que tendría coste por usuario activo y añadiría otra pieza. MFA con TOTP y *passkeys* (WCAG 3.3.8 según r1-ux §2.8).

**O-producto-benchmark-21. La compresión en el cliente impide conservar el original.**
- Cita: redimensionar a ~2400 px y JPEG al 0,85 antes de subir (r1-frontend §2.7).
- Contradicción: r1-ia D2 pide "guardar el original inmutable", y r1-legal D2 exige conservar el papel si la captura no está homologada.
- Propuesta: subir el **original** (con un límite de, p. ej., 10 MB) y derivar la versión para OCR en el servidor. El coste de almacenamiento es asumible (r1-producto §2.5: menos de 40 €/mes con 1.000 usuarios).

**O-producto-benchmark-22. La cola sin conexión en IndexedDB es "Should", no "Must".**
- Cita: r1-frontend §2.7.
- Propuesta: el MVP reintenta mientras la página siga abierta y muestra el error con la opción "Reintentar". La cola persistente en IndexedDB queda como Should. Es valiosa ("nunca pierdo un ticket"), pero cuesta 15–25 h [S].

### A ux-gui

**O-producto-benchmark-23. Los *wireframes* y el *onboarding* dan por hecho que se emiten facturas.**
- Cita: *onboarding* "paso 3: serie de facturas"; *wireframe* "Nueva factura → Emitir F-2026-0013"; T3 (r1-ux §2.3, §2.5).
- Propuesta: con la opción (c), el *onboarding* tiene dos pasos y la acción pasa a ser "Registrar factura emitida" (subir el PDF, leer el QR y el OCR, revisar). T3 se mide con ese flujo.

**O-producto-benchmark-24. Las notificaciones *push* no entran en el MVP.**
- Cita: canal "Push/email" para P1 (r1-ux §2.10).
- Problema: el *push* web exige *service worker*, permisos y servidor, y Frontend limita el *service worker* al *app shell* (r1-frontend §2.7).
- Propuesta: en el MVP, avisos dentro de la app más un correo para los plazos de P1. *Push* en fase posterior.

**O-producto-benchmark-25. La meta de "4 toques / 10 s" debe separar la interacción del procesamiento.**
- Cita: T1 "4 · ~10 s" (r1-ux §2.2).
- Mi métrica era "10 s de interacción". La latencia del OCR (proveedor y cola) no está medida [P].
- Propuesta: la meta es la **interacción humana**, y la UX asíncrona ("foto ahora, revisar después") como flujo por defecto si el p50 del OCR supera 3 s (071-04, que cita UX).

---

## 2. Posición sobre los conflictos C1–C10

| Conflicto | Posición de Producto |
|---|---|
| **C1 Emisión** | **Opción (c) sin proformas** (O-5). El registro de facturas externas **no es SIF** según H12 (FAQ oficial de la AEAT citada por Legal); planificar con ella y enviar la consulta en paralelo (O-7). El aplazamiento a 2028 anunciado el 05/10/2026 **no** cambia la decisión: no está en el BOE y, si se publica, refuerza la opción (c). Plan de emisión para el primer semestre de 2028 (O-8). |
| **C2 Redondeo** | No bloquea el MVP con (c): en facturas recibidas se guardan los importes del documento (r1-fiscal §2.2.5). Acepto la propuesta de Fiscal (por tipo y por factura, mitades hacia arriba) como valor por defecto, pendiente de asesor. Hay que **unificar tolerancias**: Fiscal ±0,01 € por tipo frente a IA ±0,01 € por línea y ±0,02 € en el total. |
| **C3 Motor fiscal** | Un único motor en `Taxation`, con el catálogo de tipos (por fecha) y las reglas como datos versionados en el repositorio (O-2), expuesto mediante `.Contracts` como funciones puras. `FiscalRecords` como contexto propio **solo cuando haya emisión**. En el MVP, la inmutabilidad se aplica a los periodos cerrados y a la auditoría *append-only* dentro de cada módulo. |
| **C4 Proveedor OCR** | Para el MVP basta un hiperescalador con región UE, DPA, sin entrenamiento y documentado en la EIPD, **si** Legal lo acepta. Mistral debe entrar en el *benchmark*: a igual precisión, prefiero un proveedor europeo porque "tus datos no salen de la UE" es además un argumento comercial [S]. Decisión humana. |
| **C5 "Disponible para ti"** | MVP: **"Cobrado − reservas (IVA + IRPF) − pagos registrados"** por defecto, con un saldo manual **opcional** que, si se introduce, sustituye a "cobrado". La cuota RETA **no** es una reserva: es un **pago recurrente registrado** (gasto automático mensual), así que resta como pago y además es deducible (F-IRPF-11). Corrijo mi r1, que la restaba como si fuera una reserva. |
| **C6 Handlers y cola** | Handlers propios sin MediatR (licencia), cola en PostgreSQL con `SKIP LOCKED` y sin Wolverine ni Hangfire en el MVP. Cuantas menos dependencias y convenciones "mágicas", menos errores de los agentes. |
| **C7 Retención** | **6 años fijos** en el MVP desde el cierre del ejercicio, con bloqueo tras la baja y exportación previa. Los 10 años solo cuando existan bases o deducciones pendientes, que es raro en el segmento P1 y se deja para fase 2. El almacenamiento es barato. Que el Código de Comercio se aplique a profesionales sigue [P]. |
| **C8 Plazo frente a cimientos** | **Compatibles si** se aplican O-9, O-10 y O-11 (quitar numeración, cadena de *hash*, outbox y proyecciones) y los *gates* se separan por niveles (O-14). Estimación revisada en §3: ≈545 h probables. |
| **C9 Demo pública** | Despliegue `demo` separado, con datos sintéticos, extractor simulado (`FakeExtractor`) y galería de tickets de ejemplo; las subidas reales se limitan en tamaño y tipo y se purgan cada noche. Sin MFA en la demo, con credenciales solo de demo. Los controles de "prod-ready" no se exigen a la demo (O-6). |
| **C10 Sesión** | *Cookie* `HttpOnly` de ASP.NET Core Identity en el mismo origen, sin IdP externo (O-20). MFA obligatoria en producción (TOTP o *passkeys*) y desactivada en la demo. |

---

## 3. Contradicciones entre informes (aunque no me afecten)

1. **Precisión numérica**:
   - r1-fiscal: `numeric(18,2)` y `(18,6)`.
   - r1-arquitectura: `(19,2)` y `(19,4)`.
   - r1-qa: `(18,2)` y `(9,4)` para tipos.
   - Hay que fijar un único ADR.
2. **Tolerancias de coherencia aritmética**: r1-fiscal ±0,01 € por tipo frente a r1-ia ±0,01 € por línea y ±0,02 € en el total.
3. **Reglas editables sin despliegue (Fiscal) frente al *gate* de CI (QA)** (O-2).
4. **Original del ticket**: el cliente comprime (Frontend) frente a "original inmutable" (IA) y conservar el papel (Legal) (O-21).
5. **Catálogo de tipos**: r1-ia lo prevé con IGIC, IPSI y recargo de equivalencia por territorio; Fiscal y Producto excluyen Canarias, Ceuta, Melilla y el recargo en el MVP. Queda abierto cómo se trata una factura **recibida** con IGIC de un proveedor canario [P Fiscal].
6. **Numeración**: Arquitectura usa `SELECT … FOR UPDATE` sobre la serie; QA, `UPDATE … RETURNING` sobre una tabla de contadores. No es urgente con (c), pero hay que unificarlo antes de la emisión.
7. **Recorridos E2E** (QA y Frontend) y *wireframes* (UX) con emisión, frente a la opción (c) recomendada por Legal (O-13, O-23).
8. **Plazos del 303**: UX los da como PENDIENTE y Fiscal los ha VERIFICADO (1–20 y 1–30). Queda resuelto a favor de Fiscal.
9. **Ticket sin NIF**: IA lo deja PENDIENTE de Legal, pero Fiscal ya lo VERIFICÓ (art. 7.2 del RD 1619/2012: IVA no deducible). Resuelto.
10. **Exenciones**: Fiscal incluye la actividad 100 % exenta y Producto la excluía. Resuelto: cambio mi postura (§4).
11. **Contadores de RETA en el dashboard**: UX resta "IVA e IRPF" del saldo; mi r1 añadía RETA como reserva. Resuelto en C5.

---

## 4. Cambios en mi propia postura

1. **La importación de facturas emitidas pasa de "registro manual" a Must con lectura de QR y OCR.**
   - La app gratuita de la AEAT **no exporta** a otros sistemas [V en mi r1].
   - Sin importación, el usuario teclea dos veces cada factura y la opción (c) pierde atractivo.
   - Por tanto, E5a pasa a incluir: subir el PDF de la factura emitida, leer el QR VERI*FACTU (NIF, número, fecha, total), usar el OCR para el desglose e importar CSV de otros sistemas.
2. **Segmento ampliado:** se admiten la estimación directa normal, los tipos 10/4/0 en gastos y un **perfil P3 de actividad 100 % exenta** (sanitarios, formación reglada), siempre que Fiscal confirme los casos TC-18 y TC-19.
3. **Proformas y presupuestos fuera del MVP** (O-5).
4. **Fórmula de "dinero real" corregida**: la cuota RETA es un pago recurrente, no una reserva (C5).
5. **Métricas de OCR**: adopto las de r1-ia por campo para elegir proveedor y mantengo la tasa *straight-through* como métrica de producto.
6. **Roadmap**: añado el hito de emisión convergente con factura electrónica para el primer semestre de 2028 y la importación UBL como primera prioridad posterior al MVP (O-8).
7. **Estimación revisada** (horas: optimista / probable / pesimista):

| Épica | r1 | r2 | Motivo |
|---|---|---|---|
| E0 Fundaciones | 40/70/120 | 40/60/100 | Sin numeración, cadena de *hash* ni outbox; RLS con tiempo acotado |
| E4 OCR | 25/45/80 | 35/60/100 | Conjunto de datos v0 y *benchmark* de proveedores |
| E5a Ingresos registrados | 20/35/60 | 25/45/75 | Importación de PDF con QR, OCR y CSV |
| E10 Seguridad y QA | 40/70/120 | 60/100/160 | Mínimos no negociables de QA y aislamiento de *tenants* |
| **Total MVP** | **292/500/845** | **≈327/545/900** | |

   Con 15 h/semana, unas 36 semanas probables; con 25 h/semana, unas 22. El corte para el TFM sigue en 250–350 h si se excluyen E9 y parte de E10 "prod-ready".

---

## 5. Decisiones que deben subir a aprobación humana

1. **C1**: aprobar la opción (c), MVP sin emisión y **sin proformas**, con importación de facturas emitidas.
2. **Objetivo del proyecto**: solo TFM demostrable o también producto comercial. Condiciona la EIPD, el asesor, la consulta a la AEAT, ASVS L2 y el presupuesto de cumplimiento.
3. **Segmento final**: P1 + P2 + P3 (exenta) y estimación directa normal.
4. **Capacidad real**: horas por semana del desarrollador.
5. **C4**: hiperescalador con región UE o proveedor europeo para el OCR.
6. **C5**: fórmula y nombre de la cifra principal; saldo manual opcional.
7. **C7**: retención de 6 años fija en el MVP.
8. **Presupuesto**:
   - Asesor fiscal que firme los casos de referencia (1.500–5.000 € [S]).
   - *Reviewer* de IA para los PR.
   - Sentry SaaS o autoalojado.
9. **Licencia del repositorio público** (MIT/Apache o AGPL/*source-available*).
10. **Roadmap 2028**: cómo se emitirá (propio VERI*FACTU + UBL/SPFE o proveedor externo, opción d) y cuándo se decide.
11. **Conjunto de datos de OCR**: quién aporta los tickets reales y con qué consentimiento.
12. **MFA**: obligatoria en producción y desactivada en la demo.
