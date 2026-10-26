# 18 · Guía de despliegue de la demo del TFM

> Proyecto: **Contelva**. Fase: planificación (sin código ni despliegue ejecutado). Fecha: 2026-10-26.
> Estado: **propuesta operativa pendiente de aprobación humana**. Las decisiones aprobadas que gobiernan el diseño se recogen en las enmiendas E-01..E-08 de [decisiones arquitectónicas](16-decisiones-arquitectonicas.md); este documento no las amplía.

Esta guía describe el límite y el proceso propuesto para una demo pública del TFM, no una configuración ejecutable ni un servicio disponible. El alcance de demo es sintético y de solo lectura; no es producción ni acredita que los controles hayan sido implementados o validados.

## Alcance aprobado y pendiente

| Estado | Elemento | Tratamiento en la demo propuesta |
|---|---|---|
| Aprobado en E-03 | Datos de prueba | Solo datos y documentos sintéticos; nunca usar datos reales. |
| Aprobado en E-03 / ADR-014 | Cuenta TFM | Una cuenta de solo lectura, restaurada cada noche desde datos sintéticos; no crear un tenant efímero por visitante. |
| Aprobado en E-03 / R-03 | Documentos | Galería fija de ejemplos sintéticos; no se permiten subidas propias en la demo pública. |
| Aprobado en E-03 / ADR-012 | OCR | Extractor simulado fijo (`FakeDocumentDataExtractor`); sin proveedor real en el despliegue público. |
| Propuesto en ADR-014 | Separación | Infraestructura de demo físicamente separada de producción; ninguna conexión con la AEAT. |
| Aprobado en R-07, actualizado por E-03 | Abuso de acceso | Limitación por IP en el inicio de sesión; sin CAPTCHA de terceros y sin cuotas por tenant efímero. |
| Pendiente de decisión | Proveedor y región de alojamiento, URL, coste y responsables operativos | No se prescribe proveedor, región concreta ni procedimiento específico de plataforma. |
| Pendiente de implementación y prueba | Despliegue, restauración, controles, cuenta y verificación de seguridad | No hay servicio publicado ni evidencia de ejecución en este repositorio. |

Las enmiendas E-01..E-08 al final de `16-decisiones-arquitectonicas.md` prevalecen sobre texto histórico o propuestas anteriores de esa ADR. El resto de los ADR y documentos técnicos continúa marcado como propuesto o pendiente de aprobación humana donde así se indique. Consulta el [README del proyecto](../../README.md) para la jerarquía y ruta documental.

## Secuencia propuesta

1. **Confirmar alcance y responsables.** Resolver las decisiones pendientes de proveedor, región, URL, coste y operación antes de preparar un entorno público. No reutilizar infraestructura ni credenciales de producción.
2. **Preparar una configuración exclusiva de demo.** Separar físicamente la infraestructura de la de producción y mantener deshabilitadas las conexiones con AEAT y proveedores OCR reales.
3. **Cargar el conjunto sintético.** Usar un seed determinista y la galería de documentos de ejemplo; revisar que los NIF, NIE, CIF, IBAN y documentos sean ficticios. No copiar datos reales, *fixtures* con PII, secretos ni credenciales productivas.
4. **Habilitar solo el acceso de demostración.** Crear la cuenta TFM de solo lectura según ADR-014. No permitir cambios de datos ni de cuenta; no habilitar registro abierto, tenant efímero ni carga de ficheros propios.
5. **Aplicar controles de borde previstos.** Configurar HTTPS, límites de petición y limitación por IP conforme al diseño de `06` y `12`. Estos son requisitos propuestos, no controles verificados aquí.
6. **Verificar antes de hacerla pública.** Ejecutar el checklist de esta guía y las pruebas aplicables de `12-seguridad-y-pruebas.md`. Si falla una condición crítica, no abrir la demo.
7. **Operar y restaurar.** Restaurar la cuenta compartida y el seed sintético cada noche según E-03 / ADR-014. Revisar incidencias y retirar el acceso público si no se puede mantener el límite de solo lectura o la separación de datos.

## Checklist previo a publicación

- [ ] El entorno está separado físicamente de producción.
- [ ] Solo hay datos y documentos sintéticos; no hay secretos ni información personal real.
- [ ] La cuenta TFM es de solo lectura y no puede modificar datos, credenciales ni configuración de cuenta.
- [ ] No existe subida pública de archivos propios ni tenant efímero por visitante.
- [ ] El OCR está fijado al extractor simulado y no existe llamada a proveedor real.
- [ ] No hay conexión con la AEAT.
- [ ] La limitación por IP y el HTTPS están configurados y probados.
- [ ] La restauración nocturna se ha probado en el entorno de demo y recupera el seed sintético esperado.
- [ ] Se muestra el aviso previsto: **«Datos ficticios. Sin validez fiscal»**.
- [ ] Las comprobaciones de seguridad y humo planificadas para M1 tienen evidencia revisable en `12-seguridad-y-pruebas.md`.

La publicación solo debería considerarse después de que una persona responsable registre la evidencia de estas comprobaciones y cierre las decisiones pendientes. Este documento no sustituye esa aprobación.

## Exclusiones

Esta guía no describe una puerta de producción. M2 requiere, entre otros bloqueantes, la revisión legal y fiscal, EIPD, casos *golden* firmados, decisiones de proveedor OCR y controles adicionales definidos en `12-seguridad-y-pruebas.md` y `14-roadmap-desarrollo-ia.md`. No se deben introducir datos reales en M1 ni interpretar la demo como servicio fiscal validado.

## Referencias

- [README y ruta de entrada del proyecto](../../README.md)
- [Arquitectura propuesta, separación de entornos e hitos](06-arquitectura-propuesta.md)
- [Modelo de dominio y datos sintéticos](08-modelo-dominio-datos.md)
- [IA, OCR y automatización](11-ia-ocr-automatizacion.md)
- [Seguridad, pruebas y entorno de demo](12-seguridad-y-pruebas.md)
- [Decisiones vigentes y enmiendas aprobadas](16-decisiones-arquitectonicas.md)
- [Roadmap y distinción entre M1 y M2](14-roadmap-desarrollo-ia.md)
