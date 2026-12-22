# Contelva: documento inicial del proyecto

Contelva ayuda a un autónomo en España a saber **cuánto dinero debe apartar para impuestos**, a partir de sus ingresos y gastos. No emite facturas, no presenta impuestos y no sustituye a una gestoría.

> Estado a 2026-12-22: planificación, sin código. El detalle que manda está en [requirements.md](requirements.md).

## Problema

El autónomo cobra importes con IVA y retenciones mezclados con su dinero, y descubre lo que debe al final del trimestre.

## Qué hará en el TFM

| Capacidad | Resumen |
|---|---|
| Perfil | Alta y bloqueo de los casos no soportados |
| Ingresos y gastos | Registro manual, listado y anulación |
| Tickets y facturas | OCR de gastos e ingresos con la clave de Mistral de cada autónomo; se revisa antes de confirmar |
| Estimación | Modelo 303 (IVA) y 130 (IRPF), con desglose |
| Declarado | Se anota lo presentado; si los datos cambian, se avisa |
| Impuestos a apartar | Suma de lo estimado y aún no declarado |

Perfil soportado, exclusiones, reglas y casos de prueba: [requisitos](requirements.md).

## Entregables del TFM

Fuente: «Documentación TFM», lección del Proyecto Final del máster.

| Requisito | Hecho |
|---|---|
| README con descripción, stack, instalación, estructura, funcionalidades y usuario de prueba | Solo la descripción |
| Repositorio público en GitHub (privado solo si está justificado) | No |
| Despliegue funcionando (recomendado) | No |
| Slides | No |
| Vídeo explicativo con captura de pantalla | No |

El plazo del temario (20/07/2026) ha pasado. Se admiten entregas posteriores, con tiempos de corrección que pueden variar.

## Abierto

- [ ] Ver publicada en el BOE la convalidación del RDL 43/2026 (aprobada el 2026-12-22, según la prensa).
- [ ] Revisar las reglas fiscales con un asesor antes de usar datos reales.
- [ ] Elegir alojamiento.
- [ ] Comprobar que el modo gratuito de Mistral incluye OCR.
- [ ] Escribir `design.md` con el modelo de datos y el contrato de API.
- [ ] Validar el problema con autónomos reales.
