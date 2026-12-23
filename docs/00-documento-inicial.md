# Contelva: documento inicial del proyecto

Contelva ayuda a un autónomo en España a saber **cuánto dinero debe apartar para impuestos**, a partir de sus ingresos y gastos. No emite facturas, no presenta impuestos y no sustituye a una gestoría.

> Estado a 2026-12-22: planificación, sin código. Si algo no coincide, vale lo que diga [requirements.md](requirements.md).

## Problema

El autónomo cobra facturas con IVA y retenciones, todo mezclado con su propio dinero, y hasta el final del trimestre no descubre cuánto debe.

## Qué hará en el TFM

| Capacidad | Resumen |
|---|---|
| Perfil | Alta y bloqueo de los casos no soportados |
| Ingresos y gastos | Registro manual, listado y anulación |
| Tickets y facturas | OCR de gastos e ingresos con un modelo local en el servidor; se revisa antes de confirmar |
| Estimación | Modelo 303 (IVA) y 130 (IRPF), con desglose |
| Declarado | Se anota lo presentado; si los datos cambian, se avisa |
| Impuestos a apartar | Suma de lo estimado y aún no declarado |

Se construye con ABP gratuito, .NET 10, PostgreSQL 18 y Angular 22, y se levanta con Docker. Si queda tiempo, la misma web se empaqueta como app Android con Capacitor.

Perfil soportado, exclusiones, reglas y casos de prueba: [requisitos](requirements.md).

## Entregables del TFM

Fuente: «Documentación TFM», lección del Proyecto Final del máster.

| Requisito | Hecho |
|---|---|
| README con descripción, stack, instalación, estructura, funcionalidades y usuario de prueba | Solo la descripción |
| Repositorio público en GitHub (privado solo si está justificado) | Sí: [jimesacardenas/Contelva](https://github.com/jimesacardenas/Contelva) |
| Despliegue funcionando (recomendado) | No |
| Slides | No |
| Vídeo explicativo con captura de pantalla | No |

El plazo del temario (20/07/2026) ya ha pasado, pero se puede entregar más tarde. En ese caso, la corrección puede tardar más o menos de lo habitual.

## Abierto

- [ ] Ver publicada en el BOE la convalidación del RDL 43/2026 (aprobada el 2026-12-22, según la prensa).
- [ ] Revisar las reglas fiscales con un asesor antes de usar datos reales.
- [ ] Elegir un alojamiento con Docker.
- [x] Elegir el [modelo de OCR local](requirements.md#modelo-de-ocr).
- [x] Escribir el [diseño técnico](design.md): modelo de datos y contrato de API.
- [ ] Validar el problema con autónomos reales.
