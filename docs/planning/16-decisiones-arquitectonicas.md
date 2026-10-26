# 16 · Decisiones arquitectónicas (ADR)

> Proyecto: **Contelva**. Fase: planificación (sin código). Fecha: 2026-10-23.
> Autor: arquitectura-dotnet (comité). Estado: **pendiente de aprobación humana**.
> Trazabilidad: decisiones D-01..D-16, resoluciones R-01..R-16 y enmiendas E-01..E-08 del proceso de planificación del 2026-10-23 se consolidan aquí; las fuentes externas verificadas y pendientes se registran en `17-referencias-verificadas.md`.

> **Ruta documental:** el [README](../../README.md) presenta el proyecto y la [guía de demo TFM](18-despliegue.md) recoge el límite operativo de M1. Este documento es la fuente actual de decisiones; su sección final de enmiendas E-01..E-08 prevalece sobre el texto previo únicamente en los puntos que enmienda. Los ADR continúan propuestos y pendientes de aprobación humana salvo donde la sección de enmiendas consigna expresamente una decisión del propietario. Los archivos de debate son evidencia histórica y no sustituyen esta fuente.

> **Fuentes del debate:** las citas a `rN-*.md`, `debate/rN-*.md` y `v1-verificacion-*.md` de este y los demás documentos de planificación remiten a [`_archivo/debate/`](_archivo/debate/). Esos archivos se eliminaron el 2026-10-26 y se restauraron ese mismo día desde las transcripciones de las sesiones; el detalle está en [`_archivo/RECUPERACION.md`](_archivo/RECUPERACION.md).

## Cómo leer este documento

- `ADR-0NN` corresponde a `D-NN` de R4. Si R5 emitió una versión "bis", **el ADR recoge la versión vigente** (por ejemplo, D-03 bis → ADR-003).
- Estado de todos los ADR: **Propuesto** (pendiente de aprobación humana). Los marcados **[HUMANA]** no pueden implementarse sin aprobación explícita.
- Orden de criterios cuando chocan (R4):
  1. legal;
  2. corrección financiera;
  3. seguridad;
  4. simplicidad de uso;
  5. complejidad;
  6. mantenibilidad;
  7. coste;
  8. rendimiento.
- Este registro, incluidas las resoluciones R-01..R-16 y las enmiendas E-01..E-08, es la fuente de decisiones vigente; las propuestas de `02`, `06`, `08`, `09`, `11`, `12`, `13` y `14` no prevalecen si contradicen este registro.
- Detalle técnico: `06-arquitectura-propuesta.md` y `08-modelo-dominio-datos.md`. Experiencia: `09-propuesta-gui-ux.md`. Demo: `18-despliegue.md`. Fuentes verificadas: `17-referencias-verificadas.md`.

> Las **enmiendas aprobadas tras el debate (2026-10-23)**, al final del documento, prevalecen sobre todo lo anterior, incluida la tabla R-01..R-16.

| ADR | Título | [HUMANA] |
|---|---|---|
| 001 | Alcance de facturación del MVP: registro, sin emisión | Sí (crítica legal) |
| 002 | Proformas fuera de M1 | No |
| 003 | Cierre de periodos, declaraciones registradas y corrección de documentos | Sí |
| 004 | Perfil fiscal soportado en el MVP | Sí |
| 005 | Motor fiscal único en `Taxation` | **Sí** (E-01: los *golden* firmados por un asesor colegiado son la puerta de E7) |
| 006 | Cifra principal sin integración bancaria | Sí |
| 007 | Estructura del backend (monolito modular) | No |
| 008 | Trabajos en segundo plano: tabla `jobs` con *lease* | No |
| 009 | Aislamiento multi-tenant y RLS | Sí |
| 010 | Integridad, inmutabilidad, transacciones y concurrencia | No |
| 011 | Conservación de datos y baja | Sí (jurista) |
| 012 | Documentos, subida y OCR | Sí (proveedor) |
| 013 | Frontend | No |
| 014 | Sesión, autenticación y demo pública | No (excepción de demo documentada) |
| 015 | Navegación y UX | No |
| 016 | Hitos y estimación | Sí (capacidad semanal; E-02/E-08: 15 h/semana, objetivo "ambos, por fases") |

---

## ADR-001 · Alcance de facturación del MVP: registro, sin emisión **[HUMANA · crítica legal]**

**Contexto.**
- [PM] La facturación es la prioridad 3 del MVP, "condicionada al cumplimiento".
- Un software que **expide** facturas es un SIF (RD 1007/2023). Su productor responde con sanciones de hasta 150.000 € por ejercicio y tipo de sistema (art. 201 bis LGT, VERIFICADO por Legal: https://www.boe.es/buscar/act.php?id=BOE-A-2003-23186).
- La obligación del productor ya es exigible. Los plazos legales para autónomos son el 1-7-2027 (RDL 15/2025: https://www.boe.es/buscar/doc.php?id=BOE-A-2025-24446). El aplazamiento a octubre de 2028 está anunciado pero no publicado en el BOE (VERIFICADO por Legal).
- La FAQ de la AEAT indica que las aplicaciones que contabilizan facturas importadas no están sujetas al RRSIF, pero sí al art. 29.2.j LGT (VERIFICADO por Legal: https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/preguntas-frecuentes/cuestiones-generales-ambitos-aplicacion.html).

**Decisión** (D-01 + D-01 bis):
- Opción (c). Contelva **no emite facturas** en el MVP: registra las emitidas en otro sistema (PDF con QR VERI*FACTU, OCR o manual).
- No hay numeración legal, `IssueInvoice`, cadena hash ni envío a la AEAT.
- La opción (c) **reduce pero no elimina** el riesgo (art. 29.2.j y 201 bis alcanzan también a los sistemas contables o de gestión). Por eso, desde M1:
  - inalterabilidad (ADR-010) y trazabilidad (revisiones y auditoría);
  - ningún borrado de documentos confirmados;
  - **un NIF = un tenant**;
  - el registro exige **adjunto o sistema de origen declarado**;
  - el número es **libre**: nunca sugerido ni autoincremental;
  - no se genera ningún PDF de factura;
  - la interfaz nunca muestra "Emitir" y avisa de que Contelva no expide facturas.
- La emisión VERI*FACTU queda diseñada para la fase 2 (`08-modelo-dominio-datos.md` §8), con un proveedor certificado (d) como contingencia. Se planifica para el primer semestre de 2028 por la factura electrónica B2B (RD 238/2026 y Orden HAC/1028/2026: obligación para autónomos el 06-10-2028, según Legal).

**Alternativas descartadas.**
- (a) VERI*FACTU desde M1: riesgo de productor, 6–10 semanas solo para este módulo y especificaciones en convergencia.
- (b) NO VERI*FACTU: más requisitos (firma, registro de eventos) y menos garantías.
- (d) Proveedor certificado ahora: coste por factura, dependencia y declaración responsable propia por componente.

**Consecuencias.**
- El MVP aporta valor en gastos, OCR, impuestos estimados y cobros.
- Un usuario que solo quiere facturar no lo verá como un "todo en uno".
- Los slices `RegisterIssuedInvoice` (MVP) e `IssueInvoice` (fase 2) están separados.

**Decisión humana requerida.**
- Aprobar (c).
- Encargar una **consulta escrita a la AEAT o a un asesor** que pregunte por ambos riesgos (SIF y art. 29.2.j). Esta consulta **bloquea M2**, no M1.

---

## ADR-002 · Proformas y presupuestos fuera de M1

**Contexto.** Legal y Arquitectura las proponían como valor añadido. Producto, UX y Fiscal detectaron el riesgo de confusión con una factura (O-fiscal-7) y que no responden a ningún *job* del segmento.

**Decisión** (D-02): **fuera de M1**. Se reevalúan tras M2 con evidencia de entrevistas.

**Alternativas descartadas.** Proforma con identificador `PRO-` y la mención "Documento sin validez como factura": técnicamente trivial, pero añade riesgo legal sin valor demostrado.

**Consecuencias.** Se ahorran unas 15–25 h. No hace falta calculadora de documentos propios en el MVP: `CalculatedTaxBreakdown` solo se usa en simulaciones.

**Decisión humana requerida.** No.

---

## ADR-003 · Cierre de periodos, declaraciones registradas y corrección de documentos **[HUMANA]**

**Contexto.**
- R4 (D-03) permitía revisiones mientras el usuario no marcara el trimestre como presentado.
- La auditoría R5 demostró que lo presentado podía alterarse en silencio (A-01, crítica):
  - cambiando una fecha hacia un periodo presentado;
  - registrando tarde;
  - con pagos de criterio de caja;
  - o por una carrera entre módulos.
- Además, el motor recalculaba trimestres anteriores en lugar de usar lo declarado (FL-A01/A02/A06).

**Decisión** (D-03 bis):
1. **`TaxFiling`** en `Taxation`, por modelo (303, 130, 115) y periodo. Guarda los importes **declarados** (casillas clave), la fecha y el origen (borrador aceptado o tecleado por el usuario). *→ Modificado por E-04 (ver enmiendas al final).* Es inmutable; una corrección es otra `TaxFiling` de tipo rectificativa vinculada.
2. El motor usa **lo declarado** para las casillas que remiten a periodos anteriores (130 c05, compensaciones del 303). Si el recálculo difiere, muestra un **aviso de diferencias** y nunca reescribe el pasado.
3. **Cierre automático:** un periodo se bloquea al vencer su plazo, o antes si el usuario registra la presentación de **todos** sus modelos. La marca es por modelo.
4. **Periodo bloqueado:**
   - un registro nuevo se permite marcado como *ajuste posterior*: entra en el aviso de diferencias y nunca altera `TaxFiling`;
   - una revisión de transcripción **no** se permite: solo cabe una rectificativa registrada o una anulación registrada;
   - en periodo abierto, la corrección es una **revisión nueva con motivo obligatorio**, sin sobrescribir.
5. **Sin desbloqueo** en el MVP. Reabrir requiere registrar una autoliquidación rectificativa (término corregido en R5; URL PENDIENTE en `17-referencias-verificadas.md`). *→ Superado por R-09 (ver resolución al final).*
6. **Concurrencia:** las escrituras con efecto fiscal y el registro de presentaciones toman `pg_advisory_xact_lock` por `(tenant, periodo)`. Se validan **el periodo anterior y el nuevo** al cambiar una fecha.

**Alternativas descartadas.**
- Marca manual de "presentado" por trimestre como única protección (R4): falla si el usuario no la pulsa (A-10) y por carreras (A-01).
- Edición libre con auditoría: incumple la inalterabilidad.
- Bloquear todo registro tardío: impide reflejar gastos reales.
- Desbloqueo manual: abre la puerta a reescribir lo declarado.

**Consecuencias.**
- +20–30 h de estimación.
- Un PBT nuevo: para todo periodo bloqueado, recálculo = `TaxFiling` salvo los ajustes marcados.
- Una tarea de bandeja "Registra lo que presentaste".
- Ver la observación 6 sobre periodos bloqueados sin `TaxFiling`.

**Decisión humana requerida.** Aprobar el modelo. El asesor valida el tratamiento de los documentos tardíos y el término "autoliquidación rectificativa".

---

## ADR-004 · Perfil fiscal soportado en el MVP **[HUMANA]**

**Contexto.** Cada perfil fiscal exige su batería de casos firmada. Calcular mal en silencio es el peor fallo (criterios legal y financiero).

**Decisión** (D-04).
- **Dentro:**
  - persona física, territorio común, IVA régimen general (devengo);
  - IRPF en estimación directa normal y simplificada;
  - tipos 21/10/4/0 % en gastos;
  - retenciones del 15 % / 7 % en facturas registradas;
  - **inversión del sujeto pasivo recibida** de proveedores de la UE (efecto neutro en el 303, con aviso de ROI/349); *→ Superado por R-10 (ver resolución al final).* *→ Modificado por E-05 (ver enmiendas al final).*
  - proveedores en criterio de caja (deducción al pago);
  - retenciones practicadas (alquiler, profesionales) como dato del gasto y de la reserva, sin generar modelos.
- **Fuera, bloqueado en el alta** con el mensaje "aún no" o "no":
  - actividad exenta (art. 20 LIVA) y prorrata;
  - módulos, recargo de equivalencia, REAGP;
  - criterio de caja como emisor;
  - emisión intracomunitaria y OSS;
  - bienes de inversión y amortizaciones;
  - moneda extranjera;
  - Canarias, Ceuta, Melilla y territorios forales;
  - empleados y sociedades.

**Alternativas descartadas.** Incluir actividades exentas: requiere un juicio de encaje y conlleva riesgo de prorrata; Producto las retiró en R3.

**Consecuencias.**
- `TaxKind` incluye `REVERSE_CHARGE_RECEIVED`, `FOREIGN_INDIRECT_TAX` y `EQUIVALENCE_SURCHARGE_RECEIVED` para *reconocer* documentos recibidos sin *soportar* esos regímenes como titular.
- Primera ampliación tras M2.

**Decisión humana requerida.** Aprobar el perfil.

---

## ADR-005 · Motor fiscal único en `Taxation` **[HUMANA]**

*→ Modificado por E-01 (ver enmiendas al final): pasa a [HUMANA]; la puerta de E7 son los casos golden firmados.*

**Contexto.**
- [PM] No duplicar lógica fiscal.
- En R1–R3 hubo tres fórmulas distintas de la cifra principal y una doble cuenta del IVA (Producto, UX, QA).
- Fiscal pedía reglas editables "sin desplegar", lo que es incompatible con el gate de CI.

**Decisión** (D-05 + D-05 bis).
- `Taxation` es el **único** dueño de:
  - el catálogo `TaxRule`: **datos versionados en el repositorio** (`Rules/<year>/*.json` con `sourceUrl`), cargados por migración; cambios solo por PR con caso golden; **sin edición en caliente**;
  - el validador de documentos;
  - las estimaciones 303 y 130 por casillas;
  - las reservas.
- Una **única función de reservas**: IVA (Σ resultados positivos de periodos **abiertos y no declarados**) + 130 + colchón de Renta opcional (20/25/30 %) + retenciones practicadas pendientes. El colchón se calcula **por ejercicio** y persiste hasta que el usuario registra la Renta. *→ Superado por R-06 (ver resolución al final).*
- `accrualDate` explícita (por defecto, la fecha de expedición). *→ Superado por R-08 (ver resolución al final).*
- Rectificativas por **diferencias** y por **sustitución** (la de sustitución anula el efecto de la original).
- En el 4T, el usuario elige devolución o compensación; solo la compensación se arrastra.
- **Precisión:** importes `numeric(18,2)`; precio y cantidad `numeric(18,6)`; tipos `numeric(7,4)`. Redondeo `AwayFromZero` en un único punto. En documentos de terceros **se guarda lo impreso**, con tolerancia por tipo `max(0,01; 0,005 × nº de líneas)` y en el total `0,01`, solo como aviso.

**Alternativas descartadas.**
- Reglas en BD editables por un administrador: sin control de CI y con superficie de manipulación.
- Lógica fiscal repartida por módulos o en el frontend.
- Motor en `SharedKernel`: las reglas cambian por fecha.

**Consecuencias.**
- La estimación del motor sube a 110–150 h.
- Toda la batería de casos (TC-25..TC-34 corregidos, con TC-30 = 4.900 / 4.950) es **borrador** hasta la firma de un asesor colegiado. *→ Modificado por E-01 (ver enmiendas al final).*
- Stryker nocturno sobre `Taxation`.

**Decisión humana requerida.** No sobre la arquitectura. **Sí** sobre quién firma los casos (asesor colegiado; presupuesto estimado de 1.500–5.000 €, SUPUESTO). *→ Modificado por E-01 y E-08: presupuesto decidido de 1.500–3.000 € (ver enmiendas al final).*

---

## ADR-006 · Cifra principal sin integración bancaria **[HUMANA]**

**Contexto.**
- Sin banca no se conoce el saldo.
- Llamar "disponible" a "cobrado − reservas" engaña, porque no descuenta lo gastado.
- La reserva crecía sin límite si el usuario no marcaba los trimestres (A-10).

**Decisión** (D-06 + D-06 bis).
- M1 muestra como cifra principal **"Impuestos a apartar"** y, debajo, **"Cobrado neto del trimestre"**.
- "Impuestos a apartar" solo suma periodos **no bloqueados ni declarados**. Lo ya declarado aparece como "pendiente de pago" hasta su fecha de cargo y luego desaparece. *→ Superado por R-06 (ver resolución al final).*
- **"Disponible para ti"** (con saldo declarado y fecha) pasa a **M2 o posterior**, con la antigüedad del saldo visible y un aviso a partir de 7 días.
- `Treasury` compone: `Disponible = cashBase − reservas − compromisos` (RETA no registrada como pago). *→ Modificado por E-06: lo compone `Invoicing` (ver enmiendas al final).*

**Alternativas descartadas.**
- "Cobrado − reservas" etiquetado como disponible.
- Saldo manual obligatorio, que queda obsoleto con el primer pago no registrado.

**Consecuencias.**
- −15–20 h en M1.
- Hay que validar la comprensión de la cifra con 5 usuarios. *→ Modificado por E-07: T-UX-1 condiciona la interfaz de Inicio (ver enmiendas al final).*

**Decisión humana requerida.** Aprobar las cifras y sus nombres.

---

## ADR-007 · Estructura del backend: monolito modular

**Contexto.** [PM] Hipótesis: monolito modular + DDD pragmático + Vertical Slices + Clean donde aporte valor; sin 4 proyectos por módulo injustificados y sin CQRS complejo. Criterios: legalidad, corrección financiera, seguridad, simplicidad de uso, complejidad, mantenibilidad, coste y rendimiento, en ese orden.

**Decisión** (D-07).
- **Plataforma (VERIFICADO el 2026-10-23):**
  - .NET 10 LTS (hasta el 14-11-2028): https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core
  - EF Core 10 + Npgsql 10: https://learn.microsoft.com/en-us/ef/core/what-is-new/
  - PostgreSQL 18 (EOL 14-11-2030): https://www.postgresql.org/support/versioning/
- **7 módulos:** `Accounts`, `Contacts`, `Invoicing`, `Expenses`, `Treasury`, `Taxation`, `Notifications`. *→ Modificado por E-06: 6 módulos; `Invoicing` absorbe `Treasury` (ver enmiendas al final).*
- **Dos proyectos por módulo:** `Contelva.<Module>` (carpetas `Domain/Features/Infrastructure`) y `Contelva.<Module>.Contracts`.
- **Vertical slices** con Minimal APIs y **handlers propios**:
  - sin MediatR (RPL 1.5 o comercial desde el 02-07-2025: https://www.jimmybogard.com/automapper-and-mediatr-commercial-editions-launch-today/);
  - Mediator (MIT) innecesario;
  - validación integrada `AddValidation()` de .NET 10 (https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0).
- **EF Core:** un `DbContext` y un schema por módulo, sin repositorio genérico y sin FKs entre schemas (con reconciliación nocturna que alerta).
- **CQRS** solo como lecturas `AsNoTracking`; estimaciones **bajo demanda** (sin proyecciones ni consistencia eventual en el MVP).
- **Hipótesis inicial: APROBADA CON MODIFICACIONES.** DDD solo donde hay invariantes; Clean como regla de dependencias verificada con ArchUnitNET (Apache-2.0, activo: https://www.nuget.org/packages/TngTech.ArchUnitNET), no como 4 proyectos.

**Alternativas descartadas.**
- Microservicios.
- 4 proyectos por módulo.
- 1 proyecto sin `.Contracts`.
- MediatR o Wolverine.
- `IRepository<T>` genérico.
- Proyecciones por eventos.
- NetArchTest (sin release desde 2021).

**Consecuencias.**
- 14 proyectos de producción. *→ Modificado por E-06: 12 proyectos de producción (ver enmiendas al final).*
- Reglas D1–D10 de `06-arquitectura-propuesta.md` §5.
- Lecturas cruzadas solo por `.Contracts`.

**Decisión humana requerida.** No.

---

## ADR-008 · Trabajos en segundo plano: tabla `jobs` con *lease*

**Contexto.**
- OCR, antivirus, alertas, purgas, reconciliación y limpiezas necesitan ejecución asíncrona.
- Un broker o una librería aportan complejidad o licencias no deseadas.
- R5 A-08 detectó que la cola sin *lease* deja trabajos huérfanos, transacciones largas y efectos duplicados.

**Decisión** (D-08 + D-08 bis).
- Una sola tabla `platform.jobs` en PostgreSQL, **insertada en la misma transacción** que el cambio (gracias a la unidad de trabajo de ADR-010).
- Toma con `FOR UPDATE SKIP LOCKED`, `locked_until` (lease), `attempts` incrementado **al tomar**, `max_attempts`, `last_error` y estado `dead`.
- Recolector de leases caducados.
- Las llamadas externas se hacen **fuera** de la transacción de toma.
- Efectos externos con clave de idempotencia por trabajo (`job_effects`).
- Contexto de tenant obligatorio por trabajo.
- Tablero mínimo de trabajos muertos.
- **Sin** outbox de eventos, broker ni Hangfire (LGPLv3 o comercial: https://www.hangfire.io/licenses.html). El *spike* de Wolverine queda cancelado.

**Alternativas descartadas.**
- RabbitMQ o Service Bus: infraestructura sin necesidad.
- Hangfire: licencia y modelo propio.
- Wolverine (MIT): sin outbox de eventos no aporta frente a la tabla.
- Colas separadas por tipo.

**Consecuencias.**
- Entrega *at-least-once* documentada.
- El *polling* del frontend se corta a los 60 s.
- En la fase 2, los efectos externos (AEAT, estados de la factura electrónica) son tipos de trabajo nuevos.

**Decisión humana requerida.** No.

---

## ADR-009 · Aislamiento multi-tenant y RLS **[HUMANA]**

**Contexto.**
- Una fuga entre tenants es una brecha notificable y es A01 de OWASP.
- Legal exigía RLS en M1. Arquitectura, QA y Producto pedían un *spike* acotado por el riesgo con el *pooling*.

**Decisión** (D-09 + R5 A-09/A-13/A-16).
- `tenant_id` en todas las tablas.
- Filtro con nombre `"Tenant"` de EF Core 10 (VERIFICADO: https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-10.0/whatsnew).
- **FKs compuestas** `(tenant_id, x_id)` dentro de cada schema.
- Las referencias entre módulos se validan con 404.
- Tests BOLA de **lectura y escritura** por endpoint y por campo `*Id`.
- Lista blanca de `IgnoreQueryFilters` y SQL crudo.
- El tenant activo se valida contra la pertenencia en cada petición.
- **RLS de PostgreSQL:** *spike* de ≤ 8 h en el sprint 1 con estos criterios:
  - (a) dos tenants intercalados sobre la misma conexión física, sin fugas;
  - (b) comportamiento *fail-closed* sin `app.tenant_id`;
  - (c) el rol de la aplicación no es propietario y no tiene `BYPASSRLS`; `FORCE ROW LEVEL SECURITY`;
  - (d) no hay arrastre tras un error;
  - (e) `set_config(…, true)` dentro de la transacción por petición;
  - (f) prueba con el *pooler* real del entorno de destino;
  - (g) el rol técnico usa una cadena de conexión distinta, solo en el worker;
  - (h) respuestas genéricas ante violaciones de `UNIQUE` globales (canal encubierto; VERIFICADO: https://www.postgresql.org/docs/18/ddl-rowsecurity.html).
- Si el *spike* pasa → RLS en M1. Si no → ADR de controles compensatorios y RLS obligatoria en M2.
- **Nunca datos reales sin RLS.** M1 solo con datos sintéticos.

**Alternativas descartadas.**
- BD o schema por tenant: coste y operación.
- RLS obligatoria en M1 sin *spike*: riesgo de calendario con el *pooling*.
- Solo filtros de EF: sin defensa en profundidad.

**Consecuencias.**
- Los trabajos entre tenants se ejecutan con un rol técnico explícito y auditado.
- Ver la observación 3 sobre la demo.

**Decisión humana requerida.** Aprobar el diferimiento condicionado y la regla "nunca datos reales sin RLS".

---

## ADR-010 · Integridad, inmutabilidad, transacciones y concurrencia

**Contexto.**
- Art. 29.2.j LGT (inalterabilidad y trazabilidad).
- La auditoría R5 encontró:
  - transacciones no atómicas entre `DbContext` (A-03);
  - *write skew* entre cobro y revisión (A-02);
  - `xmin` inútil sobre cabeceras inmutables (A-04);
  - purga imposible (A-05);
  - una IP de TTL corto dentro de la cadena (A-06).

**Decisión** (D-10 + D-10 bis).
1. **Solo inserción en tablas fiscales:**
   - facturas registradas y sus revisiones, gastos confirmados, cobros, declaraciones y auditoría;
   - el rol `contelva_app` sin `UPDATE`/`DELETE`, con un trigger de segunda capa;
   - tests que esperan SQLSTATE `42501`;
   - el estado mutable va en tablas separadas;
   - *→ Modificado por E-03 (ver enmiendas al final): el rol de purga pasa a M2.* La **única excepción** es `DELETE` por el rol `contelva_purge` (`NOLOGIN`, `SET ROLE` solo desde el trabajo de purga), comprobado en el trigger (`retain_until` vencido y sin `legal_hold`), con lápida en la auditoría.
2. **Unidad de trabajo por petición:**
   - todos los `DbContext` de la petición comparten una `NpgsqlConnection` y una `NpgsqlTransaction` (`UseTransaction`);
   - `jobs`, auditoría e idempotencia van en esa transacción;
   - **sin `EnableRetryOnFailure`**: los reintentos se hacen en el borde, reejecutando el handler completo con la misma `Idempotency-Key`;
   - VERIFICADO: https://learn.microsoft.com/en-us/ef/core/saving/transactions
3. **Bloqueos asesores** `pg_advisory_xact_lock`:
   - `doc:{tenant}:{id}` para cobros, revisiones y anulaciones; dentro se verifica Σ cobros ≤ total vigente;
   - `period:{tenant}:{T}` (ADR-003);
   - orden fijo: documento y después periodos en orden ascendente;
   - VERIFICADO: https://www.postgresql.org/docs/18/explicit-locking.html#ADVISORY-LOCKS
4. **Concurrencia optimista:**
   - documentos fiscales: **ETag = `revision_no`**, con `UNIQUE (tenant_id, document_id, revision_no)` y 23505 → **412**;
   - tablas mutables: `xmin` (`IsRowVersion`, VERIFICADO: https://www.npgsql.org/efcore/modeling/concurrency.html) → 412;
   - 409 para conflictos de estado.
5. **Idempotencia:** `Idempotency-Key` en los POST con efecto económico o documental:
   - unicidad `(tenant, user, method, route_template, key)`;
   - huella del cuerpo (otro cuerpo → 422) y respuesta almacenada;
   - TTL de 24 h;
   - misma transacción que el efecto.
6. **Auditoría:**
   - de solo inserción con referencias seudónimas;
   - cadena hash **segmentada por tenant y ejercicio** con ancla entre segmentos (purgable por segmentos); *→ Modificado por E-03: pasa a M2 (ver enmiendas al final).*
   - la **IP y los datos de red en `security_events`, fuera de la cadena**, con TTL de 12 meses;
   - ningún dato con TTL corto dentro de una estructura de solo inserción.
7. **Integridad referencial:** FKs compuestas con `tenant_id` dentro de cada módulo. La reconciliación nocturna **alerta** de los huérfanos (`integrity_findings`); un huérfano entre tenants se trata como incidente de seguridad.
8. **Migraciones:** *bundle* con el rol `contelva_migrator` en el despliegue (nunca al arrancar), historial por schema, `ALTER DEFAULT PRIVILEGES`, y un test de privilegios contra la lista de tablas mutables (R5 A-14, recomendado).

**Alternativas descartadas.**
- Trigger con lista blanca de columnas: es una puerta permanente (QA y Legal).
- `FOR UPDATE` en Treasury más una comprobación síncrona sin bloqueo compartido: *write skew*.
- `xmin` en cabeceras.
- Unificar todos los módulos en un solo `DbContext`: pierde la frontera.
- Reintentos implícitos de EF.

**Consecuencias.**
- +8–12 h.
- Tests de atomicidad (fallo tras el primer `SaveChanges` → 0 filas), de concurrencia (cobro frente a revisión), 412 y `42501`.
- Mitigación recomendada para R5 S-06: digests con HMAC por tenant con la clave fuera de la BD (seguimiento en `12-seguridad-y-pruebas.md`).

**Decisión humana requerida.** No.

---

## ADR-011 · Conservación de datos y baja **[HUMANA · jurista]**

**Contexto.**
- LGT: 4 años desde el fin del plazo de declaración.
- Código de Comercio: 6 años desde el último asiento.
- LGT art. 66 bis: 10 años para comprobar compensaciones (VERIFICADO por Legal y Fiscal).
- RGPD: limitación del plazo y supresión. Como encargado, Contelva debe devolver y suprimir al terminar el servicio (art. 28.3.g).

**Decisión** (D-11 + D-11 bis).
- Durante el contrato:
  - suelo del 31/12 de N+7, con ampliaciones por documento hasta 10 años;
  - `legal hold`;
  - supresión RGPD = **bloqueo**.
- **Al darse de baja:**
  - la obligación de conservar es del autónomo;
  - Contelva entrega una exportación completa y legible, mantiene los datos durante un periodo de gracia configurable y después **los devuelve y suprime**, salvo que una norma obligue a Contelva.
- Purga técnica con el rol `contelva_purge` (ADR-010). *→ Modificado por E-03: el rol de purga pasa a M2 (ver enmiendas al final).*
- En el almacenamiento de objetos, la purga borra **todas las versiones**.

**Alternativas descartadas.**
- "6 años desde el devengo": el cómputo arranca mal (O-fiscal-5).
- Bloquear hasta `retainUntil` tras la baja (texto de R3): no encaja con el art. 28.3.g.
- Conservar 10 años todo.

**Consecuencias.**
- El trigger de purga necesita una segunda condición de baja (observación 5).
- `document_retention` por documento.
- Test `ListObjectVersions` = 0 tras la purga.

**Decisión humana requerida.** **Revisión de un jurista antes de M2** del periodo de gracia y de la excepción por baja.

---

## ADR-012 · Documentos, subida y OCR **[HUMANA: proveedor]**

**Contexto.**
- Justificantes con valor legal: sin digitalización certificada no se puede destruir el papel (Orden EHA/962/2007, VERIFICADO por Legal: https://www.boe.es/buscar/act.php?id=BOE-A-2007-7866).
- Riesgos de subida (R5 S-02), de duplicados (A-07) y de pérdida de claves (K-01).

**Decisión** (D-12 + D-12 bis + I-01).
- **Subida:**
  - **original** sin compresión en el cliente, **multipart a través de la API**, 15 MB;
  - lista cerrada (JPEG, PNG, HEIC y PDF según R5; ver la observación 1); *→ Superado por R-01 (ver resolución al final).*
  - *magic bytes*, límite de píxeles descomprimidos y de páginas antes de decodificar;
  - procesamiento en un trabajo con límites de memoria y tiempo;
  - PDF sin ejecución de JavaScript (PdfPig, Apache-2.0; iText, AGPL, prohibido);
  - **antivirus en M1** (ClamAV como contenedor aparte, *fail-closed*); *→ Modificado por E-03: el antivirus pasa a M2 (ver enmiendas al final).*
  - SHA-256 en el servidor.
- **Original** con acceso restringido. **Derivado** sin EXIF para el OCR y la vista previa. El objeto se escribe antes que la fila.
- **Cifrado:** del lado del servidor con claves gestionadas por el KMS del proveedor y *envelope encryption* del propio proveedor. **La aplicación no gestiona claves.** Copia del material de claves según el proveedor. Este ADR debe completarse con el proveedor concreto **antes de M1**. *→ Modificado por E-03: el ADR de KMS pasa a M2 (ver enmiendas al final).*
- **Descarga:** URL prefirmadas solo para descarga, de corta duración (I-01). Ver la observación 2. *→ Superado por R-02 (ver resolución al final).*
- **Duplicados:**
  - facturas registradas: número normalizado + NIF del emisor + ejercicio → **bloqueo**, con la opción "es otra factura";
  - gastos: hash exacto → bloqueo; coincidencia semántica (NIF + número + total, o NIF + fecha + total) → **aviso** antes de confirmar;
  - hash perceptual fuera del MVP.
- **OCR:** puerto `IDocumentDataExtractor`, **un solo extractor** en producción; los LLM solo en el benchmark *offline*.
  - M1 y demo: `FakeDocumentDataExtractor` por defecto.
  - Proveedor de producción decidido en la puerta M2 por benchmark (`eval-real` con consentimiento): candidato Azure AI Document Intelligence (región UE + DPA + sin entrenamiento) frente a una alternativa europea obligatoria.
  - Si el elegido es generativo, se aplican las defensas OWASP LLM desde la selección (R5 S-07).
- Lector **QR VERI*FACTU** local como acelerador.
- Validador en `Taxation` (tolerancia de ADR-005).
- Ticket sin NIF del titular → IVA deducible 0 % con aviso.
- Aviso "Guarda el ticket en papel".

**Alternativas descartadas.**
- PUT prefirmado de subida con `CompleteUpload` (R3): dos implementaciones y cuarentena.
- Compresión en el cliente: destruye el original.
- Cifrado en la aplicación en el MVP: pérdida de justificantes si se pierde la clave.
- Segunda opinión con LLM en producción: más subencargados.
- Google Document AI, Veryfi, Nanonets: coste.
- OCR local: el parser de campos y la operación los asumiría el equipo.

**Consecuencias.** +10–15 h por la subida endurecida y el antivirus en M1, con un coste de RAM del antivirus en el hosting (PLAUSIBLE: 1–3 GB, R5 S-02). *→ Modificado por E-03: antivirus y sus horas en M2 (ver enmiendas al final).*

**Decisión humana requerida.**
- Proveedor de OCR y región (en M2).
- Política de conservación de las respuestas crudas del OCR (en la EIPD).

---

## ADR-013 · Frontend

**Contexto.** [PM] Angular + TypeScript. La simplicidad y la mantenibilidad son lo prioritario. Detalle de la propuesta en `06-arquitectura-propuesta.md` §15 y de la experiencia en `09-propuesta-gui-ux.md`.

**Decisión** (D-13 + I-01).
- **Plataforma:** Angular 22 (standalone, zoneless, signals, OnPush; VERIFICADO: https://angular.dev/reference/releases), Angular CLI sin Nx.
- **Fronteras:** Sheriff por feature, con plan B `eslint-plugin-boundaries` o `import/no-restricted-paths` (Sheriff 0.x con *bus factor* 2, R5 L-01).
- **UI:** Angular Material M3 + CDK, con los tokens de UX como única fuente y una capa `ui/` propia.
- **Cliente API:** Orval (importes como string decimal, fechas `YYYY-MM-DD`, cabeceras declaradas).
- **Pruebas:** Vitest + Testing Library + Playwright contra el backend real + axe.
- **Fuera del MVP:** SSR, service worker, cola offline en IndexedDB, push.
- **Formularios:** Signal Forms solo si son oficialmente estables; si no, Reactive Forms.
- **Regla:** el frontend no calcula impuestos ni totales.

**Alternativas descartadas.**
- Nx: retraso de unas 6 semanas en soportar Angular 22.
- PrimeNG: soporte LTS de pago.
- Spartan: obliga a Tailwind y a mantener código copiado.
- NgRx Store: ceremonia.
- SSR: CSP y servidor Node.
- Karma: deprecado.

**Consecuencias.** E0-FE de 50/70/100 h (Frontend R3). Los agentes no deben implementar la cola offline ni la idempotencia en IndexedDB que mencionan algunos textos de R3 (ver las enmiendas).

**Decisión humana requerida.** No.

---

## ADR-014 · Sesión, autenticación y demo pública

**Contexto.**
- Datos financieros: patrón BFF recomendado por el borrador IETF (VERIFICADO por Frontend: https://www.ietf.org/archive/id/draft-ietf-oauth-browser-based-apps-26.html).
- [TFM] exige publicar un usuario y una contraseña de prueba.
- La demo con cuenta compartida y sin MFA permitía secuestro, visibilidad cruzada y abuso (R5 S-01).

**Decisión** (D-14 + D-14 bis + I-01).
- **Sesión:**
  - ASP.NET Core Identity con cookie `HttpOnly; Secure; SameSite=Lax` en el mismo origen (BFF sin Duende, que es comercial: https://duendesoftware.com/products/bff);
  - MFA TOTP o passkeys (soportadas por Identity en .NET 10, VERIFICADO) **obligatoria en producción**;
  - reautenticación en acciones sensibles;
  - 30 min de inactividad y 12 h absolutas.
- **Antiforgery explícito** en todos los métodos no seguros, incluido DELETE, mediante un filtro de grupo:
  - `HeaderName = X-XSRF-TOKEN`;
  - cookie renovada tras el login;
  - `Content-Type: application/json` exigido.
  - El antiforgery automático de Minimal APIs solo cubre formularios (R5 S-03 con fuente https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0; ver la observación 4).
- **Demo pública:**
  - **sin cuenta compartida**: el botón "Probar la demo" crea un **tenant efímero por visitante** con datos sintéticos (caduca a las 24 h); *→ Modificado por E-03: tenant efímero eliminado; la demo usa solo la cuenta de solo lectura, restaurada cada noche (ver enmiendas al final).*
  - OCR simulado;
  - cuotas estrictas (documentos, tamaño, peticiones) y limitación por IP o CAPTCHA en la creación (ver la observación 7); *→ Superado por R-07 (ver resolución al final).*
  - las credenciales del TFM corresponden a una cuenta de **solo lectura** con datos sintéticos, restaurada cada noche, sin mutaciones de cuenta;
  - entorno demo **físicamente separado** de producción.

**Alternativas descartadas.**
- JWT en el navegador.
- Duende BFF.
- `SameSite=Strict`: los enlaces del email llegarían sin sesión.
- Cuenta demo compartida con escritura.

**Consecuencias.** +15–20 h por la demo efímera. Trabajo `CleanupDemoTenants`. *→ Modificado por E-03: sin tenant efímero ni `CleanupDemoTenants` en M1; horas trasladadas a M2 (ver enmiendas al final).*

**Decisión humana requerida.** No. La excepción de la cuenta demo de solo lectura sin MFA queda documentada.

---

## ADR-015 · Navegación y UX

**Contexto.** Prioridad absoluta del producto: simplicidad para un usuario sin conocimientos contables [PM]. Detalle en `09-propuesta-gui-ux.md`.

**Decisión** (D-15).
- **Alternativa A adaptativa**, centrada en tareas: Inicio · Ingresos · + · Gastos · Impuestos. Barra inferior en móvil y lateral en escritorio. *→ Modificado por E-07: T-UX-1 en paralelo al Hito A; sus resultados condicionan el cierre de E1/E8 y el inicio de E5a y de Inicio. Navegación única en M1, adaptativa en M2 (13 §6) (ver enmiendas al final).*
- Sin push. Bandeja de Inicio (máximo 3 tareas) y email de plazos fiscales.
- Los recordatorios de cobro se envían desde el correo del usuario (`mailto:`).
- Lenguaje llano con el término oficial como subtítulo; toda cifra fiscal lleva "estimado".
- WCAG 2.2 AA voluntario. Sin modo oscuro en el MVP.

**Alternativas descartadas.** B, por módulos clásicos (4,40 frente a 3,40 en la evaluación ponderada de UX).

**Consecuencias en la arquitectura:**
- endpoints de composición para el dashboard;
- `InboxTask` en `Notifications`;
- `calculatedAt` en las cifras.

**Decisión humana requerida.** No.

---

## ADR-016 · Hitos y estimación **[HUMANA: horas/semana]**

**Contexto.** La estimación de R1 (500 h) quedó invalidada por los mínimos de QA, Legal, UX y Frontend, y por los hallazgos de R5.

**Decisión** (D-16 + deltas de R5).
- **Hitos:** M1 = demo TFM; M2 = puerta de producción. *→ Modificado por E-02 y E-08: orden "motor fiscal primero" con Hito A y punto de control; 15 h/semana; objetivo "ambos, por fases" (ver enmiendas al final).*
- **Base R4:**
  - M1 ≈ 710 h probables ("M1-mínimo" ≈ 535 h);
  - M2 ≈ 167 h;
  - total ≈ 875 h (585–1.335). *→ Superado: cifras vigentes en `13-mvp-backlog.md` §6 (probables: M1 773 h, M1-mínimo 626 h, M2 250 h).*
- **Deltas de R5:**
  - motor fiscal +35–75 h;
  - `TaxFiling` y cierre de periodos +20–30 h;
  - unidad de trabajo y bloqueos +8–12 h;
  - subida endurecida y antivirus en M1 +10–15 h; *→ revertido por E-03*
  - demo efímera +15–20 h; *→ revertido por E-03*
  - "Disponible" a M2 −15–20 h.
- **La cifra final la recalcula Producto en `13-mvp-backlog.md`.** Las pruebas van dentro de cada épica.

**Alternativas descartadas.**
- Un solo hito con controles de producción en la demo: coste sin valor para el TFM.
- Recortar los mínimos de QA: riesgo financiero.

**Consecuencias.** A 15 h/semana, M1 supera el año (SUPUESTO). *→ Modificado por E-02: cifras recalculadas en `13-mvp-backlog.md` §6 (ver enmiendas al final).* La capacidad real decide el corte "M1-mínimo".

**Decisión humana requerida.** Confirmar la capacidad semanal real y el objetivo del proyecto (TFM, producto o ambos).

---

## Enmiendas a textos de R3 (superados por estos ADR)

Los agentes programadores **no** deben implementar los textos de la columna "Superado".

| Documento y sección | Superado | Vigente |
|---|---|---|
| `r3-arquitectura-dotnet.md` §2.10 | Cookie `SameSite=Strict` | `Lax` + antiforgery explícito (ADR-014) |
| `r3-arquitectura-dotnet.md` §2.10, O-ia-ocr-9 | PUT prefirmado + `CompleteUpload` | Multipart por la API (ADR-012) |
| `r3-arquitectura-dotnet.md` §2.10, §2.13 | Antivirus en M2 | Antivirus en M1 (ADR-012) *→ revertido por E-03: antivirus en M2* |
| `r3-arquitectura-dotnet.md` §2.10 | MFA opcional en la cuenta demo | Tenant efímero + cuenta de solo lectura (ADR-014) *→ E-03: solo la cuenta de solo lectura; tenant efímero eliminado* |
| `r3-arquitectura-dotnet.md` §2.4, §2.7 | `TaxPeriod` Open→Filed por marca manual; *snapshot* al presentar | `TaxFiling` + cierre automático + bloqueos de periodo (ADR-003) |
| `r3-arquitectura-dotnet.md` §2.6, §2.10 | `xmin` como ETag de documentos fiscales | ETag = `revision_no` (ADR-010) |
| `r3-arquitectura-dotnet.md` O-qa-1 | `ReceivableAccount` con `FOR UPDATE` y comprobación síncrona sin bloqueo compartido | `pg_advisory_xact_lock(doc)` en cobro y revisión (ADR-010) |
| `r3-arquitectura-dotnet.md` §2.6 | Trigger "sin excepciones"; IP con plazo corto en la cadena | Excepción del rol de purga; `security_events` fuera de la cadena (ADR-010) |
| `r3-arquitectura-dotnet.md` O-legal-8 | `UNIQUE (tenant_id, external_number)` | `active_invoice_numbers` con ejercicio, liberable al anular (ADR-003, ADR-012) |
| `r3-arquitectura-dotnet.md` §2.7 | "Insertada en la misma transacción" sin mecanismo | Unidad de trabajo por petición (ADR-010) |
| `r3-arquitectura-dotnet.md` §2.9; `r3-fiscal.md` §2.9 | Al darse de baja: bloqueo hasta `retainUntil` | Exportación, gracia, devolución y supresión (ADR-011) |
| `r3-qa-fiabilidad.md` §2.7 | `ReceivableAccount` alimentada por el inbox; consumidores de outbox/inbox; `Idempotency-Key` persistida en IndexedDB | Sin inbox ni outbox; sin IndexedDB (ADR-008, ADR-013) |
| `r3-frontend-angular.md` §2.7 | "Crear proforma, solo si se aprueba" | Proformas fuera de M1 (ADR-002) |
| `r3-frontend-angular.md` §2.3, §2.6 | `isStale` en las cifras | Solo `calculatedAt` (cálculo bajo demanda, ADR-007) |
| `r3-fiscal.md` §2.6 | `noPresentados` = no marcados manualmente; Disponible en M1 | Periodos abiertos y no declarados; Disponible en M2 (ADR-005, ADR-006) |
| `r4-seleccion-coordinador.md` D-03, D-06, D-11, D-14 | Versiones originales | Versiones "bis" de R5 |

---

## Observaciones para el coordinador

Errores o tensiones detectados en R4/R5. **No los he corregido en silencio.** Se aplica el texto de R5 salvo que el coordinador decida otra cosa.

1. **HEIC en la lista cerrada (D-12 bis) frente a R5 S-02.** *→ Resuelta por R-01: HEIC excluido en M1.*
   - La auditoría técnica recomienda excluir HEIC en M1: su decodificación en .NET requiere libheif (LGPL) o Magick.NET, con patentes HEVC y mayor superficie de bombas de descompresión.
   - Recomiendo aceptar solo JPEG, PNG y PDF en M1 y usar `accept="image/jpeg,image/png,application/pdf"` en el frontend (iOS convierte al compartir; SUPUESTO, PENDIENTE de probar en dispositivo).
2. **Descarga por URL prefirmada (I-01) frente a R5 S-04.** *→ Resuelta por R-02: URL prefirmadas descartadas.*
   - Una URL prefirmada es un token *bearer* que sobrevive a la revocación de la sesión, del tenant y a la baja.
   - Como la subida ya pasa por la API y los ficheros son ≤ 15 MB, recomiendo que la descarga también pase por la API (`GET /documents/{id}/content`, autorizado por tenant, `Content-Disposition: attachment`, `nosniff`).
   - URL prefirmadas solo si una medición lo justifica, con TTL ≤ 60 s y nunca para el original.
3. **Demo con tenant efímero y subida libre (D-14 bis) frente a "nunca datos reales sin RLS" (D-09).** *→ Resuelta por R-03: sin subida de ficheros propios en la demo. Tenant efímero eliminado por E-03.*
   - Un visitante puede subir un ticket real con datos personales a una demo sin RLS ni EIPD. La regla no se puede garantizar con una política.
   - Recomiendo que la subida en la demo admita solo una **galería de ejemplos** (R5 S-01, opción 2), o que la demo cumpla la RLS si se mantiene la subida libre. El antivirus en la demo (ADR-012) consume RAM en un hosting barato (PLAUSIBLE).
4. **Antiforgery marcado como PENDIENTE en R5 (I-01).** La auditoría técnica S-03 lo da por CONFIRMADO con fuente en Microsoft Learn. El filtro explícito se exige en cualquier caso, así que la verificación no bloquea.
5. **Purga en la baja de cuenta (ADR-011).** El trigger de A-05 solo admite `DELETE` con `retain_until` vencido. La baja de D-11 bis exige suprimir antes. He añadido una segunda condición (tenant en `Closing` con la gracia vencida y sin obligación legal de Contelva) en `08-modelo-dominio-datos.md` §6. Debe validarla el jurista.
6. **Periodo bloqueado sin `TaxFiling` (D-06 bis).**
   - Al bloquearse por plazo, un trimestre sin declaración registrada deja de sumar en "Impuestos a apartar" aunque el usuario no haya presentado ni pagado (presentación tardía). La cifra principal podría infravalorar lo que se debe.
   - Propongo mostrarlo como "pendiente de registrar" con su estimación hasta que exista la `TaxFiling` o el usuario confirme que no aplica. Hay que validarlo con Fiscal y UX.
7. **CAPTCHA en la creación de la demo (D-14 bis).** *→ Resuelta por R-07: CAPTCHA de terceros descartado.* Un CAPTCHA de terceros (por ejemplo, de Google) transfiere datos del visitante fuera del EEE. Prefiero limitar por IP con `AddRateLimiter` y, si hace falta, un reto autoalojado. Lo decide Legal.
8. **Precisión numérica sin D-xx propio.** La he incluido en ADR-005 (importes `18,2`, precio y cantidad `18,6`, tipos `7,4`, según Fiscal R3 y QA O-qa-12).

---

## Resolución del coordinador sobre las observaciones de redacción (2026-10-23)

Esta sección **prevalece** sobre el texto de los ADR anteriores y sobre las resoluciones R-01..R-16 registradas aquí en los puntos que trata. Recoge las observaciones de los redactores de 04, 09, 11, 12, 13, 14, 16 y 17. Cada una se ha aceptado por su evidencia, no por consenso.

| # | Observación (origen) | Resolución | ADR afectado |
|---|---|---|---|
| R-01 | HEIC: licencias LGPL, patentes HEVC y bombas de descompresión (16 §1, 11, 12) | **Aceptada.** En M1 solo se admiten JPEG, PNG y PDF. El frontend usa `accept="image/jpeg,image/png,application/pdf"`. Que iOS convierta HEIC está PENDIENTE de probar en dispositivo; si no lo hace, se abre un spike de conversión en servidor antes de M2. | ADR-012 |
| R-02 | Las URL prefirmadas de descarga sobreviven a la revocación de la sesión (16 §2, 11, 12) | **Aceptada.** Descarga por la API (`GET /documents/{id}/content`, autorizada por tenant, `Content-Disposition: attachment`, `X-Content-Type-Options: nosniff`). Sin URL prefirmadas en el MVP. | ADR-012 |
| R-03 | Una demo con subida libre permite meter datos personales reales sin RLS (16 §3) | **Aceptada.** En la demo pública no se pueden subir ficheros propios: solo una **galería de documentos de ejemplo** sintéticos. Desaparecen el antivirus y el coste de RAM en la demo, aunque el antivirus sigue en M1 para cualquier entorno que acepte subidas. *→ E-03: antivirus en M2.* | ADR-014, ADR-009 |
| R-04 | El antiforgery estaba PENDIENTE en R5, pero la auditoría técnica lo confirma en Microsoft Learn (16 §4) | **Cerrada.** El filtro antiforgery explícito en endpoints que modifican datos es obligatorio en cualquier caso. | ADR-014 |
| R-05 | Purga anticipada al darse de baja la cuenta (16 §5) | **Aceptada provisionalmente:** segunda condición del trigger (tenant en `Closing` con la gracia vencida y sin obligación legal de conservar de Contelva). **[HUMANA · jurista]** antes de M2. | ADR-011 |
| R-06 | Un periodo bloqueado sin presentación registrada deja de sumar en "Impuestos a apartar" (09 §obs. 2, 16 §6) | **Aceptada.** Un periodo vencido sin `TaxFiling` sigue sumando con la etiqueta **"Fuera de plazo – pendiente de registrar"** hasta que exista la `TaxFiling` o el usuario indique que no aplica. Necesita un caso de prueba nuevo en la batería de `12` (pendiente de firma del asesor). | ADR-003, ADR-006 |
| R-07 | CAPTCHA de terceros en la demo: transferencia fuera del EEE y WCAG 3.3.8 (09, 16 §7) | **Aceptada.** Sin CAPTCHA de terceros: limitación por IP (`AddRateLimiter`) y cuotas por tenant efímero. *→ E-03: tenant efímero eliminado; queda la limitación por IP.* | ADR-014 |
| R-08 | La fecha de devengo por defecto era la de expedición; para servicios es la de prestación (17 §obs. 1, VERIFICADO) | **Aceptada.** `accrualDate` por defecto = fecha de la operación si consta en el documento; si no, la de expedición, con aviso cuando difieren de trimestre. | ADR-005 |
| R-09 | La autoliquidación rectificativa solo está verificada para el 303 (17 §obs. 2) | **Aceptada.** La corrección se modela **por modelo**. 303: autoliquidación rectificativa (VERIFICADO). 130: declaración complementaria si resulta más a ingresar, solicitud de rectificación en otro caso (VERIFICADO por Fiscal en las instrucciones del modelo, ver revisión fiscal al final de `04`). 115: PENDIENTE de confirmar con el asesor; la UI no nombra su vía de corrección hasta entonces. | ADR-003 |
| R-10 | Inversión del sujeto pasivo recibida: solo es neutra si el gasto es 100 % deducible; proveedores de fuera de la UE sin resolver (04, 09, 13) | **Aceptada.** En **M1-mínimo**, toda la inversión del sujeto pasivo recibida se bloquea con explicación. En **M1 completo**, solo proveedores UE con gasto 100 % afecto; afectación parcial y proveedores de fuera de la UE, bloqueados con explicación hasta M2. | ADR-004 |
| R-11 | Bloqueos adicionales (casilla 16 del 130, criterio de cobros y pagos, regla del 70 % al inicio) (13 §obs. 3, 17) | **Aceptada.** Se añaden a la lista cerrada de perfiles bloqueados o advertidos de ADR-004, con el detalle de `13-mvp-backlog.md`. | ADR-004 |
| R-12 | Nombre del concepto de declaración registrada (13 §obs. 6) | **Fijado:** `TaxFiling` (descartado `FiledReturn`). | ADR-003 |
| R-13 | Estimaciones distintas entre 13 y 14 (14 §obs. 1–3) | **Fijado:** las cifras oficiales son las de `13-mvp-backlog.md` (M1 558/824/1.227 h; M1-mínimo 455/677/1.029 h; M2 131/196/296 h; *→ recalculadas tras E-01..E-08: M1 509/773/1.182 h, M1-mínimo 406/626/984 h, M2 183/250/346 h*). `14` remite a `13`. Antes de implementar hay que comprobar que el antivirus no se cuenta dos veces entre M1 y M2. | ADR-016 |
| R-14 | Un solo humano no puede ser revisor independiente de sus propios cambios críticos (07 §4.3, 14 §obs. 5) | **[HUMANA].** Propuesta: revisión adversarial de dos agentes ciegos (lección 102/09) + espera de 24 h + revisión del asesor en los cambios de `Taxation`. Sigue sin ser independencia humana, y así se declara en el README del TFM. | ADR-016 |
| R-15 | Plazos en días: "4 días hábiles" frente a "4 días naturales excluidos sábados, domingos y festivos nacionales" (17 §obs. 3) | **Aceptada** la redacción literal de la norma; corregir donde aparezca. | — |
| R-16 | El fundamento de la supresión en la baja depende de si Contelva es encargado o responsable (04 §obs. 3) | **[HUMANA · jurista]**, en la EIPD. El resultado práctico (exportar, devolver y suprimir salvo obligación legal propia) no cambia. | ADR-011 |

---

## Enmiendas aprobadas tras el debate (2026-10-23)

Origen: síntesis final del proceso y decisiones humanas del 2026-10-23, consolidada en este registro. **Esta sección prevalece sobre todo lo anterior**, incluidos el texto de los ADR y la tabla R-01..R-16. El texto original de cada ADR se conserva con la anotación *→ Modificado por E-0x*.

Decisiones del propietario: objetivo **ambos, por fases** (M1 = demo del TFM con datos sintéticos; M2 = puerta de producción); asesor fiscal con presupuesto de **1.500–3.000 €**; capacidad de **15 h/semana**; E-01..E-08 aprobadas tal como figuran en el resultado del debate, con el criterio del moderador en E-03 (el *spike* de RLS se queda en el sprint 1).

| # | Enmienda | ADR afectado | Cambio |
|---|---|---|---|
| E-01 | Casos *golden* firmados como puerta de E7 | ADR-005 (y tabla índice) | ADR-005 pasa a **[HUMANA]**. La condición de entrada de E7 son los casos *golden* (303, 130 y reservas) firmados en papel por un asesor fiscal colegiado, contratado en la semana 1 con un presupuesto de 1.500–3.000 €. El mismo asesor hace la consulta escrita sobre SIF (ADR-001). El jurista y la EIPD se hacen antes de M2, con presupuesto por definir. |
| E-02 | Motor fiscal primero | ADR-016 | Orden de M1: sprint 0 (base reducida, CI, asesor, T-UX-1) → sprint 1 (*spike* de RLS, E1, E2) → **Hito A** (alta manual de gastos e ingresos, E7 tras la firma, E13 y recorrido E2E "gasto manual → 303/130 → Impuestos a apartar") → **punto de control** de seguir o recortar con la velocidad medida → E5a, E3, E4 reducido (~30 h: extractor simulado + QR), interfaz de Inicio y demo. Capacidad: 15 h/semana. Objetivo: ambos, por fases. Cifras en `13-mvp-backlog.md` §6–§7. |
| E-03 | Diferimientos a M2 | ADR-010, ADR-011, ADR-012, ADR-014 | Pasan a M2: antivirus y ADR de KMS (ADR-012); rol de purga y cadena hash segmentada (ADR-010, ADR-011); el **tenant efímero se elimina** y la demo usa solo la cuenta de solo lectura, restaurada cada noche (ADR-014). En M1 se mantienen solo inserción, ETag por revisión, idempotencia y unidad de trabajo. El *spike* de RLS (8 h) se queda en el sprint 1 (criterio del moderador). |
| E-04 | Origen "presentado por mi gestoría" | ADR-003 | `TaxFiling` admite el origen "presentado por mi gestoría", con resultado y fecha. Que baste para la casilla 05 del 130 queda **PENDIENTE** del asesor. |
| E-05 | ISP de fuera de la UE y estimación incompleta | ADR-004, R-10 | La ISP recibida de proveedores de fuera de la UE con gasto 100 % afecto se admite como caso *golden* pendiente de firma (M1 completo, igual que la ISP UE de R-10). Lo no soportado no computa y se muestra como "Estimación incompleta: N gastos no incluidos". |
| E-06 | Fusión parcial de módulos | ADR-007, ADR-006 | `Treasury` se integra en `Invoicing`, que absorbe cobros y cuentas por cobrar (comparten la invariante Σ cobros ≤ total bajo el bloqueo `doc`). Quedan **6 módulos** (`Accounts`, `Contacts`, `Invoicing`, `Expenses`, `Taxation`, `Notifications`) y **12 proyectos de producción**. La unidad de trabajo se mantiene. Se rechaza la fusión total en un `Ledger`. |
| E-07 | Validación con usuarios en paralelo | ADR-006, ADR-015 | T-UX-1 se hace en paralelo al Hito A. Sus resultados son condición para cerrar E1/E8 y para iniciar E5a y la interfaz de Inicio. |
| E-08 | Decisiones humanas previas | ADR-016, R-14 | **Decidido:** objetivo (ambos, por fases) y presupuesto del asesor (1.500–3.000 €). **Pendiente [HUMANA]:** las horas reales confirmadas en la práctica (se medirán en el punto de control del Hito A) y R-14 (política de revisión sin revisor humano independiente). |
