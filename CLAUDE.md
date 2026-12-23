# Contelva

Aplicación web para que un autónomo en España sepa cuánto apartar para el IVA (modelo 303) y el IRPF (modelo 130). Es un trabajo de fin de máster, hecho por una sola persona.

Este repositorio **sí es un proyecto de software**. Si un `CLAUDE.md` de una carpeta superior habla de materiales de un curso, no se aplica aquí.

**Estado:** esqueleto creado (`B1-01`), secretos fuera del código (`B1-02`), entorno completo en Docker (`B1-03`), inicio de sesión comprobado (`B1-04`), integración continua (`B1-05`) y versión de producción probada en local (`B1-06`). Falta publicarla (`B1-07`). En marcha, el bloque 2: pruebas de la API con PostgreSQL real (`B2-01`) y registro y acceso protegidos (`B2-02`). Todavía no hay funciones fiscales.

## Qué leer antes de trabajar

1. [docs/requirements.md](docs/requirements.md): qué se construye. Manda sobre todo lo demás.
2. [docs/design.md](docs/design.md): cómo se construye.
3. [docs/planning/18-despliegue.md](docs/planning/18-despliegue.md): solo para Docker y publicación.

`docs/planning/04-investigacion-normativa.md` es material de consulta anterior al RDL 43/2026. No saques reglas fiscales de ahí.

## Tecnología

ABP 10.6 gratuito (plantilla `app-nolayers`), .NET 10, PostgreSQL 18, Angular 22, LeptonX Lite y Docker Compose.

## Comandos

La primera instalación está en el [README](README.md#arrancar-en-local).

| Acción | Comando |
|---|---|
| Base de datos | `docker compose up -d --wait db` |
| Todo en Docker, como en la demo | `docker compose up --build --wait` |
| Aplicar migraciones | `dotnet run -- --migrate-database`, desde `Contelva` |
| API | `dotnet run --project Contelva` |
| Web | `yarn start`, desde `angular` |
| Pruebas de .NET | `dotnet test Contelva.Tests`, con Docker en marcha |
| Pruebas de Angular | `yarn test --watch=false`, desde `angular` |
| Pruebas e2e | `yarn e2e`, desde `angular` y después de `docker compose up --build --wait` |
| Compilar la web | `yarn build:prod`, desde `angular` |

Las contraseñas locales van en `.env` y `Contelva/appsettings.secrets.json`, que Git ignora.

## Reglas

**Reglas fiscales**
- No inventes ni completes de memoria una regla fiscal. Si no está en los requisitos, pregunta.
- No cambies el resultado esperado de un caso CP para que pase una prueba.
- Los importes son `decimal`, nunca `double` ni `float`.
- `Taxes/Engine` no depende de ABP, de la base de datos ni del reloj.

**ABP**
- Usa solo paquetes, módulos y temas gratuitos. Nada de `*.Pro`, `nuget.abp.io`, `AbpLicenseCode` ni ABP Suite.
- No ejecutes `abp login`, `abp logout` ni actualices el CLI de ABP: afectan a todo el equipo.
- No ejecutes `etc/docker/run-docker.ps1` de la plantilla. Su contenedor `postgres-db` choca con otros proyectos; Contelva usa el puerto 5434.

**Seguridad y datos**
- Usa solo datos ficticios.
- No escribas claves, contraseñas ni claves de Mistral en el código, los logs o los commits. El repositorio es público.
- Toda entidad del usuario implementa `IUserOwned`, y todo endpoint nuevo lleva su prueba de acceso cruzado.
- Ocultar una opción en la pantalla no la protege: el permiso se comprueba en la API.

**Alcance**
- No añadas funciones que no estén en los requisitos. Propónlas antes.
- Si el código obliga a cambiar el diseño, actualiza el documento en el mismo commit.

## Forma de trabajar

- Las tareas están en [GitHub Issues](https://github.com/jimesacardenas/Contelva/issues), agrupadas por bloque en *milestones*.
- Cada tarea lleva un código de bloque y número: `B1-01`, `B2-01`… y `AND-01` para Android. No se cambia ni se reutiliza; una tarea nueva toma el siguiente número libre de su bloque.
- Título del issue: `B3-01 · Registrar un ingreso (RF-03)`. Rama: `b3-01-registrar-ingreso`. Commit: `feat: add income entry (B3-01)`, con `Closes #N` en el cuerpo al terminar la tarea.
- Una tarea por requisito (RF) o por parte de él, con cambios pequeños.
- En el motor fiscal y las reglas de negocio, escribe antes la prueba y comprueba que falla.
- Código, identificadores y mensajes de commit en inglés. Interfaz y documentación en español.
- Commits convencionales (`feat:`, `fix:`, `docs:`), sin atribución a herramientas de IA. Haz commit solo cuando se pida o al terminar una tarea.

### Antes del commit de una tarea

Se aplica a toda tarea que cambie código, en este orden. En una tarea pequeña y sin riesgo (textos, estilos o ajustes menores que no toquen lo del paso 3, el motor fiscal ni las reglas de negocio) se omiten los pasos 2, 3 y 4.

1. Escribir el código y ejecutar solo las pruebas de esa función.
2. Ejecutar `/code-review` en un subagente que no haya visto la conversación.
3. Ejecutar a la vez `/security-review`, en otro subagente, solo si el cambio toca acceso, datos de usuarios, API, ficheros, dependencias o despliegue.
4. Corregir los fallos reales. Lo que se descarte se explica al usuario.
5. Ejecutar todas las pruebas, las de .NET y las de Angular.
6. Ejecutar `yarn e2e` dentro de `angular`, con todo en Docker. Si la tarea añade o cambia un flujo de la web, incluye su prueba e2e.
7. Hacer el commit.

Si falla el paso 5 o el 6, se corrige y se repite desde el 5. Nunca se hace el commit con algo en rojo. Los cambios que solo tocan documentación no pasan por estos pasos.

Se hace un solo commit por tarea, después de estos pasos. Ningún comando ni skill (por ejemplo, `/desarrollar`) puede hacer commits intermedios por criterio o por subtarea.

### Al cerrar un bloque

Cuando todas las tareas del *milestone* estén fusionadas:

1. Ejecutar `/simplify` sobre el código del bloque, en una rama propia (`b2-cierre`, `b3-cierre`…) y con su propio pull request. Se aplican los pasos 4 a 7.
2. Ejecutar `/security-review` de todo el bloque como repaso, en un subagente que no haya visto la conversación. Sus correcciones van en la misma rama.

El código ya está en `master`, así que el bloque se revisa desde su tag de inicio. Antes de la primera tarea de cada bloque, crea en `master` el tag `b3-inicio`, `b4-inicio`… Para el bloque 2, que ya ha empezado, el inicio es el commit de `master` anterior a la fusión de `B2-01`.

### Trabajo en worktrees

- Un worktree nuevo no trae los ficheros que Git ignora. Antes de arrancar la aplicación, copia `.env` y `Contelva/appsettings.secrets.json` desde el checkout principal, sin mostrar su contenido.
- Todos los worktrees comparten los mismos contenedores, puertos y base de datos (`name: contelva` en `compose.yaml`). Usa Docker, las migraciones y `yarn e2e` en un solo worktree a la vez. Si otra tarea los está usando, espera o pregunta.

### Cambios en la interfaz

Se aplica a toda tarea que cree o cambie una pantalla, dentro de los pasos anteriores:

- Usar siempre las skills `frontend-design`, `web-design-guidelines` y `accessibility` (en `.claude/skills`): la primera al construir y las otras dos al revisar, antes del paso 2. Mandan [docs/requirements.md](docs/requirements.md) y [docs/design.md](docs/design.md): las skills pulen ese diseño, no lo cambian ni añaden librerías. Tampoco se instala lo que sugieran (`npx`, `npm -g`): para axe basta `yarn e2e`.
- La prueba e2e de la pantalla se ejecuta en móvil (360×740) y en web (1280×800). En los dos tamaños: el flujo funciona, no hay desplazamiento horizontal y axe no da errores graves ni críticos.
- Comprobar que el flujo se puede completar con teclado.
- Mirar una captura de cada tamaño antes de dar la pantalla por buena.
- El móvil es una emulación en Chrome. Si no se ha probado en un teléfono real, se dice.

### Ramas y pull requests

- Cada tarea se hace en su propia rama, creada desde `master`. No se trabaja ni se hace commit directamente en `master`.
- La rama se queda en local hasta que el usuario dé la orden de hacer push.
- Esa orden incluye dos pasos: subir la rama de la tarea y abrir su pull request hacia `master`.
- El pull request lleva el mismo título que el issue, un resumen, las comprobaciones hechas, lo que no se ha probado y `Closes #N`. Sin atribución a herramientas de IA.
- No se fusiona un pull request con la integración continua en rojo.
- La orden de push no autoriza a fusionar. El usuario decide cuándo se fusiona.
- No se usa `push --force`, `--all` ni `--mirror`.

## Una tarea está terminada cuando

- [ ] Se cumplen los criterios de aceptación de su RF.
- [ ] Las pruebas pasan y se han ejecutado de verdad.
- [ ] La pantalla funciona en móvil (360 px), en web (1280 px) y con teclado, si la hay.
- [ ] Lo que no se haya podido comprobar está dicho.
