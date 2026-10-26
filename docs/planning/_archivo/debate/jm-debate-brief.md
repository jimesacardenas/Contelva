# Brief del debate: ADR de Contelva

## Contexto
Contelva es una aplicación web para autónomos españoles (personas físicas): registro de facturas emitidas, gastos con foto y OCR, IVA e IRPF estimados, cobros y una cifra principal "Impuestos a apartar".
- La desarrolla **un solo desarrollador con agentes de IA** (Codex, Claude). También es su Trabajo Fin de Máster: README, repositorio público, demo desplegada, slides y vídeo. La fecha del TFM (20/07/2026) ya pasó y se admite entregar después.
- Stack impuesto por el propietario: Angular + TypeScript, ASP.NET Core / .NET, PostgreSQL, monolito modular, REST.
- Fecha de hoy: 2026-10-23.

## Documento a debatir (léelo COMPLETO antes de argumentar)
`D:\DessarolloIA\_Repo\Contelva\docs\planning\16-decisiones-arquitectonicas.md`
Contiene ADR-001 a ADR-016, y al final la tabla "Resolución del coordinador" R-01 a R-16, que prevalece sobre el texto de los ADR.
Para verificar detalles puedes consultar en la misma carpeta:
- `04-investigacion-normativa.md` (normativa);
- `13-mvp-backlog.md` (alcance y horas);
- `12-seguridad-y-pruebas.md`;
- `06-arquitectura-propuesta.md`.
Los documentos son extensos: busca con Grep en lugar de leerlos enteros.

## Resumen de lo decidido
1. ADR-001: el MVP no emite facturas; solo registra las emitidas en otro sistema, para evitar ser "sistema informático de facturación" (VERI*FACTU, sanción art. 201 bis LGT). La emisión llega en la fase 2, previsiblemente en 2028.
2. ADR-003 y 005: un motor fiscal único, `TaxFiling` con lo declarado, cierre automático de periodos por modelo, revisiones de solo inserción y aviso de diferencias.
3. ADR-004: perfil fiscal estrecho; exentos, módulos, recargo de equivalencia, intracomunitarias emitidas, etc. quedan bloqueados.
4. ADR-007 a 010: siete módulos con dos proyectos cada uno (14 proyectos), handlers propios sin MediatR, un `DbContext` por módulo con una transacción compartida por petición, tabla `jobs` con *lease*, RLS sujeta a un spike, tablas fiscales sin UPDATE ni DELETE, bloqueos asesores, ETag por revisión e idempotencia.
5. ADR-011 y 012: conservación hasta N+7; original del ticket cifrado con KMS; solo JPEG, PNG o PDF; antivirus ya en M1; OCR simulado en M1; el proveedor de OCR real se decide en M2.
6. ADR-013 a 015: Angular 22 con Material; sesión por cookie con MFA; demo con tenant efímero y solo una galería de ejemplos; navegación por tareas.
7. ADR-016: M1 (demo del TFM) 824 h probables, M1-mínimo 677 h y M2 196 h más; a 25 h/semana, M1 son unas 33 semanas.

## Pregunta concreta
¿Debe el propietario aprobar este conjunto de ADR tal como está y empezar a implementar? Si no, ¿qué hay que cambiar? Indica qué ADR concretos y por qué.

## Restricciones conocidas
- No se puede afirmar cumplimiento legal sin validación profesional.
- La precisión fiscal no se negocia.
- La simplicidad para el usuario es la prioridad del producto.
- Capacidad de un solo desarrollador, sin revisor humano independiente.
