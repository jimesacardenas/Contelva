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

## Pendiente de decidir

Falta decidir el proveedor, la región, la URL y el coste. Tiene que estar resuelto antes del primer despliegue.

## Antes de publicar

- [ ] No hay datos ni secretos reales.
- [ ] Un usuario no puede ver los datos de otro.
- [ ] La restauración nocturna se ha probado.
- [ ] El aviso se muestra.
- [ ] La cuenta de prueba no admite claves de OCR.
- [ ] El README incluye la URL y el usuario de prueba.
