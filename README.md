# Contelva

[![CI](https://github.com/jimesacardenas/Contelva/actions/workflows/ci.yml/badge.svg)](https://github.com/jimesacardenas/Contelva/actions/workflows/ci.yml)

Contelva ayuda a un autónomo en España a saber **cuánto apartar para el IVA y el IRPF** a partir de sus ingresos y gastos. Es mi trabajo de fin de máster (TFM).

**Estado:** esqueleto de la aplicación con inicio de sesión. Todavía no calcula impuestos ni está desplegada.

## Arrancar con Docker

Solo necesitas Docker.

1. Crea `.env` a partir de `.env.example` y da un valor a cada variable. Usa letras y números; `ADMIN_PASSWORD` debe tener 12 caracteres como mínimo.
2. Levanta todo:

```bash
docker compose up --build --wait
```

La web queda en <http://localhost:4200> y la API en <http://localhost:5080>. Entra con el usuario `admin` y la contraseña de `ADMIN_PASSWORD`. La primera vez tarda unos minutos, porque compila las imágenes.

El OCR real es opcional. Para activarlo, añade `COMPOSE_PROFILES=ocr` a `.env` antes de levantar todo: descarga un modelo de 3,5 GB la primera vez y necesita unos 8 GB de memoria para Docker.

Para publicarlo con HTTPS, sigue la [guía de despliegue](docs/planning/18-despliegue.md).

Para pararlo, `docker compose down`. Los datos se conservan en un volumen; con `docker compose down -v` se borran.

## Arrancar en local

Es la forma cómoda de programar: solo la base de datos va en Docker. Para antes la web de Docker, porque usa el mismo puerto.

Necesitas Docker, .NET SDK 10 o posterior, Node.js 24.15 o posterior, Yarn 1 y el [CLI de ABP](https://abp.io/docs/latest/cli).

1. Crea `.env` a partir de `.env.example` y elige una contraseña para PostgreSQL.
2. Crea `Contelva/appsettings.secrets.json` a partir de `Contelva/appsettings.secrets.example.json`, con esa misma contraseña. En `Seed:AdminPassword` pon la contraseña que tendrá `admin`: mínimo 12 caracteres. Git ignora los dos ficheros.
3. Prepara la base de datos y las dependencias:

```bash
docker compose up -d --wait db
cd Contelva
abp install-libs
dotnet run -- --migrate-database
cd ../angular
yarn install --frozen-lockfile
```

4. Arranca la API en una terminal y la web en otra:

```bash
dotnet run --project Contelva
cd angular && yarn start
```

La web queda en <http://localhost:4200> y la API en <https://localhost:44393>. Si el navegador no confía en el certificado, ejecuta `dotnet dev-certs https --trust`.

### Secretos

En `.env`, para Docker: `POSTGRES_PASSWORD`, `ADMIN_PASSWORD`, `ENCRYPTION_PASSPHRASE` y `CERTIFICATE_PASSPHRASE`. Compose los pasa a la API con los nombres de la tabla.

La API no arranca si falta un valor obligatorio, y tampoco si conserva `CHANGE_ME` o una contraseña pública de ABP.

| Valor | Variable de entorno | Cuándo hace falta |
|---|---|---|
| Conexión a PostgreSQL | `ConnectionStrings__Default` | Siempre |
| Contraseña de `admin` | `Seed__AdminPassword` | Al aplicar migraciones |
| Frase de cifrado | `StringEncryption__DefaultPassPhrase` | Fuera de desarrollo |
| Contraseña del certificado | `AuthServer__CertificatePassPhrase` | Fuera de desarrollo |
| Ruta del certificado | `AuthServer__CertificatePath` | Fuera de desarrollo, si no es `openiddict.pfx` en la carpeta de la API |

El certificado firma los accesos; no es el de HTTPS. Si no existe, se crea al aplicar migraciones fuera de desarrollo, y dura cinco años. Si cambias su contraseña, borra también el fichero: con Docker, `docker compose down` y `docker volume rm contelva_keys`. Habrá que volver a iniciar sesión.

`appsettings.secrets.json` solo se lee en desarrollo, y las variables de entorno tienen prioridad sobre él. `Seed:AdminPassword` solo se usa al crear el usuario `admin`; cambiarla después no modifica una cuenta que ya existe.

### Pruebas

`dotnet test Contelva.Tests`, con Docker en marcha porque levanta una base de datos temporal y después de `abp install-libs`, y, dentro de `angular`, `yarn test --watch=false`.

Las pruebas e2e usan el Chrome instalado contra el entorno de Docker, así que antes hay que actualizarlo con `docker compose up --build --wait`. Dentro de `angular`:

| Comando | Para qué |
|---|---|
| `yarn e2e` | Ejecutarlas sin abrir ventana |
| `yarn e2e --headed` | Verlas en Chrome |
| `yarn e2e --ui` | Recorrerlas paso a paso |

Entran como `admin` con la contraseña de `.env`, que debe ser la que tenía al crear la base de datos.

En cada pull request, GitHub Actions repite las pruebas, levanta el entorno con Docker y busca secretos, dependencias vulnerables y paquetes de pago de ABP.

## Documentación

| Si quieres... | Empieza aquí |
|---|---|
| Saber qué se construye | [Requisitos del TFM](docs/requirements.md): es la fuente que manda |
| Saber cómo se construye | [Diseño técnico](docs/design.md) |
| Entender el proyecto en una página | [Documento inicial](docs/00-documento-inicial.md) |
| Ver cómo se llegó a este alcance | [Revisión de la planificación](docs/revision-planificacion.md) |
| Conocer el marco fiscal y sus fuentes | [Investigación normativa](docs/planning/04-investigacion-normativa.md), anterior al RDL 43/2026 |
| Publicar la demo | [Guía de despliegue](docs/planning/18-despliegue.md) |

La planificación anterior del producto completo se retiró el 2026-12-22 y sigue disponible en el historial de Git.
