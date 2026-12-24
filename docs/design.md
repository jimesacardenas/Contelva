# Contelva: diseño técnico

Cómo se construye lo que piden los [requisitos](requirements.md). Si algo no coincide, mandan los requisitos.

> Fecha: 2026-12-22. Base: plantilla abierta `app-nolayers` de ABP 10.6.1, probada ese día. Los nombres de código van en inglés; la interfaz, en español.

## Visión general

```mermaid
flowchart LR
    U[Autónomo o evaluador] --> W
    M[App Android<br/>opcional] --> A
    W[web<br/>Angular + nginx] --> A[api<br/>ABP, .NET 10]
    A --> D[(db<br/>PostgreSQL 18)]
    G[migrator] --> D
    A --> X[ocr<br/>llama.cpp + modelo con visión]
```

La página de acceso y registro la sirve la API, porque es la que trae ABP. El resto de pantallas son de Angular.

## Organización del código

Un solo proyecto de API, con una carpeta por módulo. Cada una contiene sus entidades, servicios y DTO.

| Carpeta | Contenido | Requisitos |
|---|---|---|
| `Accounts/` | Cambios sobre el registro y el perfil de ABP | RF-01 |
| `Profiles/` | Perfil fiscal por ejercicio y bloqueos | RF-02 |
| `Ledger/` | Ingresos, gastos y exportación CSV | RF-03, RF-04, RF-10 |
| `Taxes/` | Estimaciones y declarado | RF-05 a RF-08 |
| `Taxes/Engine/` | Motor fiscal | RF-05, RF-06 |
| `Ocr/` | Extracción de datos de documentos | RF-11 |
| `Demo/` | Datos de ejemplo y restauración | RF-09 |

Las pruebas van en un proyecto aparte, `Contelva.Tests`.

**El motor fiscal no conoce ABP, la base de datos ni el reloj.** Recibe datos y devuelve casillas. Una prueba de arquitectura comprueba que `Taxes/Engine` no usa `Volo.*` ni `Microsoft.EntityFrameworkCore`.

### Angular

Una carpeta por funcionalidad en `angular/src/app`, con el nombre del módulo de la API que usa: `profiles/`, `ledger/`, `taxes/` y `ocr/`. Cada una se carga solo cuando se visita.

| Dónde | Qué contiene |
|---|---|
| `<funcionalidad>/pages/` | Pantallas: piden los datos a la API y controlan la navegación |
| `<funcionalidad>/components/` | Componentes que solo reciben datos, los muestran y avisan de lo que hace el usuario |
| `shared/` | Lo que usan dos o más funcionalidades; nada se crea aquí por adelantado |
| `proxy/` | Cliente de la API. Lo genera `abp generate-proxy` y no se edita a mano |

Una funcionalidad no importa código de otra. Por eso, el formulario de ingresos y gastos pasará de `ledger/` a `shared/` cuando lo use también el OCR. Angular no calcula impuestos: muestra lo que devuelve la API.

## Modelo de datos

```mermaid
erDiagram
    USER ||--o{ TAX_PROFILE : "uno por ejercicio"
    USER ||--o{ INCOME : registra
    USER ||--o{ EXPENSE : registra
    USER ||--o{ TAX_FILING : anota

    TAX_PROFILE {
        uuid Id
        uuid UserId
        int Year
        string ActivityType "profesional o empresarial"
        date ActivityStartDate
        decimal PreviousYearNetIncome
        decimal PreviousYearWithheldPct "solo profesionales"
        decimal OpeningVatCredit
        decimal ReferenceTurnover
        decimal ReferenceTaxBalance "cuota diferencial"
        decimal ReferenceInstalments "pagos fraccionados"
    }
    INCOME {
        uuid Id
        uuid UserId
        string Number
        string Customer
        date IssueDate
        date OperationDate "opcional"
        date AccrualDate
        int IssueYear
        decimal Base
        decimal VatRate
        decimal VatAmount
        decimal WithholdingRate
        decimal WithholdingAmount
        string Source "manual u OCR"
        timestamp VoidedAt "opcional"
    }
    EXPENSE {
        uuid Id
        uuid UserId
        string Supplier
        date Date
        string Concept
        decimal Base
        decimal VatAmount
        decimal VatDeductiblePct
        decimal IncomeTaxDeductiblePct
        string Source "manual u OCR"
        timestamp VoidedAt "opcional"
    }
    TAX_FILING {
        uuid Id
        uuid UserId
        int Model "303 o 130"
        int Year
        int Quarter
        decimal Amount "303 resultado, 130 casilla 07"
        string NegativeOption "compensar o devolver"
        timestamp CreationTime
    }
```

`USER` es la tabla de usuarios de ABP. Reglas que garantiza la base de datos:

- Los importes son `numeric(12,2)` y los porcentajes `numeric(5,2)`. Las fechas fiscales son `date`, sin hora ni zona horaria.
- `TAX_PROFILE` es único por usuario y ejercicio.
- El número de ingreso es único por usuario y `IssueYear`, solo entre los no anulados. Así se puede reutilizar el número de uno anulado (CP-12), y dos altas simultáneas no crean un duplicado.
- Ingresos, gastos y declarado no se editan. Anular rellena `VoidedAt`; corregir lo declarado añade otra fila, y vale la más reciente.

No hay tabla de documentos ni de propuestas de OCR: el fichero no se guarda y la propuesta vive en la pantalla hasta que se confirma. Las estimaciones tampoco se guardan; se calculan al consultarlas.

## Aislamiento entre usuarios

Las cuatro entidades implementan `IUserOwned`. Un filtro global de Entity Framework añade `UserId = usuario actual` a todas las consultas, y el servidor asigna `UserId` al crear: nunca se acepta desde el cliente.

Pedir un registro ajeno equivale a que no exista, así que devuelve 404. Solo la restauración de la demo desactiva el filtro. Cada endpoint tiene su prueba de acceso cruzado (RNF-01).

## Cálculo fiscal

Las reglas de cada ejercicio están en código (`TaxRules2026`, `TaxRules2027`), no en la base de datos: así cambian con revisión y pruebas. Un ejercicio sin reglas da error; no se usan las del anterior.

1. El servicio carga el perfil, los registros no anulados y lo declarado del ejercicio.
2. El motor recorre los trimestres en orden, porque cada uno depende de los anteriores.
3. Devuelve las casillas, si hay obligación de presentar el 130 y su causa, y los registros que componen cada importe.

Detalles que los requisitos dejan abiertos:

| Caso | Decisión |
|---|---|
| Saldo de IVA al empezar el año | Sale del 4T anterior si ese ejercicio está en Contelva. Si no, se usa `OpeningVatCredit`. El perfil conserva el que ya tuviera aunque después se guarde el año anterior |
| Aviso de diferencias | Se compara lo declarado con la estimación actual del mismo trimestre |
| Trimestre sin obligación de 130 | No suma a la casilla 05 ni genera saldo negativo, salvo que se haya declarado. **Supuesto, pendiente de asesor** |
| Perfil no soportado | Responde 422 con las causas y no guarda nada. El perfil que ya hubiera de ese año se queda como estaba |
| Cifra de negocios elevada al año | Por días y sin redondear, para que el redondeo no la cruce con un límite |
| Obligación del 130 en el perfil | `model130`: obligado, no obligado por retenciones o por devolución, o depende de cada trimestre (profesional que inicia ese año) |
| Trimestre anterior al inicio de la actividad | No tiene obligación, casillas ni saldo en el 130. **Supuesto, pendiente de asesor** |
| Registros de una estimación | En el 303, los del trimestre; en el 130, los acumulados desde el 1 de enero. Van en dos listas, ingresos y gastos, con sus datos y lo que aporta cada gasto (`deductibleVat` e `incomeTaxExpense`). Lo que viene de trimestres anteriores no lleva lista propia |
| 130 sin obligación al estimar | `required: false`, la causa (retenciones, devolución o actividad sin empezar), pago 0, sin casillas ni registros |
| Ejercicio sin perfil al estimar | Responde 404, sin cifras |
| Redondeo | Se redondea cada registro y cada casilla, con `MidpointRounding.AwayFromZero` |

## API

Rutas bajo `/api/app`, con sesión obligatoria. El cliente de Angular se genera con `abp generate-proxy`.

| Método y ruta | Uso |
|---|---|
| `GET /profiles/years` | Ejercicios con reglas fiscales, para el selector |
| `GET`, `PUT /profiles/{year}` | Leer o guardar el perfil |
| `GET`, `POST /incomes` | Listar (`year` obligatorio y `quarter` opcional según `AccrualDate`, con los anulados, paginación) o crear |
| `POST /incomes/{id}/void` | Anular |
| `GET`, `POST /expenses` y `POST /expenses/{id}/void` | Igual que en ingresos |
| `GET /incomes/export`, `GET /expenses/export` | CSV |
| `GET /estimates/{year}` | Impuestos a apartar, los cuatro trimestres y avisos, incluido lo pendiente de otros años |
| `GET /estimates/{year}/{quarter}/{model}` | Casillas y registros de un modelo (303 o 130). El 303 no numera casillas: usa conceptos con nombre |
| `GET`, `POST /filings` | Historial de lo declarado o anotar uno nuevo |
| `POST /ocr/extractions` | Fichero y tipo (gasto o ingreso). Devuelve la propuesta |
| `POST /ocr/samples/{kind}` | Propuesta simulada, sin fichero |

Ejemplo, CP-01 en `GET /estimates/2027` (solo el primer trimestre):

```json
{
  "year": 2027,
  "toSetAside": 1300.00,
  "quarters": [
    {
      "quarter": 1,
      "model303": { "estimated": 840.00, "declared": null, "toSetAside": 840.00 },
      "model130": { "required": true, "reason": null, "payment": 460.00, "declared": null, "toSetAside": 460.00 },
      "differences": []
    }
  ]
}
```

Los errores usan el formato de ABP:

| Código | Cuándo |
|---|---|
| 400 | Datos no válidos |
| 401 / 403 | Sin sesión / sin permiso |
| 404 | No existe o es de otro usuario |
| 409 | Número de ingreso repetido o perfil guardado a la vez desde dos sitios |
| 422 | Perfil no soportado, ejercicio sin reglas fiscales, ingreso sin IVA o fichero no admitido |
| 429 | Demasiados intentos |
| 502 / 504 | El servicio de OCR falla / no responde en 30 s |

Fuera de `/api`, la API sí redirige: a la página de acceso o a la de error.

ABP devuelve 403 en los errores de negocio, así que los códigos 409, 422, 502 y 504 hay que asignarlos en `AbpExceptionHttpStatusCodeOptions`.

## OCR

```mermaid
sequenceDiagram
    actor U as Autónomo
    participant W as Angular
    participant A as API
    participant X as ocr (llama.cpp)
    U->>W: Elige gasto o ingreso y un fichero
    W->>A: POST /ocr/extractions
    A->>A: Comprueba tamaño, formato real y páginas
    A->>X: Imagen y esquema, por la red interna
    X-->>A: Respuesta
    A->>A: Valida contra el esquema y descarta el fichero
    A-->>W: Propuesta y avisos
    U->>W: Corrige y confirma
    W->>A: POST /expenses o /incomes
```

- `IDocumentExtractor` tiene dos versiones, `LocalExtractor` y `SimulatedExtractor`. La integración continua solo usa la simulada.
- Lo que no pasa el esquema llega vacío a la pantalla. El texto leído es siempre un dato: no se interpreta como instrucción ni como HTML.
- Los registros técnicos guardan el resultado y la duración, nunca el contenido ni el nombre del fichero. La auditoría de ABP no guarda los parámetros de ninguna llamada.
- `ocr` es el servidor de [llama.cpp](https://llama.app) (`ghcr.io/ggml-org/llama.cpp:server`, con una versión fija), con la API compatible con OpenAI. No publica puertos y va en una red interna, sin salida a Internet, que solo comparte con la API (RNF-07). El modelo es [NuExtract3](requirements.md#modelo-de-ocr), con un límite de 600 *tokens* por imagen para no pasar de 30 s.
- Es opcional: solo arranca con `COMPOSE_PROFILES=ocr`. La API no lo espera, así que sin él funciona todo lo demás.
- `ocr-model` descarga el modelo a un volumen la primera vez, comprueba su SHA-256 en cada arranque y termina.
- Carga el modelo al arrancar y lee un documento cada vez; los demás esperan.
- No guarda documentos: su disco es de solo lectura, y la caché de peticiones y la consulta de lecturas en curso de llama.cpp están desactivadas.
- Un PDF hay que convertirlo en imagen antes de pasarlo al modelo.
- NuExtract3 no recibe un *prompt*: los campos van como plantilla e instrucciones en `chat_template_kwargs`. La [prueba](../tools/ocr-benchmark/README.md) tiene un ejemplo.
- La retención llega con el signo impreso, casi siempre negativo. La API usa su valor absoluto antes de comprobar el total.
- Una cuota 0 con la base igual al total se vacía antes de devolver la propuesta (RF-11). El aviso de los 0,02 € no lo detecta, porque la suma cuadra.

## Acceso y seguridad

- La web usa código de autorización con PKCE. El cliente de Angular solo admite ese flujo y la renovación de sesión; se quitaron `password` y `client_credentials`, que traía la plantilla.
- La sesión se renueva sola antes de que caduque el token de acceso, y se recupera al volver a abrir la web. Cada token de renovación sirve una sola vez y dura 14 días.
- La API solo da permiso a los orígenes de `App:CorsOrigins`, escritos completos y separados por comas. No admite comodines.
- Fuera de desarrollo, la API no arranca si falta un secreto o si conserva un valor público de la plantilla.
- `/health-status` solo devuelve el estado, sin detalles. Se quitó el panel `/health-ui` de la plantilla porque arrastraba `YamlDotNet`, con una vulnerabilidad conocida.
- El registro de ABP avisa si un email ya existe. Se sustituye por el mensaje genérico de RF-01, tanto en la API como en la página de registro. El mismo mensaje vale para un nombre de usuario repetido o no válido, y para el cambio de perfil.
- Pedir el cambio de contraseña responde igual si el email no existe o si el correo no se puede enviar. El fallo queda en el log, con el id del usuario.
- El CSV neutraliza las celdas que empiezan por `=`, `+`, `-` o `@` en los campos de texto, para que una hoja de cálculo no las ejecute.
- El límite de intentos por IP se aplica al acceso, al registro y al OCR. En el acceso y el registro son 10 envíos por minuto en total, contando los demás formularios de cuenta: contraseña y perfil. Detrás de Caddy, la API usa la IP que le pasa ese proxy, que descarta la que envíe el cliente.
- Los registros técnicos no guardan emails ni contraseñas (RNF-02). El log de texto oculta cualquier email al escribirlo. Los registros de auditoría y seguridad de ABP identifican al usuario por su id, sin su nombre, los parámetros de las llamadas ni el texto de los errores; sí guardan la IP y el navegador, para investigar ataques. Las peticiones correctas de ASP.NET Core y OpenIddict no se escriben en el log, porque incluyen la dirección completa y lo enviado.
- En la demo solo se publican los puertos de Caddy. La API y la base de datos no son accesibles desde fuera.

### Seguridad de la cuenta (pendiente de programar)

- **Contraseña (RF-01):** longitud mínima y bloqueo se fijan con los ajustes de ABP Identity. La lista de contraseñas comunes es un validador propio en `Accounts/`, con la lista en el repositorio. Al programarlo, el mínimo de `RequiredSecrets.AdminPasswordMinLength` y el del README pasan de 12 a 15: ABP no valida la contraseña inicial de `admin`.
- **Mensajes del acceso (RF-01):** ABP avisa de que una cuenta está bloqueada, y eso revela que existe. Se sustituye por el mensaje de credenciales incorrectas, en la página y en la API. Hay que comprobarlo con una prueba en la versión instalada.
- **Doble factor (RF-15):** TOTP de ASP.NET Core Identity, desactivado por defecto. Las pantallas de activación y del segundo paso del acceso son páginas propias en `Accounts/`, junto a las de ABP. La clave TOTP se cifra con AES-GCM y un *nonce* aleatorio, con una clave maestra de 32 bytes que llega como secreto del entorno: quien copie la base de datos no puede generar códigos. No se usa `IStringEncryptionService` de ABP porque su vector de inicialización es fijo y no detecta si alguien altera el dato. La web no cambia su flujo: el segundo paso ocurre en la página de acceso de la API.
- **Verificación del correo (RF-14):** confirmación de ASP.NET Core Identity, con el inicio de sesión cerrado hasta confirmar. Se activa por configuración y está apagada en la demo. Donde se active necesita un servidor SMTP; en desarrollo hoy no se envía ningún correo.

## Demo

`Demo:Enabled` activa los datos de ejemplo, el aviso fijo y la restauración, que se ejecuta cada noche a las 3:00 (hora de Madrid) en una sola transacción. Borra las cuentas de visitantes con todo lo suyo y deja la de prueba como al principio.

La cuenta de prueba solo usa el OCR simulado, para no saturar el servidor, y no puede cambiar su contraseña, su email o su nombre de usuario: un visitante dejaría fuera a los demás. La API lo rechaza aunque la pantalla lo oculte.

## Pantallas

Todas se diseñan primero para 360 px.

| Pantalla | Contenido |
|---|---|
| Inicio | Impuestos a apartar y desglose por trimestre |
| Ingresos / Gastos | Lista, alta manual, alta con OCR y anulación |
| Detalle de modelo | Casillas, registros que las forman y lo que no incluye |
| Declarado | Historial y alta por modelo y trimestre |
| Perfil fiscal | Datos del ejercicio, o por qué no está soportado |

**Selector de ejercicio.** Inicio, Ingresos, Gastos, Declarado y Perfil fiscal muestran el año elegido y permiten cambiarlo. Se abren en el año actual, y la elección se mantiene al pasar de una pantalla a otra. Solo ofrece los años con reglas fiscales, y en todos se puede consultar, registrar y declarar.

**Detalle de modelo.** Está en `/estimates/{año}/{trimestre}/{modelo}` y no aparece en el menú: se llega desde Inicio. «Lo que no incluye» es una lista fija por modelo, sacada de «Fuera de alcance» de los requisitos. Un trimestre anterior al inicio de la actividad se muestra como no obligado, con esa causa y sin el aviso de la declaración anual.

**Impuestos pendientes de otro año.** El 4T se presenta en enero del año siguiente. Si queda algún trimestre sin declarar de otro ejercicio, Inicio lo avisa con su importe, por ejemplo «Te falta apartar 400,00 € de 2026», y un enlace a ese año.

## Identidad visual

**Tique, en tonos Bruma.** El importe que hay que apartar aparece en un tique de papel blanco, con el borde inferior en zigzag, sobre un azul pastel. El logotipo es ese mismo tique.

| Uso | Color |
|---|---|
| Fondo de marca | `#CBDDEE` |
| Texto y logotipo | `#1C2F45` |
| Texto secundario | `#4A5D73` |
| Botones y enlaces | `#2F5D9B` |
| Acento | `#FF9F66` |
| Tique, tablas y formularios | `#FFFFFF` |
| Confirmación | `#1F7A4D` |
| Error | `#B3261E` |

- **El fondo de marca a toda pantalla** se usa solo en el inicio, el acceso y el icono de Android. En el resto va en la cabecera, y el contenido sobre blanco.
- **El tique** se reserva para el importe que hay que apartar y el detalle de cada modelo.
- **El acento** es siempre un fondo con texto oscuro. Marca el trimestre actual o lo pendiente, nunca un error.
- El verde y el rojo van sobre blanco. Ningún aviso depende solo del color: lleva también icono o texto.
- La letra es Familjen Grotesk, servida desde la propia aplicación, sin llamar a Google Fonts.
- Solo hay modo claro.

Los colores se definen una vez, como variables CSS, y se aplican al tema LeptonX Lite. La página de acceso la sirve la API y necesita sus propios estilos.

### Componentes

Se usan los que trae la plantilla: Bootstrap 5, los componentes de ABP, ng-bootstrap y ngx-datatable en escritorio, con tarjetas en móvil. No se añade otra librería. Las fechas usan el campo nativo del navegador.

ng-bootstrap declara soporte hasta Angular 21 y ngx-datatable hasta Angular 20. En `B1-01` se comprobó con Angular 22 que funcionan la tabla, los menús, las ventanas y las pestañas.

## App Android (RF-13, opcional)

Capacitor empaqueta el mismo Angular. `PlatformService` es el único sitio que pregunta si se ejecuta dentro de la app. Tiene su propio cliente de acceso, `Contelva_Android`, y vuelve a la app mediante App Links. Lo primero es un prototipo del inicio de sesión: si no funciona bien, se queda en web.

## Pruebas

| Nivel | Qué cubre |
|---|---|
| Unitarias | CP-01 a CP-13 y las reglas del motor |
| Integración, con PostgreSQL real | Endpoints, acceso cruzado, números repetidos y restauración. La API completa se levanta con la configuración de producción sobre una base de datos temporal en Docker, y cada usuario entra como en la web |
| Extremo a extremo | Registro, perfil, ingreso, gasto y estimación; OCR simulado; axe |

## Decisiones

| Decisión | Alternativa descartada | Motivo |
|---|---|---|
| ABP gratuito | ASP.NET Core sin ABP | Trae cuentas, permisos y auditoría |
| Un proyecto de API | Plantilla por capas | Una sola persona y pocos módulos |
| Filtro por usuario | Un *tenant* por autónomo | Cada autónomo es un único usuario |
| Calcular al consultar | Guardar estimaciones | Evita datos desfasados; son pocos registros |
| Reglas en código | Reglas en base de datos | Cambian una vez al año y necesitan pruebas |
| Componentes de la plantilla | PrimeNG o Angular Material | Evita duplicar estilos y peso |
| OCR con un modelo local | Mistral u otro servicio en la nube | Sin claves ni coste por documento, y los datos no salen del servidor |
| No guardar documentos | Almacén de ficheros | Menos coste y menos datos que proteger |

## Por decidir

- [ ] Alojamiento y dominio.
- [ ] Biblioteca para contar las páginas de un PDF y convertirlo en imagen, con licencia compatible.
- [ ] Cómo detectar una factura con varios tipos de IVA: el modelo solo devuelve el primero.
- [ ] Proveedor SMTP, si se activa RF-14.
