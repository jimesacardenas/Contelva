# Debate ADR — Réplica 1 (5 intervenciones)

## DEFENSOR (ajusta)
Refuta: el retrabajo si el asesor cambia de criterio se corrige en datos (reglas versionadas, ADR-005 l.175); el backlog lo estima en +10–30 h (13 l.579), no 800 h. El cierre irreversible no afecta a nadie antes de M2, porque M1 es sintético. La consulta a la AEAT cambia cómo entran las facturas, no el motor.
Concede: KMS antes de M1 contradice 13 (lo pone en M2); el antivirus pasa a M2; ADR-005 debe ser [HUMANA]; E7 y el asesor van primero; la ISP de proveedores de fuera de la UE es un hueco real.
Postura: aprobar con 3 enmiendas: (a) KMS y antivirus a M2; (b) ADR-005 [HUMANA]; (c) E7 primero, con el asesor contratado en el sprint 1. Rechaza fusionar módulos y reabrir ADR-001: solo redistribuyen la incertidumbre.

## DETRACTOR (ajusta)
Refuta: "lo pendiente bloquea M2" es falso para el KMS (ADR-012 l.442 dice "antes de M1") y la firma del asesor no tiene puerta en ningún ADR.
Concede: 710 frente a 824 h no es contradicción; el antivirus es una ambigüedad; ADR-001 es un blindaje sólido; R-10 es un error de precisión (sin Figma/IA, el 130 sale inflado).
Postura: "no aprobar TAL CUAL"; aprobaría con 4 condiciones: (1) ADR-005 [HUMANA] y la firma del asesor como puerta antes de construir el cierre de ADR-003; (2) KMS cerrado o declarado innecesario en M1 sintético; (3) los diferimientos del Pragmático; (4) la ISP de fuera de la UE en la consulta al asesor.

## ALTERNATIVO (mantiene y amplía)
Refuta al Usuario: probar con 5 autónomos no cambia el código. El bloqueo de R-10 existe porque el caso no está firmado. La ISP de servicios de proveedores no establecidos aplica sea cual sea su origen (art. 84.Uno.2º LIVA), y con el gasto 100 % afecto es neutra: cuesta un caso golden, no un rediseño.
Concede: el doble tecleo y que falta "lo presentó mi gestoría" (Usuario); medir la velocidad con un recorrido completo (Pragmático); el KMS (Detractor), que deja de bloquear si la subida pasa a M2.
Postura: Hito A (motor fiscal primero) + ISP de fuera de la UE al 100 % + TaxFiling "presentado por mi gestoría" + recorrido completo como criterio de salida + 5 entrevistas en paralelo. Mantiene la fusión en Ledger (nadie la ha refutado).

## PRAGMÁTICO (mantiene y ajusta)
Refuta: la firma no depende del código; los golden son tablas que el asesor puede firmar en papel antes de que exista E7 (0 h de desarrollo). Contratar ya al asesor saca la firma de la ruta crítica. El Hito A son unas 280 h, no 250. Pasar E4 entero a M2 vacía la propuesta de valor: dejarlo en unas 30 h con extractor simulado y QR.
Concede: el antivirus sobra en M1 y el KMS también pasa a M2; la fusión en Ledger es legítima para un solo desarrollador; R-10 sesga el IRPF, pero no debe bloquear ADR-001.
Postura: asesor contratado ya y golden firmados antes de E7 (condición); el orden del Hito A como punto de control de seguir o recortar a ~280 h; añadir los recortes de KMS y de fusión de módulos; objetivo de unas 590 h.

## USUARIO FINAL (ajusta)
Refuta al Defensor: 02 §179 exige 6–8 entrevistas y 2 tests con 5 usuarios ANTES de cerrar el backlog de M1, y un prototipo cuesta decenas de horas, no 824.
Concede: retira "emitir en el MVP"; el OCR simulado solo afecta a la demo; el bloqueo de R-10 sobreestima la reserva, que es el error menos dañino; la firma del asesor en la semana 10; diferir el antivirus, el tenant efímero y la purga.
Postura: validar ADR-001, ADR-004 y la cifra principal con 5 autónomos antes de congelar el backlog de M1; añadir "Lo presentó mi gestoría" a ADR-003; mostrar "estimación incompleta: N gastos no incluidos".
