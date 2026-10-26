# Debate ADR — Ronda de apertura (5 intervenciones)

## DEFENSOR
Tesis: aprobar ADR-001..016 + R-01..R-16 y empezar; los riesgos caros ya tienen puerta, spike o repliegue escritos.
1. Lo pendiente (consulta AEAT, proveedor OCR, jurista) bloquea M2, no M1 (ADR-001 l.77, ADR-012 l.449-450, ADR-011 l.422).
2. La RLS se resuelve con un spike de ≤8 h y 8 criterios, con repliegue escrito (ADR-009).
3. No emitir saca a Contelva del RRSIF y del riesgo de 150.000 €; los controles del art. 29.2.j ya están (ADR-001, ADR-010).
4. Cinco rondas y una auditoría que corrigió fallos críticos; otra ronda da rendimientos decrecientes.
5. El recorte ya existe (M1-mínimo, 677 h) y aprobar fija el orden, no las 824 h.
Riesgos de los demás: recortar TaxFiling o el cierre reabre A-01; cambiar el enfoque tira R1–R5; "demasiado caro" ignora lo ya podado; la UX se valida con software funcionando.

## DETRACTOR
Tesis: no aprobar. Hay contradicciones internas, y el núcleo fiscal depende de una firma que nadie ha contratado. Con 824 h, el TFM llega a mediados de 2027.
1. ADR-005 dice "Decisión humana: No", pero toda la batería es borrador hasta la firma del asesor (presupuesto SUPUESTO). La vía del 115 está PENDIENTE. Sin embargo, ADR-003 cierra periodos de forma automática e irreversible. Son 110–150 h de motor sobre reglas sin firmar.
2. ADR-009 + R-03 (sin subidas en la demo, solo datos sintéticos) frente a ADR-012/R-03 (antivirus en M1): no hay ningún entorno M1 real que acepte subidas. Son +10–15 h y 1–3 GB de RAM sin uso, y R-13 admite que puede estar contado dos veces.
3. ADR-012 exige fijar el proveedor de KMS y de almacenamiento antes de M1, y no está fijado. Aprobar e implementar incumple esa condición.
4. 14 proyectos y 7 DbContext "por frontera", pero todos con una transacción compartida, más bloqueos asesores, cadena hash segmentada, HMAC y reconciliación nocturna. Lo mantiene un solo desarrollador sin revisor (R-14).
5. ADR-016 dice 710 h y R-13 dice 824 h. M1 llega hacia junio de 2027, coincidiendo con el plazo VERI*FACTU del 1-7-2027. La consulta a la AEAT solo bloquea M2: se invierten 800 h antes de saber si la opción (c) es viable.

## ALTERNATIVO
Tesis: reordenar. Un "Hito A" de unas 250 h con el núcleo fiscal, alta manual y la batería firmada por el asesor; la demo del TFM se monta encima.
1. Hito A = E7 (130 h) + E13 (25 h) + E0 reducido + alta manual. Así la firma del asesor entra en la ruta crítica en la semana 10, no en la 33.
2. Con R-03, la subida endurecida, el antivirus, E4 (80 h) y el tenant efímero (+18 h) son controles de producción: pasan a M2. Para el TFM basta la cuenta de solo lectura de ADR-014.
3. Fusionar Contacts, Invoicing, Expenses y Treasury en un módulo `Ledger`, con 3–4 módulos en total. Los bloqueos de documento quedan dentro de un solo contexto y desaparece la transacción compartida entre DbContext.
4. 33 semanas llevan a junio de 2027, justo antes de VERI*FACTU, y sin un motor validado.

## PRAGMÁTICO
Tesis: aprobar ya los ADR de producto y fiscales (001–006, 013, 015) con el perfil M1-mínimo, y recortar los de producción (008–012, 014) a lo que necesita una demo sintética. Unas 600 h y empezar esta semana.
1. M1-mínimo son 677 h: 27 semanas a 25 h/sem y 45 a 15 h/sem. M1 completo (824 h) no es defendible.
2. Diferir a M2 el antivirus (13 h), el tenant efímero (18 h; basta la cuenta de solo lectura) y el spike de RLS (8 h; obligatoria en M2 de todos modos): unas 39 h.
3. E4 solo con extractor simulado y QR (−25 h) y una navegación única (−10 h): unas 74 h en total.
4. Diferir a M2 el rol `contelva_purge`, la cadena hash segmentada, el HMAC, el tablero de trabajos muertos, `job_effects` y Stryker. Se mantienen en M1 el solo-inserción, el ETag y la idempotencia.
5. No tocar E7, E13 ni la deduplicación. Adelantar un recorrido completo (gasto manual → 303/130 → "Impuestos a apartar") para medir la velocidad real (×1,5–2,5).

## USUARIO FINAL (autónomo, persona P1 diseñadora)
Tesis: no pagaría por este MVP. ADR-001, ADR-004 (R-10) y ADR-003 me obligan a teclear dos veces y me dejan fuera mis gastos habituales.
1. Facturo con la app de la AEAT, que no exporta, así que tengo que volver a teclear cada factura. El QR VERI*FACTU no trae base, IVA ni retención, y en M1 el OCR es simulado. Quipu, Declarando y Cuéntica facturan y estiman por 7,5–15 €/mes.
2. R-10 bloquea la inversión del sujeto pasivo de proveedores de fuera de la UE (Figma, Canva, IA), que son mis gastos típicos. Sin ellos, "Impuestos a apartar" sale inflada y deja de ser fiable.
3. Mi gestoría presenta el 303. Contelva me pide las casillas y no las sé. Falta importar el PDF del modelo o un "lo presentó mi gestoría".
4. Lo que funciona: "Impuestos a apartar", "Fuera de plazo" y el cierre automático si yo no tengo que hacer nada. Pero el aviso del papel debería explicar para qué sirve la foto.
5. Sale a mediados de 2027 y la emisión llega en 2028.
Riesgo de los demás: un producto impecable que nadie usa. Probar con 5 autónomos ANTES de aprobar ADR-001 y ADR-004.
