# 02 · Visión de producto

> Proyecto: **Contelva**. Fase: planificación (sin código). Fecha: 2026-10-23.
> Autor: producto-benchmark (comité). Estado: **pendiente de aprobación humana**.
> Fuentes de planificación: benchmark y síntesis de producto consolidados en este documento; decisiones vigentes y su trazabilidad en `16-decisiones-arquitectonicas.md`; fuentes externas verificadas en `17-referencias-verificadas.md`.

> **Estado y navegación:** el [README de raíz](../../README.md) resume la ruta documental y la jerarquía de estado. Esta visión es una propuesta de planificación pendiente de aprobación humana; sus marcas **[TFM]**, **[PM]**, **[REC]** y **[HUMANA]** distinguen el origen y la necesidad de aprobación. No afirma implementación ni cumplimiento legal.

**Marcas de origen:**
- **[TFM]** requisito del Trabajo Final.
- **[PM]** prompt maestro.
- **[REC]** recomendación del comité.
- **[HUMANA]** requiere aprobación.

**Marcas de evidencia:** VERIFICADO (con URL o ruta), SUPUESTO, PENDIENTE.

Este documento **no afirma cumplimiento legal** de ningún tipo.

---

## 1. Problema

El autónomo español sin formación contable no sabe cuánto del dinero que cobra es suyo y cuánto debe apartar para Hacienda. Además, pierde tiempo y justificantes registrando gastos.

| Evidencia | Dato | Estado |
|---|---|---|
| Tamaño del colectivo | 3.472.357 afiliados al RETA en julio de 2026 (incluye societarios y colaboradores) | VERIFICADO (dato ministerial citado por la prensa): https://www.bolsamania.com/noticias_amp/mercados/economiaparo--uatae-destaca-afiliacion-practicamente-intacta-de-los-autonomos-en-julio-pese-a-perder-103-afiliados--23181463.html |
| Sin asalariados | 78 % (ENA 2025, n = 878, ±3,3 %) | VERIFICADO: https://www.infoautonomos.com/club-cursos/wp-content/uploads/sites/2/2025/11/NOTA-DE-PRENSA-VI-ENA-2025.pdf |
| Perfil modal | 40–54 años, actividades profesionales, científicas y técnicas; ingresos habituales de 1.300–1.500 €/mes | VERIFICADO (ENA 2025) |
| Uso de software de facturación | 50 % | VERIFICADO (ENA 2025) |
| Primer obstáculo | Sistema tributario 27 %, cuota de la Seguridad Social 24 %, burocracia 21 %; percepción de la carga fiscal: 8,8/10 | VERIFICADO (ENA 2025) |
| VERI*FACTU | El 81 % lo conoce y el 64 % no está preparado | VERIFICADO (ENA 2025) |
| Porcentaje con gestoría | No hay fuente fiable | PENDIENTE |
| Reparto entre estimación directa y módulos | No hay cifra oficial localizada | PENDIENTE (estadística IRPF de la AEAT) |

## 2. Segmento objetivo del MVP **[REC][HUMANA]** (ADR-004)

**Perfil soportado** (según `r4` D-04, ampliado por `r5` D-05 bis):
- Persona física con domicilio fiscal en territorio común (península y Baleares).
- Sin empleados.
- IVA en régimen general con criterio de devengo.
- IRPF en estimación directa normal o simplificada.
- Actividad profesional o de servicios con clientes nacionales, empresas y particulares.

Dentro del perfil soportado el sistema admite:
- Retenciones del 15 % y del 7 % en las facturas emitidas.
- Gastos a 21/10/4/0 %, exentos o no sujetos.
- Inversión del sujeto pasivo **recibida** de proveedores de la UE.
- Proveedores en criterio de caja: la deducción se aplica al pago.

| Persona | Descripción | *Jobs-to-be-done* |
|---|---|---|
| **P1 "Lucía"** (principal) | Diseñadora, 34 años, 2 años de alta. Factura 3.000–4.000 €/mes a 6–10 clientes. Guarda los tickets en una carpeta y paga 50 €/mes a una gestoría. | **J1** "Cuando cobro, quiero saber cuánto debo apartar para impuestos para no gastarme el IVA."<br>**J2** "Cuando pago algo del trabajo, quiero registrarlo en segundos y saber si es deducible."<br>**J3** "Antes del plazo (del 1 al 20 de abril, julio y octubre; del 1 al 30 de enero) quiero saber cuánto pagaré y por qué."<br>**J4** "Quiero pasar a mi gestoría todo ordenado." |
| **P2** (secundario) | Pluriactivo (el 18 % según ENA 2025, VERIFICADO) o autónomo en su primer año, con retención del 7 % y minoración del 130. | "Quiero empezar bien sin pagar todavía una gestoría." |

**Fuera del MVP, con bloqueo explícito en el alta** (nunca se calcula mal en silencio):
- Actividad exenta (art. 20 LIVA) y prorrata.
- Módulos.
- Recargo de equivalencia.
- REAGP.
- Criterio de caja como emisor.
- Emisión intracomunitaria y OSS.
- Bienes de inversión.
- Moneda extranjera.
- Canarias, Ceuta, Melilla y territorios forales.
- Empleados y sociedades.

Además se bloquean la deducción por vivienda del 130 (casilla 16) y el criterio de cobros y pagos del IRPF (`r5-auditoria-fiscal-legal.md` A-28; incorporado al backlog según `r5` §2).

Por qué se excluyen: cada perfil exige su propia batería de casos firmada por un asesor colegiado. Las exentas en concreto exigen un juicio de encaje fiscal que el producto no debe hacer (`r3-fiscal.md`). La primera ampliación prevista tras M2 es la actividad exenta.

## 3. Propuesta de valor **[REC]**

Contelva no compite en amplitud con Holded ni en servicio con Declarando o TaxDown. El benchmark de 2026-10-23 observó que estimaciones fiscales y OCR ya existen en competidores; la hipótesis diferenciadora es explicar el cálculo, reducir la revisión OCR destacando dudas y exportar información ordenada a la gestoría, sin sustituirla. Estos supuestos requieren validación con usuarios:

1. **"Impuestos a apartar"** como cifra principal: IVA e IRPF estimados de los periodos que aún no están declarados ni bloqueados, más los vencidos sin presentación registrada, que siguen sumando como "Fuera de plazo – pendiente de registrar" hasta que se registre la `TaxFiling` o el usuario indique que no aplica (R-06). Debajo aparece "Cobrado neto del trimestre". "Disponible para ti", basada en un saldo declarado y fechado, se incorpora en M2 (ADR-006, según `r5` D-06 bis).
2. **Captura en 10 segundos de interacción**: foto del ticket, OCR, revisión de 4 campos visibles y confirmación. El resto de datos fiscales (NIF del destinatario, bases y cuotas por tipo, retención) se extrae y se valida en segundo plano, y solo se muestra si hay dudas.
3. **IVA explicado**: cada estimación dice de qué documentos sale, qué no incluye y con qué versión de las reglas se calculó.
4. **Puente con la gestoría**: exportación ordenada de libros y justificantes. No sustituye al asesor.
5. **Honestidad de alcance**: si un caso no está soportado, se bloquea; nunca se estima en silencio.

**Decisión clave: Contelva no emite facturas en el MVP** (ADR-001, opción c).
- Registra las facturas emitidas en otro sistema, por ejemplo la aplicación gratuita VERI*FACTU de la AEAT, que no permite exportar registros (VERIFICADO: https://sede.agenciatributaria.gob.es/Sede/ayuda/consultas-informaticas/presentacion-declaraciones-ayuda-tecnica/aplicacion-gratuita-verifactu-aeat.html).
- El registro se hace subiendo el PDF, con lectura del QR y OCR, o a mano.
- La opción (c) **reduce el riesgo pero no lo elimina**: el art. 29.2.j y el art. 201 bis de la LGT también alcanzan al software contable o de gestión (`r5` D-01 bis). Por eso, desde M1 se aplican inalterabilidad, trazabilidad, un NIF por *tenant*, numeración libre (nunca sugerida por Contelva) y ningún PDF de factura.

### Síntesis del benchmark (2026-10-23)

La investigación observó bandas de precio aproximadas de 7,5–15 €/mes para software sin gestoría y 30–100 €/mes para herramientas con presentación o asesoría; son referencias de mercado, no precios validados para Contelva. La disponibilidad de estimación fiscal, OCR y compatibilidad con VERI*FACTU no basta por sí sola para diferenciar el producto. Se propone validar si aportan valor la explicación de cada estimación, la revisión OCR centrada en campos dudosos y la exportación ordenada a la gestoría. El multi-tenant para asesorías queda fuera de la propuesta M1.

La investigación de precios, reseñas independientes, uso del PDF de la app AEAT y proporción de autónomos con gestoría quedó incompleta; estos puntos no se presentan como hechos.

## 4. Principios de producto

| # | Principio | Consecuencia |
|---|---|---|
| P1 | Simplicidad sin sacrificar la precisión fiscal **[PM]** | Valores por defecto inteligentes, campos avanzados plegados y bloqueo de perfiles no soportados. |
| P2 | "Estimado" significa estimado | Ninguna cifra fiscal aparece sin la etiqueta "estimación", su fecha y lo que no incluye. |
| P3 | La IA propone y el usuario confirma | Nada que venga del OCR computa hasta que se confirma (TC-34). |
| P4 | Lo declarado no se reescribe | `TaxFiling` guarda lo presentado. Los cambios posteriores generan un aviso de diferencias (ADR-003, según `r5` D-03 bis). |
| P5 | Un único motor fiscal | Todo cálculo vive en `Taxation`. El *frontend* no calcula impuestos (ADR-005). |
| P6 | El papel se conserva | Aviso "Guarda el ticket en papel": no hay digitalización certificada (Orden EHA/962/2007). |

**Afirmaciones prohibidas** en la interfaz y en el marketing (`r5-auditoria-fiscal-legal.md` §3):
- "Cumple VERI*FACTU", "homologado", "certificado por Hacienda".
- "Libros oficiales", "listo para presentar", "sin errores".
- "Tira tus tickets".
- "Evita sanciones", "garantizado", "tu gestor ya no hace falta".
- Cualquier cifra "a pagar" sin la palabra "estimado".
- Cualquier fecha del aplazamiento a 2028 presentada como vigente.

## 5. Qué no es Contelva en el MVP (no-objetivos)

- No emite facturas, ni presupuestos ni proformas (ADR-002: los presupuestos se reevalúan tras M2).
- No presenta modelos ante la AEAT ni actúa como representante.
- No se conecta al banco.
- No ofrece asesoramiento fiscal.
- No da acceso multi-*tenant* a gestorías.
- No es una app nativa: la web es *responsive* y usa la cámara del navegador.

## 6. Modelo de negocio y costes **[REC]** (todo SUPUESTO salvo lo indicado)

**Precio objetivo:**
- 9–12 €/mes + IVA.
- Nivel gratuito limitado, sin OCR.
- Ancla de mercado del software sin gestoría: 7,5–15 €/mes (VERIFICADO, ver `03`).

**Infraestructura mensual en la UE:**

| Partida | 100 usuarios | 1.000 usuarios |
|---|---|---|
| Cómputo + PostgreSQL + almacenamiento + copias | ≈30–60 € | ≈105–240 € |
| OCR (30 documentos/usuario/mes; ≈10 USD/1.000 páginas con *prebuilt*, precio de terceros) | ≈30 € | ≈300 € |
| Email, observabilidad, dominio | ≈1–20 € | ≈10–55 € |
| **Total** | **≈60–100 €** | **≈420–600 €** |

**Demo del TFM**: unos 15–30 €/mes (despliegue mínimo y OCR simulado).

**Cumplimiento, antes de M2** (`r5-auditoria-fiscal-legal.md` §3):

| Partida | Coste |
|---|---|
| Asesor fiscal colegiado que firme los casos de prueba | 1.500–5.000 € |
| EIPD, registro de actividades de tratamiento, contrato de encargo, aviso legal (LSSI art. 10), condiciones con limitación de responsabilidad y revisión por un jurista | 1.000–3.000 € |
| Seguro de responsabilidad civil profesional y de ciberriesgo | 300–1.500 €/año |
| Consulta escrita a la AEAT o al asesor sobre el alcance del RRSIF y del art. 201 bis | Sin tasa conocida (PENDIENTE); el coste real es el plazo |

**Punto de equilibrio orientativo**: con 100 usuarios de pago a 9 €/mes se cubre la infraestructura, pero no el cumplimiento ni el tiempo de desarrollo. El OCR es la partida variable dominante, así que se limita el número de escaneos por plan, como hacen Quipu, Billin y TaxDown.

## 7. Restricciones del TFM y demo pública **[TFM][REC]** (ADR-014, según `r5` D-14 bis)

| Exigencia del TFM | Cómo se cumple sin exponer datos reales |
|---|---|
| Repositorio público | Sin secretos (escaneo en CI), *seeds* sintéticos y sin documentos reales. Licencia **[HUMANA]**. |
| Despliegue funcionando | Entorno `demo` separado físicamente de producción, que nunca recibe datos reales. |
| Usuario y contraseña de prueba | Cuenta de **solo lectura** con datos sintéticos, restaurada cada noche. Para probar las funciones, el botón "Probar la demo" crea un *tenant* efímero de 24 h con cuotas y limitación por IP. |
| Vídeo y *slides* | Grabados sobre `demo`. El OCR real solo se activa con una bandera durante la grabación, con cuota diaria. |
| Fecha 20/07/2026 vencida | Se planifica por hitos M1 y M2 (ver `13-mvp-backlog.md`). **[HUMANA]**: confirmar con la escuela el plazo de corrección. |

## 8. Hitos

| Hito | Contenido | Estimación probable |
|---|---|---|
| **M1 · Demo del TFM** | Funcionalidad del MVP con datos sintéticos, OCR simulado por defecto, sin MFA en la demo y sin AEAT | ≈824 h (versión "M1-mínimo": ≈680 h) |
| **M2 · Puerta de producción** | RLS, MFA obligatoria, EIPD, consulta a la AEAT, casos firmados por un asesor, *benchmark* de OCR, "Disponible para ti" | ≈196 h |
| **Fase 2** | Emisión convergente (VERI*FACTU o su sucesor + UBL/SPFE), recepción UBL, perfiles exentos, banca | Sin estimación cerrada |

El detalle está en `13-mvp-backlog.md` §6.

**Hito normativo**: la factura electrónica B2B será obligatoria para autónomos el 06/10/2028 (Orden HAC/1028/2026, VERIFICADO por Legal: https://www.boe.es/buscar/doc.php?id=BOE-A-2026-20587). La emisión debe planificarse para el primer semestre de 2028.

El aplazamiento de VERI*FACTU a 2028 es solo un anuncio de Hacienda (05/10/2026) **sin norma en el BOE**. Las fechas vigentes siguen siendo el 01/01/2027 (sociedades) y el 01/07/2027 (resto) (VERIFICADO: https://www.boe.es/buscar/doc.php?id=BOE-A-2025-24446).

## 9. Métricas de éxito (resumen; el detalle está en `13` §8)

- **Activación**: al menos un 50 % de las altas completa el perfil y registra 1 ingreso y 1 gasto en 7 días.
- **Tiempo de interacción al registrar un gasto con foto**: mediana de 10 s o menos.
- **Latencia de extracción del OCR**: p95 de 8 s o menos.
- **Precisión fiscal**: el 100 % de los casos *golden* firmados.
- **Retención**: al menos un 60 % de usuarios vuelve en el cierre trimestral.
- **Justificantes perdidos**: 0.

## 10. Riesgos de producto

| Riesgo | Mitigación |
|---|---|
| La diferenciación no se valida: Quipu, Declarando y Cuéntica ya estiman impuestos (VERIFICADO, `03`) | 6–8 entrevistas y 2 rondas de test con 5 usuarios antes de cerrar el backlog de M1 |
| Doble trabajo: quien factura con otro sistema tiene que registrar dos veces (A-25) | Importar el PDF con QR y OCR en M1; importar CSV en M2 (o M1.5); recibir UBL tras M2 |
| El usuario toma una estimación por cifra oficial | Etiquetas, fecha, "no incluye", versión de reglas guardada como prueba de diligencia |
| El plazo de M1 es largo para un TFM ya vencido | Corte "M1-mínimo" y decisión **[HUMANA]** sobre las horas semanales |
| Cambio normativo (convergencia VERI*FACTU / factura electrónica) | Reglas como datos versionados; revisión normativa trimestral; comprobar el BOE antes del 01/01/2027 |

## 11. Decisiones para aprobación humana (por prioridad)

1. Objetivo y corte: solo TFM ("M1-mínimo") o TFM + producción (M1 + M2). Horas semanales reales.
2. ADR-001: MVP sin emisión, con registro de facturas externas.
3. ADR-004: segmento P1/P2 con los bloqueos indicados.
4. ADR-006: "Impuestos a apartar" como cifra principal en M1 y "Disponible para ti" en M2.
5. Presupuesto de cumplimiento antes de M2 (asesor, jurista, EIPD, seguros).
6. Entrevistas de validación antes de cerrar el backlog.
7. Licencia del repositorio público.
8. Roadmap de emisión para 2028: propia o mediante proveedor.

## Observaciones para el coordinador

- `r5` D-04 mantiene la inversión del sujeto pasivo solo para proveedores **de la UE**. La auditoría A-22 señala que los SaaS de EE. UU. que facturan sin IVA son habituales en el segmento y no están resueltos. En este documento y en `13` quedan **bloqueados con explicación** en M1 (bloquear es seguro) y con una historia en M2. Pido confirmar.
- La auditoría A-07 propone que el saldo caduque a los 14 y 31 días; `r5` D-06 bis fija el aviso a los 7 días. Aplico `r5`.
