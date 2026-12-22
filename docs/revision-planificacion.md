# Revisión de la planificación de Contelva

**Veredicto: mejorable. No empieces a programar con estos documentos tal como están.** El análisis es bueno; fallan el tamaño del alcance, la vigencia fiscal y la coherencia entre documentos.

> Fecha: 2026-12-22. Para esta revisión se leyeron los documentos de planificación anteriores y los módulos 017–019, 046, 070 y 113 del máster. Además hubo dos revisiones independientes: una de coherencia y requisitos, y otra de hechos legales y técnicos.
>
> Los números 02 a 17 que aparecen en el texto son esos documentos anteriores. Se retiraron después y siguen en el historial de Git.

## Antes de escribir código

1. Decidir un **alcance TFM** mucho menor.
2. Actualizar las reglas fiscales por el RDL 43/2026.
3. Escribir **un solo documento de requisitos** para ese alcance.
4. Desplegar un esqueleto vacío y completar el resto sobre él.

## Lo que está bien

- Se distingue lo verificado de lo supuesto y lo pendiente, y se citan fuentes oficiales.
- Las historias tienen ID, dependencias y criterios Dado/Cuando/Entonces, muchos con importes.
- Queda claro qué no se va a hacer, los flujos incluyen alternativas y las decisiones explican qué opciones se descartaron.
- Las sumas de horas cuadran y el README no exagera el estado del proyecto.

## ¿Están bien planteados los requisitos?

En parte. Hay mucho contenido, pero no en la forma que pide el máster.

| Criterio del máster | Estado | Qué falta |
|---|---|---|
| Actores, incluido «Sistema» | Disperso | Sección propia |
| Glosario | Anunciado y ausente | Escribirlo |
| RF y RNF con ID | No hay catálogo; RNF repartidos en 06, 12 y 13 | Un único listado |
| Restricciones | Dispersas | Listarlas |
| Priorización MoSCoW | Las 14 capacidades mínimas son *Must* | Priorizar de verdad |
| Criterios verificables | Bien, aunque 14 pide EARS y 13 usa Dado/Cuando/Entonces | Elegir un formato |
| Validación con usuarios | Ninguna entrevista hecha | Cinco entrevistas cortas |
| MVP con un problema central | Alcance de producto completo | Recortar |

## Hallazgos

### 1. Cambios fiscales (crítico)

El [RDL 43/2026](https://www.boe.es/buscar/doc.php?id=BOE-A-2026-24701) (BOE de 25/11/2026) es posterior a la investigación. **Su convalidación se vota hoy, 2026-12-22, y no consta el resultado.** Si se derogase, habría que volver a revisar estos puntos.

| Cambio | Efecto en Contelva |
|---|---|
| Gastos de difícil justificación de 2026: 10 % con tope de 3.000 € (antes 5 % y 2.000 €). [AEAT](https://sede.agenciatributaria.gob.es/Sede/todas-noticias/2026/noviembre/25/medidas-tributarias-introducidas-real-decreto-432026.html) | 04, 17 y el caso FIS-TC-16 quedan mal |
| Pago fraccionado del IRPF desde 2027: 19 % si la cifra de negocios es inferior a 250.000 € | El cálculo del 130 usa 20 % |
| IVA de declaración anual desde 2027, voluntario, hasta 85.000 € | Falta bloquearlo en el alta o soportarlo |
| VERI\*FACTU: los sistemas deben adaptarse antes del 06/10/2028 | 02, 04, 11, 12, 16 y 17 mencionan 2027 |

Por eso **las reglas fiscales deben versionarse por ejercicio** desde el primer día.

### 2. Alcance (crítico)

- La demo mínima son 626 h probables, unas 42 semanas a 15 h/semana; el TFM es aprobado o suspenso.
- Despliegue, slides y vídeo llegan al final: no hay nada entregable antes.
- La demo es de solo lectura, pero hay historias y pruebas que escriben en ella. Quien evalúe no podrá usarla.
- Sobra para una demo: varios proyectos y contextos de datos, cola con *lease*, bloqueos por periodo, RLS, ZAP y Stryker.

### 3. Contradicciones (alto)

Las enmiendas de 16 prevalecen, pero el texto antiguo sigue vivo y un agente lo implementaría.

| Problema | Dónde |
|---|---|
| La firma del asesor bloquea M1 en unos textos y M2 en otros | 16 y 13 frente a 12 y 04 |
| US-12 cita una factura «de 462»; el caso de prueba indica 210 la original y 252 la rectificativa | 13, 12 |
| US-01 revela «Este NIF ya tiene una cuenta»; seguridad exige mensaje genérico | 13, 12 |
| El adaptador OCR real sigue en la demo mínima aunque pasó a M2 | 13 (US-27) |
| Trabajos y estados ya eliminados siguen descritos | 06, 08, 12 |
| Inversión del sujeto pasivo y «presentado por mi gestoría» sin propagar | 08, 09, 12 |
| Referencias a listas que no existen (TFM-03..09, glosario) | 13, 14, 09 |

### 4. Diseño técnico (medio)

- La transacción por petición quedaría abierta mientras se sube un fichero.
- Los adjuntos de ingresos no tienen tabla de destino y la tabla de documentos exige un `UPDATE` que ella misma prohíbe.
- .NET 10 sigue siendo válido; solo hay que revisar su justificación frente a .NET 11.

## Alcance TFM recomendado

**Aceptado el 2026-12-22** y desarrollado en [requirements.md](requirements.md), que manda sobre este resumen. Después se añadió el OCR real de gastos e ingresos con clave propia, que aquí figura como excluido. También se eligió ABP en su versión gratuita y se añadió una app Android opcional.

Objetivo: entregable en unas 12 semanas. **Las 150–200 h son orientativas**: hay que estimarlas historia a historia.

| Entra | Sale (después del TFM) |
|---|---|
| Acceso, aislamiento por usuario y alta con bloqueos | RLS, auditoría encadenada |
| Ingresos y gastos manuales | OCR real; el simulado, solo si sobra tiempo |
| 303 y 130 en directa normal, con explicación | Directa simplificada, RECC, ISP, 115, rectificativas |
| «Impuestos a apartar» y exportación CSV | Cierre automático y presentaciones completas |
| Casos de prueba fiscales de lo incluido | Mutación y análisis dinámico |
| Despliegue, README, slides y vídeo | Puerta M2 |

Este alcance obliga a cambiar dos enmiendas que ya estaban aprobadas:

- Permitir escritura en la demo con datos sintéticos, sin subida de ficheros y con reinicio nocturno.
- Exigir la firma del asesor antes de usar datos reales, no para la demo. Mostrar «Sin validez fiscal».

## Cómo documentar antes de desarrollar

| Paso | Documento | Contenido | Tope |
|---|---|---|---|
| 1 | `requirements.md` | Problema, actores, glosario, fuera de alcance, RF/RNF con ID y MoSCoW, criterios autocontenidos | 4 páginas |
| 2 | `design.md` | Diagrama de contexto y contenedores, modelo entidad-relación, contrato de API | 4 páginas |
| 3 | `adr/` | Una decisión por fichero, solo las vigentes | 1 página cada una |
| 4 | `tasks.md` | Tareas de menos de un día, enlazadas a su RF | — |
| 5 | `README.md` | Los seis apartados del TFM, al día desde el primer despliegue | — |

Reglas:

- **Una sola fuente por dato.** Lo enmendado se reescribe, no se anota encima.
- El resto de documentos actuales pasa a ser consulta; no se corrigen enteros.
- Especifica cada función justo antes de construirla y actualízala al cerrarla (*spec-anchored*).
- Cada RF referencia su prueba.

## Fiabilidad de esta revisión

| Comprobado directamente | Procede de las revisiones, sin recomprobar |
|---|---|
| US-01, US-12 y US-27; requisitos del TFM; cambios 1–3 del RDL en el texto del BOE; plazo del 06/10/2028 en la nota de la AEAT | El resto de contradicciones y hallazgos técnicos |

Queda sin verificar: el resultado de la convalidación, las órdenes de los modelos para 2027 y los casos de prueba que dependen de documentos archivados.
