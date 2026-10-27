# Restos del proceso de debate

Estos bloques se retiraron de los documentos de planificación vigentes el 2026-10-27 porque son historia del proceso de debate (observaciones de los redactores al coordinador y enmiendas a borradores de R3). **No son la fuente de decisiones vigente:** las decisiones actuales están en [`16-decisiones-arquitectonicas.md`](../16-decisiones-arquitectonicas.md) (ADR, resoluciones R-01..R-16 y enmiendas E-01..E-08).

El texto se conserva literalmente; solo se ha bajado un nivel cada encabezado para anidarlo bajo su documento de origen. Las anotaciones *→ Resuelta por…* son las que ya tenía el texto original.

## Desde `02-vision-producto.md` (líneas 204–207 en el commit 046a9ea)

### Observaciones para el coordinador

- `r5` D-04 mantiene la inversión del sujeto pasivo solo para proveedores **de la UE**. La auditoría A-22 señala que los SaaS de EE. UU. que facturan sin IVA son habituales en el segmento y no están resueltos. En este documento y en `13` quedan **bloqueados con explicación** en M1 (bloquear es seguro) y con una historia en M2. Pido confirmar.
- La auditoría A-07 propone que el saldo caduque a los 14 y 31 días; `r5` D-06 bis fija el aviso a los 7 días. Aplico `r5`.

## Desde `04-investigacion-normativa.md` (líneas 501–507 en el commit 046a9ea)

### 17. Observaciones para el coordinador

1. **D-01 bis es correcto, y mi R1 lo subestimó.** En R1 (H2) cité el art. 201 bis como si solo afectara a los SIF, cuando su texto dice «procesos contables, de facturación o de gestión». Corregido en §3.1 y §3.4.
2. **A-11 de R5 es parcialmente inexacto.** La FAQ de **ámbitos** no trata expresamente el software de solo registro, pero la FAQ **«Sistemas VERI*FACTU»** sí trata las «aplicaciones que contabilizan las facturas importadas de un sistema VERI*FACTU» y las sujeta solo al art. 29.2.j (URL en L2). El hueco real son las facturas expedidas **a mano o en papel**. Recomiendo citar esa FAQ en ADR-001 y en `17-referencias-verificadas.md`.
3. **D-11 bis y A-12:** D-11 bis apoya la supresión al darse de baja en el art. 28.3.g, que solo rige si Contelva es **encargado**. Para los datos fiscales propios del autónomo, R5 (A-12) propone que Contelva sea **responsable**. En ese caso la base sería la limitación del plazo de conservación (art. 5.1.e) y el art. 17, no el art. 28.3.g. El resultado práctico es el mismo (devolver y suprimir), pero el ADR debe recoger los dos fundamentos.
4. **D-04 sin «bis»:** el texto «efecto neutro en 303» de la inversión del sujeto pasivo recibida quedó corregido en R5 (A-22: solo es neutro si el gasto es 100 % deducible), pero r5-resolucion no lo recoge, ni decide sobre los proveedores **no UE** (SaaS de EE. UU. en USD). Además, el recorte de R5 §4 proponía **bloquear** la inversión del sujeto pasivo, el RECC del proveedor y el 115 en M1, y la resolución no se pronuncia. Hace falta una decisión explícita en ADR-004. *→ Resuelta por R-10: en M1-mínimo se bloquea toda la ISP recibida; en M1 completo solo proveedores UE con gasto 100 % afecto; lo parcial y los proveedores no UE, bloqueados con explicación hasta M2.*
5. **Coherencia de la fórmula de conservación:** se usa la de `r3-fiscal.md` §2.9 (suelo N+7 y ampliación a 31/12 de N+11), que coincide con D-11 y D-11 bis. El «N+6» de mi R3 queda superado.

## Desde `08-modelo-dominio-datos.md` (líneas 378–382 en el commit 046a9ea)

### 9. Observaciones para el coordinador

1. **Excepción de purga por baja de cuenta.** El trigger de R5 A-05 solo admite `DELETE` con `retain_until < current_date`. D-11 bis exige además **suprimir en la baja** tras el periodo de gracia, antes de `retain_until`. He añadido esa segunda condición al trigger (§6). Debe confirmarse con el jurista, porque convierte la baja en la vía principal de borrado anticipado.
2. **Periodos bloqueados sin `TaxFiling`.** D-06 bis hace que "Impuestos a apartar" solo sume periodos abiertos y no declarados. Un trimestre bloqueado por plazo vencido **sin** `TaxFiling` registrada deja de sumar aunque el usuario aún no haya pagado (por ejemplo, presentación tardía). Propongo mostrarlo como "pendiente de registrar" con su estimación, sin restarlo de la cifra principal. Hay que validarlo con Fiscal y UX. *→ Resuelta por R-06: sigue sumando con la etiqueta "Fuera de plazo – pendiente de registrar" (ver §3.6).*
3. **Precisión de tipos.** Uso `numeric(7,4)` (Fiscal R3, O-qa-12) en lugar del `numeric(9,4)` de mi R2. No hay ningún D-xx que lo fije; queda dentro de ADR-005.

## Desde `09-propuesta-gui-ux.md` (líneas 622–628 en el commit 046a9ea)

### 13. Observaciones para el coordinador

1. **Número de preguntas de UX.** El encargo que recibió el agente UX enumeraba 9 preguntas, no 10, porque juntaba «móvil» y «desktop» en la 7.ª. Se separan en las preguntas 7 y 8, y la de «registrar presentación y aviso de diferencias» se mantiene como pregunta extra para cubrir D-03 bis.
2. **Hueco en D-03 bis y D-06 bis.** «Impuestos a apartar» solo suma periodos **no bloqueados ni declarados**, y el periodo se bloquea al vencer el plazo. Si el usuario **no presentó** el modelo y responde «Aún no» en la bandeja, la deuda desaparecería de la cifra principal justo cuando es más urgente (plazo vencido, posibles recargos). Propuesta: un periodo bloqueado y sin presentación registrada sigue sumando, como «Fuera de plazo», hasta que se registre la presentación. Necesita la confirmación de Fiscal y un caso golden. *→ Resuelta por R-06: sigue sumando como «Fuera de plazo – pendiente de registrar» (caso FIS-TC-49 en `12`).*
3. **Definición de «Cobrado neto del trimestre».** `r5-auditoria-fiscal-legal.md` señala que en R3 esta cifra restaba las reservas y mezclaba un saldo con un flujo. En este documento se define como **cobros − pagos registrados del trimestre, sin restar impuestos**. Debe coincidir con la fórmula de `08-modelo-dominio-datos.md` y con los casos de `12-seguridad-y-pruebas.md`.
4. **CAPTCHA en la demo efímera** (D-14 bis). Si se usa un CAPTCHA, debe cumplir WCAG 3.3.8 (sin pruebas cognitivas). Se recomienda limitar por IP más una cuota, o usar un CAPTCHA sin interacción, en lugar de reconocimiento de imágenes. *→ Resuelta por R-07: CAPTCHA de terceros descartado; limitación por IP (`AddRateLimiter`) y cuotas por tenant efímero. → E-03: tenant efímero eliminado; queda la limitación por IP.*
5. **Inversión del sujeto pasivo de proveedores de fuera de la UE** (A-22). r5 no la resuelve en sus decisiones. La UI necesita saber si se bloquea o se admite en EUR para escribir el mensaje del alta y de la revisión. *→ Resuelta por R-10: bloqueada con explicación hasta M2.*

## Desde `11-ia-ocr-automatizacion.md` (líneas 484–490 en el commit 046a9ea)

### 16. Observaciones para el coordinador

1. **HEIC en la lista cerrada (D-12 bis) frente a la auditoría técnica S-02.** r5 admite HEIC, pero decodificarlo en .NET exige libheif o Magick.NET (LGPL y patentes HEVC; auditoría S-02 y dependencias). Generar el derivado sin EXIF obliga a decodificar. Azure DI acepta HEIF directamente (VERIFICADO: https://learn.microsoft.com/en-us/azure/ai-services/document-intelligence/concept-receipt), pero entonces el GPS llegaría al proveedor. Propuesta: mantener HEIC en la API solo si un spike confirma una biblioteca de licencia compatible; si no, `accept="image/jpeg,image/png,application/pdf"` en el front (iOS convierte al compartir), como propone la auditoría. No lo he cambiado en el documento. *→ Resuelta por R-01: HEIC excluido en M1; aplicado en §0 y §5.3.*
2. **Antivirus en M1** (r5) frente a la auditoría (M2, por 1–3 GB de RAM de ClamAV en un hosting barato). Lo he aplicado en M1 tal como dice r5. Señalo que con la demo sin OCR real y con tenant efímero, el beneficio en M1 es bajo y el coste de infraestructura, real. Conviene confirmar el tamaño del servidor de demo. *→ Resuelta por E-03: antivirus en M2 y tenant efímero eliminado.*
3. **URL prefirmadas de descarga** (r5 I-01) frente a la auditoría S-04, que recomienda descargar por la API (`GET /documents/{id}/content`): una URL prefirmada es un token *bearer* que sobrevive a la revocación de la sesión. He aplicado r5 con "corta duración". Recomiendo valorar la descarga por la API (TTL ≤ 60 s si se mantiene la prefirmada, y nunca para el original). *→ Resuelta por R-02: URL prefirmadas descartadas; descarga solo por la API.*
4. **Extractor generativo:** D-12 dice "LLM solo en benchmark offline", pero el candidato europeo obligatorio (Mistral OCR con anotaciones) es generativo. He incorporado la corrección de la auditoría S-07: las defensas OWASP LLM se exigen en la puerta de selección. Conviene recogerlo en el ADR-012.
5. **Vídeo del TFM con OCR real:** D-14 bis fija el OCR simulado en la demo. Si se quiere mostrar extracción real en el vídeo [TFM], debe grabarse en local o en el entorno de evaluación, nunca activando OCR real en el despliegue público.

## Desde `12-seguridad-y-pruebas.md` (líneas 687–695 en el commit 046a9ea)

### 15. Observaciones para el coordinador

- **O-1 · HEIC en la lista cerrada (ADR-012 bis).** La resolución admite "JPEG, PNG, HEIC, PDF". La auditoría técnica (T-S02, T-L01) advierte de que decodificar HEIC en .NET exige libheif o Magick.NET, con complejidad de licencias (LGPL) y de patentes HEVC, y propone excluirlo y que el *front* lo convierta. Propongo marcar HEIC como PENDIENTE de un spike de licencia antes de E0, o pedir JPEG en `accept`. Aquí no lo he corregido. *→ Resuelta por R-01: HEIC excluido en M1 (solo JPEG, PNG y PDF); conversión en servidor pendiente de spike antes de M2.*
- **O-2 · Antivirus en M1 y coste del hosting.** *→ Resuelta por E-03: antivirus en M2.* ADR-012 bis lo fija en M1, cosa que respeto. T-S02 estima que ClamAV necesita entre 1 y 3 GB de RAM (PLAUSIBLE). Conviene reflejarlo en el coste de infraestructura de `13-mvp-backlog.md` / `02-vision-producto.md`.
- **O-3 · URL prefirmadas de descarga.** I-01 las mantiene "solo para descarga, de corta duración", y T-S04 recomienda la descarga por la API. He puesto como control un TTL corto y que nunca se usen para el original. Sugiero que ADR-012 decida explícitamente entre las dos opciones. *→ Resuelta por R-02: URL prefirmadas descartadas; descarga solo por la API.*
- **O-4 · Numeración de casos nuevos.** He asignado FIS-TC-42 a FIS-TC-48, además de 13S y 13RR, a los casos derivados de hallazgos que no tenían ID (FL-A20, FL-A22, FL-A23, FL-A21, FL-A17, T-A10, FL-A06). `17-referencias-verificadas.md` y `13-mvp-backlog.md` deben usar los mismos.
- **O-5 · "Disponible" en los casos TC-25…TC-31.** Con ADR-006 bis, el "Disponible" pasa a M2. En M1 esos casos validan `reservas` y "Cobrado neto"; los valores de "Disponible" quedan marcados `milestone: M2`.
- **O-6 · TC-28.** Con ADR-006 bis, lo declarado se muestra como "pendiente de pago" hasta su cargo. He añadido esa aserción al caso; Fiscal debe confirmar el importe que aparece en "pendiente de pago" (300).
- **O-7 · Bloqueo por periodo frente a presentación por modelo.** ADR-003 bis usa `pg_advisory_xact_lock(tenant, period)`, mientras que la presentación es por modelo (FL-A06). Un bloqueo por periodo, común a todos los modelos, es correcto y más simple. Lo dejo así; solo hay que hacerlo explícito en ADR-003.

## Desde `13-mvp-backlog.md` (líneas 684–692 en el commit 046a9ea)

### Observaciones para el coordinador

1. **Delta de E5a no incluido en `r5` §4.** FL-A-25 estima E5a en 70–90 h por la cadena de rectificativas, la deduplicación normalizada y el QR. `r5` §4 no lo recoge. He aplicado un delta propio menor (+10/+15/+20) porque el QR y el OCR ya estaban en mi estimación de R3. Pido validarlo.
2. *→ Resuelta por E-05.* **ISP de proveedores de fuera de la UE (FL-A-22).** `r5` D-04 mantiene "proveedores UE" y no resuelve los SaaS estadounidenses en USD, que son habituales en P1. En el backlog quedan **bloqueados con explicación** en M1 (US-18) y como Should en M2. Requiere decisión.
3. **Bloqueos de FL-A-28/29** (casilla 16, criterio de cobros y pagos, regla del 70 % en el inicio): no figuran en D-04 de `r4` ni de `r5`. Los incorporo como criterios de US-02 y US-03 según `r5` §2 (hallazgos medios y bajos al backlog). Conviene recogerlos en ADR-004.
4. **M1-mín recorta funciones que D-04 incluye** (ED simplificada, ISP recibida, RECC del proveedor, 115). Es un recorte por fases, siempre con bloqueo explícito, propuesto en FL §4. Requiere aprobación **[HUMANA]** porque altera el perfil de ADR-004 durante M1-mín.
5. **Recorte de FL §4 no aplicado:** "anular y volver a registrar en lugar de revisiones". Contradice `r5` D-03 bis (revisión nueva con motivo), así que no lo aplico.
6. **Nombre del concepto:** uso `TaxFiling` (`r5`). La auditoría usa `FiledReturn`; conviene unificarlo en `08-modelo-dominio-datos.md`.
7. *→ Resuelta por E-08: 15 h/semana y objetivo "ambos, por fases" (§6.5).* **Plazo:** con cualquier capacidad realista, M1 completo supera los 6 meses. Recomiendo que la decisión humana sobre las horas por semana y el corte (M1-mín o M1) preceda a cualquier implementación.

## Desde `14-roadmap-desarrollo-ia.md` (líneas 327–333 en el commit 046a9ea)

### 9. Observaciones para el coordinador

1. **Cifra de M1.** `r5-resolucion-coordinador.md` §4 da deltas pero no recalcula, y `r4` (ADR-016) dice "M1 ≈ 710 h". Con los deltas, M1 probable ronda las **810 h** y M1 + M2 las **975 h** (cálculo de §7.1). Debe fijarse en `13-mvp-backlog.md` y actualizarse en ADR-016. *→ Resuelta por R-13: las cifras oficiales son las de `13-mvp-backlog.md` §6; §7.1 remite a ellas.*
2. **Antivirus contado dos veces.** R5 lo mueve a M1 (+10–15 h), pero la partida de M2 de `r3-producto-benchmark.md` ("Antivirus, KMS, WORM…", 30 h) lo sigue incluyendo. Al recalcular, hay que restarlo de M2. Además, el KMS necesita su ADR antes de M1 (D-12 bis), así que parte de esa partida también se adelanta.
3. **M1-mínimo sin ajustar.** Las 535 h no incorporan los deltas de R5. Mi orden de magnitud (600–670 h) es SUPUESTO. *→ Resuelta por R-13: M1-mínimo 455/677/1.029 h según `13-mvp-backlog.md` §6; superadas tras E-01..E-08: 406/626/984 h.*
4. **Discrepancia sobre el antivirus en la auditoría técnica.** `r5-auditoria-tecnica.md` S-02 proponía "en M1, sin antivirus" y `r5-resolucion` D-12 bis dice "antivirus en M1". Prevalece la resolución y así lo refleja este documento. Conviene que `12-seguridad-y-pruebas.md` no herede el texto de S-02.
5. **Revisor IA.** La lección 052 no documenta configuración por fichero ni precio para repositorios públicos. Coste y licencia quedan PENDIENTE y se proponen como decisión humana.

## Desde `16-decisiones-arquitectonicas.md` (líneas 597–642 en el commit 046a9ea)

### Enmiendas a textos de R3 (superados por estos ADR)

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

### Observaciones para el coordinador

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

## Desde `17-referencias-verificadas.md` (líneas 343–352 en el commit 046a9ea)

### Observaciones para el coordinador

1. **D-05 bis, fecha de devengo por defecto.** D-05 bis toma como valor por defecto de `accrualDate` la fecha de expedición. El manual de IVA 2025 de la AEAT (VERIFICADO hoy) dice que el IVA de un servicio se devenga **cuando se presta**, y que la factura a un empresario puede expedirse hasta el día 15 o 16 del mes siguiente, declarándose el IVA en el periodo de devengo.
   - Ejemplo: un servicio prestado el 28/09 y facturado el 10/10 asignaría el IVA al 4T cuando corresponde al 3T.
   - Propuesta: usar como valor por defecto `operationDate` cuando exista, y avisar si la expedición cae en el mes siguiente al cierre de un trimestre.
   - No lo corrijo en silencio: es una decisión del ADR-005. *→ Resuelta por R-08.*
2. **D-03 bis, punto 5.** La autoliquidación rectificativa como vía general está verificada para el **303**. D-03 bis la extiende a todos los modelos («reabrir un periodo»). Para el 130 y el 115 no está verificado (P-17). *→ Resuelta por R-09: corrección por modelo; el 115 sigue PENDIENTE del asesor.*
3. **A-20 resuelto.** El total del QR y del registro VERI*FACTU no descuenta la retención (VERIFICADO). El validador de documentos registrados (r3-fiscal §2.3) debe comparar el total del QR con `Σ bases + Σ cuotas`, no con el líquido. Afecta a `11-ia-ocr-automatizacion.md` y `12-seguridad-y-pruebas.md`.
4. **Legal R1, F2.** Decía «4 días **hábiles**». El RD 238/2026 dice 4 días **naturales**, sin contar sábados, domingos ni festivos nacionales. En la práctica el resultado es parecido, pero el texto de `04-investigacion-normativa.md` debe usar la redacción literal.
5. **Contradicción resuelta.** Las fechas de convalidación del RDL 15/2025 que daban Legal (11/12/2025) y Producto (16/12/2025) son las dos correctas: la primera es la votación y la segunda, la publicación.
