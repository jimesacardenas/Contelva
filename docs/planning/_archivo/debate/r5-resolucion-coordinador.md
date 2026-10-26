# Ronda 5 — Resolución de la auditoría adversarial (coordinador)

Fecha: 2026-10-23. Entradas: `r5-auditoria-fiscal-legal.md` (30 hallazgos: 2 críticos, 11 altos) y `r5-auditoria-tecnica.md` (30 hallazgos: 1 crítico, 12 altos). Este documento **corrige y prevalece** sobre `r4-seleccion-coordinador.md` donde haya conflicto. Los IDs `FL-xx` remiten a la auditoría fiscal-legal y `T-xx` a la técnica (en sus archivos: `A-xx`, `S-xx`, `K-xx`, `I-xx`).

Ningún hallazgo se acepta por consenso: se acepta si tiene escenario reproducible o evidencia. Los marcados PLAUSIBLE quedan como pendiente de validar por asesor o spike, no como hecho.

## 1. Cambios a decisiones de R4

### D-03 bis · Cierre de periodos y lo declarado (sustituye a D-03) — FL-A01, FL-A02, FL-A06, T-A01 · **[HUMANA]**
1. **Declaraciones como hechos registrados.** Nuevo concepto `TaxFiling` en `Taxation`: por modelo (303, 130, 115) y periodo, guarda los importes **declarados** (casillas clave), la fecha y el origen (borrador de Contelva aceptado o importes tecleados por el usuario). Es inmutable; una corrección es otra `TaxFiling` de tipo rectificativa vinculada.
2. **El motor usa lo declarado, no un recálculo.** Las casillas que remiten a declaraciones anteriores (130 casilla 05 "pagos fraccionados de trimestres anteriores", compensaciones del 303 de periodos previos) se alimentan de `TaxFiling`. Si el recálculo actual difiere de lo declarado, se muestra un **aviso de diferencias** ("Tus datos de 2T han cambiado desde que lo presentaste: diferencia +200 €. Puede que necesites una autoliquidación rectificativa") y nunca se reescribe el pasado.
3. **Cierre automático.** Un periodo queda **bloqueado** al vencer su plazo de presentación (o antes, si el usuario registra la presentación de todos sus modelos). La marca manual deja de ser la única protección y es **por modelo**, no por trimestre.
4. **Cambios en periodos bloqueados.** Registrar o corregir un documento cuya fecha de devengo cae en un periodo bloqueado está permitido, pero se marca como *ajuste posterior*, entra en el aviso de diferencias y nunca altera `TaxFiling`. Correcciones de transcripción de facturas registradas: revisión nueva con motivo (sin sobrescribir) si el periodo está abierto; en periodo bloqueado, solo rectificativa o anulación registrada.
5. **Desbloqueo:** no existe en el MVP. Reabrir un periodo requiere registrar una autoliquidación rectificativa (corregido el término: desde 2024 la vía general es la *autoliquidación rectificativa*, no la complementaria — FL, pendiente de URL en `17`).
6. **Concurrencia:** registrar/revisar documentos y registrar una presentación toman un bloqueo asesor de transacción `pg_advisory_xact_lock(tenant, period)` y validan **el periodo anterior y el nuevo** al cambiar fechas (T-A01).

### D-05 bis · Motor fiscal (amplía D-05) — FL-A03, FL-A04, FL-A05, FL-A08, FL-A09
- Fecha de devengo explícita (`accrualDate`) distinta de la fecha de expedición; por defecto la de expedición, editable. El trimestre se asigna por devengo (PLAUSIBLE: validar con asesor el criterio para servicios).
- Rectificativas: se modelan **por diferencias** y **por sustitución**; la de sustitución anula el efecto de la original (corrige 462 → 252 del caso FL-A03). Casos de prueba nuevos.
- 4T con resultado a devolver: el usuario indica "devolución" o "compensación"; solo la compensación se arrastra.
- Colchón de la Renta: se calcula por **ejercicio** y persiste hasta que el usuario registra la Renta de ese ejercicio (junio N+1), no se reinicia el 1 de enero.
- Corregir TC-30: la cuota RETA de octubre también cuenta → resultados esperados 4.900 / 4.950. Toda la batería sigue siendo **borrador** hasta firma de asesor colegiado.
- Estimación del motor fiscal: 110–150 h (antes 75 h).

### D-06 bis · Cifra principal (precisa D-06) — FL-A07, T-A10
- M1 muestra como cifra principal **"Impuestos a apartar"** y, debajo, "Cobrado neto del trimestre". "Disponible para ti" (saldo declarado) pasa a M2 o posterior, con antigüedad visible del saldo y aviso al superar 7 días.
- "Impuestos a apartar" solo suma periodos **no bloqueados ni declarados**; lo ya declarado se muestra como "pendiente de pago" hasta su fecha de cargo y luego desaparece. Así no crece sin límite si el usuario nunca marca nada.

### D-01 bis · Riesgo legal de la opción (c) (precisa D-01) — FL-A10, FL-A11
- La opción (c) **reduce** el riesgo (Contelva no expide facturas) pero **no lo elimina**: el art. 29.2.j LGT y el art. 201 bis LGT alcanzan también a sistemas que soporten procesos **contables o de gestión** (CONFIRMADO en BOE por FL). Por tanto, desde M1: inalterabilidad (D-10), trazabilidad (revisiones y auditoría), sin borrado de documentos confirmados, un NIF = un tenant (sin dos cuentas con el mismo NIF), y avisos claros de que Contelva no expide facturas.
- Para no funcionar como SIF de hecho: el registro de factura emitida exige **adjuntar el documento externo o declarar el sistema origen**, el número es libre (nunca sugerido ni autoincremental por Contelva) y no se genera PDF de factura.
- La consulta escrita a la AEAT o al asesor debe preguntar expresamente por ambos riesgos. Sigue bloqueando M2.

### D-11 bis · Conservación y baja (corrige D-11) — FL-A12, T-A05, T-A06 · **[HUMANA · jurista]**
- Durante el contrato: suelo 31/12 de N+7, ampliaciones hasta 10 años, `legal hold`, supresión RGPD = bloqueo.
- **Al darse de baja:** la obligación de conservar es del autónomo. Contelva entrega una exportación completa y legible, mantiene los datos un periodo de gracia configurable y después los **devuelve y suprime** (art. 28.3.g RGPD), salvo que una norma obligue a Contelva a conservarlos. Revisión obligatoria por jurista antes de M2.
- Purga técnica: rol de base de datos `contelva_purge` separado; el trigger solo admite su `DELETE` si `retain_until < now()` y no hay `legal hold`. La IP y datos de red de la auditoría se guardan **fuera** de la cadena hash (tabla aparte con su propia caducidad de 12 meses).

### D-10 bis · Integridad (amplía D-10) — T-A02, T-A03, T-A04, T-A09
- **Una unidad de trabajo por petición:** todos los `DbContext` de módulos de una misma petición comparten conexión y transacción de Npgsql; estrategia de reintentos de EF ejecutada manualmente sobre la unidad completa (los reintentos automáticos no son compatibles con transacciones compartidas — Microsoft Learn). Así `jobs`, auditoría e idempotencia son realmente atómicos con el cambio.
- **ETag = número de revisión** del documento (índice único `(document_id, revision)` → 412 al colisionar), no `xmin` de la cabecera.
- Cobro vs revisión que baja el total: ambos toman `pg_advisory_xact_lock(tenant, document)`; invariante Σ cobros ≤ total vigente verificada dentro del bloqueo.
- FKs compuestas con `tenant_id` dentro de cada módulo; referencias entre módulos validadas en el handler contra el mismo tenant + reconciliación nocturna que **alerta** (no borra) huérfanos.

### D-12 bis · Documentos y duplicados — FL-A13, T-A07, T-S02, T-K01
- Duplicados de facturas registradas: número normalizado (sin espacios, separadores ni ceros a la izquierda) + NIF emisor + ejercicio → **bloquea** con opción explícita "es otra factura". Duplicados de gastos: hash exacto bloquea; coincidencia semántica (NIF proveedor + número + total, o NIF + fecha + total) **avisa en la revisión** antes de confirmar. Hash perceptual sigue fuera del MVP.
- Subida: lista cerrada de formatos (JPEG, PNG, HEIC, PDF), validación por *magic bytes*, límite 15 MB y límite de píxeles descomprimidos, procesamiento de imagen en un *worker* con límites de memoria/tiempo, PDF sin ejecución de JavaScript, **antivirus en M1** (no M2).
- Cifrado de originales: cifrado del lado del servidor con claves gestionadas por el proveedor cloud (KMS) y *envelope encryption*; la gestión de claves no la hace la aplicación; copia de seguridad del material de claves según el proveedor; ADR obligatorio antes de M1.

### D-14 bis · Demo pública (corrige D-14) — T-S01
- Sin cuenta compartida: botón "Probar la demo" que crea un **tenant efímero por visitante** con datos sintéticos (caduca a las 24 h), OCR simulado, cuotas estrictas (documentos, tamaño, peticiones) y CAPTCHA o limitación por IP en la creación. Las credenciales de prueba que exige el TFM corresponden a una cuenta de **solo lectura** con datos sintéticos que se restaura cada noche.
- Entorno demo físicamente separado de producción; nunca recibe datos reales (refuerza D-09).

### D-08 bis · Cola de trabajos — T-A08
- `jobs` con `locked_until` (lease), `attempts`, `max_attempts`, `last_error` y estado `dead`; recolector de leases caducados; efectos externos (emails) con clave de idempotencia por job. Tablero mínimo de jobs muertos.

### I-01 · Contradicciones residuales entre r3 (fijadas)
- Cookie `SameSite=Lax` + antiforgery explícito en endpoints que mutan (no confiar en el automático de formularios — PENDIENTE de verificar en doc oficial).
- Subida **multipart a través de la API**; URLs prefirmadas solo para descarga, de corta duración.
- No hay inbox ni outbox de eventos en el MVP; no hay cola offline en IndexedDB ni service worker.
- Dependencias: añadir iText (AGPL) a la lista de paquetes prohibidos; Sheriff con plan B (reglas de `eslint-plugin-boundaries` o `import/no-restricted-paths`) por su ritmo de publicación.

## 2. Hallazgos MEDIOS y BAJOS
Se trasladan a la matriz de riesgos de `12-seguridad-y-pruebas.md` y al backlog (`13-mvp-backlog.md`) como tareas o pruebas, con referencia al hallazgo. No cambian decisiones.

## 3. Hallazgos que quedan PLAUSIBLES (requieren validación)
Fecha de devengo en servicios, IGIC/IPSI en IRPF, detalle de la especificación técnica VERI*FACTU, calendario del estado de pago en factura electrónica B2B, antiforgery automático en Minimal APIs. Se listan en `17-referencias-verificadas.md` como pendientes.

## 4. Impacto en estimación
Motor fiscal +35–75 h; cierre de periodos y `TaxFiling` +20–30 h; unidad de trabajo y bloqueos +8–12 h; subida endurecida y antivirus en M1 +10–15 h; demo efímera +15–20 h. Compensación propuesta: "Disponible para ti" a M2 (−15–20 h). Producto debe recalcular M1 con estos deltas en `13-mvp-backlog.md`.
