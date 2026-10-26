# R3 — Defensa y revisión: Producto y benchmarking (Agente 8)

Fecha: 2026-10-23. Base: los ocho `r2-*.md` y mis informes `r1-producto-benchmark.md` y `r2-producto-benchmark.md`.

Leyenda: **[V]** verificado, **[S]** supuesto, **[P]** pendiente.

Este documento sustituye a mis R1 y R2 como propuesta de Producto. Los datos de mercado y de competencia de R1 §1 siguen vigentes y no los repito.

---

## 1. Respuesta a las objeciones recibidas

| ID | Autor | Veredicto | Justificación con evidencia | Cambio aplicado |
|---|---|---|---|---|
| O-arquitectura-dotnet-10 | Arquitectura | **ACEPTADA** | Había tres fórmulas para la misma cifra, lo que duplica lógica fiscal (regla del brief). Además, en mi fórmula la RETA se resta dos veces si ya está registrada como pago (TC-12 de Fiscal). | Una sola fórmula (§2.4): `Treasury` compone la cifra y `Taxation` aporta las reservas mediante una única función. |
| O-arquitectura-dotnet-11 | Arquitectura | **ACEPTADA** | Las condiciones de la opción (c) prohíben generar documentos con aspecto de factura (r1-legal §2.1). Una demo pública que los genere contradice esas condiciones. | Ningún flujo de emisión en el MVP, tampoco en la demo. |
| O-arquitectura-dotnet-12 | Arquitectura | **ACEPTADA** (hitos) / **PARCIAL** (cifras) | Los hitos M1/M2 son correctos. Las 210–260 h probables de E0+E10 juntan trabajo de M1 y de M2, y además se solapan con las 78 h de infraestructura de calidad de QA. | Separo E0, E10 (calidad) y M2 (endurecimiento) sin contar dos veces (§2.7). M1 E0+E10 = 145 h probables, dentro del rango de 130–160 h de Arquitectura. |
| O-fiscal-1 | Fiscal | **ACEPTADA** | Un resultado negativo del 303 en el 1T–3T solo se compensa en periodos posteriores; no es dinero disponible (instrucciones del 303, [V] Fiscal). Con criterio de devengo, el IVA se debe aunque la factura no esté cobrada. | Adopto la fórmula C5 de Fiscal (`max(0, …)` por trimestre no presentado y RETA como próximo pago solo si aún no se ha cargado). |
| O-fiscal-2 | Fiscal | **ACEPTADA** | Los tipos 21/10/4/0 están vigentes ([V] AEAT) y son imprescindibles para registrar gastos. | Catálogo completo para documentos recibidos. En ingresos, 21 % por defecto y el tipo lo elige el usuario. Ya lo había corregido en R2. |
| O-fiscal-3 | Fiscal | **ACEPTADA** | El perfil P1 compra publicidad, software y nube a proveedores de la UE con inversión del sujeto pasivo (ROI y 349 [V] AEAT). Bloquearlo deja el producto inservible para el segmento. | **ISP recibida mínima en el MVP**: marca `reverseChargeReceived`, efecto neutro en el 303 y aviso de obligaciones formales (ROI, 349). Emitir facturas a la UE sigue fuera. |
| O-fiscal-4 | Fiscal | **ACEPTADA** | La gestoría puede aplicar ajustes que Contelva no conoce. | La métrica de precisión real solo cuenta trimestres confirmados por el usuario como "sin ajustes ajenos", y cada desviación se registra con su motivo. |
| O-frontend-angular-12 | Frontend | **ACEPTADA** | No había horas para el *shell* adaptativo, la capa `ui/` ni el cliente OpenAPI. | Nueva épica E0-FE de 50/70/100 h. Acepto los recortes que propone: cola offline, *service worker*, encuadre guiado, i18n y Trusted Types en modo *enforce* pasan a Could. |
| O-frontend-angular-13 | Frontend | **ACEPTADA PARCIAL** | Acepto que el cliente no calcule nada y que el servidor devuelva `{amount, components[], excluded[], calculatedAt}`. **Rechazo** prescindir del saldo manual: sin saldo, "cobrado − reservas" con la etiqueta "disponible" engaña, porque no descuenta lo ya gastado (O-ux-gui-4). Su riesgo de que el saldo caduque se mitiga mostrando la fecha. | El saldo es opcional y fechado. Si no hay saldo, no se muestra la cifra principal (§2.4). |
| O-ia-ocr-14 | IA | **ACEPTADA** | Sin el NIF del destinatario ni la cuota desglosada no hay deducción (RD 1619/2012, art. 7.2, [V] Fiscal F-FAC-02). | El usuario ve 4 campos. El resto se extrae y se valida en segundo plano y solo aparece si hay duda. |
| O-ia-ocr-15 | IA | **ACEPTADA PARCIAL** | Acepto dos métricas con nombres distintos. No acepto que mi umbral sea "demasiado bajo": mide la aceptación sin edición, no la corrección. La corrección la garantizan la precisión del proveedor (≥ 98 % en el total) y las validaciones deterministas (D3). | `extraction_accuracy_<campo>` (gate de release) y `ocr_accepted_without_edit` (producto). Añado la alarma `ocr_total_edited` > 5 %. |
| O-ia-ocr-16 | IA | **ACEPTADA** | Etiquetar el conjunto de datos y montar el arnés de evaluación lleva horas reales. | E4 sube. Conjunto de datos v1 de unos 100 documentos en M1 y de 200–300 en M2. |
| O-ia-ocr-17 | IA | **ACEPTADA** | Una demo pública con OCR real supone coste, datos personales de terceros e inyección de *prompt*. | `FakeExtractor` por defecto en la demo. El OCR real se activa con una bandera solo para grabar el vídeo, con cuota diaria. |
| O-legal-10 | Legal | **ACEPTADA** | La recepción obligatoria de factura electrónica empieza el 06/10/2028 (Orden HAC/1028/2026, [V] Legal). | Importación UBL/Facturae como primera prioridad tras M2. Hito de emisión convergente en el primer semestre de 2028. |
| O-legal-11 | Legal | **ACEPTADA** | Es la misma objeción que O-arquitectura-dotnet-11. | Sin "facturas" en la demo y sin conexión con el entorno de pruebas de la AEAT. |
| O-legal-12 | Legal | **ACEPTADA** | Faltaban partidas de cumplimiento. | Costes desglosados en §2.6. |
| O-legal-13 | Legal | Sin objeción | Las dos fechas son correctas: convalidación el 11/12/2025, publicada en el BOE el 16/12/2025. | Ninguno. |
| O-qa-20 | QA | **ACEPTADA** | Si las pruebas son una épica final, se dejan para el final (065-03, TDD con IA). | Cada épica funcional incluye sus pruebas (+25 %). E10 queda solo para la infraestructura de calidad (unas 78 h de QA, con el *job* de restauración en M2). |
| O-qa-21 | QA | **ACEPTADA PARCIAL** | Acepto la fórmula única, el *golden* y las invariantes PBT. Igual que con Frontend, rechazo "cobrado − reservas" con la etiqueta "disponible". | §2.4. Invariantes: ningún pago se resta dos veces y la reserva de IVA es ≥ 0 por trimestre. |
| O-qa-22 | QA | **ACEPTADA** | Es la misma objeción que O-ia-ocr-17. | Igual que O-ia-ocr-17. |
| O-ux-gui-4 | UX | **ACEPTADA** | Un nombre único reduce la carga cognitiva (071-01). "Saldo cobrado" no es un saldo. | Nombre único: **"Disponible para ti"**, pendiente de test con 5 usuarios. Saldo manual opcional y fechado. Sin saldo, la cifra principal es "Impuestos a apartar". |
| O-ux-gui-5 | UX | **ACEPTADA** (error factual mío) | El 4T se presenta del 1 al 30 de enero ([V] instrucciones del 303, Fiscal F-IVA-04). | J3 corregido. Las fechas salen siempre del calendario versionado de `Taxation`. |
| O-ux-gui-6 | UX | **ACEPTADA** | Es la misma objeción que O-ia-ocr-14. | Línea informativa "Ticket sin tus datos: su IVA no se deduce", sin toques extra. |
| O-ux-gui-7 | UX | **ACEPTADA** | Ya lo había corregido en R2 (O-25). | Dos métricas: tiempo de interacción (mediana ≤ 10 s) y latencia de extracción (p95 ≤ 8 s [S]). |
| O-ux-gui-8 | UX | **ACEPTADA PARCIAL** | Faltaban horas de UX, pero sus 25 h de "tokens y capa `ui/`" se solapan con E0-FE de Frontend: el código de `ui/` se cuenta una sola vez. | E12 UX de 35/45/70 h: diseño, 2 rondas de test, auditoría manual de accesibilidad y entrevistas compartidas. |

Además reviso un cambio que hice en R2: **devuelvo la actividad 100 % exenta a "fuera del MVP"**. Fiscal la retiró en su R2 con dos argumentos. Primero, la interfaz es distinta (no hay 303). Segundo, decidir si una actividad encaja en la exención sanitaria o educativa exige un juicio que el producto no debe hacer (r2-fiscal §4.2). Acepto la evidencia: TC-18 pasa a ser una prueba de bloqueo.

---

## 2. Propuesta consolidada de Producto (versión final de R3)

### 2.1 Segmento del MVP

**Dentro**:
- Persona física en territorio común (península y Baleares), sin empleados.
- IRPF en **estimación directa simplificada o normal**.
- IVA en **régimen general** con criterio de devengo.
- Actividad profesional o de servicios con clientes nacionales, empresas y particulares.
- Modelos 303 y 130.
- Recibe facturas a cualquier tipo (21/10/4/0, exento, no sujeto).
- **ISP recibida mínima**: servicios de proveedores de la UE, con efecto neutro en el 303 y aviso de obligaciones formales.
- Retenciones practicadas (111 a profesionales y 115 de alquiler): solo como dato del gasto y en la reserva, sin generar esos modelos.

**Personas**:
- **P1, "Lucía"**: diseñadora con 2 años de alta, factura 3–4 k€/mes a 6–10 clientes y tiene gestoría.
- **P2**: pluriactivo o autónomo en su primer año (retención del 7 %). Mismo motor que P1.

**Jobs-to-be-done**:
- **J1**: saber cuánto de lo que cobro es mío.
- **J2**: registrar un gasto en segundos y saber si es deducible.
- **J3**: saber antes del plazo (del 1 al 20 de abril, julio y octubre, y del 1 al 30 de enero) cuánto pagaré y por qué.
- **J4**: entregar todo ordenado a la gestoría.

**Fuera, con bloqueo en el *onboarding* y el mensaje "perfil no soportado"**:
- módulos;
- recargo de equivalencia;
- REAGP;
- prorrata;
- actividad exenta (art. 20);
- criterio de caja como emisor;
- emisión a la UE, OSS e importaciones;
- Canarias, Ceuta, Melilla y territorios forales;
- moneda distinta del euro;
- empleados;
- sociedades.

Los bienes de inversión se registran como "pendiente de amortizar", sin deducción.

### 2.2 Propuesta de valor (diferenciación realista)

Quipu, Declarando y Cuéntica ya estiman impuestos ([V] R1 §1.3). Contelva compite en **experiencia**, y esa ventaja no está validada:

1. **"Disponible para ti"** con un desglose explicable, según la fórmula única de §2.4.
2. **Captura en 10 s de interacción**: 4 campos visibles y validación fiscal en segundo plano.
3. **IVA explicado**: de dónde sale cada importe y qué no incluye.
4. **Puente con la gestoría**: exportación ordenada; no compite con la asesoría.
5. **Honestidad de alcance**: bloquea en lugar de calcular mal.

Hay que validar las hipótesis H1–H3 de R1 con 6–8 entrevistas antes de cerrar el backlog de M1. Las entrevistas comparten ronda con el primer test de UX.

### 2.3 Facturación en el MVP: opción (c)

- **Contelva no emite facturas**, tampoco en la demo. Registra las **facturas emitidas en otro sistema** por cuatro vías:
  - manual;
  - subida del PDF, con lectura del **QR VERI*FACTU** (NIF, número, fecha y total) más OCR para el desglose;
  - importación CSV (en M2);
  - UBL (después de M2).
- La app gratuita de la AEAT no exporta ([V] R1). Por eso importar el PDF es el puente principal.
- Base legal: las aplicaciones que contabilizan facturas importadas no están sujetas al RRSIF (FAQ de la AEAT sobre ámbitos, H12 [V] Legal). La consulta escrita se envía en paralelo y bloquea M2, no M1.
- **Correcciones de una factura registrada.** Mi propuesta concilia la postura de Arquitectura y la de Fiscal:
  - **Error de transcripción** (lo tecleado no coincide con el PDF): se puede editar con motivo y auditoría mientras el trimestre no esté marcado como "presentado".
  - **Cambio real de la factura** (el emisor la rectificó): solo mediante una **rectificativa registrada** que referencia la original.
  - Después de "presentado", nada se edita.
- **Presupuestos y proformas**: fuera de M1 y Could en M2 (ver §3).

### 2.4 Fórmula única de "Disponible para ti"

Fórmula de Fiscal (r2-fiscal C5). `Taxation` calcula las reservas y `Treasury` compone la cifra:

```
saldoBase     = saldo declarado en la fecha D + cobros − pagos registrados desde D
reservaIVA    = Σ trimestres no presentados de max(0, resultado303Estimado)
reservaIRPF   = obligado130 ? Σ pago130Estimado no presentado
                            : max(0, pctReserva × RN_acum − retenciones soportadas)
retPendientes = retenciones practicadas no ingresadas
disponible    = saldoBase − reservaIVA − reservaIRPF − retPendientes   (puede ser negativo)
```

Reglas de presentación:
- La RETA aparece aparte como "próximo pago" si está configurada y aún no se ha cargado.
- **Sin saldo declarado**, la cifra principal es "Impuestos a apartar este trimestre", acompañada de la tarea "Añade tu saldo".
- El saldo muestra su fecha, y la app sugiere actualizarlo cada mes.
- Todas las cifras llevan la etiqueta "Estimación".
- `pctReserva` se elige en el *onboarding* (conservador / medio / a medida), con el aviso "la Renta puede salir a pagar".

Hacen falta casos *golden* específicos para esta cifra (Fiscal propone, UX nombra, Producto valida):
- factura emitida y no cobrada;
- 303 negativo en el 2T;
- RETA ya pagada frente a RETA pendiente;
- ausencia de saldo.

### 2.5 Tabla de alcance (MoSCoW × hito)

Criterio: valor para el usuario × (1/riesgo legal) × (1/coste).

| Funcionalidad | Decisión | Hito |
|---|---|---|
| *Onboarding* en 2–3 pasos con perfil fiscal y bloqueo de perfiles no soportados | Must | M1 |
| Clientes y proveedores (validación de NIF por algoritmo) | Must | M1 |
| Ingresos: registro manual, PDF + QR + OCR, rectificativa registrada | Must | M1 |
| Ingresos: importación CSV | Should | M2 |
| Ingresos: importación UBL/Facturae | Should | Post-M2 (prioridad 1) |
| Gastos con justificante **original** (sin compresión, SHA-256 en el servidor) y aviso de conservar el papel | Must | M1 |
| ISP recibida mínima; detección de ticket sin NIF del titular | Must | M1 |
| OCR con revisión humana: un extractor, `FakeExtractor` y QR local | Must | M1 (demo con *Fake*) |
| *Benchmark* de OCR (alternativa europea) y conjunto de datos de 200–300 documentos | Must antes de producción | M2 |
| Cobros y pagos; "Te deben" | Must | M1 |
| Motor 303/130 con reglas versionadas en el repositorio y calendario | Must | M1 |
| "Disponible para ti" / "Impuestos a apartar", bandeja de tareas | Must | M1 |
| Exportación CSV de libros | Must | M1 |
| Exportación Excel y ZIP de justificantes | Should | M2 |
| Auditoría *append-only*, idempotencia, `ETag`/412, filtro de *tenant* con tests negativos | Must | M1 |
| RLS, MFA obligatoria y *step-up*, antivirus, KMS, WORM, restauración probada, ZAP, Sentry en la UE | Must para producción | M2 |
| EIPD, contrato de encargo, consulta a la AEAT, casos *golden* firmados por un asesor | Must para producción | M2 |
| Correo de plazos fiscales | Should | M2 |
| Presupuestos y proformas ("NO ES FACTURA", `PRO-`, sin conversión) | Could | M2 o posterior (ver §3) |
| Cola offline en IndexedDB, *service worker*, encuadre guiado, i18n | Could | Posterior |
| *Push*, conciliación bancaria PSD2, acceso multi-*tenant* de gestorías, LLM para categorías o segunda opinión | Won't (MVP) | Posterior |
| Emisión VERI*FACTU + UBL/SPFE (propia o mediante proveedor) | Won't (MVP) | Hito del primer semestre de 2028 |
| Presentación de modelos, Renta, 111/115/347/349 como modelos | Fuera | — |
| Módulos, recargo de equivalencia, exentas, prorrata, Canarias y forales, sociedades | Fuera (bloqueo) | — |

### 2.6 Modelo de negocio y costes

**Precio objetivo**: 9–12 €/mes + IVA, más un nivel gratuito limitado sin OCR [S]. El ancla de mercado es de 7,5–15 € ([V] R1).

**Infraestructura** (sin cambios respecto a R1, coherente con r1-ia): unos 60–100 €/mes con 100 usuarios y unos 420–600 €/mes con 1.000. El OCR es la partida dominante, así que hay que poner cuota por plan.

**Cumplimiento antes de M2** (todo [S]):
- Asesor fiscal que firme los casos *golden*: 1.500–5.000 €.
- EIPD, registro de actividades, contrato de encargo y política de privacidad, con revisión externa: 1.000–3.000 €.
- Consulta escrita sobre el ámbito del RRSIF: sin tasa conocida [P]; el coste real es el plazo.
- Seguro de responsabilidad civil profesional: 300–1.000 €/año.

**Demo del TFM**: el despliegue más pequeño posible y OCR simulado. Unos 15–30 €/mes [S].

### 2.7 Estimación recalculada por épica e hitos

Supuestos:
- Las horas son del humano e incluyen la revisión del código generado por agentes.
- Cada épica funcional incluye sus pruebas (+25 % sobre R1, O-qa-20).
- No se cuenta dos veces el código de `ui/` (E0-FE frente a E12) ni las horas de calidad (E10 frente a E0).

**M1 — Demo del TFM.** Datos sintéticos, `FakeExtractor` por defecto, cuenta demo sin MFA, sin AEAT y sin datos reales.

| Épica | Optimista | Probable | Pesimista | Fuente del ajuste |
|---|---|---|---|---|
| E0 Fundaciones backend: Identity + *cookie*, *tenant*, auditoría, almacenamiento, cola PG, despliegue | 50 | 70 | 100 | Arquitectura O-12 (sin numeración ni outbox) |
| E10 Infraestructura de calidad: CI, Testcontainers, ArchUnitNET, *golden*, PBT, idempotencia, E2E + axe, *gates* | 60 | 75 | 100 | QA O-20 (78 h; el *job* de restauración pasa a M2) |
| E0-FE *Shell*, capa `ui/` y cliente OpenAPI | 50 | 70 | 100 | Frontend O-12 |
| E12 UX: diseño, 2 rondas de test, auditoría de accesibilidad, entrevistas | 35 | 45 | 70 | UX O-8 (sin solapamiento) |
| E1 *Onboarding* y perfil fiscal con bloqueos | 20 | 30 | 50 | +25 % de pruebas |
| E2 Contactos | 15 | 25 | 40 | +25 % |
| E3 Gastos: original, SHA-256, ISP recibida, NIF del titular | 40 | 65 | 100 | +25 % y O-fiscal-3 |
| E4 OCR: *pipeline*, 1 adaptador, *Fake*, QR, revisión, conjunto de datos v1 (~100) y arnés | 50 | 80 | 125 | IA O-16 |
| E5a Ingresos registrados: manual, PDF + QR + OCR, rectificativa | 30 | 50 | 80 | +25 % y §2.3 |
| E6 Cobros y pagos | 20 | 30 | 50 | +25 % |
| E7 Motor 303/130, reservas, reglas en el repositorio, calendario | 45 | 75 | 120 | Fiscal C8 (70 h, realista con c) |
| E8 Dashboard "Disponible para ti" y bandeja | 25 | 40 | 65 | +25 % |
| E9 Exportación CSV | 10 | 15 | 25 | — |
| E11 Modo demo y entregables del TFM (*seeder*, reinicio, README, *slides*, vídeo) | 25 | 35 | 50 | IA/QA O-17/22 |
| **Total M1** | **475** | **710** | **1.075** | |

**M2 — Puerta de producción** (antes del primer dato real):

| Partida | Optimista | Probable | Pesimista |
|---|---|---|---|
| RLS (*spike* + políticas + tests) | 10 | 16 | 30 |
| MFA obligatoria (TOTP o *passkeys*) y *step-up* | 8 | 12 | 20 |
| Antivirus, KMS, WORM/*object lock*, PITR y *job* de restauración | 20 | 30 | 45 |
| ZAP/DAST, Sentry en la UE, *gates* adicionales | 8 | 12 | 20 |
| EIPD, registro de actividades, contrato de encargo, privacidad (redacción humana) | 20 | 30 | 45 |
| Consulta a la AEAT, coordinación con el asesor, *golden* firmados | 8 | 12 | 20 |
| Conjunto de datos OCR de 200–300 documentos y *benchmark* con alternativa europea | 20 | 30 | 40 |
| Importación CSV, Excel/ZIP, correo de plazos | 15 | 25 | 40 |
| **Total M2** | **109** | **167** | **260** |

**Total M1 + M2: unas 585 / 875 / 1.335 h.**

La subida frente a las 545 h de R2 tiene cuatro causas: el *frontend* base (+70), UX (+45), las pruebas dentro de cada épica (≈+90) y el endurecimiento de M2 (+167). Antes faltaban o estaban subestimadas.

**Duración**:
- M1 probable: 710 h son unas 47 semanas a 15 h/semana o unas 28 a 25 h/semana.
- M1 + M2 probable: unas 58 semanas a 15 h/semana o unas 35 a 25 h/semana.

**Alternativa recomendada: "M1-mínimo"** para entregar el TFM antes, dado que el plazo del 20/07/2026 ya ha pasado.
- Recortes:
  - E10 a 55 h (3 recorridos E2E y sin detección de deriva de contrato);
  - E0-FE a 55 h;
  - E12 a 25 h (una ronda de test);
  - E4 a 55 h (conjunto de datos de 50 documentos);
  - E5a a 35 h (sin OCR del desglose; QR y entrada manual);
  - E7 a 60 h;
  - el resto, igual.
- Resultado: **unas 385 / 535 / 800 h**, es decir, unas 21 semanas a 25 h/semana.
- Lo recortado pasa a un **M1.5** antes de M2.

**Riesgos que alteran la estimación**:
- falta de dominio de Angular 22 o .NET 10;
- retrabajo de código de agentes sin revisión;
- cambios normativos (aplazamiento a 2028 o convergencia técnica);
- calidad del OCR en tickets térmicos;
- crecimiento del alcance sin MoSCoW;
- horas reales disponibles [P].

### 2.8 Restricciones del TFM y demo

- Despliegue `demo` separado físicamente de la futura producción.
- Datos sintéticos (NIF con formato válido pero ficticios) y reinicio nocturno.
- `FakeExtractor` con respuestas grabadas y una galería de tickets sintéticos.
- Subidas limitadas en tamaño y frecuencia y purgadas cada noche, con el banner "No subas documentos reales".
- Cuenta demo sin MFA, documentada en el README, limitada a su *tenant* y sin exportación masiva.
- Ni emisión ni conexión con la AEAT.
- Repositorio público con escaneo de secretos. La licencia la decide el humano.

### 2.9 Métricas de éxito

| Métrica | Objetivo [S] |
|---|---|
| Activación: perfil completo + 1 ingreso + 1 gasto en 7 días | ≥ 50 % |
| *Time-to-value* hasta la primera cifra (Disponible o Impuestos a apartar) | mediana ≤ 5 min |
| Tiempo de interacción al registrar un gasto con foto | mediana ≤ 10 s; p90 ≤ 30 s |
| Latencia de extracción | p95 ≤ 8 s (si se supera, flujo asíncrono) |
| `ocr_accepted_without_edit` (producto) | ≥ 70 % de documentos; alarma si `ocr_total_edited` > 5 % |
| `extraction_accuracy_<campo>` (gate de release, IA) | total ≥ 98 %, fecha ≥ 97 %, NIF ≥ 95 %, IVA ≥ 90 % |
| Precisión fiscal | 100 % de los *golden*; ≤ 1 % o ≤ 5 € en trimestres confirmados "sin ajustes ajenos" |
| Retención | ≥ 40 % activos en la semana 4; ≥ 60 % vuelven en el cierre trimestral |
| Comprensión: "¿Entiendes por qué pagas este IVA?" | ≥ 4/5 |
| Justificantes perdidos | 0 |

### 2.10 Alternativas descartadas (resumen)

- **Emitir facturas en el MVP**: implica riesgo de productor y sanción de 150.000 €/año (r1-legal H2) y especificaciones en revisión. La app gratuita de la AEAT cubre la necesidad.
- **Saldo derivado sin declarar como "disponible"**: engaña al usuario.
- **Tres proveedores de IA**: multiplica DPA y evaluación.
- **Incluir la actividad exenta**: exige un juicio de encaje fiscal (Fiscal R2).
- **Una épica de pruebas al final**: contradice el TDD (O-qa-20).

---

## 3. Puntos aún en conflicto (para la Ronda 4)

| Conflicto | Partes | Postura final de Producto | Criterio de decisión en R4 |
|---|---|---|---|
| **Presupuestos y proformas en el MVP** | Legal, Arquitectura y Fiscal: sí, con condiciones. Producto y UX: no en M1. | No en M1; Could en M2. Lo llamaría **"Presupuesto"**, no "proforma", porque se parece menos a una factura. Ningún *job* del segmento lo exige, y todos los competidores lo ofrecen [V R1], así que no diferencia. | Valor en las entrevistas (¿lo piden?), coste (8–20 h) y riesgo de confusión (Legal R7). Si las entrevistas lo piden, entra en M2. |
| **Saldo manual** | UX: sí (sin saldo, no hay cifra). Frontend y QA: no en el MVP. Fiscal: ambos modos. | Saldo opcional y fechado; sin saldo, la cifra principal es "Impuestos a apartar". | Corrección (no mostrar una cifra engañosa) por encima del coste de estado en la interfaz (bajo). Test de 5 usuarios con los dos prototipos. |
| **RLS en M1 o en M2** | Legal: obligatoria. Arquitectura: M2. | **M2**, porque M1 solo tiene datos sintéticos. En M1 se hace el *spike* de 8 h para que M2 no traiga sorpresas, junto con los tests BOLA por *endpoint*. | Si existe algún dato real en M1 (no debe existir), RLS pasa a M1. Riesgo con datos sintéticos frente a 16 h y el plazo. |
| **Edición de facturas registradas** | Arquitectura: editable con auditoría en periodo abierto. Fiscal: solo rectificativa. | Distinguir error de transcripción (editable con motivo) de cambio real (rectificativa registrada), y nada después de "presentado". | Conformidad con el art. 29.2.j LGT (Legal) y usabilidad ante errores de OCR. |
| **Retención de datos** | Legal: hasta el 31/12 de N+7, ampliable. Fiscal: cálculo por documento con `legalHold`. | Preferencia por la regla fija **N+7 + `legalHold`**, que es más simple de explicar y probar. El almacenamiento es barato. | Cumplimiento (lo decide Legal) y simplicidad de prueba. |
| **Proveedor OCR (C4)** | IA: hiperescalador con región UE. Legal: EEE y sin entrenamiento. | En M1 basta un hiperescalador (o *Fake*). La elección para producción sale del *benchmark* de M2; a igual precisión, proveedor europeo. | Precisión y calibración medidas, base de transferencia (Legal) y coste. |

---

## 4. Decisiones para aprobación humana (de mi área, por prioridad)

1. **Objetivo y corte**:
   - ¿Solo TFM (M1-mínimo, unas 535 h probables) o TFM + producto (M1 + M2, unas 875 h)?
   - ¿Cuántas horas por semana reales?
2. **Opción (c)**: MVP sin emisión, con registro de facturas emitidas por PDF + QR + OCR.
3. **Segmento final**:
   - P1 + P2;
   - estimación directa normal y simplificada;
   - ISP recibida mínima;
   - exentas fuera.
4. **"Disponible para ti"**: fórmula única de §2.4, saldo opcional y "Impuestos a apartar" cuando no hay saldo.
5. **Presupuestos**: fuera de M1 y en M2 solo si las entrevistas lo piden.
6. **Presupuesto de cumplimiento para M2**: asesor (1,5–5 k€), EIPD y documentos (1–3 k€) y seguro de responsabilidad civil.
7. **Entrevistas** con 6–8 autónomos y 1–2 gestores antes de cerrar el backlog de M1.
8. **Roadmap 2028**: importación UBL tras M2 y decisión sobre la emisión (propia o mediante proveedor) en el primer semestre de 2028.
9. **Licencia** del repositorio público.
