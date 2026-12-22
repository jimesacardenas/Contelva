# Guía de despliegue de la demo del TFM

Cómo publicar la demo definida en los [requisitos](../requirements.md). Todavía no hay nada desplegado.

## Qué debe cumplir

| Tema | Regla |
|---|---|
| Datos | Solo sintéticos |
| Acceso | Cuenta de prueba con lectura y escritura, y registro abierto |
| Restauración | Cada noche se restaura la cuenta de prueba y se borran las cuentas registradas, incluidas sus claves de OCR |
| Tickets y facturas | Se procesan y se descartan; no se guardan ficheros |
| OCR | Cuenta de prueba: solo simulado. Cuentas registradas: con su propia clave de Mistral |
| Clave maestra de cifrado | En los secretos del alojamiento, nunca en la base de datos ni en el repositorio |
| Aviso | «Usa solo datos ficticios. Sin validez fiscal» en toda pantalla pública |
| Seguridad | HTTPS, límite de intentos por IP en el acceso y sin secretos en el repositorio |

## Contenedores

| Servicio | Qué hace |
|---|---|
| `db` | PostgreSQL 18, con los datos en un volumen |
| `migrator` | Crea las tablas y los datos de ejemplo, y termina |
| `api` | API con ABP y .NET 10 |
| `web` | Angular compilado, servido con nginx |

La plantilla de ABP trae un Compose solo para local, que hay que adaptar: usa PostgreSQL 14, imágenes que exigen compilar antes fuera de Docker y el nombre de contenedor `postgres-db`, que choca con otros proyectos.

Local y demo usan las mismas imágenes; cambia la configuración:

| Fichero | Contenido |
|---|---|
| `compose.yaml` | Lo común |
| `compose.override.yaml` | Local: puertos y contraseñas de desarrollo. PostgreSQL en el 5434 |
| `compose.prod.yaml` | Demo: HTTPS y secretos del alojamiento |
| `.env.example` | Variables necesarias, sin valores reales |

Para programar basta con `db` en Docker; la API y Angular se ejecutan directamente. El entorno completo se levanta antes de publicar.

## App Android (opcional)

Se compila en el equipo de desarrollo, se prueba en un emulador y se publica como APK en las *releases* de GitHub. La API debe aceptar el origen `https://localhost`, que es el que usa Capacitor en Android. La clave de firma no se sube al repositorio.

## Pendiente de decidir

Falta decidir el proveedor, la región, la URL y el coste. El alojamiento debe admitir Docker Compose. Tiene que estar resuelto antes del primer despliegue.

## Antes de publicar

- [ ] No hay datos ni secretos reales.
- [ ] Un usuario no puede ver los datos de otro.
- [ ] La restauración nocturna se ha probado.
- [ ] El aviso se muestra.
- [ ] La cuenta de prueba no admite claves de OCR.
- [ ] Se han cambiado la contraseña de `admin` y los secretos de la plantilla.
- [ ] No hay paquetes de pago de ABP ni claves de licencia.
- [ ] El README incluye la URL y el usuario de prueba.
