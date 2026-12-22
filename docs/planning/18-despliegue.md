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
| `migrator` | Crea las tablas y el certificado que firma los accesos, y termina. Más adelante, también los datos de ejemplo |
| `api` | API con ABP y .NET 10 |
| `web` | Angular compilado, servido con nginx |

Las imágenes se compilan enteras dentro de Docker. No se usa el Compose de la plantilla de ABP: exige compilar antes fuera y su contenedor `postgres-db` choca con otros proyectos.

La API se ejecuta en modo producción también en local. La web recibe las direcciones públicas al arrancar (`WEB_URL` y `API_URL`), así que la misma imagen sirve para cualquier entorno.

Local y demo usan las mismas imágenes; cambia la configuración:

| Fichero | Contenido |
|---|---|
| `compose.yaml` | Lo común |
| `compose.override.yaml` | Local: puertos (web 4200, API 5080, PostgreSQL 5434) y acceso sin HTTPS |
| `compose.prod.yaml` | Demo: HTTPS y secretos del alojamiento. Se crea en `B1-06` |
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
