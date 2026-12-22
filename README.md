# Contelva

Contelva ayuda a un autónomo en España a saber **cuánto apartar para el IVA y el IRPF** a partir de sus ingresos y gastos. Es mi trabajo de fin de máster (TFM).

**Estado:** esqueleto de la aplicación con inicio de sesión. Todavía no calcula impuestos ni está desplegada.

## Arrancar en local

Necesitas Docker, .NET SDK 10 o posterior, Node.js 24.15 o posterior, Yarn 1 y el [CLI de ABP](https://abp.io/docs/latest/cli).

1. Crea `.env` a partir de `.env.example` y elige una contraseña para PostgreSQL.
2. Crea `Contelva/appsettings.secrets.json` a partir de `Contelva/appsettings.secrets.example.json`, con esa misma contraseña. En `Seed:AdminPassword` pon la contraseña que tendrá `admin`: mínimo 12 caracteres. Git ignora los dos ficheros.
3. Prepara la base de datos y las dependencias:

```bash
docker compose up -d --wait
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

La API no arranca si falta un valor obligatorio, y tampoco si conserva `CHANGE_ME` o una contraseña pública de ABP.

| Valor | Variable de entorno | Cuándo hace falta |
|---|---|---|
| Conexión a PostgreSQL | `ConnectionStrings__Default` | Siempre |
| Contraseña de `admin` | `Seed__AdminPassword` | Al aplicar migraciones |
| Frase de cifrado | `StringEncryption__DefaultPassPhrase` | Fuera de desarrollo |
| Contraseña del certificado | `AuthServer__CertificatePassPhrase` | Fuera de desarrollo |
| Ruta del certificado | `AuthServer__CertificatePath` | Fuera de desarrollo, si no es `openiddict.pfx` en la carpeta de la API |

`appsettings.secrets.json` solo se lee en desarrollo, y las variables de entorno tienen prioridad sobre él. `Seed:AdminPassword` solo se usa al crear el usuario `admin`; cambiarla después no modifica una cuenta que ya existe.

### Pruebas

`dotnet test Contelva.Tests` y, dentro de `angular`, `yarn test --watch=false`.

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
