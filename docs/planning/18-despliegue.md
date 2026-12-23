# Guía de despliegue de la demo del TFM

Cómo publicar la demo definida en los [requisitos](../requirements.md). Todavía no hay nada desplegado.

## Qué debe cumplir

| Tema | Regla |
|---|---|
| Datos | Solo sintéticos |
| Acceso | Cuenta de prueba con lectura y escritura, y registro abierto |
| Restauración | Cada noche se restaura la cuenta de prueba y se borran las cuentas registradas |
| Tickets y facturas | Se procesan y se descartan; no se guardan ficheros |
| OCR | Cuenta de prueba: solo simulado. Cuentas registradas: modelo local en el servidor, sin claves ni servicios externos |
| Clave maestra de cifrado | En los secretos del alojamiento, nunca en la base de datos ni en el repositorio |
| Aviso | «Usa solo datos ficticios. Sin validez fiscal» en toda pantalla pública |
| Seguridad | HTTPS, límite de intentos por IP en el acceso y sin secretos en el repositorio |

## Contenedores

| Servicio | Qué hace |
|---|---|
| `db` | PostgreSQL 18, con los datos en un volumen |
| `migrator` | Crea las tablas y el certificado que firma los accesos, y termina. Más adelante, también los datos de ejemplo |
| `api` | API con ABP y .NET 10 |
| `web` | Angular compilado, servido con nginx |
| `proxy` | Solo en la demo: Caddy, que da HTTPS y es el único accesible desde fuera |
| `ocr-model` | Opcional: descarga el modelo de OCR la primera vez, comprueba su SHA-256 en cada arranque y termina |
| `ocr` | Opcional: lee los documentos con el modelo local |

Los dos últimos solo arrancan con `COMPOSE_PROFILES=ocr` en `.env`. `ocr` es el servidor de [llama.cpp](https://llama.app) (imagen `ghcr.io/ggml-org/llama.cpp:server`, con una versión fija) y el modelo [NuExtract3](../requirements.md#modelo-de-ocr), de 3,5 GB. Solo lo llama la API: no publica puertos y su red no tiene salida a Internet. Carga el modelo al arrancar, lee un documento cada vez y no guarda ninguno. Su log solo contiene errores, porque los avisos de llama.cpp citan parte de las peticiones mal formadas. La API todavía no lo usa: falta `B6-03`.

Las imágenes se compilan enteras dentro de Docker. No se usa el Compose de la plantilla de ABP: exige compilar antes fuera y su contenedor `postgres-db` choca con otros proyectos.

La API se ejecuta en modo producción también en local. La web recibe las direcciones públicas al arrancar (`WEB_URL` y `API_URL`), así que la misma imagen sirve para cualquier entorno.

Local y demo usan las mismas imágenes; cambia la configuración:

| Fichero | Contenido |
|---|---|
| `compose.yaml` | Lo común |
| `compose.override.yaml` | Local: puertos (web 4200, API 5080, PostgreSQL 5434) y acceso sin HTTPS |
| `compose.prod.yaml` | Demo: HTTPS, reinicio automático y un único punto de entrada |
| `deploy/Caddyfile` | Las dos direcciones públicas y a qué contenedor va cada una |
| `.env.example` | Variables necesarias, sin valores reales |

Para programar basta con `db` en Docker; la API y Angular se ejecutan directamente. El entorno completo se levanta antes de publicar.

## Desplegar

Hace falta un servidor Linux con Docker y Git y los puertos 80 y 443 abiertos:

| Recurso | Sin OCR | Con OCR local |
|---|---|---|
| Procesador | Sin requisito probado | 4 vCPU x86-64, sin GPU |
| Memoria | 4 GB | 8 GB y 4 GB de *swap* |
| Disco | Sin requisito probado | 40 GB SSD |

En marcha, los contenedores actuales ocupan unos 400 MB; el resto es margen para compilar las imágenes. Con menos de 4 GB no se ha probado.

El servicio `ocr` se midió el 2026-12-23 con Docker Compose en un portátil, limitado a 4 CPU y 8 GB:

| Medida | Resultado |
|---|---|
| Memoria | 4,1 GB de pico |
| Disco | 3,5 GB del modelo y 1,3 GB de la imagen |
| Arranque | Unos 25 s, con la comprobación del modelo. La primera vez se suma la descarga: 4 min en la prueba |
| Los dos documentos más lentos | Entre 27 y 29 s; hasta 35 s con otros programas usando el procesador |

El límite es de 30 s por documento, así que **apenas hay margen**. Los tamaños de servidor de la primera tabla siguen siendo una previsión: falta repetir la [prueba](../../tools/ocr-benchmark/README.md) en el servidor antes de contratarlo.

1. Apuntar al servidor dos direcciones del dominio, una para la web y otra para la API. Ejemplo: `example.com` y `api.example.com`. Solo registros A (IPv4): con IPv6, la API vería la misma IP para todos los visitantes.
2. En el servidor, descargar el proyecto:

   ```bash
   git clone https://github.com/jimesacardenas/Contelva.git && cd Contelva
   ```

3. Crear `.env` con secretos aleatorios, cambiando las dos direcciones. Se hace **una sola vez**: repetirlo deja inservibles la base de datos y el certificado de accesos.

   ```bash
   (umask 077; {
     echo "COMPOSE_FILE=compose.yaml:compose.prod.yaml"
     echo "WEB_URL=https://example.com"
     echo "API_URL=https://api.example.com"
     echo "COMPOSE_PROFILES=ocr"
     for name in POSTGRES_PASSWORD ADMIN_PASSWORD ENCRYPTION_PASSPHRASE CERTIFICATE_PASSPHRASE; do
       echo "$name=$(openssl rand -hex 24)"
     done
   } > .env)
   ```

   Las direcciones van sin barra final. `COMPOSE_FILE` evita levantar por error la configuración local. `COMPOSE_PROFILES=ocr` activa el OCR; sin esa línea, la demo funciona sin él.

4. Guardar una copia de `.env` en un gestor de contraseñas.
5. Levantar todo:

   ```bash
   docker compose up -d --build --wait
   ```

6. Abrir la web, entrar con `admin` y la contraseña `ADMIN_PASSWORD`, y salir.

Caddy pide los certificados al arrancar y los renueva solo. Si la web no abre por HTTPS, el motivo está en `docker compose logs proxy`; lo más habitual es que el dominio aún no apunte al servidor.

### Actualizar

Primero, una [copia de la base de datos](#copiar-y-restaurar). Después:

```bash
git switch master && git pull --ff-only
docker compose pull db proxy && docker compose build --pull
docker compose up -d --wait --force-recreate
```

La segunda línea trae también los parches de seguridad de las imágenes base. La web se corta unos segundos y las tablas se actualizan solas.

### Volver a una versión anterior

```bash
docker compose stop proxy web api
git checkout <commit>
docker compose build
```

Si la versión nueva cambió las tablas, hay que restaurar la copia hecha antes de actualizar. Si no, basta con `docker compose up -d --wait --force-recreate`.

### Copiar y restaurar

```bash
(umask 077; docker compose exec -T db pg_dump -U contelva -Fc contelva > ../contelva-$(date +%F-%H%M).dump)
```

La copia debe guardarse fuera del servidor. Restaurarla **borra los datos actuales**, así que antes conviene hacer otra copia:

```bash
docker compose stop proxy web api
docker compose exec -T db pg_restore --list < ../<copia>.dump > /dev/null && docker compose exec -T db dropdb -U contelva --force contelva
docker compose exec -T db createdb -U contelva contelva
docker compose exec -T db pg_restore -U contelva -d contelva --single-transaction < ../<copia>.dump
docker compose up -d --wait --force-recreate
```

La segunda línea comprueba que la copia se puede leer antes de borrar nada. Si falla, hay que parar ahí.

Esta copia no incluye `.env` ni el volumen `keys`. Sin `keys`, los usuarios tienen que volver a entrar, pero no se pierden datos. Sin `.env` no se podrán leer los datos cifrados.

`docker compose down` conserva los datos; `docker compose down -v` los borra.

### Probarlo en local

Con `WEB_URL=https://contelva.localhost` y `API_URL=https://api.contelva.localhost`, Caddy usa un certificado propio y el navegador avisa de que no es de confianza. La integración continua hace esta prueba en cada pull request.

Swagger solo está disponible en desarrollo.

## App Android (opcional)

Se compila en el equipo de desarrollo, se prueba en un emulador y se publica como APK en las *releases* de GitHub. La API debe aceptar el origen `https://localhost`, que es el que usa Capacitor en Android. La clave de firma no se sube al repositorio.

## Pendiente de decidir

Falta decidir el proveedor, la región, la URL y el coste. El alojamiento debe admitir Docker Compose y tener los recursos de [Desplegar](#desplegar). Se resuelve en `B1-07`, antes de que acabe el bloque 2.

## Antes de publicar

- [ ] No hay datos ni secretos reales.
- [ ] Un usuario no puede ver los datos de otro.
- [ ] La restauración nocturna se ha probado.
- [ ] El aviso se muestra.
- [ ] La cuenta de prueba solo usa el OCR simulado y el servicio `ocr` no es accesible desde fuera.
- [ ] Se han cambiado la contraseña de `admin` y los secretos de la plantilla.
- [ ] No hay paquetes de pago de ABP ni claves de licencia.
- [ ] El README incluye la URL y el usuario de prueba.
