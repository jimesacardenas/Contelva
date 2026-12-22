# Contelva: requisitos del TFM

**Este documento manda** sobre cualquier otro del repositorio. Objetivo: una aplicación desplegada en la que un autónomo registra ingresos y gastos y ve cuánto apartar para el IVA y el IRPF.

> Fecha: 2026-12-22. Cifras **sin validez fiscal**: ningún asesor las ha firmado. Las reglas suponen convalidado el RDL 43/2026, cuya votación es el 2026-12-22 (resultado sin confirmar).

## Alcance

**Perfil soportado:** persona física en territorio común, IVA general trimestral por devengo, IRPF en estimación directa **normal**, cifra de negocios inferior a 250.000 €, sin empleados.

**Incluye OCR real de gastos e ingresos** (tickets, facturas recibidas y facturas emitidas con otro programa), con la clave de cada autónomo: RF-11 y RF-12.

**Fuera de alcance:** emitir facturas, presentar impuestos, guardar los ficheros de los justificantes, estimación directa simplificada, rectificativas, inversión del sujeto pasivo, criterio de caja, modelo 115, criterio de cobros y pagos en el IRPF, bienes de inversión y amortizaciones, facturas con varios tipos de IVA, cierre automático de periodos, banca, gestorías, avisos por email, datos reales.

La estimación directa simplificada es muy común entre autónomos. Dejarla fuera es la **principal limitación** y la primera ampliación.

## Actores

| Actor | Qué hace |
|---|---|
| Autónomo | Se da de alta, registra datos y consulta la estimación |
| Evaluador | Usa la cuenta de prueba, con lectura y escritura |
| Sistema | Valida, calcula y restaura la demo cada noche |
| Mistral (externo) | Lee el documento con la clave del propio autónomo |

## Glosario

| Término | Significado |
|---|---|
| Base | Importe sin IVA |
| Cuota | Importe del IVA |
| Retención | Parte de la base que el cliente ingresa en Hacienda a cuenta del IRPF |
| Devengo | Fecha que decide el trimestre: la de operación o, si no hay, la de expedición |
| 303 / 130 | Autoliquidación trimestral del IVA / pago a cuenta del IRPF |
| Declarado | Importe que el usuario anota como ya presentado |
| Impuestos a apartar | Suma de lo estimado y aún no declarado |
| Clave de OCR | Clave de API de Mistral que crea y aporta cada autónomo |
| Documento | Ticket, factura recibida o factura emitida que se lee con OCR |
| Propuesta | Datos leídos de un documento que el usuario aún no ha confirmado |

## Requisitos funcionales

MoSCoW: **M** imprescindible, **S** si no compromete el plazo, **C** solo si sobra tiempo.

| ID | Requisito | P |
|---|---|---|
| RF-01 | Registrarse e iniciar sesión | M |
| RF-02 | Declarar el perfil y bloquear los no soportados | M |
| RF-03 | Registrar, listar y anular ingresos | M |
| RF-04 | Registrar, listar y anular gastos con % deducible | M |
| RF-05 | Estimar el 303 del trimestre | M |
| RF-06 | Estimar el 130 acumulado | M |
| RF-07 | Anotar lo declarado de un trimestre | M |
| RF-08 | Mostrar «Impuestos a apartar» y su desglose | M |
| RF-09 | Cuenta de prueba con datos sintéticos restaurados cada noche | M |
| RF-10 | Exportar ingresos y gastos a CSV | S |
| RF-11 | Subir un documento, revisar los datos extraídos y confirmarlo como gasto o ingreso | S |
| RF-12 | Guardar, sustituir y borrar la clave de OCR propia | S |

RF-11 y RF-12 están en el plan, pero son **S** porque la aplicación funciona sin ellos.

### Criterios de aceptación

**RF-01 · Acceso**
- Dado un email ya registrado, cuando intento registrarme, entonces el mensaje de error es genérico.
- Limitación aceptada: sin verificación por email, el alta puede revelar si una cuenta existe.
- Dado un usuario autenticado, cuando pide un registro de otro, entonces recibe 404.

**RF-02 · Perfil**
- Dado cualquiera de estos casos, cuando lo declaro, entonces veo «Contelva aún no soporta tu caso», la causa y ninguna cifra: módulos, simplificada, IVA anual, recargo de equivalencia, REAGP, actividad exenta o prorrata, criterio de caja en IVA, criterio de cobros y pagos en IRPF, operaciones intracomunitarias, Canarias, Ceuta, Melilla, territorio foral, sociedad, empleados, 250.000 € o más de cifra de negocios, deducción por vivienda en el 130, u opciones de pago fraccionado por cuartas partes o del 25 %.
- Dado un perfil soportado, cuando lo guardo, entonces indico el ejercicio, el rendimiento neto del año anterior (0 si no hubo actividad), si estoy obligado al 130 y el saldo de IVA a compensar de ejercicios anteriores. El rendimiento neto se pide en cada ejercicio.
- El cálculo empieza siempre el 1 de enero: si me doy de alta a mitad de año, registro los ingresos y gastos desde esa fecha y anoto los trimestres ya declarados.
- Dado que al menos el 70 % de los ingresos del año anterior tuvo retención, cuando consulto el 130, entonces veo «no obligado» y no se suma nada.

**RF-03 · Ingresos**
- Datos: número, cliente, fecha de expedición, fecha de operación (opcional), base, tipo de IVA (21, 10, 4 o 0 %) y retención (0, 7, 15 o 19 %).
- La cuota y la retención se calculan: `base × porcentaje`.
- Dada una operación del 28/09 facturada el 05/10, cuando guardo ambas fechas, entonces computa en el 3T.
- Dado un número usado por un ingreso no anulado del mismo año, cuando lo repito, entonces se rechaza.
- Dado un registro erróneo, cuando lo anulo, entonces deja de computar y sigue visible como anulado. No se edita.

**RF-04 · Gastos**
- Datos: proveedor, fecha, concepto, base, cuota, % deducible en IVA y % deducible en IRPF (100 por defecto).
- Dado un gasto de base 100 y cuota 21 con 50 % en IVA y 0 % en IRPF, cuando lo guardo, entonces deduce 10,50 en el 303 y nada en el 130.
- El gasto en el 130 es `(base + cuota no deducible en IVA) × % IRPF`.
- La cuota se teclea tal como figura en el justificante.
- Los gastos se listan y se anulan igual que los ingresos (RF-03).
- El formulario avisa: «No registres bienes de inversión».

**RF-07 · Declarado**
- Se anota **por modelo y trimestre**: en el 303, el resultado y, si el del 4T es negativo, compensar o devolver; en el 130, la casilla 07. No se sobrescribe: corregir crea un registro nuevo.
- Los saldos que pasan a trimestres posteriores usan lo declarado; si falta, lo estimado. En el 4T, por defecto se compensa.
- Dado un trimestre declarado, cuando cambian sus datos, entonces veo un aviso de diferencias y lo declarado no cambia.

**RF-08 · Impuestos a apartar**
- Suma `max(0, 303)` y el pago del 130 de cada modelo y trimestre aún no declarado.
- Cada importe enlaza con los registros que lo componen y muestra «lo que no incluye».

**RF-09 · Demo**
- Dada la cuenta publicada en el README, cuando añado un ingreso, entonces la estimación cambia; al día siguiente vuelven los datos iniciales.
- La restauración nocturna borra también las cuentas registradas por visitantes.
- Toda pantalla pública avisa: «Usa solo datos ficticios. Sin validez fiscal».

**RF-10 · CSV**
- Dado un usuario con registros, cuando exporta, entonces obtiene solo sus ingresos y gastos, con los anulados marcados.

**RF-11 · Documentos con OCR**
- El usuario indica si es gasto o ingreso antes de subirlo.
- Datos propuestos en un gasto: proveedor, fecha, base, cuota y total. Los porcentajes deducibles los decide el usuario.
- Datos propuestos en un ingreso: número, cliente, fecha de expedición, fecha de operación, base, tipo de IVA, cuota, retención y total.
- Al confirmar se aplican las mismas reglas que en el registro manual (RF-03 y RF-04), incluido el rechazo de números de factura repetidos.
- Dada una factura de ingreso con varios tipos de IVA, cuando se lee, entonces se avisa de que no está soportada y no se puede confirmar.
- Dado un JPG, PNG o PDF de una página y hasta 5 MB, cuando lo subo con mi clave guardada, entonces veo una propuesta editable junto a la imagen, y no computa hasta que la confirmo.
- Dado otro formato, comprobado por su contenido y no por la extensión, o un tamaño mayor, cuando lo subo, entonces se rechaza sin enviarlo a Mistral.
- Dado un dato que no se lee, cuando veo la propuesta, entonces aparece vacío, nunca inventado.
- Dada una propuesta cuyo total difiere en más de 0,02 € de base + cuota (en ingresos, menos la retención), cuando la veo, entonces hay un aviso. En ingresos se admite también el total sin descontar la retención.
- Dado un fallo, una clave rechazada, una cuota agotada o 30 s sin respuesta, cuando ocurre, entonces veo la causa y puedo registrar el gasto o el ingreso a mano.
- El fichero no se guarda: se descarta al terminar la extracción.
- Sin clave propia solo se ofrecen documentos de ejemplo (un gasto y un ingreso) con extracción simulada, sin llamadas externas.

**RF-12 · Clave de OCR**
- Dada una clave guardada, cuando abro los ajustes, entonces veo solo sus 4 últimos caracteres, y puedo sustituirla o borrarla.
- Antes de guardarla veo que el documento se envía a Mistral, que su modo gratuito puede usar los datos para entrenar y cómo desactivarlo.
- Dada la cuenta de prueba compartida, cuando intento guardar una clave, entonces no se permite: otros visitantes podrían gastarla.

## Reglas fiscales

Se guardan **por ejercicio**. Redondeo a 2 decimales, con el medio alejándose del cero.

**303 del trimestre:** `cuotas de ingresos − cuotas deducibles − saldo a compensar`. Un resultado negativo de 1T a 3T se arrastra. En el 4T el usuario elige compensar (se arrastra) o devolver (no se arrastra).

**130, acumulado desde el 1 de enero:**

| Casilla | Cálculo |
|---|---|
| 03 | ingresos − gastos |
| 04 | `max(0, c03) × tipo` |
| 05 | suma de las c07 positivas de trimestres anteriores del ejercicio: la declarada o, si falta, la estimada |
| 06 | retenciones acumuladas, por devengo |
| 07 | c04 − c05 − c06 |
| 13 | minoración: 100, 75, 50 o 25 € si el neto del año anterior es ≤ 9.000, 10.000, 11.000 o 12.000 € |
| 14 | `max(0, c07) − c13` |
| 15 | `min(saldo negativo pendiente, max(0, c14))`; el saldo son las c19 negativas no aplicadas del mismo ejercicio |
| 19 | c14 − c15 |
| Pago | `max(0, c19)` |

| Ejercicio | Tipo del 130 |
|---|---|
| 2026 | 20 % |
| 2027 | 19 % (cifra de negocios inferior a 250.000 €) |

Pendiente de asesor: imputar retenciones por devengo o cobro, y qué año determina el límite de 250.000 € (para 2027 podría ser 2025; sin verificar).

## Casos de prueba de referencia

Neto del año anterior superior a 12.000 €, salvo en CP-07.

| ID | Datos | Esperado |
|---|---|---|
| CP-01 | 1T 2027: ingresos base 5.000, IVA 1.050, retención 300; gastos base 1.000, IVA 210, deducibles al 100 % | 303: **840,00** · 130: c04 760,00, pago **460,00** · Apartar **1.300,00** |
| CP-02 | Los datos de CP-01 en 2026 | 130: c04 800,00, pago **500,00** |
| CP-03 | CP-01 declarado. 2T: ingresos base 4.000, IVA 840, retención 300; gastos base 500, IVA 105 | 303: **735,00** · 130: c04 1.425,00, c05 460,00, c06 600,00, pago **365,00** |
| CP-04 | Gasto base 100, IVA 21, 50 % en IVA y 0 % en IRPF | Deduce **10,50** en el 303 y **0,00** en el 130 |
| CP-05 | 1T: cuotas de ingresos 100, deducibles 300. 2T: cuotas de ingresos 500, deducibles 0 | 303 a apartar: 1T **0,00** · 2T **300,00** |
| CP-06 | Datos de CP-01 y CP-03 en 2027, con el 1T **sin declarar** | 130: 1T 460,00 y 2T 365,00 (suma **825,00**) · Apartar **2.400,00** |
| CP-07 | 2027, neto anterior 8.000, sin retenciones. 1T: ingresos 1.000, gastos 600. 2T (solo el trimestre): ingresos 2.000, gastos 600 | 1T: c19 −24,00, pago **0,00** · 2T: c05 76,00, c15 24,00, pago **142,00** |

## Requisitos no funcionales

| ID | Requisito | Verificación |
|---|---|---|
| RNF-01 | Cada usuario ve solo sus datos | Prueba de acceso cruzado en cada endpoint |
| RNF-02 | Contraseñas con hash, HTTPS y sin datos personales en logs | Revisión y escaneo de secretos en CI |
| RNF-03 | Panel en menos de 2 s con 500 registros | Medición en la demo desplegada |
| RNF-04 | Usable a 360 px de ancho y con teclado, sin errores críticos de accesibilidad | axe en las pantallas principales |
| RNF-05 | El motor fiscal es puro y sin acceso a datos | Pruebas unitarias de CP-01 a CP-07 |
| RNF-06 | Instalable en local siguiendo solo el README | Prueba en una copia limpia |
| RNF-07 | Las claves de OCR se cifran en la base de datos, con la clave maestra fuera de ella, y nunca salen en respuestas ni logs | Prueba automática e inspección de la base de datos |
| RNF-08 | La respuesta del OCR se trata como no confiable: se valida contra un esquema y nunca ejecuta acciones | Prueba con un documento que contiene instrucciones |
| RNF-09 | El proveedor de OCR se puede cambiar sin tocar ingresos, gastos ni motor fiscal | El simulado y Mistral comparten interfaz y pruebas |

## Restricciones

- Una persona, 15 h por semana.
- .NET 10, PostgreSQL 18 y Angular 22, con **un solo proyecto de API** organizado en carpetas por módulo.
- Entrega del TFM: README completo, repositorio en GitHub, despliegue, slides, vídeo y usuario de prueba.

## Plan y esfuerzo

Horas **supuestas**, sin medir. Los bloques 1 a 4 suman 144 h. Si al terminar el bloque 4 se han gastado más de 165 h, se quita primero el aviso de diferencias de RF-07 y, si no basta, el OCR real, dejando solo el simulado.

| Bloque | Contenido | Horas |
|---|---|---|
| 1 | Esqueleto, CI y primer despliegue | 30 |
| 2 | RF-01 y RF-02 | 30 |
| 3 | RF-03 y RF-04 | 44 |
| 4 | Motor fiscal: RF-05 y RF-06 | 40 |
| 5 | RF-07, RF-08 y RF-09 | 24 |
| 6 | OCR de gastos e ingresos: RF-11 y RF-12 | 44 |
| 7 | README, slides y vídeo | 20 |
| | **Total** | **232** |

232 h son unas **16 semanas**; sin el OCR serían 188 h. RF-10 queda fuera de esa cifra.

## Cerrado significa

- [ ] CP-01 a CP-07 pasan en CI.
- [ ] Los criterios de los RF imprescindibles y los RNF se verifican.
- [ ] La demo desplegada cumple RF-09.
- [ ] RF-11 y RF-12 funcionan con una clave real, en un gasto y en un ingreso ficticios.
- [ ] El README tiene los seis apartados del TFM.
- [ ] Slides y vídeo están publicados y enlazados.
- [ ] `output/` y `tmp/` no están en el repositorio publicado.

## Riesgo abierto: OCR gratuito

**Sin confirmar:** que el modo gratuito de Mistral incluya OCR, y con qué límites. Se comprueba antes del bloque 6 con una clave propia y diez documentos ficticios: cinco gastos y cinco ingresos.

- Si no lo incluye: Tesseract en el servidor (gratis, menos preciso) o uso de pago por cada autónomo.
- Gemini gratuito está descartado: [sus condiciones](https://aistudio.google.com/docs/terms) exigen el servicio de pago en aplicaciones para usuarios del Espacio Económico Europeo.

## Siguiente paso

Cinco entrevistas cortas a autónomos, en paralelo al bloque 1. Después, `design.md` con el modelo de datos y el contrato de API.
