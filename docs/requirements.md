# Contelva: requisitos del TFM

El objetivo es tener una aplicación desplegada en la que un autónomo registre sus ingresos y gastos y vea cuánto apartar para el IVA y el IRPF. **Si otro documento del repositorio dice algo distinto, manda este.**

> Fecha: 2026-12-22. Las cifras **no tienen validez fiscal**: ningún asesor las ha firmado. Las reglas aplican el RDL 43/2026, [convalidado el 2026-12-22 según la prensa](https://www.idealista.com/news/inmobiliario/vivienda/2026/12/22/930319-la-diputacion-permanente-aprueba-prorrogar-el-impuesto-a-la-banca-y-destinar-lo); falta verlo publicado en el BOE.

## Alcance

**Perfil soportado:** persona física en territorio común, IVA general trimestral por devengo, IRPF en estimación directa **normal**, cifra de negocios inferior a 250.000 €, sin empleados.

**Incluye OCR real de gastos e ingresos** (tickets, facturas recibidas y facturas emitidas con otro programa), con un modelo local que se ejecuta en el propio servidor, sin claves ni servicios externos: RF-11.

**Versión móvil, solo Android y opcional:** la misma aplicación Angular empaquetada con Capacitor (RF-13).

**Fuera de alcance:**

- **Funciones:** emitir facturas, presentar impuestos, guardar los ficheros de los justificantes, cierre automático de periodos, banca, gestorías, avisos por email (los correos de la cuenta, como el de verificación, no son avisos), versión iOS y publicación en Google Play.
- **IVA:** rectificativas, inversión del sujeto pasivo, criterio de caja, facturas con varios tipos de IVA e ingresos sin IVA (exentos, clientes de fuera de España, exportaciones y donativos al 0 %).
- **IRPF:** estimación directa simplificada, modelo 115, criterio de cobros y pagos, bienes de inversión y amortizaciones.
- **Datos reales.**

La estimación directa simplificada es muy común entre autónomos. No incluirla es la **principal limitación** de esta versión, y es lo primero que habría que añadir después.

## Actores

| Actor | Qué hace |
|---|---|
| Autónomo | Se da de alta, registra datos y consulta la estimación |
| Evaluador | Usa la cuenta de prueba, con lectura y escritura |
| Sistema | Valida, calcula y restaura la demo cada noche |
| Servicio de OCR (propio) | Lee el documento en el servidor de Contelva, sin enviarlo a terceros |

## Glosario

| Término | Significado |
|---|---|
| Base | Importe sin IVA |
| Cuota | Importe del IVA |
| Retención | Parte de la base que el cliente ingresa en Hacienda a cuenta del IRPF |
| Devengo | Fecha que decide el trimestre: la de operación o, si no hay, la de expedición |
| 303 / 130 | Autoliquidación trimestral del IVA / pago a cuenta del IRPF |
| Cifra de negocios | Ingresos sin IVA de todas las actividades en un ejercicio |
| Año de referencia | Último IRPF cuyo plazo de presentación acabó antes del primer pago a cuenta del ejercicio: para 2027, el de 2025 |
| Declarado | Importe que el usuario anota como ya presentado |
| Impuestos a apartar | Suma de lo estimado y aún no declarado |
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
| RF-12 | Retirado: el OCR local no necesita clave | — |
| RF-13 | Usar Contelva como app Android y fotografiar documentos | C |
| RF-14 | Verificar el correo antes de poder entrar | C |
| RF-15 | Activar y desactivar el doble factor con una app autenticadora | S |

RF-11 está en el plan, pero es **S** porque la aplicación funciona sin él.

La seguridad de la cuenta se hace en tres fases: contraseña (RF-01), doble factor (RF-15) y verificación del correo (RF-14). Esta última es **C** porque depende de un proveedor de correo externo y exige un email real, que es un dato personal.

### Criterios de aceptación

**RF-01 · Acceso**
- Dado un email ya registrado, cuando intento registrarme, entonces el mensaje de error es genérico.
- Limitación aceptada mientras RF-14 no esté activo, como en la demo: sin verificación por email, el alta puede revelar si una cuenta existe.
- Dado un usuario autenticado, cuando pide un registro de otro, entonces recibe 404.
- Dada una contraseña de menos de 15 caracteres, cuando creo o cambio la mía, entonces se rechaza y se explica por qué. Se admiten al menos 64.
- No se exigen mayúsculas, minúsculas, números ni símbolos, y la contraseña no caduca ([NIST 800-63B](https://pages.nist.gov/800-63-4/sp800-63b.html)).
- Dada una contraseña de la lista de contraseñas comunes, cuando creo o cambio la mía, entonces se rechaza. La lista es local: la contraseña no se envía a terceros.
- Dados 5 fallos seguidos, cuando vuelvo a intentarlo, entonces la cuenta queda bloqueada 5 minutos. La cuenta de prueba no se bloquea; el límite de intentos por IP se le sigue aplicando.
- Dada una cuenta bloqueada, cuando intento entrar, entonces veo el mismo mensaje que con una contraseña incorrecta o una cuenta que no existe.
- Limitación aceptada: cualquiera puede bloquear una cuenta 5 minutos, también la de `admin`, fallando a propósito.
- La contraseña inicial de `admin` cumple el mismo mínimo de 15 caracteres.

**RF-02 · Perfil**
- Dado cualquiera de estos casos, cuando lo declaro, entonces veo «Contelva aún no soporta tu caso», la causa y ninguna cifra: módulos, simplificada, IVA anual, recargo de equivalencia, REAGP, actividad exenta o prorrata, criterio de caja en IVA, criterio de cobros y pagos en IRPF, operaciones intracomunitarias, clientes de fuera de España, exportaciones, Canarias, Ceuta, Melilla, territorio foral, sociedad, empleados, 250.000 € o más de cifra de negocios, deducción por vivienda en el 130, u opciones de pago fraccionado por cuartas partes o del 25 %.
- Dado un perfil soportado, cuando lo guardo, entonces indico los datos siguientes, que se piden en cada ejercicio:
  - si la actividad es profesional o empresarial, y su fecha de inicio;
  - rendimiento neto del año anterior (0 si no hubo actividad) y saldo de IVA a compensar, este último solo si el ejercicio anterior no está en Contelva;
  - si es profesional, porcentaje de ingresos del año anterior que tuvo retención;
  - del año de referencia: cifra de negocios, cuota diferencial del IRPF y pagos fraccionados hechos.
- Dada una actividad iniciada durante el año de referencia, cuando indico la cifra de negocios, entonces se eleva al año antes de compararla con los límites: `cifra × días del año / días desde el inicio hasta el 31/12`.
- El sistema decide si estoy obligado al 130 (ver Reglas fiscales) y muestra la causa. El usuario no lo elige.
- El cálculo empieza siempre el 1 de enero: si me doy de alta a mitad de año, registro los ingresos y gastos desde esa fecha y anoto los trimestres ya declarados.
- Dado que no estoy obligado, cuando consulto el 130, entonces veo «no obligado», no se suma nada y se avisa de que el IRPF se pagará en la declaración anual.

**RF-03 · Ingresos**
- Datos: número, cliente, fecha de expedición, fecha de operación (opcional), base, tipo de IVA (21, 10 o 4 %) y retención (0, 7, 15 o 19 %).
- La cuota y la retención se calculan: `base × porcentaje`.
- Dado un ingreso sin IVA, cuando intento registrarlo, entonces se rechaza y se explica por qué: no es lo mismo exento, no sujeto, exportación y tipo 0 %, y ninguno está soportado.
- Dada una operación del 28/09 facturada el 05/10, cuando guardo ambas fechas, entonces computa en el 3T.
- Dado un número usado por un ingreso no anulado del mismo año, cuando lo repito, entonces se rechaza.
- Dado un registro erróneo, cuando lo anulo, entonces deja de computar y sigue visible como anulado. No se edita.

**RF-04 · Gastos**
- Datos: proveedor, fecha, concepto, base, cuota, % deducible en IVA y % deducible en IRPF (100 por defecto).
- Dado un gasto de base 100 y cuota 21 con 50 % en IVA y 0 % en IRPF, cuando lo guardo, entonces deduce 10,50 en el 303 y nada en el 130.
- El gasto en el 130 es `(base + cuota no deducible en IVA) × % IRPF`.
- La cuota se teclea tal como figura en el justificante; puede ser 0 (por ejemplo, un seguro).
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
- Dada la cuenta de prueba, cuando intento cambiar su contraseña, email o nombre de usuario, entonces no se permite.
- Toda pantalla pública avisa: «Usa solo datos ficticios. Sin validez fiscal».

**RF-10 · CSV**
- Dado un usuario con registros, cuando exporta, entonces obtiene solo sus ingresos y gastos, con los anulados marcados.

**RF-11 · Documentos con OCR**
- El usuario indica si es gasto o ingreso antes de subirlo.
- Datos propuestos en un gasto: proveedor, fecha, base, cuota y total. Los porcentajes deducibles los decide el usuario.
- Datos propuestos en un ingreso: número, cliente, fecha de expedición, fecha de operación, base, tipo de IVA, cuota, retención y total.
- Al confirmar se aplican las mismas reglas que en el registro manual (RF-03 y RF-04), incluido el rechazo de números de factura repetidos.
- Dada una factura de ingreso con varios tipos de IVA, cuando se lee, entonces se avisa de que no está soportada y no se puede confirmar.
- Dado un JPG, PNG o PDF de una página y hasta 5 MB, cuando lo subo, entonces veo una propuesta editable junto a la imagen, y no computa hasta que la confirmo.
- Dado un móvil, cuando subo un documento, entonces puedo hacer una foto con la cámara o elegir un fichero. La foto sigue el mismo proceso que un fichero subido y, si pasa de 5 MB, la web la reduce antes de enviarla.
- Dado otro formato, comprobado por su contenido y no por la extensión, o un tamaño mayor, cuando lo subo, entonces se rechaza sin pasarlo al modelo.
- Dado un dato que no se lee, cuando veo la propuesta, entonces aparece vacío, nunca inventado.
- Dada una lectura con cuota 0 y base igual al total, cuando veo la propuesta, entonces la base y la cuota aparecen vacías: el modelo responde así cuando el documento no desglosa el IVA.
- Dada una propuesta cuyo total difiere en más de 0,02 € de base + cuota (en ingresos, menos la retención), cuando la veo, entonces hay un aviso. En ingresos se admite también el total sin descontar la retención.
- Dado un fallo o 30 s sin respuesta, cuando ocurre, entonces veo la causa y puedo registrar el gasto o el ingreso a mano.
- El fichero no se guarda ni sale del servidor: se descarta al terminar la extracción.
- El servidor lee un documento cada vez; los demás esperan.
- La cuenta de prueba solo ofrece documentos de ejemplo (un gasto y un ingreso) con extracción simulada, para que sus visitantes no saturen el servidor.

**RF-13 · App Android**
- La app sale del mismo código Angular que la web. Lo que cambia entre las dos se decide en un único servicio de plataforma.
- Dada la app en Android, cuando inicio sesión, entonces vuelvo a la app con la sesión abierta, sin quedarme en el navegador.
- Dada la app, cuando fotografío un documento, entonces sigue el mismo proceso que un fichero subido (RF-11).
- Dada una opción oculta en el móvil, cuando se llama a su API directamente, entonces se aplican los mismos permisos que en la web: ocultar no protege.
- La app se entrega como APK en las *releases* de GitHub.

**RF-14 · Verificación del correo**
- Se activa por configuración. En la demo está apagada, porque allí solo se usan datos ficticios.
- Dada una cuenta nueva, cuando me registro, entonces recibo un enlace de confirmación y no puedo entrar hasta usarlo.
- Dado un email ya registrado, cuando intento registrarme, entonces veo la misma respuesta que con uno nuevo.
- Dado un enlace caducado o ya usado, cuando lo abro, entonces no confirma nada y puedo pedir otro.
- Dada una cuenta sin confirmar, cuando intento entrar con una contraseña incorrecta, entonces veo el mensaje genérico. Solo con la correcta se avisa de que falta confirmar el correo.
- La cuenta de prueba y la de `admin` se crean ya confirmadas.

**RF-15 · Doble factor**
- Es opcional y está desactivado por defecto. Cada usuario configura el suyo desde su perfil; nadie se lo activa.
- Al activarlo se muestra un código QR (TOTP), y solo queda activo al escribir un código válido.
- Al activarlo se muestran códigos de recuperación de un solo uso, una única vez. Puedo generar otros con la contraseña y un código, y los anteriores dejan de valer.
- La clave que comparten el servidor y la app se cifra en la base de datos, y solo se muestra durante la activación.
- Dado el doble factor activo, cuando entro con la contraseña correcta, entonces no hay sesión hasta escribir el código de la app o uno de recuperación. Los códigos erróneos cuentan para el bloqueo.
- Cambiar la contraseña por correo no desactiva el doble factor.
- Para desactivarlo se piden la contraseña y un código.
- Dada la cuenta de prueba, cuando intento activarlo, entonces no se permite.
- Limitación aceptada: sin el móvil y sin códigos de recuperación, no se puede recuperar la cuenta.
- No hay códigos por SMS ni por correo.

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

Un trimestre que acaba antes de la fecha de inicio de la actividad no cuenta: no tiene obligación, casillas ni saldo, aunque se haya declarado. **Supuesto, pendiente de asesor.**

**Obligación de presentar el 130.** No está obligado quien cumpla cualquiera de estas:

| Causa | Condición | Desde |
|---|---|---|
| Retenciones | Actividad profesional y al menos el 70 % de los ingresos del año anterior con retención | 2026 |
| Retenciones, al iniciar la actividad | Lo mismo, medido sobre los ingresos del 1 de enero al fin del trimestre | 2026 |
| Devolución | En el año de referencia, cifra de negocios inferior a 85.000 € **y** cuota diferencial negativa que, en valor absoluto, iguala o supera los pagos fraccionados | 2027 |

| Ejercicio | Tipo del 130 |
|---|---|
| 2026 | 20 % |
| 2027 | 19 % (cifra de negocios del año de referencia inferior a 250.000 €, o sin actividad en él) |

Fuentes: [RDL 43/2026](https://www.boe.es/buscar/doc.php?id=BOE-A-2026-24701), art. 2, y [Reglamento del IRPF](https://www.boe.es/buscar/act.php?id=BOE-A-2007-6820), arts. 109 y 110.

Pendiente de asesor:
- imputar retenciones por devengo o cobro;
- que el año de referencia de 2027 sea 2025 (deducido de los plazos, no consta como tal en la norma);
- que al iniciar la actividad el 70 % se mida sobre el acumulado del año;
- que un trimestre sin obligación de presentar el 130 no cuente en las casillas 05 y 15 de los siguientes;
- que la cifra de negocios se eleve al año por días;
- que al iniciar la actividad, sin ingresos todavía, se esté obligado;
- que la exención por devolución valga también sin actividad en el año de referencia (cifra de negocios 0);
- que un trimestre anterior al inicio de la actividad no cuente en el 130.

## Casos de prueba de referencia

Neto del año anterior superior a 12.000 €, salvo en CP-07. Obligado al 130, salvo en CP-13.

| ID | Datos | Esperado |
|---|---|---|
| CP-01 | 1T 2027: ingresos base 5.000, IVA 1.050, retención 300; gastos base 1.000, IVA 210, deducibles al 100 % | 303: **840,00** · 130: c04 760,00, pago **460,00** · Apartar **1.300,00** |
| CP-02 | Los datos de CP-01 en 2026 | 130: c04 800,00, pago **500,00** |
| CP-03 | CP-01 declarado. 2T: ingresos base 4.000, IVA 840, retención 300; gastos base 500, IVA 105 | 303: **735,00** · 130: c04 1.425,00, c05 460,00, c06 600,00, pago **365,00** |
| CP-04 | Gasto base 100, IVA 21, 50 % en IVA y 0 % en IRPF | Deduce **10,50** en el 303 y **0,00** en el 130 |
| CP-05 | 1T: cuotas de ingresos 100, deducibles 300. 2T: cuotas de ingresos 500, deducibles 0 | 303 a apartar: 1T **0,00** · 2T **300,00** |
| CP-06 | Datos de CP-01 y CP-03 en 2027, con el 1T **sin declarar** | 130: 1T 460,00 y 2T 365,00 (suma **825,00**) · Apartar **2.400,00** |
| CP-07 | 2027, neto anterior 8.000, sin retenciones. 1T: ingresos 1.000, gastos 600. 2T (solo el trimestre): ingresos 2.000, gastos 600 | 1T: c19 −24,00, pago **0,00** · 2T: c05 76,00, c15 24,00, pago **142,00** |
| CP-08 | Datos de CP-03, pero el 1T se declaró con c07 de 400,00 en vez de 460,00 | 130 del 2T: c05 400,00, pago **425,00** · aviso de diferencias en el 1T |
| CP-09 | 4T: cuotas de ingresos 200, deducibles 1.000. 1T siguiente: ingresos 1.000, deducibles 200 | 4T: −800,00 · 1T: **0,00** si se compensa, **800,00** si se devuelve |
| CP-10 | Sin retenciones. 2026 completo: ingresos 10.000, gastos 2.000, c07 declaradas de 1T a 3T 1.200. 1T 2027: ingresos 2.000, gastos 500. En el perfil de 2027 el neto anterior sigue siendo superior a 12.000 € | 4T 2026: c04 1.600,00, pago **400,00** · 1T 2027: c04 285,00, c05 0,00, pago **285,00** |
| CP-11 | Ingreso de base 0,50 al 21 % | Cuota **0,11** (no 0,10) |
| CP-12 | CP-01, anulando un ingreso de base 1.000, IVA 210 y sin retención | 303: **630,00** · 130: c04 570,00, pago **270,00** · su número se puede volver a usar |
| CP-13a | Profesional con el 70,00 % del año anterior con retención / con el 69,99 % | **No obligado** / obligado |
| CP-13b | 2027. Año de referencia: cifra 84.999,99, cuota −1.500, pagos 1.500 / pagos 1.600 | **No obligado** / obligado |
| CP-13c | Profesional que inicia en 2027. 1T: ingresos 1.000, de ellos 700 con retención | **No obligado** en el 1T |

## Requisitos no funcionales

| ID | Requisito | Verificación |
|---|---|---|
| RNF-01 | Cada usuario ve solo sus datos | Prueba de acceso cruzado en cada endpoint |
| RNF-02 | Contraseñas con hash, HTTPS y sin datos personales en logs | Revisión y escaneo de secretos en CI |
| RNF-03 | Panel en menos de 2 s con 500 registros | Medición en la demo desplegada |
| RNF-04 | Usable a 360 px de ancho y con teclado, sin errores críticos de accesibilidad | axe en las pantallas principales |
| RNF-05 | El motor fiscal es puro y sin acceso a datos | Pruebas unitarias de CP-01 a CP-13 |
| RNF-06 | El entorno completo se levanta con `docker compose up --build`, siguiendo solo el README. El OCR real es opcional: se activa con `COMPOSE_PROFILES=ocr`, porque descarga 3,5 GB | Prueba en una copia limpia, sin .NET, Node ni PostgreSQL instalados |
| RNF-07 | Los documentos subidos no salen del servidor, no se guardan y su contenido no aparece en logs; el servicio de OCR no es accesible desde fuera | Prueba automática e inspección de logs y puertos |
| RNF-08 | La respuesta del OCR se trata como no confiable: se valida contra un esquema y nunca ejecuta acciones | Prueba con un documento que contiene instrucciones |
| RNF-09 | El proveedor de OCR se puede cambiar sin tocar ingresos, gastos ni motor fiscal | El simulado y el local comparten interfaz y pruebas |
| RNF-10 | Solo se usan módulos, temas y paquetes gratuitos de ABP; ninguna clave ni código de licencia en el repositorio | Comprobación en CI: falla si aparece `AbpLicenseCode`, `nuget.abp.io` o un paquete Pro |
| RNF-11 | La web y la app usan la misma API, que solo acepta los orígenes autorizados | Prueba con un origen no autorizado |

## Restricciones

- Una persona, 15 h por semana.
- ABP 10.6 en su versión gratuita ([LGPL-3.0](https://github.com/abpframework/abp)), con .NET 10, PostgreSQL 18, Angular 22 y el tema LeptonX Lite.
- Plantilla abierta de una capa (`app-nolayers`): **un solo proyecto de API** organizado en carpetas por módulo.
- Sin multi-tenancy. ABP no separa por sí solo los datos de cada usuario: el filtro es propio y lo verifica RNF-01.
- ABP aporta cuentas, permisos, ajustes y auditoría. No se vuelven a programar. La excepción son las pantallas de RF-14 y RF-15, que la documentación de ABP sitúa en su versión de pago: se programan sobre ASP.NET Core Identity.
- Docker Compose en local y en la demo, con las mismas imágenes. La app Android se compila fuera de Docker.
- Entrega del TFM: README completo, repositorio en GitHub, despliegue, slides, vídeo y usuario de prueba.

## Plan y esfuerzo

Las horas son **supuestas**; todavía no se ha medido nada. Los bloques 1 a 4 suman 150 h. Si al terminar el bloque 4 se han gastado más de 165 h, primero se quita el aviso de diferencias de RF-07. Si no basta, se quita también el OCR real y queda solo el simulado.

| Bloque | Contenido | Horas |
|---|---|---|
| 1 | Esqueleto con ABP, inicio de sesión, Docker, CI y primer despliegue | 36 |
| 2 | RF-01 y RF-02, con 6 h para las reglas de contraseña y el bloqueo | 26 |
| 3 | RF-03 y RF-04 | 44 |
| 4 | Motor fiscal: RF-05 y RF-06 | 44 |
| 5 | RF-07, RF-08 y RF-09 | 24 |
| 6 | OCR de gastos e ingresos: RF-11 | 44 |
| 7 | README, slides y vídeo | 20 |
| | **Total** | **238** |

238 h son unas **16 semanas**. Sin el OCR serían 194 h. No están contados RF-10, el doble factor (RF-15, unas 16 h), la verificación del correo (RF-14, unas 10 h) ni la app Android (RF-13), que sumaría unas 30 h y solo se empieza con la web desplegada.

Las pantallas se diseñan para móvil desde el bloque 2, se haga o no la app.

## Cerrado significa

- [ ] CP-01 a CP-13 pasan en CI.
- [ ] Los criterios de los RF imprescindibles y los RNF se verifican.
- [ ] La demo desplegada cumple RF-09.
- [ ] RF-11 funciona con el modelo local desplegado, en un gasto y en un ingreso ficticios.
- [ ] El entorno se levanta con Docker en una copia limpia.
- [ ] El README tiene los seis apartados del TFM.
- [ ] Slides y vídeo están publicados y enlazados.
- [ ] `output/` y `tmp/` no están en el repositorio publicado.

## Modelo de OCR

Decidido el 2026-12-23: el OCR usa un modelo local. Se descarta Mistral porque [su modo gratuito no incluye uso de la API](https://docs.mistral.ai/admin/billing-usage/usage-limits), y los modelos gratuitos en la nube, porque un justificante lleva datos personales.

**El modelo es [NuExtract3](https://huggingface.co/numind/NuExtract3-GGUF)** (Q4_K_M, licencia Apache 2.0), servido con [llama.cpp](https://llama.app). Se eligió con una [prueba](../tools/ocr-benchmark/README.md) de diez documentos ficticios, cinco gastos y cinco ingresos, con 4 CPU y 8 GB:

| Modelo | Campos correctos | Datos inventados | Documento más lento | Pico de memoria |
|---|---|---|---|---|
| Mínimo | 63 de 70 | 0 | menos de 30 s | 8 GB |
| **NuExtract3** | 65 | 2, en un documento | 26,7 s | 6,0 GB |
| Qwen3.5-2B | 65 | 4 | 24,2 s | 5,2 GB |
| Granite Vision 5.0 4B | 65 | 3 | 51,6 s | 7,2 GB |
| GLM-OCR | 49 | 5 | 41,2 s | 3,6 GB |
| PaddleOCR-VL 1.8 | 0 | 9 | 46,9 s | 3,8 GB |

**Ningún modelo cumple por sí solo «nada inventado».** NuExtract3 falla en un ticket que solo dice «IVA incluido»: da el total como base y 0 de cuota. Ese caso lo corrige la API (RF-11).

Límites conocidos:

- De una factura con varios tipos de IVA solo lee el primero y no avisa. Falta decidir cómo se detecta (B6-03).
- El margen hasta los 30 s es de entre 1 y 3 s en el equipo de la prueba, y con el procesador ocupado se superan. Hay que repetir la medida en el servidor real.
- Un gasto sin IVA, como un seguro, se lee igual que un ticket sin desglose: la base y la cuota quedan vacías y se rellenan a mano.
- Son diez documentos ficticios: sirven para elegir, no garantizan el mismo acierto con facturas reales.
- La estimación del bloque 6 no se ha revisado tras este cambio.

## Riesgos abiertos de ABP y Android

- **Plantilla abierta: probada el 2026-12-22.** `--use-open-source-template` genera ABP 10.6.1 sin paquetes de pago; la API y Angular compilan, y las migraciones y el inicio de sesión contra la API funcionan con PostgreSQL 18.
- **Dependencias vulnerables:** la plantilla arrastra `YamlDotNet` 16.3.0 (gravedad alta) y `MessagePack` 3.1.7 (moderada). Hay que actualizarlas en el bloque 1.
- **Valores por defecto:** antes de publicar hay que cambiar la contraseña de `admin`, la frase de cifrado, la del certificado y las contraseñas de Docker que trae la plantilla.
- **Inicio de sesión: resuelto en `B1-04`.** Entrar, salir y renovar la sesión funciona con la API y Angular ejecutados directamente y con todo en Docker.
- **Inicio de sesión en Android:** ABP no documenta Capacitor. Se prueba antes de invertir en el resto de RF-13.

## Siguiente paso

Hacer cinco entrevistas cortas a autónomos, en paralelo al bloque 1, y empezar ese bloque siguiendo el [diseño técnico](design.md).
