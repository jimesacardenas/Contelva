# R1 — Producto y benchmarking (Agente 8)

Fecha de referencia: 2026-10-23. Alcance: competencia, mercado, segmento, propuesta de valor, alcance del MVP, costes, restricciones del TFM, estimación temporal y métricas.

Leyenda: **[V]** VERIFICADO (fuente consultada hoy), **[S]** SUPUESTO (estimación propia razonada), **[P]** PENDIENTE (requiere verificación o decisión). "Existente" = viene del brief/prompt maestro; "Nueva" = recomendación de este informe.

---

## 1. Hallazgos con evidencia

### 1.1 Mercado

| Dato | Valor | Estado / fuente |
|---|---|---|
| Afiliados al RETA, julio 2026 | 3.472.357 (+1,7 % interanual) | [V] dato del Ministerio citado por Europa Press/Bolsamanía: https://www.bolsamania.com/noticias_amp/mercados/economiaparo--uatae-destaca-afiliacion-practicamente-intacta-de-los-autonomos-en-julio-pese-a-perder-103-afiliados--23181463.html. Cifra oficial de septiembre/octubre 2026 [P] (consultar seg-social.es). |
| Autónomos a 31/12/2025 | 3.431.797 | [V] https://www.infoautonomos.com/autonomos-espana-ley/cuantos-autonomos-espana-como-son |
| Autónomos sin asalariados | 78 % (encuesta ENA 2025, n=878, error ±3,3 %); 86,1 % según datos SS citados por prensa | [V] Nota de prensa VI ENA 2025: https://www.infoautonomos.com/club-cursos/wp-content/uploads/sites/2/2025/11/NOTA-DE-PRENSA-VI-ENA-2025.pdf ; [V/fecha sin confirmar] https://www.vozpopuli.com/economia/el-numero-de-autonomos-con-trabajadores-en-nomina-sigue-en-caida-libre.html |
| Perfil modal | Hombre 40–54 años, actividades profesionales, científicas y técnicas; ingresos habituales 1.300–1.500 €/mes | [V] ENA 2025 (misma URL) |
| Usa software de facturación | 50 % | [V] ENA 2025 |
| Conoce VERI*FACTU / no está preparado | 81 % / 64 % | [V] ENA 2025 |
| Principales obstáculos | Sistema de tributación 27 %, cuota SS 24 %, burocracia 21 %; percepción de carga fiscal 8,8/10 | [V] ENA 2025 |
| Ve la IA como oportunidad | 54 % (47 % la considera la tendencia más prometedora) | [V] ENA 2025 |
| % de autónomos con gestoría | No encontrado en fuentes públicas fiables | [P] Buscar en informe completo ENA 2025 o Consejo General de Gestores. No usar ninguna cifra hasta verificarla. |
| Precio de una gestoría online | 25–80 €/mes + IVA según servicios; presencial 60–150 €/mes | [V, fuentes comerciales] https://www.oie.es/gestorias-online-para-autonomos , https://invoo.es/es/blog/analisis/gestorias-online-vs-presencial-autonomos-2026/ , https://trustlocal.es/coste/asesores-fiscales-coste/gestoria-para-autonomos-precios/ |
| Reparto estimación directa / módulos | Sin cifra oficial localizada | [P] Estadística IRPF de la AEAT. |

Lectura de producto: el mercado es grande (≈3,4 M afiliados, aunque el RETA incluye societarios y colaboradores; las personas físicas son "la mayoría" sin cifra verificada hoy [P]), la mitad no usa software y la fiscalidad es el dolor nº 1. VERI*FACTU genera urgencia comercial (64 % no preparado), pero también la usan todos los competidores como argumento de venta.

### 1.2 Plazos normativos con impacto en producto

- RDL 15/2025 (BOE 03/12/2025, convalidado BOE 16/12/2025): obligados del art. 3.1.a) RD 1007/2023 (contribuyentes del Impuesto sobre Sociedades) antes del **1/01/2027**; resto (autónomos) antes del **1/07/2027**. [V] https://www.boe.es/buscar/doc.php?id=BOE-A-2025-24446 ; https://www.boe.es/diario_boe/txt.php?id=BOE-A-2025-25695 ; https://sede.agenciatributaria.gob.es/Sede/iva/sistemas-informaticos-facturacion-verifactu/nota-informativa-ampliacion-plazo-adaptacion-facturacion.html
- Productores de software (art. 3.2): plazo de nueve meses desde la orden ministerial (disposición final tercera). Si ese plazo ya ha vencido, **cualquier SIF que Contelva comercialice debe cumplir ya** y requiere declaración responsable. [P] — lo confirma el agente Fiscal/Legal.
- La AEAT ofrece una **aplicación gratuita de facturación VERI*FACTU** sin límite de facturas, sin facturas simplificadas y **sin exportación** a otros sistemas. [V] https://sede.agenciatributaria.gob.es/Sede/todas-noticias/2025/octubre/13/aplicacion-gratuita-facturacion-verifactu.html ; https://sede.agenciatributaria.gob.es/Sede/ayuda/consultas-informaticas/presentacion-declaraciones-ayuda-tecnica/aplicacion-gratuita-verifactu-aeat/acceso-identificacion.html
  Implicación: el autónomo pequeño ya tiene emisión conforme gratis; el valor diferencial de Contelva **no puede ser "emitir facturas"**, sino lo que la app de la AEAT no hace: gastos, OCR, impuestos estimados y tesorería.

### 1.3 Competidores (precios sin IVA, plan de entrada relevante para autónomo)

| Producto | Público | Facturación / gastos / OCR / banca / impuestos / asesor | Precio | VERI*FACTU declarado | Fuerte / débil | Hueco para Contelva |
|---|---|---|---|---|---|---|
| **Holded** (grupo Visma) | Autónomos a medianas; ERP generalista | Sí / sí / escáner ilimitado en Plus / 1 banco (Plus) / contabilidad, modelos / acceso gratis de la asesoría | Plus 15 €/mes; Básico 29; Estándar 59; Avanzado 99; Premium 199. −50 % 3 meses, prueba 14 días | Sí, "todos los planes" | Fuerte: amplitud, marca, ecosistema de asesorías. Débil (reseñas): soporte y precio [S, informe de terceros: https://kimola.com/reports/explore-in-depth-holded-software-reviews-make-informed-decisions-trustpilot-es-es-140924] | Complejidad de ERP para alguien que solo quiere saber cuánto debe a Hacienda. [V] precios: https://www.holded.com/es/precios (datos estructurados de la página descargada hoy) |
| **Quipu** | Autónomos, pymes, asesorías | Sí / sí / OCR con IA (30–350 escaneos/mes) / desde Solution / previsión de impuestos y modelos automáticos / portal de asesorías | Starter 8,5; Solution 15; Premium 29,5 (promoción −50 %, precio base 17/30/59) | "Adaptado a Verifactu" | Fuerte: foco en autónomo, previsión fiscal. Débil: límites de escaneo por plan | Muy cercano a nuestra propuesta; competir en claridad, no en funcionalidad. [V] https://getquipu.com/es/ |
| **Declarando** | Autónomos (EDS) | Sí / sí / OCR PDF / Pro+ / presentación trimestral y renta en modo "con impuestos" / asesor en Premium | Sin impuestos 29,90–49,90; con impuestos 49,90–99,90; "Verifactu Plus" (solo facturación) 9,90 | Sí, todos los planes | Fuerte: resultado completo (presentan por ti). Débil: precio frente a software puro | Referente directo en "fiscalidad para no expertos". [V] https://declarando.es/precios |
| **Billin** | Autónomos y pequeños negocios | Sí / gastos recurrentes / digitalización 5–250 docs/mes / 0–4 bancos / no presenta impuestos / conexión con gestor | Básico 6,6 (anual) o 8 (mensual); Pro 14/17; Ilimitado 23/28 | Sí, ilimitado (más Facturae y TicketBAI) | Fuerte: precio, facturación. Débil: no hace fiscalidad | Billin = facturar; Contelva = entender impuestos. [V] https://www.billin.net/precios/ |
| **Contasimple** | Autónomos | Sí / sí / — / remesas / presentación de impuestos / — | Básico 0 € (12 docs/año); Profesional 10,95–12,95; Ultimate 15,95–19,95 | No en la página de precios; existe página "Declaración Responsable Verifactu" | Fuerte: gratuito de entrada. Débil: UX antigua [S] | Plan gratuito obliga a pensar en un nivel gratuito o demo generosa. [V] https://www.contasimple.com/precios |
| **Cuéntica** | Autónomos y sociedades | Sí / sí / buzón de tickets (OCR no mencionado) / conciliación / modelos y libros; tutelado presenta por ti | 9 / 19 / 29; Tutelada autónomos 59 | Certificado, con y sin envío | Fuerte: transparencia fiscal, API. Débil: sin OCR explícito | Captura rápida como diferencial frente a Cuéntica. [V] https://cuentica.com/precios/ |
| **Anfix** | Autónomos y pymes | Sí / sí / — / 1–ilimitados bancos / 303, 130, 111, 190 según plan | Básico 4,99–5,99; Avanzado (autónomos) 12,49–14,99; hasta 99,99 | "Todos los planes incluyen Veri*Factu" | Fuerte: precio y modelos. Débil: orientado a contabilidad | — [V] https://www.anfix.com/precios |
| **TaxDown autónomos** | Autónomos EDS (excluye módulos, forales, Canarias, Ceuta y Melilla) | Facturación / lector de gastos 30–100/mes / — / presenta IVA, IRPF, 036, renta / asesor ilimitado | Standard 29,90; Premium 59,90 | No mencionado en la página | Fuerte: servicio completo. Débil: es gestoría, no herramienta | Sus exclusiones coinciden con las que proponemos: validan el recorte de segmento. [V] https://taxdown.es/autonomos |
| **Sage (Active / Facturador Verifactu)** | Autónomos y pymes | Facturación; Sage Active Starter con límite de 300 facturas/año | Precio oficial no localizado | Sí (comunicados de Sage) | Marca y canal de asesorías | [P] precio. https://softabase.com/es/guides/mejor-programa-facturacion-verifactu (terceros) |
| **Txerpa** | Gestoría online para autónomos | Facturación + gestoría | No localizado | No localizado | Sin reseñas en Trustpilot | [P] https://es.trustpilot.com/review/txerpa.com |
| **Facturadirecta** | Pymes | Facturación | No verificado (página de precios vacía al consultarla) | [P] | — | [P] |
| **FreeAgent (Reino Unido, referencia)** | Sole traders, ltd | Facturas, Smart Capture (10/mes, ilimitado +5 £), feeds bancarios, MTD, **Tax Timeline** en tiempo real | Sole trader 19 £/mes; gratis con NatWest/RBS/Ulster/Mettle | n/a | Referente de UX: "qué debes y cuándo" | Patrón a copiar: línea temporal de impuestos y distribución gratuita vía banco. [V] https://www.freeagent.com/pricing/ |

Conclusiones del benchmark:

1. **Precio ancla de software puro: 7,5–15 €/mes** (con promociones); con presentación de impuestos o asesor: **30–100 €/mes**. [V]
2. **VERI*FACTU es requisito de partida, no un diferencial**: todos los actores maduros lo declaran y la AEAT ofrece una app gratuita. [V]
3. **Estimar impuestos ya existe** (Quipu, Declarando, Cuéntica). El hueco real está en la **comprensión** ("¿por qué debo esto?") y en el **dinero disponible neto** en una sola cifra, como hace la Tax Timeline de FreeAgent; en España no lo he visto como experiencia central [S].
4. La investigación de reseñas ha sido débil: Trustpilot no devuelve resultados útiles de Quipu y Declarando, y el análisis de Holded procede de terceros. [P] Repetir con Capterra, Google Play y App Store en R2 si se considera crítico.

### 1.4 Lecciones del máster aplicables

- `D:\DessarolloIA\md_docs\046-mvp-con-ia\01-que-es-un-mvp.md`: el MVP "se centra en resolver un único problema clave" y "sirve para aprender del usuario, no para escalar aún"; además, hay que evitar el *feature creep*. Esto justifica recortar el segmento y retrasar la emisión de facturas.
- `D:\DessarolloIA\md_docs\046-mvp-con-ia\04-conclusiones.md`: cada funcionalidad añadida antes de validar "incrementa el coste del fracaso". Hay que adoptar la IA por su valor y no por miedo a quedarse atrás. Esto apoya usar OCR solo donde ahorra tiempo medible.
- `D:\DessarolloIA\md_docs\018-analisis-de-requisitos\01-tipologias-de-requisitos.md` y `03-documentacion-y-especificacion.md`: MoSCoW como herramienta de gobernanza; historias de usuario con criterios Dado-Cuando-Entonces como contrato verificable. Se usan en la tabla de alcance (§2.4).
- `D:\DessarolloIA\md_docs\018-analisis-de-requisitos\02-metodos-para-conseguir-requerimientos.md` y `06-conclusiones.md`: si el problema no está claro, hay que hacer entrevistas y *shadowing* antes de especificar, y anonimizar los datos (LOPD) al resumir entrevistas con IA. Esto justifica el plan de investigación de §2.2.
- `D:\DessarolloIA\md_docs\107-emprendimiento-y-freelancing\01-emprendimiento-y-freelancing.md`: posicionamiento de nicho "fuerte" frente a generalista y precios basados en valor. Esto apoya un nicho estrecho en lugar de competir con Holded en amplitud.
- `D:\DessarolloIA\md_docs\113-proyecto-final\01-proyecto-final.md` (líneas 39–66): entregables del TFM. Véase §2.7.

---

## 2. Propuesta

### 2.1 Segmento objetivo del MVP (nueva)

**Perfil P1 (principal): "Profesional de servicios en solitario".**
Persona física, alta en RETA y en IAE de sección profesional o de servicios; IRPF en **estimación directa simplificada**; IVA en **régimen general** al 21 % (admitir 10 % y 4 % solo si Fiscal/Legal lo valida); sin empleados; clientes nacionales, sobre todo empresas (con retención IRPF del 15 % o del 7 % en los primeros años) y algunos particulares; residencia en territorio común peninsular o Baleares; criterio de devengo; modelos 303 y 130 trimestrales. Ejemplos: diseñadora, desarrollador *freelance*, consultor, traductora o formador no exento.

- Persona "Lucía, 34, diseñadora gráfica, 2 años de autónoma". Factura 3.000–4.000 €/mes a 6–10 clientes, guarda los tickets en una carpeta y una gestoría le cobra 50 €/mes. *Jobs-to-be-done*:
  - J1: "Cuando cobro una factura, quiero saber cuánto de ese dinero es realmente mío para no gastarme el IVA".
  - J2: "Cuando pago algo del trabajo, quiero registrarlo en segundos y saber si es deducible".
  - J3: "Antes del día 20 de abril, julio, octubre o enero, quiero saber cuánto pagaré y por qué, sin sorpresas".
  - J4: "Quiero pasarle a mi gestoría todo ordenado sin enviar fotos por WhatsApp".

**Perfil P2 (secundario, mismo motor): "Pluriactivo o recién llegado".**
Asalariado que también factura como autónomo (18 % según ENA 2025 [V]) o autónomo en su primer año (retención del 7 %, tarifa plana). Es el mismo modelo fiscal que P1 con menos volumen. Encaja en el nivel gratuito o de demo y es buen canal de adquisición. *Job*: "Quiero empezar bien sin pagar todavía una gestoría".

**Fuera del MVP (y por qué):**

| Fuera | Motivo |
|---|---|
| Estimación objetiva (módulos) | Rendimiento calculado por signos y módulos, sin lógica de gastos reales; otro motor. TaxDown también lo excluye [V]. |
| Recargo de equivalencia / comercio minorista | Régimen de IVA distinto, el comerciante no presenta 303 por esa actividad y requiere facturas simplificadas o tickets. |
| Operaciones intracomunitarias, ROI, importaciones y exportaciones | Inversión del sujeto pasivo, modelo 349, validación VIES: alto riesgo fiscal. |
| Territorios forales (TicketBAI/Batuz), Canarias (IGIC), Ceuta y Melilla (IPSI) | Normas y sistemas distintos. |
| Actividades exentas (art. 20 LIVA: sanitarias, educativas) y prorrata | Cálculo de deducibilidad parcial. |
| Criterio de caja (RECC), REAGP, bienes de inversión y amortizaciones complejas | Casos límite; las amortizaciones simples pueden ir en una fase posterior. |
| Empleados, nóminas y modelos 111/190 de trabajo | El 78–86 % no tiene asalariados [V]. |
| Sociedades | Otro impuesto (IS) y otro plazo VERI*FACTU. |

La app **detecta y bloquea** los perfiles fuera de alcance en el *onboarding* con un mensaje honesto ("Contelva aún no soporta tu caso") en lugar de calcular mal. Es requisito de producto, no solo de alcance.

### 2.2 Validación antes de construir (nueva)

Antes de cerrar el backlog: 6–8 entrevistas a perfiles P1 y P2, 1–2 a gestores, y un *shadowing* de un cierre trimestral (lección 018/02). Las hipótesis a falsar son:

- H1: el usuario valora más "saber cuánto es mío" que emitir facturas.
- H2: tardar menos de 10 s por gasto cambia su hábito.
- H3: si ya tiene gestoría, la usaría como herramienta de entrega al gestor.

Coste estimado: 10–15 h. [S]

### 2.3 Propuesta de valor y diferenciación realista

Contelva no puede ganar en amplitud a Holded ni en servicio a Declarando o TaxDown. Diferenciación defendible (nueva):

1. **"Tu dinero real"**: una cifra principal = saldo cobrado − IVA repercutido pendiente + IVA soportado deducible − pago fraccionado IRPF estimado − cuota RETA del periodo. Se acompaña de un desglose explicable al tocarla. Inspiración: FreeAgent Tax Timeline [V]. La fórmula exacta la validan Fiscal/Legal y UX [P].
2. **Captura en 10 segundos**: foto → OCR → confirmación de cuatro campos (fecha, proveedor/NIF, total, tipo de IVA) → guardado. Sugerencia de categoría y deducibilidad marcada siempre como "sugerida" hasta que el usuario la confirme.
3. **IVA explicado**: cada estimación muestra "de dónde sale" en lenguaje llano, con trazabilidad a los registros y con aviso de que es una estimación y no un asesoramiento.
4. **Puente con la gestoría**: exportación ordenada (libros registro y justificantes) en lugar de competir con ella. Así evitamos el conflicto con el canal de asesorías que explotan Holded y Quipu [V].
5. **Honestidad de alcance**: bloquear casos no soportados (§2.1).

Riesgo de la propuesta: Quipu y Declarando ya hacen previsión fiscal [V]. La diferencia es de experiencia, no de funcionalidad, y debe validarse con usuarios (H1).

### 2.4 Alcance: MVP / posterior / fuera

Criterio: **valor para el usuario × (1/riesgo legal) × (1/coste)**, con MoSCoW. La lista de partida es la del brief (existente). La columna "Decisión" es nueva.

| # | Funcionalidad | Valor | Riesgo legal | Coste | Decisión |
|---|---|---|---|---|---|
| 1 | Configuración del autónomo y *onboarding* con detección de perfil fuera de alcance | Alto | Medio (perfil incorrecto = cálculo incorrecto) | Bajo | **MVP — Must** |
| 2 | Clientes y proveedores (NIF, validación de formato) | Medio | Bajo | Bajo | **MVP — Must** (mínimo) |
| 3a | **Registro de ingresos** (facturas emitidas en otro sistema, p. ej. la app gratuita de la AEAT, introducidas o importadas) | Alto | Bajo (no es SIF emisor) [P: confirmar con Fiscal/Legal] | Bajo | **MVP — Must** |
| 3b | **Emisión de facturas conforme a VERI*FACTU** (encadenamiento por hash, QR, envío, anulación, rectificativas, declaración responsable) | Alto | **Muy alto** | **Muy alto** | **Posterior — Should**, con *feature flag*; en el modo demo solo como borrador marcado "SIN VALIDEZ FISCAL" [P] |
| 4 | Captura y registro de gastos con justificante | Muy alto | Medio (conservación de justificantes) | Medio | **MVP — Must** |
| 5 | OCR con revisión humana obligatoria | Muy alto | Medio (datos personales a terceros, RGPD/IA) | Medio | **MVP — Must** (un proveedor y adaptador desacoplado) |
| 6 | Cobros y pagos (marcar cobrado/pagado, vencimientos) | Alto | Bajo | Bajo | **MVP — Must** |
| 7 | Estimación de IVA (303) e IRPF (130) con reglas validadas y casos de referencia | Muy alto | Alto | Alto | **MVP — Must**, solo para el segmento P1/P2 y siempre etiquetado "estimación" |
| 8 | Dashboard "tu dinero real" y calendario fiscal | Muy alto | Medio | Medio | **MVP — Must** |
| 9 | Exportaciones (libros registro de ingresos y gastos en CSV/Excel y ZIP de justificantes) | Alto | Medio (formato) | Bajo | **MVP — Should** (CSV mínimo = Must) |
| 10 | Seguridad, auditoría y pruebas | Requisito | Alto | Medio | **MVP — Must** (transversal) |
| — | Alertas (vencimientos, trimestre) | Medio | Bajo | Bajo | MVP — Could (solo dentro de la app; por email después) |
| — | Reservas fiscales automáticas ("apartar el X %") | Alto | Bajo | Bajo | Posterior — Should (deriva del punto 8) |
| — | Conexión bancaria PSD2 / conciliación | Alto | Alto (agregador, licencias) | Alto | Posterior — Could |
| — | Presentación de modelos a la AEAT | Alto | Muy alto | Muy alto | **Fuera** (exportar el borrador para el gestor o para el usuario) |
| — | Renta anual (modelo 100), 111/190, 347, 349 | Medio | Alto | Alto | Fuera / posterior |
| — | Módulos, RE, intracomunitario, forales, IGIC | — | Muy alto | Alto | **Fuera** (bloqueo explícito) |
| — | Multiusuario y acceso del gestor | Medio | Medio | Medio | Posterior |
| — | App nativa | Bajo (la web responsive con cámara basta) | — | Alto | Fuera |

Decisión clave: **el MVP no emite facturas con validez fiscal**. Esto reduce el riesgo legal y el coste del MVP en un 25–30 % (§2.6) y no destruye valor, porque existe una alternativa gratuita y conforme de la AEAT [V]. A cambio, los usuarios que solo quieren facturar no lo verán como un "todo en uno". Es aceptable en un MVP de aprendizaje.

### 2.5 Modelo de negocio y costes operativos

**Precio objetivo (nueva, [S])**: nivel gratuito limitado (p. ej., 10 gastos/mes, sin OCR) y nivel Pro de **9–12 €/mes + IVA**, dentro del ancla de 7,5–15 € [V]. Sin presentación de impuestos, así que no compite con gestorías de 30–100 €. Otra vía es la licencia "para gestorías" (puente §2.3), en fase posterior.

**Costes operativos mensuales estimados** (todo [S] salvo lo indicado). Supuestos: 30 documentos OCR por usuario activo y mes; 2 MB por justificante; 5 emails por usuario y mes; alojamiento en la UE.

| Partida | 100 usuarios | 1.000 usuarios | Base |
|---|---|---|---|
| Cómputo (VPS UE, app + API) | 10–20 € | 40–80 € (2–3 nodos) | Hetzner desde 6,49 €/mes, DE/FI [V] https://www.hetzner.com/cloud/ |
| PostgreSQL (gestionado o autogestionado con copias) | 15–30 € | 50–120 € | [S] |
| Almacenamiento de objetos + copias (≈6 GB/mes → 70 GB/año a 100 usuarios; ≈700 GB/año a 1.000) | 5–10 € | 15–40 € | [S] |
| OCR (3.000 / 30.000 páginas/mes) | ≈30 € | ≈300 € | Azure prebuilt receipt ≈10 $/1.000 páginas [S, fuente de terceros, la página oficial no muestra el precio]: https://erpresearch.com/erp-add-ons/ocr/azure-document-intelligence/pricing ; Mindee ≈0,10 $/página [V, su página] https://www.mindee.com/lp/read-receipts-with-our-cutting-edge-ocr-af539 (300–3.000 $, descartado por coste). La extracción con un LLM multimodal podría quedar por debajo de 0,01 €/documento [P: IA/OCR] |
| Email transaccional | 0–10 € | 10–25 € | [S] |
| Observabilidad (Sentry, *uptime*) | 0 € (planes gratuitos) | 0–30 € | [S] |
| Dominio y TLS | ≈1 € (Let's Encrypt gratuito) | ≈1 € | [S] |
| **Total infraestructura** | **≈60–100 €/mes** | **≈420–600 €/mes** | |
| Cumplimiento (única vez) | Revisión fiscal y legal externa de reglas y textos: 1.500–5.000 €; RC profesional: 300–1.000 €/año | igual + auditoría de seguridad | [S] |
| VERI*FACTU (solo si se emite, fase posterior) | Declaración responsable sin tasa conocida; coste real = desarrollo, pruebas en el entorno AEAT y mantenimiento normativo | | [P: Fiscal/Legal] |
| Certificados | El envío VERI*FACTU suele exigir certificado o apoderamiento del obligado; modelo operativo por definir | | [P] |

Punto de equilibrio orientativo: con 100 usuarios de pago a 9 € se cubre la infraestructura, pero no el cumplimiento ni el tiempo del desarrollador. **Con 1.000 usuarios (≈9.000 €/mes) el OCR es la partida variable dominante**: limitar escaneos por plan, como hacen Quipu, Billin y TaxDown [V]. Ingresos y CAC: [P], fuera del alcance del TFM.

### 2.6 Estimación temporal desde cero

Supuestos [S]: 1 desarrollador con agentes de IA; los agentes aceleran la escritura de código (×1,5–2,5), pero no la especificación, la revisión, la validación fiscal ni el despliegue, que pasan a ser el cuello de botella. Horas totales del humano (incluida la revisión del código generado). **Capacidad semanal [P]: el humano debe confirmarla**; se muestran 15 y 25 h/semana.

| Épica | Optimista (h) | Probable (h) | Pesimista (h) |
|---|---|---|---|
| E0 Fundaciones: repo, CI/CD, autenticación, multi-tenant, auditoría, despliegue | 40 | 70 | 120 |
| E1 Configuración del autónomo y *onboarding* con bloqueo de perfiles | 15 | 25 | 40 |
| E2 Clientes y proveedores | 12 | 20 | 35 |
| E3 Gastos y justificantes (captura móvil) | 30 | 50 | 80 |
| E4 OCR con revisión humana (adaptador, cola, UI de corrección) | 25 | 45 | 80 |
| E5a Registro de ingresos (facturas emitidas externas, importación CSV) | 20 | 35 | 60 |
| E6 Cobros y pagos | 15 | 25 | 40 |
| E7 Motor IVA/IRPF (303/130) con batería de casos de referencia | 40 | 70 | 120 |
| E8 Dashboard "dinero real" y calendario fiscal | 20 | 35 | 60 |
| E9 Exportaciones (libros y justificantes) | 15 | 25 | 45 |
| E10 Seguridad, pruebas y endurecimiento (transversal) | 40 | 70 | 120 |
| E11 Modo demo y entregables del TFM (README, slides, vídeo) | 20 | 30 | 45 |
| **Total MVP sin emisión** | **292** | **500** | **845** |
| E5b Emisión VERI*FACTU (posterior) | 80 | 140 | 250 |
| **Total con emisión** | **372** | **640** | **1.095** |

Duración del MVP sin emisión: a **15 h/semana**, 19 / **33** / 56 semanas; a **25 h/semana**, 12 / **20** / 34 semanas. [S]

**Corte "TFM entregable"** (nueva): E0 (reducido), E1, E2, E3, E4, E5a, E7 (solo 303 y 130 básicos), E8 y E11 suman **≈250–350 h**. Es una demo funcional con datos sintéticos, presentable en 3–5 meses a 15–25 h/semana.

Riesgos que alteran la estimación:

- Cambios en las reglas fiscales o necesidad de validarlas con un asesor (+20–40 % en E7).
- Incluir E5b en el MVP (+140 h probables).
- Calidad del OCR con tickets térmicos o arrugados (+30 h en E4).
- Curva de Angular y .NET si no se dominan.
- Retrabajo por código de agentes sin revisión (mitigar con SDD y pruebas).
- Alcance que crece sin MoSCoW.
- Disponibilidad real de horas del humano.

### 2.7 Restricciones del TFM y convivencia con datos reales

Exigencias del TFM (`113-proyecto-final/01-proyecto-final.md`, existente): README completo con usuario y contraseña de prueba, repositorio público en GitHub (privado solo si está justificado), despliegue recomendado, slides públicas y vídeo con captura de pantalla. Fecha 20/07/2026 vencida; se admiten entregas posteriores con plazos de corrección variables. [V, documento local]

Propuesta (nueva):

1. **Dos entornos separados físicamente**: `demo` (público, para el TFM) y `prod` (futuro, datos reales). Ni bases de datos ni buckets compartidos. El TFM solo necesita `demo`.
2. **Modo demo**:
   - Datos sintéticos generados (NIF ficticios con formato válido, empresas inventadas) y reinicio programado diario.
   - Banner permanente: "Entorno de demostración. Datos ficticios. Sin validez fiscal".
   - Registro abierto deshabilitado o con aviso de no subir datos reales.
   - OCR real con cuota baja o simulado con documentos de ejemplo.
   - Cualquier "factura" generada lleva una marca de agua "SIN VALIDEZ" y no se envía a la AEAT. Si se usa el entorno de pruebas de la AEAT, debe estar documentado [P].
3. **Usuario de prueba** con credenciales solo de demo, documentadas en el README (exigencia del TFM) y rotables. No sirven en ningún otro entorno.
4. **Repositorio público** sin secretos (escaneo de secretos en CI), con *seeds* sintéticos y sin documentos reales. Licencia a decidir [P, humano]: MIT/Apache facilita el TFM; AGPL o *source-available* protege una explotación comercial posterior.
5. **Vídeo y slides** grabados sobre `demo`.

### 2.8 Métricas de éxito del MVP (nueva)

| Métrica | Definición | Objetivo inicial [S] |
|---|---|---|
| Activación | % de altas que completan la configuración y registran ≥1 ingreso y ≥1 gasto en 7 días | ≥ 50 % |
| *Time-to-value* | Desde el alta hasta ver la primera cifra de "dinero real" | Mediana ≤ 5 min |
| Tiempo de registro de un gasto con foto | Desde abrir la cámara hasta guardar | Mediana ≤ 10 s de interacción; p90 ≤ 30 s |
| OCR sin corrección | % de documentos con los campos críticos (fecha, NIF, base, cuota, total) aceptados sin editar, medido por campo | ≥ 70 % por documento y ≥ 90 % por campo "total" |
| Precisión fiscal | Casos de referencia 303/130 que coinciden al céntimo; diferencia entre la estimación y el modelo presentado por el usuario o su gestor | 100 % de los casos de referencia; ≤ 1 % o ≤ 5 € en usuarios reales |
| Retención | Usuarios activos en la semana 4; usuarios que vuelven en el cierre trimestral | ≥ 40 % semana 4; ≥ 60 % en el trimestre |
| Comprensión | Pregunta en la app: "¿Entiendes por qué pagas este IVA?" | ≥ 4/5 |
| Fiabilidad | Pérdida de justificantes | 0 (requisito absoluto) |

En el TFM, las métricas se miden con 5–10 usuarios piloto de forma cualitativa y se instrumentan para medirlas después.

---

## 3. Riesgos y preguntas abiertas (decisión humana)

1. **[P] Capacidad semanal real** del desarrollador (las 15 y 25 h son supuestos). Cambia la duración entre ×1 y ×2.
2. **[P] ¿Se acepta que el MVP no emita facturas?** Es mi recomendación; la alternativa es incluir E5b (+140 h probables y riesgo legal alto).
3. **[P] Objetivo del proyecto**: ¿TFM demostrable, producto comercial o ambos? Condiciona la licencia, el entorno `prod`, la revisión legal externa y el presupuesto de cumplimiento (1.500–5.000 € [S]).
4. **[P] Licencia del repositorio público.**
5. **[P] Proveedor de OCR/IA**: coste frente a residencia de datos en la UE y transferencias internacionales (RGPD) y obligaciones del Reglamento de IA.
6. **[P] Nivel gratuito**: competir con el plan gratuito de Contasimple y con la app de la AEAT obliga a tenerlo; aumenta el coste de OCR si no se limita.
7. **Riesgo de mercado**: Quipu y Declarando cubren ya gran parte de la propuesta [V]; la diferenciación es de experiencia y no está validada (H1–H3).
8. **Riesgo de responsabilidad**: un usuario que paga de menos por una estimación errónea. Mitigación: textos de "estimación", bloqueo de perfiles fuera de alcance, casos de referencia validados por un profesional.
9. **Datos de mercado pendientes**: % de autónomos con gestoría, reparto entre EDS y módulos, número de personas físicas frente a societarios.

## 4. Qué necesito de otros expertos / conflictos previstos

- **Fiscal/Legal (conflicto principal)**:
  - (a) Confirmar si registrar facturas emitidas externamente convierte a Contelva en SIF a efectos del RD 1007/2023. De ello depende toda la estrategia "MVP sin emisión".
  - (b) Confirmar el plazo vigente para productores (art. 3.2).
  - (c) Validar las exclusiones de §2.1 y los tipos de IVA admitidos.
  - (d) Validar la fórmula de "dinero real" y los textos de "estimación".
  - (e) Indicar si en el modo demo se puede mostrar un flujo de emisión no válido.
  - Preveo que Fiscal/Legal presione para ampliar el alcance de la precisión (más regímenes, rectificativas) o para retrasar el MVP hasta tener validación externa. Mi posición: segmento estrecho y bloqueo explícito antes que cobertura amplia con riesgo.
- **Arquitectura**: soportar dos entornos aislados y un modo demo con reinicio; motor fiscal como módulo único y versionado (no duplicar lógica); E5b como módulo añadible sin reescritura. Posible conflicto si se propone una estructura pesada (cuatro proyectos por módulo) que infle E0 por encima de 120 h.
- **IA/OCR**: coste real por documento, residencia UE y precisión medible por campo para la métrica de OCR.
- **UX**: validar la experiencia de "dinero real" y de captura en 10 s. Puede discrepar en cuántos campos se confirman tras el OCR.
- **Seguridad**: repositorio público, credenciales de demo publicadas y conservación de justificantes. Conflicto posible si exige controles de producción en el entorno demo del TFM, lo que aumentaría E10.
- **DevOps/datos**: confirmar los costes de PostgreSQL gestionado y del almacenamiento de objetos en la UE.
