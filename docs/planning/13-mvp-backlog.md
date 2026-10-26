# 13 · Backlog del MVP

> Proyecto: **Contelva**. Fase: planificación (sin código). Fecha: 2026-10-23.
> Autor: producto-benchmark (comité). Estado: **pendiente de aprobación humana**.
> Fuentes de planificación: decisiones vigentes y trazabilidad en `16-decisiones-arquitectonicas.md`; fuentes externas verificadas en `17-referencias-verificadas.md`.

> **Estado y navegación:** la [entrada del proyecto](../../README.md) explica cómo leer la documentación. Este backlog sigue pendiente de aprobación humana en conjunto; las enmiendas E-01..E-08 señaladas abajo son decisiones aprobadas que prevalecen sobre el texto anterior en caso de conflicto, no una aprobación global del backlog ni evidencia de implementación.

**Marcas de origen:**
- **[TFM]** requisito del Trabajo Final.
- **[PM]** prompt maestro.
- **[REC]** recomendación del comité.
- **[HUMANA]** requiere aprobación.

**Hallazgos de auditoría:** `FL-A-xx` (`r5-auditoria-fiscal-legal.md`) y `T-xx` (`r5-auditoria-tecnica.md`).

**Casos de prueba:** `TC-xx` es la batería fiscal de `r3-fiscal.md`, que sigue en **borrador** hasta que la firme un asesor colegiado. La batería consolidada está en `12-seguridad-y-pruebas.md`.

> **Enmiendas aprobadas (2026-10-23):** este documento incorpora E-01..E-08 de `16-decisiones-arquitectonicas.md` (sección final "Enmiendas aprobadas tras el debate"), que prevalecen sobre el texto anterior. Capacidad decidida: **15 h/semana**. Objetivo: **ambos, por fases** (M1 = demo del TFM con datos sintéticos; M2 = puerta de producción).

**Hitos y cortes:**
- **Hito A** = núcleo fiscal de punta a punta dentro de M1 (E-02), seguido de un punto de control.
- **M1** = demo del TFM.
- **M1-mín** = corte mínimo para entregar el TFM.
- **M1.5** = lo que completa M1 tras el corte mínimo.
- **M2** = puerta de producción, antes del primer dato real.
- **F2** = fase 2.

---

## 1. Alcance: de las 10 prioridades del prompt maestro al MVP

| # [PM] | Prioridad original | Decisión | Qué cambia y por qué |
|---|---|---|---|
| 1 | Configuración del autónomo | **MVP (M1)** | Se añade un **bloqueo explícito** de los perfiles no soportados (ADR-004) y de los casos que el motor calcularía mal: casilla 16 del 130, criterio de cobros y pagos (FL-A-28) e inicio de actividad (FL-A-15, A-29). Un NIF = un *tenant* (FL-A-10). |
| 2 | Clientes y proveedores | **MVP (M1)** | Sin cambios de fondo. Validación del NIF por algoritmo; los servicios de la AEAT y VIES quedan para después. |
| 3 | Facturación (condicionada al cumplimiento) | **Cambia: registro de facturas emitidas en otro sistema (M1). Emisión: F2** | ADR-001 opción (c). Emitir convierte a Contelva en SIF, y la obligación del productor ya es exigible (`r1-legal`; sanción del art. 201 bis LGT). Registrar reduce el riesgo pero no lo elimina (`r5` D-01 bis). Por eso se exige adjunto o sistema de origen, número libre y ningún PDF de factura. Presupuestos y proformas: fuera (ADR-002). |
| 4 | Captura y registro de gastos | **MVP (M1)** | Se sube el **original sin compresión** (ADR-012). El antivirus pasa a M2 (E-03): en M1 solo hay datos sintéticos y la demo no admite subidas propias (R-03). Aviso de conservar el papel: no hay digitalización certificada. |
| 5 | OCR con revisión humana | **MVP (M1), con extractor simulado en la demo** | Un único extractor. El proveedor de producción se decide en M2 mediante *benchmark* con una alternativa europea. Nada computa sin confirmación del usuario. |
| 6 | Cobros y pagos | **MVP (M1)** | Cobros parciales con `Idempotency-Key` y bloqueo por documento (`r5` D-10 bis). Devoluciones y abonos al cliente en M1.5 (FL-A-23). |
| 7 | IVA estimado con reglas validadas | **MVP (M1): 303 + 130 + reservas + declaraciones registradas (`TaxFiling`)** | Se amplía con el cierre de periodos y lo declarado (ADR-003, según `r5` D-03 bis). Tras E-01, los casos *golden* firmados en papel por un asesor colegiado son **condición de entrada de E7** (asesor contratado en la semana 1). |
| 8 | Dashboard | **MVP (M1): "Impuestos a apartar" + "Cobrado neto del trimestre"** | "Disponible para ti" pasa a M2 (ADR-006, según `r5` D-06 bis): sin banca, el saldo se queda viejo (FL-A-07). |
| 9 | Exportaciones | **CSV en M1; Excel y ZIP en M2** | La palabra "libros oficiales" está prohibida (FL §3). La importación CSV de facturas emitidas va a M1.5 o M2 (FL-A-25). |
| 10 | Seguridad, auditoría y pruebas | **Se reparte entre M1 y M2** | M1: solo inserción, ETag por revisión, idempotencia, unidad de trabajo, auditoría, aislamiento de *tenant* con tests, *gates* de calidad. M2 (E-03): antivirus, ADR de KMS, rol de purga, cadena hash segmentada, RLS (salvo que el *spike* la adelante), MFA obligatoria, KMS/WORM/restauración, EIPD. Las pruebas van **dentro de cada épica** (`r3-qa`). |

### 1.1 Tabla MVP / posterior / fuera

| Funcionalidad | MoSCoW | Hito |
|---|---|---|
| *Onboarding* con perfil fiscal y bloqueos; NIF único | Must | M1-mín |
| Contactos con validación de NIF | Must | M1-mín |
| Registrar factura emitida: manual y PDF + QR | Must | M1-mín |
| Registrar factura emitida: OCR del desglose | Must | M1.5 |
| Revisión de transcripción, rectificativa (por diferencias y por sustitución) y anulación registradas | Must | M1-mín |
| Duplicados normalizados de facturas registradas | Must | M1-mín |
| Gastos con original, SHA-256, tipos completos, ticket sin NIF y % de afectación (antivirus en M2, E-03) | Must | M1-mín |
| ISP recibida de la UE; proveedor en criterio de caja; retenciones practicadas (115) | Must (ADR-004) | M1.5 (en M1-mín, bloqueadas con explicación) **[HUMANA]** |
| OCR: cola, extractor simulado, QR local, revisión de 4 campos (adaptador real con bandera en M2, E-02) | Must | M1-mín |
| OCR: conjunto de datos v1 (~100) y arnés de métricas | Must | M1.5 (en M1-mín, ~50 documentos) |
| Cobros y pagos; "Te deben"; recordatorio por `mailto:` | Must | M1-mín |
| Devoluciones y abonos al cliente | Should | M1.5 |
| Motor 303/130, reservas, reglas como datos versionados, calendario | Must | M1-mín |
| Colchón de la Renta a elegir (20/25/30 %) | Should | M1.5 (en M1-mín, fijo al 20 %) |
| Estimación directa simplificada (5 % de difícil justificación) | Must (ADR-004) | M1.5 (en M1-mín, solo directa normal) **[HUMANA]** |
| `TaxFiling` (incluido el origen "presentado por mi gestoría", E-04), cierre automático, aviso de diferencias | Must (no recortable) | M1-mín |
| "Estimación incompleta: N gastos no incluidos" para lo no soportado (E-05) | Must | M1-mín |
| Inicio: "Impuestos a apartar", próximo plazo, bandeja de 3 tareas, explicación del cálculo | Must | M1-mín |
| Exportación CSV de libros | Must | M1-mín |
| Demo: cuenta de solo lectura restaurada cada noche (el *tenant* efímero se elimina de M1, E-03) | Must [TFM] | M1-mín |
| "Disponible para ti" (saldo declarado, caducidad, pago pendiente al presentar) | Should | M2 |
| RLS, MFA obligatoria y *step-up*, KMS/WORM/PITR/restauración, ZAP, Sentry en la UE | Must para producción | M2 (RLS en M1 si el *spike* pasa, ADR-009) |
| EIPD, contrato de encargo, aviso legal y condiciones, consulta a la AEAT, casos firmados, revisión por jurista | Must para producción | M2 |
| *Benchmark* de OCR y conjunto de datos de 200–300 documentos; proveedor de producción | Must para producción | M2 |
| Importación CSV de emitidas; exportación Excel y ZIP; email de plazos | Should | M2 |
| ISP de proveedores de fuera de la UE con importe en EUR y gasto 100 % afecto (FL-A-22, E-05; caso *golden* pendiente de firma) | Should | M1.5 (afectación parcial: M2) |
| Antivirus, ADR de KMS, rol de purga, cadena hash segmentada, adaptador OCR real, navegación adaptativa (E-03, recortes de §6) | Must para producción | M2 |
| Presupuestos y proformas | Could | Reevaluar tras M2 (ADR-002) |
| Recepción de facturas electrónicas UBL/Facturae | Should | F2 (prioridad 1 tras M2) |
| Emisión convergente VERI*FACTU o sucesor + UBL/SPFE (propia o mediante proveedor) | — | F2 (primer semestre de 2028) |
| Actividad exenta y prorrata | — | F2 (primera ampliación de perfil) |
| Conciliación bancaria PSD2; acceso multi-*tenant* de gestorías; *push*; cola offline; *service worker*; i18n | Won't (MVP) | F2 |
| Presentación de modelos; Renta; 111/115/347/349 como modelos; módulos; recargo de equivalencia; forales; Canarias; sociedades; empleados | Won't | Fuera |

---

## 2. Épicas por hito

| Épica | Módulo propietario | Contenido | Hito |
|---|---|---|---|
| **E0** Fundaciones de *backend* | `BuildingBlocks`, `Accounts` | Identity con *cookie*, *tenant*, auditoría, almacenamiento, cola `jobs` con *lease*, unidad de trabajo por petición, despliegue | M1 |
| **E0-FE** *Shell*, capa `ui/` y cliente OpenAPI | web | Navegación adaptativa, componentes `MoneyAmount`, `MoneyInput`, `ConfidenceField` y `DocumentViewer`, Orval | M1 |
| **E1** *Onboarding* y perfil fiscal | `Accounts` | Perfil, bloqueos, inicio de actividad, RETA, colchón | M1 |
| **E2** Contactos | `Contacts` | Clientes y proveedores | M1 |
| **E3** Gastos y documentos | `Expenses` | Subida endurecida, gasto, deducibilidad, ISP, criterio de caja, duplicados | M1 |
| **E4** OCR | `Expenses` (puerto `IDocumentDataExtractor`) | *Pipeline*, extractor simulado, QR, revisión, conjunto de datos (adaptador real en M2, E-02) | M1 / M2 |
| **E5a** Ingresos registrados | `Invoicing` | Registro, revisiones, rectificativas, anulación, duplicados | M1 |
| **E6** Cobros y pagos | `Invoicing` (absorbe `Treasury`, E-06) | Cobros, pagos, "Te deben", devoluciones | M1 |
| **E7** Motor fiscal | `Taxation` | Reglas, 303, 130, reservas, calendario, validador | M1 |
| **E13** Cierre y declaraciones | `Taxation` | `TaxFiling`, cierre automático, aviso de diferencias, bloqueos asesores | M1 |
| **E8** Inicio (dashboard) | `Invoicing` (compone) + web | "Impuestos a apartar", bandeja, explicación | M1 |
| **E9** Exportaciones | `Taxation` | CSV de libros | M1 |
| **E10** Infraestructura de calidad | transversal | CI, Testcontainers, ArchUnitNET, *golden*, PBT, E2E + axe, *gates* | M1 |
| **E11** Demo y entregables del TFM | `Accounts`, web | Cuenta de solo lectura restaurada cada noche (sin *tenant* efímero, E-03), README, *slides*, vídeo | M1 |
| **E12** UX | web | Diseño, entrevistas, tests con usuarios, auditoría de accesibilidad | M1 |
| **E-M2** Puerta de producción | transversal | Ver §6.2 | M2 |
| **F2-x** | varios | Ver §6.3 | F2 |

---

## 3. Historias de usuario

Formato: **ID · módulo · corte · dependencias**, historia en una línea y criterios Dado / Cuando / Entonces. Cada criterio es verificable con un test automático salvo que se indique "manual".

### E1 · *Onboarding* y perfil fiscal (`Accounts`)

**US-01 · Accounts · M1-mín · E0**
Como autónomo quiero darme de alta con mi NIF para tener mi espacio privado.
- Dado un NIF ya asociado a otro *tenant*, cuando intento darme de alta con él, entonces el sistema lo rechaza con el mensaje "Este NIF ya tiene una cuenta" y no crea el *tenant* (FL-A-10).
- Dado un NIF con dígito de control incorrecto, cuando lo envío, entonces veo un error accionable y no se crea la cuenta.

**US-02 · Accounts · M1-mín · US-01**
Como autónomo quiero responder unas preguntas sobre mi actividad para que Contelva me diga si puede ayudarme.
- Dado que elijo módulos, recargo de equivalencia, REAGP, prorrata, actividad exenta, criterio de caja como emisor, domicilio en Canarias, Ceuta, Melilla o territorio foral, sociedad o empleados, cuando avanzo, entonces veo "Contelva aún no soporta tu caso" con la causa y **no** se calcula ninguna estimación (FIS-TC-19).
- Dado que declaro que aplico la deducción por vivienda del 130 (casilla 16) o el criterio de cobros y pagos en el IRPF, cuando avanzo, entonces el alta queda bloqueada con explicación (FL-A-28).
- Dado un perfil soportado, cuando termino, entonces el perfil queda guardado con su fecha de efecto y la versión de las reglas.

**US-03 · Accounts · M1-mín · US-02**
Como autónomo nuevo quiero indicar cuándo empecé para que se apliquen la retención del 7 %, la minoración y la regla del 70 % que me corresponden.
- Dado un alta en el ejercicio en curso, cuando la registro, entonces `fiscalStartPeriod` impide crear reservas de trimestres anteriores al alta (FL-A-17).
- Dado el año de inicio o alguno de los dos siguientes y sin actividad el año anterior, cuando el perfil se guarda, entonces el 7 % se ofrece como valor por defecto en las facturas registradas y se recuerda que hay que comunicarlo al pagador (F-IRPF-01).
- Dado el primer año de actividad, cuando se calcula la obligación del 130, entonces se pregunta por el porcentaje de ingresos con retención del periodo (FL-A-29, FIS-TC-10b, PLAUSIBLE: validar con un asesor).

**US-04 · Accounts · M1-mín · US-02**
Como autónomo quiero configurar mi cuota de autónomos para que aparezca como próximo pago.
- Dada una cuota mensual configurada y no registrada como pago en el mes, cuando consulto Inicio, entonces aparece como "próximo pago" y **no** se resta dos veces si ya está registrada (FIS-TC-30 corregido: 4.900 / 4.950).

**US-05 · Accounts · M1.5 (M1-mín: fijo al 20 %) · US-02**
Como autónomo no obligado al 130 quiero elegir un colchón para la Renta (20, 25 o 30 %).
- Dado el colchón al 25 % con un rendimiento neto acumulado de 10.000 y retenciones de 1.500, cuando se calcula la reserva, entonces la reserva de IRPF es 1.000,00 (FIS-TC-32).
- Dado el 1 de enero, cuando cambia el año, entonces el colchón del ejercicio anterior **persiste** hasta que registro su Renta (`r5` D-05 bis, FL-A-05).

### E2 · Contactos (`Contacts`)

**US-06 · Contacts · M1-mín · E0**
Como autónomo quiero dar de alta clientes y proveedores indicando si son empresa o particular.
- Dado un cliente particular, cuando registro una factura emitida para él, entonces la retención por defecto es 0 y no puede aplicarse (FIS-TC-03).
- Dado un NIF, NIE o CIF inválido, cuando guardo, entonces se rechaza sin intentar corregirlo automáticamente.
- Dado un intento de referenciar un contacto de otro *tenant* por ID, cuando guardo cualquier documento, entonces la API responde 404 (T-A09, BOLA en escritura).

**US-07 · Contacts · M1.5 · US-06, US-24**
Como autónomo quiero que un proveedor nuevo leído por el OCR se cree sin volver a teclearlo.
- Dado un NIF de emisor que no existe entre mis contactos, cuando confirmo el gasto, entonces se me propone crear el proveedor con los datos leídos (WCAG 3.3.7).

### E5a · Ingresos registrados (`Invoicing`)

**US-08 · Invoicing · M1-mín · US-06**
Como autónomo quiero registrar una factura que emití en otro programa para que cuente en mi IVA y mi IRPF.
- Dado el formulario, cuando guardo sin adjunto **ni** sistema de origen, entonces se rechaza (`r5` D-01 bis).
- Dado cualquier pantalla, cuando busco acciones, entonces **no** existe "Emitir", el número de factura nunca se sugiere ni se autoincrementa, y no se genera ningún PDF de factura (test E2E + revisión de *copy*).
- Dada una factura con base 1.000, IVA 21 % y retención 15 %, cuando la registro, entonces quedan guardados los importes **tal como aparecen en el documento**, `issueDate` y `accrualDate` (por defecto la fecha de la operación si consta en el documento; si no, la de expedición, con aviso cuando caen en trimestres distintos; editable), con trimestre asignado por devengo (R-08).

**US-09 · Invoicing · M1-mín (OCR del desglose: M1.5) · US-08, US-26**
Como autónomo quiero subir el PDF de mi factura y que se rellene solo.
- Dado un PDF con QR VERI*FACTU, cuando se procesa, entonces NIF, número, fecha y `qrTotal` se rellenan con origen `FiscalQr`, y `qrTotal` **no** se valida contra `payableTotal` (FL-A-20, PLAUSIBLE).
- Dado un PDF sin QR, cuando se procesa, entonces se ofrece la entrada manual con el PDF adjunto como prueba.

**US-10 · Invoicing · M1-mín · US-08**
Como autónomo no quiero registrar dos veces la misma factura.
- Dados un número normalizado (sin espacios, separadores ni ceros a la izquierda), un NIF emisor y un ejercicio ya registrados, cuando registro otra con esos datos, entonces se **bloquea** salvo que pulse "Es otra factura", y esa decisión queda auditada (`r5` D-12 bis, FL-A-13).

**US-11 · Invoicing · M1-mín · US-08, US-43**
Como autónomo quiero corregir un error de transcripción.
- Dado un periodo abierto, cuando corrijo un importe, entonces se crea una **nueva revisión** con motivo obligatorio, la anterior se conserva y ninguna fila se sobrescribe (ADR-003).
- Dados dos usuarios que corrigen la misma revisión, cuando el segundo guarda con un `If-Match` desactualizado, entonces recibe 412 (ETag = número de revisión, `r5` D-10 bis).
- Dado un periodo **bloqueado**, cuando intento corregir, entonces solo se ofrecen la rectificativa o la anulación registradas.

**US-12 · Invoicing · M1-mín · US-08**
Como autónomo quiero registrar una factura rectificativa que recibió mi cliente.
- Dada una rectificativa **por diferencias** con base −200, cuando la registro, entonces la cuota es −42, la retención −30 y el total −212, y la original queda intacta y referenciada (FIS-TC-13).
- Dada una rectificativa **por sustitución** de una factura de 462, cuando la registro con 252, entonces el efecto neto en la estimación es 252, no 462 + 252 (FL-A-03).

**US-13 · Invoicing · M1-mín · US-08**
Como autónomo quiero anular un registro equivocado.
- Dada una factura registrada, cuando la anulo con motivo, entonces se crea un registro de anulación, la original permanece consultable y deja de computar desde la fecha de la anulación.

### E3 · Gastos y documentos (`Expenses`)

**US-14 · Expenses · M1-mín · E0**
Como autónomo quiero subir el ticket original sin perder calidad.
- Dado un fichero que no es JPEG, PNG ni PDF según sus *magic bytes* (HEIC excluido en M1, R-01), o que supera 15 MB o el límite de píxeles, cuando lo subo, entonces se rechaza con un mensaje claro.
- ~~Dado un fichero con firma de malware, cuando se analiza, entonces se rechaza y no se almacena (antivirus en M1, `r5` D-12 bis).~~ *→ Diferido a M2 por E-03.*
- Dado un fichero válido, cuando se sube por *multipart* a la API, entonces se guarda el original cifrado, el servidor calcula SHA-256 y una resubida idéntica con la misma `Idempotency-Key` no crea un duplicado.

**US-15 · Expenses · M1-mín · US-14**
Como autónomo quiero registrar un gasto sin ticket con dos campos.
- Dado un proveedor habitual, cuando introduzco solo el importe y el proveedor, entonces la fecha (hoy), el tipo de IVA y la categoría se heredan del último uso, y todo es editable.

**US-16 · Expenses · M1-mín · US-14**
Como autónomo quiero saber si el IVA de un ticket es deducible.
- Dado un ticket simplificado sin mi NIF, cuando lo confirmo, entonces el IVA deducible es 0 %, el gasto computa en el IRPF y veo "Ticket sin tus datos: su IVA no se deduce. [Cómo pedir factura]" (FIS-TC-07, F-FAC-02).
- Dado combustible de un turismo con cuota de 21,00, cuando lo confirmo, entonces el IVA deducible es 10,50 (50 %) (FIS-TC-07).

**US-17 · Expenses · M1-mín · US-14**
Como autónomo quiero registrar gastos a cualquier tipo de IVA.
- Dado un documento con bases al 10 % y al 21 %, cuando lo registro, entonces se guardan las cuotas tal como aparecen; si la diferencia con el recálculo supera `max(0,01 €; 0,005 € × nº de líneas)` por tipo, se muestra un **aviso** que no bloquea, generado por el validador de `Taxation` (ADR-012).

**US-18 · Expenses · M1.5 (M1-mín: bloqueado con explicación) · US-17**
Como autónomo quiero registrar una factura de un proveedor de la UE sin IVA.
- Dado un gasto de un proveedor UE marcado `reverseChargeReceived` con un 100 % de afectación, cuando se estima el 303, entonces la cuota se suma a devengado y a deducible, y el aviso dice "neutro si el gasto es 100 % deducible" (FL-A-22).
- Dado un 50 % de afectación, cuando intento registrarlo, entonces se bloquea con explicación hasta M2 (R-10, FIS-TC-43).
- Dada la ISP de un proveedor de fuera de la UE con un 100 % de afectación, cuando se estima el 303, entonces se trata como la ISP UE (caso *golden* pendiente de firma del asesor, E-05); con afectación parcial se bloquea con explicación hasta M2.
- Dado un gasto no soportado, cuando se estima, entonces no computa y la estimación muestra "Estimación incompleta: N gastos no incluidos" (E-05).

**US-19 · Expenses · M1.5 (M1-mín: bloqueado) · US-17, US-31**
Como autónomo quiero que el IVA de un proveedor en criterio de caja se deduzca cuando pago.
- Dada una factura de un proveedor en RECC del 1T pagada en el 2T, cuando se estima, entonces el IVA se deduce en el 2T (FIS-TC-21).
- Dado un pago parcial, cuando se estima, entonces se deduce la parte proporcional (FL-A-16, PLAUSIBLE).

**US-20 · Expenses · M1-mín · US-14**
Como autónomo no quiero duplicar gastos.
- Dado un SHA-256 idéntico, cuando subo, entonces se bloquea.
- Dados el mismo NIF, número y total (o NIF, fecha y total), cuando reviso, entonces veo un aviso "Parece que ya lo registraste" antes de confirmar (`r5` D-12 bis).

**US-21 · Expenses · M1-mín · US-14**
Como autónomo quiero saber que debo conservar el papel.
- Dada una subida de foto, cuando termina, entonces veo "Guarda el ticket en papel"; el texto "tira tus tickets" no existe en la aplicación (test de *copy*).

**US-22 · Expenses · M1-mín · US-17**
Como autónomo quiero que un gasto confirmado no cambie en silencio.
- Dado un gasto confirmado, cuando intento editarlo, entonces se ofrece una nueva revisión con motivo (periodo abierto) o un ajuste posterior (periodo bloqueado). Un `UPDATE` directo con el rol de la aplicación falla con SQLSTATE `42501` (ADR-010).

### E4 · OCR (`Expenses`)

**US-23 · Expenses · M1-mín · E0, US-14**
Como autónomo quiero que mi ticket se lea en segundo plano sin bloquearme.
- Dado un documento subido, cuando se encola en `jobs` con *lease*, entonces un trabajador lo procesa. Un *lease* caducado se recupera y, tras `max_attempts`, el trabajo pasa a `dead` y queda visible en el tablero (`r5` D-08 bis).
- Dado el proveedor caído, cuando falla, entonces el gasto queda en `PendingExtraction` y puedo completarlo a mano en ese momento, sin perder la foto.

**US-24 · Expenses · M1-mín · US-23**
Como autónomo quiero revisar solo lo dudoso.
- Dado un resultado de extracción, cuando abro la revisión, entonces veo 4 campos (proveedor, fecha, total, IVA). Los campos de baja confianza o que no pasan validación se resaltan con icono, texto y borde, y el foco va al primero.
- Dado un gasto extraído **sin confirmar**, cuando se calcula la estimación, entonces no computa (FIS-TC-34).

**US-25 · Expenses · M1-mín · US-23**
Como visitante de la demo quiero probar el OCR sin enviar datos a terceros.
- Dado el entorno `demo`, cuando subo un ticket de la galería sintética, entonces responde `FakeDocumentDataExtractor` con una respuesta grabada y no hay ninguna llamada de red a un proveedor.

**US-26 · Expenses · M1-mín · US-23**
Como autónomo quiero que el QR fiscal se lea sin depender de un servicio externo.
- Dada una imagen o PDF con QR VERI*FACTU válido, cuando se decodifica localmente, entonces NIF, número, fecha y total se fijan con confianza 1,0. Si discrepan del OCR, prevalece el QR.

**US-27 · Expenses · M1-mín (adaptador) · US-23**
Como responsable del producto quiero un adaptador real activable por bandera.
- Dada la bandera desactivada, cuando se procesa, entonces se usa `FakeDocumentDataExtractor`.
- Dada la bandera activada con cuota diaria N, cuando se supera N, entonces los nuevos documentos quedan en `PendingExtraction`.
- El texto del documento se trata como no confiable: la salida se valida contra un esquema y una salida inválida va a revisión manual (test con un ticket adversarial).

**US-28 · Expenses · M1.5 (M1-mín: ~50 documentos) · US-27**
Como equipo quiero medir la extracción con un conjunto de datos etiquetado.
- Dado el conjunto de datos v1 (~100 documentos sintéticos o con consentimiento), cuando se ejecuta el arnés, entonces se informa `extraction_accuracy_<campo>` y la tasa de errores con confianza alta, y el resultado queda versionado. Los umbrales provisionales están en §8.

### E6 · Cobros y pagos (`Invoicing`, antes `Treasury`; E-06)

**US-29 · Invoicing · M1-mín · US-08**
Como autónomo quiero marcar una factura como cobrada, total o parcialmente.
- Dado un total vigente de 1.060, cuando registro un cobro de 600 y después otro de 460, entonces queda cobrada. Un tercer cobro se rechaza (Σ cobros ≤ total vigente, verificado bajo `pg_advisory_xact_lock(tenant, document)`).
- Dados dos POST con la misma `Idempotency-Key`, cuando se ejecutan a la vez, entonces se registra un único cobro y ambas respuestas son idénticas.
- Dados un cobro y una revisión que baja el total, ejecutados a la vez, cuando ambos terminan, entonces la invariante se mantiene (T-A02).

**US-30 · Invoicing · M1-mín · US-29**
Como autónomo quiero ver quién me debe, ordenado por antigüedad.
- Dadas facturas vencidas y por vencer, cuando abro "Te deben", entonces aparecen ordenadas por días de vencimiento, con el estado en texto ("Vencida hace 45 días") y el importe a recibir tras la retención.

**US-31 · Invoicing · M1-mín · US-17**
Como autónomo quiero registrar el pago de un gasto.
- Dado un gasto confirmado, cuando registro su pago con fecha, entonces cuenta en "pagos" y, si el proveedor está en criterio de caja, fija la fecha de deducción.

**US-32 · Invoicing · M1-mín · US-30**
Como autónomo quiero reclamar un cobro desde mi propio correo.
- Dada una factura vencida, cuando pulso "Reclamar", entonces se abre `mailto:` con una plantilla editable y Contelva no envía nada.

**US-33 · Invoicing · M1.5 · US-29**
Como autónomo quiero registrar una devolución o un abono a un cliente.
- Dado un cobro de 1.060 y una devolución de 200, cuando la registro, entonces el pendiente se recalcula sin modificar el cobro original (FL-A-23, PLAUSIBLE).

### E7 · Motor fiscal (`Taxation`)

**US-34 · Taxation · M1-mín · E10**
Como equipo quiero que las reglas fiscales sean datos versionados en el repositorio.
- Dada una regla con `validFrom`, `validTo`, `scope` (devengo o ejercicio, FL-A-19) y `sourceUrl`, cuando cambia en un PR sin un caso *golden* asociado, entonces CI falla (*job* `fiscal-change-without-case`).
- Dada una operación del 15/07/2026 y una regla de electricidad al 10 % con `validTo` 30/06/2026, cuando se calcula, entonces se aplica el 21 % (FIS-TC-24).
- No existe ninguna vía de edición en caliente en producción.

**US-35 · Taxation · M1-mín · US-08, US-17, US-34**
Como autónomo quiero ver cuánto IVA pagaré este trimestre y de dónde sale.
- Dados los datos de FIS-TC-07, cuando se estima el 303, entonces el resultado es 1.879,50, con desglose enlazado a cada documento y la sección "No incluye todavía" (tickets sin confirmar, documentos en revisión).
- Dado un 1T de −290 y un 2T de +900, cuando se estima el 2T, entonces el resultado es 610 (FIS-TC-08), y la compensación procede de lo **declarado** en el 1T si existe `TaxFiling` (`r5` D-03 bis).
- Dado un 4T negativo, cuando el usuario elige "devolución", entonces no se arrastra al 1T siguiente (FL-A-04).

**US-36 · Taxation · M1-mín (solo directa normal) / M1.5 (directa simplificada) · US-35**
Como autónomo quiero ver mi pago fraccionado del 130 estimado.
- Dados los datos de FIS-TC-09, FIS-TC-09b y FIS-TC-09c, cuando se estima, entonces los resultados son 600,00 / 500,00, 300,00 y 0,00.
- Dado un 70 % o más de ingresos con retención el año anterior, cuando se estima, entonces el estado es "no obligado al 130" y se usa el colchón (FIS-TC-10).
- La casilla 05 (pagos fraccionados de trimestres anteriores) se alimenta de `TaxFiling`, no de un recálculo (`r5` D-03 bis).

**US-37 · Taxation · M1-mín · US-35, US-36**
Como autónomo quiero saber cuánto apartar.
- Dados FIS-TC-25 a FIS-TC-34 (corregidos según `r5`), cuando se calculan las reservas, entonces "Impuestos a apartar" suma los periodos **no bloqueados ni declarados** y, además, los vencidos sin `TaxFiling` con la etiqueta "Fuera de plazo – pendiente de registrar" hasta que exista la `TaxFiling` o el usuario indique que no aplica (R-06, FIS-TC-49), la reserva de IVA es ≥ 0 por trimestre y ningún pago se resta dos veces (invariantes PBT).
- Dado un periodo declarado y no cargado, cuando consulto, entonces aparece como "pendiente de pago" hasta su fecha de cargo (`r5` D-06 bis).

**US-38 · Taxation · M1-mín · US-34**
Como autónomo quiero un calendario de plazos fiable.
- Dado el calendario versionado, cuando se muestra el plazo del 4T, entonces dice "del 1 al 30 de enero"; ninguna fecha está escrita a mano en los textos de la interfaz.

### E13 · Cierre de periodos y declaraciones (`Taxation`)

**US-39 · Taxation · M1-mín · US-35, US-36**
Como autónomo quiero registrar lo que presenté (303, 130, 115) para que Contelva no lo reescriba.
- Dado un borrador aceptado, importes tecleados o el origen "presentado por mi gestoría" (resultado y fecha, E-04; que baste para la casilla 05 del 130 está PENDIENTE del asesor), cuando registro la presentación de un modelo y periodo, entonces se crea un `TaxFiling` inmutable con casillas clave, fecha y origen, y un **pago pendiente** por el importe.
- Dado un error en lo registrado, cuando lo corrijo, entonces se crea un `TaxFiling` rectificativo vinculado; el original no cambia.

**US-40 · Taxation · M1-mín · US-39**
Como autónomo quiero que un trimestre se cierre solo al vencer el plazo.
- Dado el día siguiente al fin del plazo de un modelo, cuando corre el trabajo de cierre, entonces ese (modelo, periodo) queda **bloqueado**. No existe desbloqueo en el MVP: reabrir exige registrar la corrección que corresponda al modelo (R-09): autoliquidación rectificativa en el 303; declaración complementaria si resulta más a ingresar, o solicitud de rectificación en otro caso, en el 130; en el 115 la UI no nombra la vía hasta que la confirme el asesor.

**US-41 · Taxation · M1-mín · US-40**
Como autónomo quiero que se me avise si algo cambia después de presentar.
- Dado un periodo bloqueado con `TaxFiling`, cuando registro una factura con devengo en ese periodo, entonces se marca como *ajuste posterior*, aparece el aviso "Tus datos de 2T han cambiado desde que lo presentaste: diferencia +200 €. Puede que necesites una autoliquidación rectificativa" (texto del 303; en el 130 y el 115 la vía sigue R-09) y el `TaxFiling` no cambia (FL-A-01, FL-A-02).

**US-42 · Taxation · M1-mín · US-39**
Como equipo quiero que registrar una presentación y modificar documentos no se pisen.
- Dados un registro de presentación y una revisión de un documento del mismo periodo, ejecutados a la vez, cuando ambos toman `pg_advisory_xact_lock(tenant, period)`, entonces uno espera al otro.
- Dado un cambio de fecha que mueve un documento de periodo, cuando se valida, entonces se comprueban **el periodo anterior y el nuevo** (T-A01).

### E8 · Inicio (`Invoicing` compone, web presenta)

**US-43 · Invoicing + web · M1-mín · US-37, US-30**
Como autónomo quiero ver de un vistazo qué apartar y qué me deben.
- Dado un *tenant* con datos, cuando abro Inicio, entonces veo, en este orden: "Impuestos a apartar (estimado)", "Cobrado neto del trimestre", el próximo plazo, "Te deben" y una bandeja con un máximo de 3 tareas.
- La cifra "Disponible para ti" **no** aparece en M1.
- Toda cifra fiscal lleva "estimado" y la fecha de cálculo.

**US-44 · Taxation + web · M1-mín · US-43**
Como autónomo quiero saber de dónde sale cada cifra.
- Dada una cifra de Inicio, cuando pulso "¿De dónde sale?", entonces veo los componentes, los documentos enlazados, lo excluido y la **versión de las reglas** aplicada, que queda registrada como prueba de diligencia (FL §3).

### E9 · Exportaciones (`Taxation`)

**US-45 · Taxation · M1-mín · US-35**
Como autónomo quiero exportar el trimestre para mi gestoría.
- Dado un trimestre, cuando exporto, entonces obtengo un CSV de ingresos y otro de gastos con NIF de la contraparte, fechas, bases, cuotas, retenciones, estado de revisión y marca de borrador o ajuste posterior.
- El nombre del fichero y el texto **no** dicen "libros oficiales".

### E0 / E10 · Plataforma y calidad (transversal)

**US-46 · BuildingBlocks · M1-mín**
Aislamiento de *tenant*.
- Dado cualquier *endpoint* de lectura o escritura, cuando un usuario A pide o referencia un recurso de B, entonces la respuesta es 404. Un test de arquitectura exige el filtro y un test por *endpoint* lo verifica.

**US-47 · BuildingBlocks · M1-mín**
*Spike* de RLS de 8 h como máximo en el sprint 1, con los 8 criterios ejecutables (a)–(h) de ADR-009.
- Dado el *spike*, cuando terminan las 8 h, entonces existe un ADR con el resultado: RLS en M1 si pasa, o en M2 si no. Ningún dato real entra sin RLS.

**US-48 · BuildingBlocks · M1-mín**
Integridad.
- Dado el rol de la aplicación, cuando ejecuta `UPDATE` o `DELETE` sobre tablas fiscales, entonces falla con `42501`.
- ~~Dada la purga, cuando la ejecuta el rol `contelva_purge` sobre una fila con `retain_until` futuro o con *legal hold*, entonces el *trigger* la rechaza (`r5` D-11 bis).~~ *→ Rol de purga diferido a M2 por E-03.*

**US-49 · BuildingBlocks · M1-mín**
Auditoría.
- Dada cualquier mutación, cuando se confirma, entonces existe un evento *append-only* con referencias seudónimas (la cadena hash segmentada por *tenant* y ejercicio pasa a M2, E-03), y la IP queda en una tabla aparte que caduca a los 12 meses.

**US-50 · BuildingBlocks · M1-mín**
Unidad de trabajo.
- Dada una petición que toca varios módulos, cuando falla a mitad, entonces no persiste nada: ni el cambio, ni `jobs`, ni la auditoría, ni la idempotencia (transacción compartida, `r5` D-10 bis).

**US-51 · Accounts · M1-mín**
Sesión.
- Dada una sesión, cuando pasan 30 min de inactividad o 12 h en total, entonces expira.
- Dada una petición que muta datos sin *token* antiforgery, cuando llega, entonces se rechaza.
- La MFA es opcional en M1 y obligatoria en M2.

### E11 · Demo y entregables del TFM

**US-52 · Accounts · M1-mín · US-46**
Como visitante quiero probar la demo sin registrarme.
- ~~Dado el botón "Probar la demo", cuando lo pulso, entonces se crea un *tenant* efímero con datos sintéticos que caduca a las 24 h (`r5` D-14 bis).~~ *→ Tenant efímero eliminado de M1 por E-03: la demo usa solo la cuenta de solo lectura de US-53.*
- Dada la demo pública, cuando busco subir un documento, entonces no existe subida de ficheros propios (R-03).

**US-53 · Accounts · M1-mín [TFM]**
Como evaluador del TFM quiero unas credenciales de prueba.
- Dada la cuenta publicada en el README, cuando inicio sesión, entonces solo puedo leer datos sintéticos, que se restauran cada noche, y no puedo exportar de forma masiva.

**US-54 · web · M1-mín [TFM]**
Entregables.
- Dado el repositorio público, cuando corre CI, entonces el escaneo de secretos pasa.
- El README contiene descripción, *stack*, instalación, estructura, funcionalidades, URL de la demo, credenciales de prueba, *slides* y vídeo (revisión manual con la lista TFM-03..09 de `README.md`).

### E12 · UX (tareas, no historias)

- **T-UX-1 (M1-mín)**: 6–8 entrevistas con autónomos y 1–2 con gestores (hipótesis H1–H3 de `02`). Salida: informe de síntesis.
- **T-UX-2 (M1-mín)**: test con 5 usuarios de las tareas T1–T8 (`09-propuesta-gui-ux.md`) y del nombre de la cifra principal.
- **T-UX-3 (M1.5)**: segunda ronda de test.
- **T-UX-4 (M1-mín)**: auditoría manual con teclado y lector de pantalla de las pantallas clave (WCAG 2.2 AA voluntario).
- **T-UX-5 (M1-mín)**: revisión de *copy* contra la lista de afirmaciones prohibidas (`02` §4).

---

## 4. Dependencias

```mermaid
graph LR
  E0[E0 Fundaciones] --> E1[E1 Onboarding]
  E0 --> E2[E2 Contactos]
  E0FE[E0-FE Shell/ui] --> E8
  E0 --> E10[E10 Calidad]
  E1 --> E5a[E5a Ingresos registrados]
  E2 --> E5a
  E0 --> E3[E3 Gastos]
  E3 --> E4[E4 OCR]
  E5a --> E6[E6 Cobros/pagos]
  E3 --> E6
  E10 --> E7[E7 Motor fiscal]
  E5a --> E7
  E3 --> E7
  E7 --> E13[E13 Cierre/TaxFiling]
  E7 --> E8[E8 Inicio]
  E6 --> E8
  E13 --> E8
  E7 --> E9[E9 Exportación]
  E0 --> E11[E11 Demo]
  E8 --> E11
  E12[E12 UX: entrevistas] --> E1
  E12 --> E8
```

**Ruta crítica**: E0 → E1/E2 → E5a + E3 → E7 → E13 → E8 → E11. *→ Tras E-02, el orden de entrega es "motor fiscal primero": E0 → E1/E2 → alta manual → E7 (tras la firma de los golden) → E13 = Hito A; después E5a, E3, E4 y E8 (§7).*

**Trabajo en paralelo posible** (un solo desarrollador con agentes; una sola rama de escritura cada vez): E0-FE con E0, E4 tras E3, y E12 (entrevistas) **antes** de cerrar E1 y E8. Tras E-07, T-UX-1 corre en paralelo al Hito A y es condición para cerrar E1/E8 y para iniciar E5a y la interfaz de Inicio.

**Dependencias externas**:

| Dependencia | Bloquea |
|---|---|
| Asesor colegiado (contratado en la semana 1, E-01) | **E7**: firma en papel de los *golden*; consulta escrita sobre SIF (ADR-001); criterio del c06 y del % de difícil justificación de 2026 |
| Jurista | M2: baja y roles RGPD |
| Respuesta de la AEAT | M2 |
| DPA del proveedor de OCR | M2 |
| Conjunto de datos con consentimiento | US-28 |

---

## 5. Supuestos de estimación

- Las horas son del humano e incluyen especificar, orquestar agentes, revisar el código generado, probar y desplegar.
- Los agentes aceleran la escritura de código, no la validación (`r1-producto` §2.6).
- **Las pruebas van dentro de cada épica** (+25 % sobre las cifras de R1, `r3-qa` O-20). E10 cubre solo la infraestructura de calidad.
- No se cuentan dos veces el código de `ui/` (E0-FE frente a E12) ni las horas de calidad (E10 frente a E0).
- Deltas de `r5` §4 aplicados (extremo bajo → optimista, punto medio → probable, extremo alto → pesimista):

| Delta | Optimista | Probable | Pesimista | Épica |
|---|---|---|---|---|
| Motor fiscal | +35 | +55 | +75 | E7 |
| Cierre de periodos y `TaxFiling` | +20 | +25 | +30 | E13 |
| Unidad de trabajo y bloqueos | +8 | +10 | +12 | E0 |
| Subida endurecida y antivirus en M1 *(→ revertido por E-03, §5.1)* | +10 | +13 | +15 | E3 |
| Demo efímera *(→ revertido por E-03, §5.1)* | +15 | +18 | +20 | E11 |
| "Disponible para ti" pasa a M2 | −15 | −17 | −20 | E8 (y se suma en M2) |

- **Delta propio [REC]** (ver "Observaciones"): E5a +10/+15/+20 por la deduplicación normalizada, las rectificativas por sustitución y la separación `qrTotal`/`payableTotal` (FL-A-25 lo estima en +20–40).
- No se incluyen vacaciones, aprendizaje inicial de Angular 22 / .NET 10 si no se dominan, ni la espera de terceros.

### 5.1 Deltas de las enmiendas aprobadas (2026-10-23)

Convención de §5: el extremo de menor magnitud va al optimista y el de mayor al pesimista. **SUPUESTO** marca lo que estima el redactor.

| Delta | Optimista | Probable | Pesimista | Épica | Destino de las horas |
|---|---|---|---|---|---|
| Antivirus a M2 (E-03; fila "Subida endurecida y antivirus" de §5, SUPUESTO que toda es antivirus) | −10 | −13 | −15 | E3 | Se suman a M2 |
| *Tenant* efímero eliminado (E-03; fila "Demo efímera") | −15 | −18 | −20 | E11 | Se suman a M2 |
| E4 reducido: extractor simulado + QR (E-02; palanca de la versión anterior de §6) | −25 | −25 | −25 | E4 | Se suman a M2 (adaptador real) |
| Navegación única (palanca de la versión anterior de §6) | −10 | −10 | −10 | E0-FE | Se suman a M2 (navegación adaptativa) |
| KMS, rol de purga y cadena hash segmentada a M2 (E-03) | 0 | 0 | 0 | E0 | No cuantificados en E0; el KMS ya figura en su fila de M2 |
| "Presentado por mi gestoría" (E-04) | +3 | +4 | +5 | E13 | SUPUESTO (reparto de las ~10 h) |
| "Estimación incompleta" e ISP de fuera de la UE al 100 % (E-05) | +5 | +6 | +10 | E7 | SUPUESTO (reparto de las ~10 h) |
| Fusión `Invoicing` + `Treasury` (E-06) | −5 | −7 | −10 | E6 | SUPUESTO; ahorro neto, no se traslada |
| *Spike* de RLS (E-03, criterio del moderador) | 0 | 0 | 0 | E0 | Se mantiene en el sprint 1 (8 h ya incluidas en E0) |
| Coordinación con el asesor y casos firmados (consecuencia de E-01) | +8 | +12 | +20 | M1 | Movida desde M2 |

## 6. Estimación recalculada (tras las enmiendas E-01..E-08)

> Cifras anteriores a las enmiendas: M1 558/824/1.227 h; M1-mín 455/677/1.029 h; M2 131/196/296 h. Quedan **superadas** por este apartado. Los deltas aplicados están en §5.1. Las horas que salen de M1 se suman a M2: no desaparecen.

### 6.1 M1 · Demo del TFM (y corte M1-mín)

| Épica | M1 optimista | M1 probable | M1 pesimista | M1-mín optimista | M1-mín probable | M1-mín pesimista | Recorte en M1-mín / enmienda aplicada |
|---|---|---|---|---|---|---|---|
| E0 Fundaciones (incluye el *spike* de RLS de 8 h, E-03) | 58 | 80 | 112 | 58 | 80 | 112 | KMS, rol de purga y cadena hash a M2 sin mover horas (no cuantificados) |
| E10 Calidad | 60 | 75 | 100 | 45 | 55 | 75 | 3 recorridos E2E, sin detección de deriva de contrato |
| E0-FE *Shell*/`ui`/cliente | 40 | 60 | 90 | 30 | 45 | 70 | Navegación única (−10) |
| E12 UX | 35 | 45 | 70 | 20 | 25 | 40 | Una ronda de test |
| E1 *Onboarding* | 20 | 30 | 50 | 20 | 30 | 50 | — |
| E2 Contactos | 15 | 25 | 40 | 15 | 25 | 40 | — |
| E3 Gastos | 40 | 65 | 100 | 32 | 53 | 85 | Antivirus a M2 (−10/−13/−15); ISP, RECC y 115 bloqueados en M1-mín |
| E4 OCR | 25 | 55 | 100 | 10 | 30 | 65 | Extractor simulado + QR; adaptador real a M2 (−25) |
| E5a Ingresos registrados | 40 | 65 | 100 | 30 | 50 | 80 | Sin OCR del desglose (QR + manual) |
| E6 Cobros y pagos (en `Invoicing`) | 15 | 23 | 40 | 15 | 23 | 40 | Fusión `Invoicing` + `Treasury` (−5/−7/−10, SUPUESTO) |
| E7 Motor fiscal | 85 | 136 | 205 | 55 | 96 | 152 | "Estimación incompleta" e ISP de fuera de la UE (+5/+6/+10, SUPUESTO) |
| E13 Cierre / `TaxFiling` | 23 | 29 | 35 | 23 | 29 | 35 | Origen "presentado por mi gestoría" (+3/+4/+5, SUPUESTO); no recortable |
| E8 Inicio | 10 | 23 | 45 | 10 | 23 | 45 | — |
| E9 Exportación CSV | 10 | 15 | 25 | 10 | 15 | 25 | — |
| E11 Demo y TFM | 25 | 35 | 50 | 25 | 35 | 50 | Sin *tenant* efímero (−15/−18/−20) |
| Coordinación con el asesor y casos firmados (movida desde M2, E-01) | 8 | 12 | 20 | 8 | 12 | 20 | Derivado de E-01: el asesor firma antes de E7 |
| **Total** | **509** | **773** | **1.182** | **406** | **626** | **984** | |

**M1.5** = M1 − M1-mín = **103 / 147 / 198 h** (sin cambios: los deltas afectan por igual a ambos cortes).

**Cuadre con el debate:** sin la fila del asesor, M1-mín probable = 614 h, en línea con las ~613 h (SUPUESTO) de `16-decisiones-arquitectonicas.md`. La fila del asesor (+12 h) no estaba en la lista de deltas: se mueve desde M2 porque E-01 adelanta la firma de los casos a antes de E7.

### 6.2 Hito A · Núcleo fiscal de punta a punta (E-02)

Contenido: E0 reducido, CI, E1, E2, alta manual de gastos e ingresos, E7 (tras la firma de los *golden*), E13, recorrido E2E "gasto manual → 303/130 → Impuestos a apartar" y T-UX-1 en paralelo. Las fracciones de épica son **SUPUESTO** del redactor sobre las cifras de M1-mín de §6.1.

| Partida | Optimista | Probable | Pesimista | Base |
|---|---|---|---|---|
| E0 Fundaciones (con *spike* de RLS) | 58 | 80 | 112 | 100 % de E0 |
| E10 CI, *runner golden*, PBT y 1 recorrido E2E | 27 | 33 | 45 | 60 % de E10 M1-mín (SUPUESTO) |
| E0-FE *shell* mínima | 15 | 23 | 35 | 50 % de E0-FE M1-mín (SUPUESTO) |
| E1 + E2 | 35 | 55 | 90 | 100 % |
| Alta manual de gastos (parte de E3) | 13 | 21 | 34 | 40 % de E3 M1-mín (SUPUESTO) |
| Alta manual de ingresos (parte de E5a) | 12 | 20 | 32 | 40 % de E5a M1-mín (SUPUESTO) |
| E7 Motor fiscal (M1-mín) | 55 | 96 | 152 | 100 % |
| E13 Cierre / `TaxFiling` | 23 | 29 | 35 | 100 % |
| Tarjeta "Impuestos a apartar" (parte de E8) | 3 | 7 | 14 | 30 % de E8 (SUPUESTO) |
| T-UX-1 (en paralelo, mismas horas humanas) | 8 | 10 | 16 | 40 % de E12 M1-mín (SUPUESTO) |
| Coordinación con el asesor (E-01) | 8 | 12 | 20 | Fila movida desde M2 |
| **Total Hito A** | **257** | **386** | **585** | |

El debate estimó el Hito A en ~280 h (SUPUESTO). Con las cifras de este documento sale **386 h probables**: la diferencia procede sobre todo de contar E0 y E7 completos.

**Punto de control tras el Hito A [HUMANA]:** con la velocidad medida (horas reales frente a §6.2), se decide seguir con M1 completo, recortar a M1-mín o aplicar más palancas de §6.5.

### 6.3 M2 · Puerta de producción

| Partida | Optimista | Probable | Pesimista |
|---|---|---|---|
| RLS (si no entró en M1) | 10 | 16 | 30 |
| MFA obligatoria y *step-up* | 8 | 12 | 20 |
| KMS (ADR de cifrado incluido, E-03), WORM/*object lock*, PITR y *job* de restauración | 17 | 25 | 37 |
| Rol de purga y cadena hash segmentada (E-03) | — | — | — |
| Antivirus (desde M1, E-03) | 10 | 13 | 15 |
| *Tenant* efímero de la demo, si se mantiene una demo pública en M2 (desde M1, E-03) | 15 | 18 | 20 |
| Adaptador OCR real con bandera y cuota (desde E4, E-02) | 25 | 25 | 25 |
| Navegación adaptativa (desde E0-FE) | 10 | 10 | 10 |
| ZAP/DAST, Sentry en la UE, *gates* adicionales | 8 | 12 | 20 |
| EIPD, registro de actividades, contrato de encargo, privacidad (redacción) | 20 | 30 | 45 |
| Aviso legal LSSI, condiciones, revisión de la baja con jurista (`r5` D-11 bis) | 10 | 16 | 24 |
| Consulta a la AEAT, coordinación con el asesor, casos firmados | *movida a M1* | *movida a M1* | *movida a M1* |
| Conjunto de datos OCR de 200–300 documentos y *benchmark* con alternativa europea | 20 | 30 | 40 |
| Importación CSV de emitidas, Excel y ZIP, email de plazos, ISP de fuera de la UE con afectación parcial | 15 | 25 | 40 |
| "Disponible para ti": saldo fechado, aviso a los 7 días, pago pendiente al presentar | 15 | 18 | 20 |
| **Total M2** | **183** | **250** | **346** |

- El rol de purga y la cadena hash segmentada no estaban cuantificados por separado en E0: pasan a M2 **sin mover horas**. SUPUESTO: su coste real en M2 es pequeño (≤ 5 h) y queda absorbido en el margen pesimista.
- La parte de ISP de fuera de la UE que entra en M1 (E-05) no se descuenta de la fila de M2 porque no estaba cuantificada por separado (criterio conservador).
- Los recortes −10/−13/−15 del antivirus usan la fila "Subida endurecida y antivirus" de §5. SUPUESTO: toda la fila se atribuye al antivirus; si parte corresponde a la subida endurecida, que sigue en M1, el ahorro real en M1 es menor.
- Con esto queda resuelto el riesgo de doble cómputo del antivirus entre M1 y M2 (R-13): ahora solo figura en M2.

**Total M1 + M2: 692 / 1.023 / 1.528 h.** Cuadre con las cifras anteriores (689 / 1.020 / 1.523): +8/+10/+15 de añadidos (E-04, E-05) − 5/7/10 de la fusión de módulos (E-06) = +3/+3/+5. El resto son traslados entre M1 y M2.

### 6.4 Fase 2 (orientativo, SUPUESTO, sin compromiso)

| Épica | Rango (h) |
|---|---|
| Emisión convergente VERI*FACTU o sucesor + UBL/SPFE | 150–400 |
| Recepción UBL/Facturae | 30–80 |
| Actividad exenta (sin prorrata) | 40–110 |
| Presupuestos | 15–25 |
| Conciliación PSD2 | 60–160 |
| Acceso de gestorías multi-*tenant* | 40–110 |

### 6.5 Conversión a semanas y fecha estimada de fin

**Capacidad decidida: 15 h/semana** desde el lunes **2026-11-02**, sin vacaciones. Semanas = horas ÷ 15, redondeadas hacia arriba; la fecha es el viernes de la última semana. M2 se cuenta a continuación de M1 completo.

| Alcance | Horas (opt. / prob. / pes.) | Semanas a 15 h | Fin optimista | Fin probable | Fin pesimista |
|---|---|---|---|---|---|
| Hito A | 257 / 386 / 585 | 18 / **26** / 39 | 2027-03-05 | **2027-04-30** | 2027-07-30 |
| M1-mín | 406 / 626 / 984 | 28 / **42** / 66 | 2027-05-14 | **2027-08-20** | 2028-02-04 |
| M1 completo | 509 / 773 / 1.182 | 34 / **52** / 79 | 2027-06-25 | **2027-10-29** | 2028-05-05 |
| M2 (solo) | 183 / 250 / 346 | 13 / **17** / 24 | — | — | — |
| M1 + M2 | 692 / 1.023 / 1.528 | 47 / **69** / 102 | 2027-09-24 | **2028-02-25** | 2028-10-13 |

**Sensibilidad a la capacidad** (semanas opt. / prob. / pes.; entre paréntesis, la fecha de fin del escenario probable):

| Alcance | 10 h/semana | 15 h/semana | 25 h/semana |
|---|---|---|---|
| Hito A | 26 / **39** / 59 (2027-07-30) | 18 / **26** / 39 (2027-04-30) | 11 / **16** / 24 (2027-02-19) |
| M1-mín | 41 / **63** / 99 (2028-01-14) | 28 / **42** / 66 (2027-08-20) | 17 / **26** / 40 (2027-04-30) |
| M1 completo | 51 / **78** / 119 (2028-04-28) | 34 / **52** / 79 (2027-10-29) | 21 / **31** / 48 (2027-06-04) |
| M2 | 19 / **25** / 35 | 13 / **17** / 24 | 8 / **10** / 14 |
| M1 + M2 | 70 / **103** / 153 (2028-10-20) | 47 / **69** / 102 (2028-02-25) | 28 / **41** / 62 (2027-08-13) |

**Escenario aparte: riesgo de velocidad (§9, ×1,5–2,5 en semanas).** No se mezcla con el probable. Se aplica a las semanas probables a 15 h/semana:

| Alcance | Probable | ×1,5 | ×2,5 |
|---|---|---|---|
| Hito A | 26 sem. (2027-04-30) | 39 sem. (2027-07-30) | 65 sem. (2028-01-28) |
| M1-mín | 42 sem. (2027-08-20) | 63 sem. (2028-01-14) | 105 sem. (2028-11-03) |
| M1 completo | 52 sem. (2027-10-29) | 78 sem. (2028-04-28) | 130 sem. (2029-04-27) |
| M1 + M2 | 69 sem. (2028-02-25) | 104 sem. (2028-10-27) | 173 sem. (2030-02-22) |

**Lectura:** a 15 h/semana, incluso M1-mín probable supone unos 9,5 meses, y M1 completo, alrededor de un año. El punto de control del Hito A (finales de abril de 2027 en el escenario probable) es el momento de decidir el corte con datos reales **[HUMANA]**.

Palancas restantes sin riesgo fiscal ni legal (las de E4 y la navegación única ya están aplicadas):
- E12 sin segunda ronda: ya aplicado en M1-mín.
- Recortar M1 completo a M1-mín tras el punto de control del Hito A: −147 h probables.

En cambio, **E13 y la deduplicación no se recortan** (FL §4).

---

## 7. Orden de entrega (E-02: motor fiscal primero)

1. **Sprint 0 · Base técnica reducida:**
   - E0 base (sin antivirus, sin ADR de KMS, sin rol de purga ni cadena hash: E-03), E0-FE *shell* mínima con navegación única, E10 CI.
   - **Contratación del asesor fiscal** en la semana 1 (E-01; presupuesto 1.500–3.000 €), con el encargo de firmar los *golden* del 303, el 130 y las reservas, y de la consulta escrita sobre SIF (ADR-001).
   - **T-UX-1** (entrevistas), en paralelo durante el Hito A (E-07).
2. **Sprint 1:** *spike* de RLS (US-47, 8 h; se mantiene en M1 por E-03); E1 y E2, con la batería FIS-TC-19 de bloqueos.
3. **Hito A** (§6.2):
   - alta manual de gastos e ingresos (sin OCR ni subida endurecida completa);
   - E7 (303, 130, reservas, "Estimación incompleta") **después de la firma** de los *golden* por el asesor;
   - E13 (`TaxFiling` con origen "presentado por mi gestoría", cierre, diferencias);
   - recorrido E2E "gasto manual → 303/130 → Impuestos a apartar".
4. **Punto de control [HUMANA]:** con la velocidad medida, seguir con M1 completo o recortar a M1-mín. Los resultados de T-UX-1 son condición para cerrar E1/E8 y para iniciar E5a y la interfaz de Inicio (E-07).
5. **Después del Hito A:**
   - E5a (registro de emitidas, PDF + QR, revisiones, rectificativas, duplicados) y E6 en `Invoicing` (E-06);
   - E3 completo (subida endurecida, duplicados; ISP UE y de fuera de la UE al 100 % en M1 completo);
   - E4 reducido (~30 h en M1-mín: extractor simulado + QR; adaptador real en M2);
   - E8 (interfaz de Inicio) y E9.
6. **Demo y entrega:** E11 (cuenta de solo lectura restaurada cada noche, sin *tenant* efímero), T-UX-2, T-UX-4, T-UX-5 y grabación del vídeo.

Cada historia se cierra con sus pruebas: RED observado cuando aplique y CI en verde. Las rutas críticas (`Taxation`, `Invoicing`, `TaxFiling`, migraciones, *auth* y *tenancy*) requieren aprobación humana. El agente autor no aprueba su propio cambio [PM]. La política de revisión sin revisor humano independiente (R-14) sigue **PENDIENTE [HUMANA]** (E-08).

---

## 8. Métricas de éxito

| Métrica | Definición | Objetivo [S] | Cuándo se mide |
|---|---|---|---|
| Activación | Altas que completan el perfil y registran 1 ingreso y 1 gasto en 7 días | ≥ 50 % | Piloto M2 |
| *Time-to-value* | Desde el alta hasta ver "Impuestos a apartar" por primera vez | Mediana ≤ 5 min | Test M1 (T-UX-2) |
| Tiempo de interacción al registrar un gasto con foto | Toques y edición, sin contar el procesamiento | Mediana ≤ 10 s; p90 ≤ 30 s | Test M1 |
| Latencia de extracción | Subida → resultado | p95 ≤ 8 s (si se supera, el flujo pasa a "te avisamos") | Adaptador real |
| `extraction_accuracy_<campo>` (*gate* de *release*) | Sobre el conjunto de datos etiquetado | Total ≥ 98 %, fecha ≥ 97 %, NIF ≥ 95 %, IVA ≥ 90 %; errores con confianza alta ≤ 1 % | M2 (*benchmark*) |
| `ocr_accepted_without_edit` | Documentos confirmados sin editar | ≥ 70 %; alarma si `ocr_total_edited` > 5 % | Piloto |
| Precisión fiscal | Casos *golden* firmados que pasan | 100 % | M2 |
| Desviación frente a lo declarado | Solo trimestres confirmados por el usuario como "sin ajustes ajenos", con motivo de cada desviación | ≤ 1 % o ≤ 5 € | Piloto |
| Retención | Activos en la semana 4; usuarios que vuelven en el cierre trimestral | ≥ 40 %; ≥ 60 % | Piloto |
| Comprensión | "¿Entiendes por qué pagas este IVA?" | ≥ 4/5 | T-UX-2 |
| Justificantes perdidos | Documentos sin objeto o sin fila (reconciliación) | 0 | Continuo |

En M1 (TFM) las métricas se miden **cualitativamente** con 5–10 usuarios sobre la demo; el sistema queda instrumentado para el piloto de M2.

## 9. Riesgos que alteran el plan

| Riesgo | Efecto en el plan | Señal temprana | Respuesta |
|---|---|---|---|
| Capacidad real menor de la supuesta | ×1,5–2,5 en semanas (escenario aparte en §6.5) | Velocidad del sprint 0 | Recortar a M1-mín o a las palancas de §6.5 **[HUMANA]** |
| Con 15 h/semana, M1 supera los 9 meses (M1 completo probable: 52 semanas, fin 2027-10-29; M1-mín probable: 42 semanas) | El TFM puede no llegar a M1 completo | Horas reales del Hito A frente a las 386 h probables de §6.2 | Punto de control del Hito A y recorte a M1-mín **[HUMANA]** |
| El asesor no firma los *golden* a tiempo | Bloquea el inicio de E7 (E-01) | Sin firma al cerrar el sprint 1 | Avanzar E7 en borrador sin cerrarlo; adelantar E5a o E3 sin romper el Hito A |
| El asesor cambia el criterio del c06, el % de difícil justificación o el devengo en servicios | Retrabajo en E7 y E13 (+10–30 h) | Respuesta del asesor | Reglas como datos versionados; *golden* en borrador hasta la firma |
| La consulta a la AEAT concluye que el registro es SIF de hecho | Bloquea M2; obliga a rediseñar E5a o a la opción (d) | Respuesta escrita | Mantener las condiciones de `r5` D-01 bis; plan B con proveedor certificado |
| El aplazamiento de VERI*FACTU a 2028 o la convergencia técnica se publican en el BOE | Cambia el diseño de F2, no el MVP | Revisión normativa trimestral; BOE antes del 01/01/2027 | Replanificar F2 |
| El *spike* de RLS falla | RLS en M2 (+16 h) | Final del sprint 1 | ADR-009: ningún dato real sin RLS |
| OCR por debajo de los umbrales en tickets térmicos | E4 +20–40 h o cambio de proveedor | Arnés US-28 | Puerto `IDocumentDataExtractor`; *benchmark* en M2 |
| Las entrevistas no validan la propuesta (H1–H3) | Repriorizar E8 y E4 o pivotar el segmento | T-UX-1 | Decidir antes de cerrar E1 y E8 |
| Retrabajo por código de agentes sin revisar | +10–30 % | PR rechazados | DoD de `12-seguridad-y-pruebas.md`; CODEOWNERS |
| Ruptura con Angular 23 (prevista hacia junio de 2027) o con dependencias | +10–20 h | *Changelog* | Reservar capacidad de actualización (`14-roadmap-desarrollo-ia.md`) |
| La app de la AEAT no permite descargar el PDF | El flujo PDF + QR pierde valor para ese origen | Prueba manual (PENDIENTE, `03` §5) | Registro manual; CSV o UBL desde otros sistemas |

---

## Observaciones para el coordinador

1. **Delta de E5a no incluido en `r5` §4.** FL-A-25 estima E5a en 70–90 h por la cadena de rectificativas, la deduplicación normalizada y el QR. `r5` §4 no lo recoge. He aplicado un delta propio menor (+10/+15/+20) porque el QR y el OCR ya estaban en mi estimación de R3. Pido validarlo.
2. *→ Resuelta por E-05.* **ISP de proveedores de fuera de la UE (FL-A-22).** `r5` D-04 mantiene "proveedores UE" y no resuelve los SaaS estadounidenses en USD, que son habituales en P1. En el backlog quedan **bloqueados con explicación** en M1 (US-18) y como Should en M2. Requiere decisión.
3. **Bloqueos de FL-A-28/29** (casilla 16, criterio de cobros y pagos, regla del 70 % en el inicio): no figuran en D-04 de `r4` ni de `r5`. Los incorporo como criterios de US-02 y US-03 según `r5` §2 (hallazgos medios y bajos al backlog). Conviene recogerlos en ADR-004.
4. **M1-mín recorta funciones que D-04 incluye** (ED simplificada, ISP recibida, RECC del proveedor, 115). Es un recorte por fases, siempre con bloqueo explícito, propuesto en FL §4. Requiere aprobación **[HUMANA]** porque altera el perfil de ADR-004 durante M1-mín.
5. **Recorte de FL §4 no aplicado:** "anular y volver a registrar en lugar de revisiones". Contradice `r5` D-03 bis (revisión nueva con motivo), así que no lo aplico.
6. **Nombre del concepto:** uso `TaxFiling` (`r5`). La auditoría usa `FiledReturn`; conviene unificarlo en `08-modelo-dominio-datos.md`.
7. *→ Resuelta por E-08: 15 h/semana y objetivo "ambos, por fases" (§6.5).* **Plazo:** con cualquier capacidad realista, M1 completo supera los 6 meses. Recomiendo que la decisión humana sobre las horas por semana y el corte (M1-mín o M1) preceda a cualquier implementación.
