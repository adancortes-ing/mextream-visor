# Fase 1 Hub+Windows (HW-F01) - Reporte de Backend

- **Unidad:** `M0`, línea principal (rama activa `dev/winhub`, sin commit ni push)
- **Fecha:** 2026-12-19
- **Estado:** T-BE-01, T-BE-02 y T-BE-03 completadas y verificadas en el servidor. T-BE-01 verificada tras reinicio completo del servidor Ubuntu con el Hub en marcha; T-INT-01 queda pendiente de la coordinacion con Frontend.

## 1. Tareas completadas (`fase1_hub_win_task.md`)

- `[x]` **T-BE-02:** endpoint publico `GET /api/v1/health` y sobre de error unico `{code,message,action,traceId}` implementados y verificados por HTTPS en el servidor. Cubre RF-M0-02.
- `[x]` **T-BE-03:** EF Core con migracion inicial `schema_migrations` (id, aplicada_en) aplicada al arrancar el servicio sobre la base `mextream`; configuracion tomada del `.env` del stack sin crear `/etc/mextream/mextream.env` en el host. Cubre RF-M0-02.
- `[x]` **T-BE-01:** solucion ASP.NET Core + Core + Tests creada, `dotnet test` 6/6 en verde, `dotnet format --verify-no-changes` limpio, publicado `linux-x64` y ejecutandose en el contenedor `mextream-hub` con `restart: unless-stopped`. Verificado tras reinicio completo del servidor Ubuntu con el Hub en marcha: el servidor arranco a las `08:15:09Z` y `mextream-hub` volvio solo a las `08:16:38Z` (`restartCount=0`), `running`/`healthy`, usuario `10001:10001`, comando `dotnet /opt/mextream/hub/current/MeXtream.Hub.dll`, 5081 solo en la IP LAN; NTP sincronizado (`NTPSynchronized=yes`). Nota: un primer reinicio con el contenedor detenido manualmente lo dejo en `exited`, comportamiento esperado de `unless-stopped`; se restauro el servicio y se repitio el reinicio completo con el Hub en marcha para verificar el arranque automatico real.
- `[ ]` **T-INT-01:** no tocada; pendiente de coordinacion con Frontend.
- `T-FE-01` y `T-FE-02`: marcadas por Frontend; no modificadas por Backend.

## 2. Archivos creados/modificados (rama `dev/winhub`, sin commit ni push)

- `01_mextream_hub/MeXtream.Hub.sln` — solucion con proyectos Core, Hub y Tests.
- `01_mextream_hub/src/MeXtream.Hub.Core/MeXtream.Hub.Core.csproj` y `HubCoreAssembly.cs` — nucleo vacio de dominio, sin referencias a UI ni datos.
- `01_mextream_hub/src/MeXtream.Hub/MeXtream.Hub.csproj` — ASP.NET Core .NET 10 con EF Core 10 y Npgsql.
- `01_mextream_hub/src/MeXtream.Hub/Program.cs` — configuracion, `TimeProvider`, DbContext y aplicacion de migraciones al arrancar.
- `01_mextream_hub/src/MeXtream.Hub/Controllers/HealthController.cs` — `GET /api/v1/health`.
- `01_mextream_hub/src/MeXtream.Hub/Middleware/ServerTimeMiddleware.cs` — cabecera `X-Server-Time` en todas las respuestas.
- `01_mextream_hub/src/MeXtream.Hub/Middleware/ErrorEnvelopeMiddleware.cs` — sobre de error unico y saneado.
- `01_mextream_hub/src/MeXtream.Hub/Data/HubDbContext.cs` — mapeo EF Core de `schema_migrations`.
- `01_mextream_hub/src/MeXtream.Hub/Migrations/20261219000000_InitialSchemaMigrations.cs` y `HubDbContextModelSnapshot.cs` — migracion inicial.
- `01_mextream_hub/tests/MeXtream.Hub.Tests/` — proyecto xUnit, fabrica de pruebas en memoria y pruebas de health, errores, middleware y contrato del DbContext.
- `01_mextream_hub/deploy/ubuntu/Dockerfile` — comando de arranque `exec dotnet /opt/mextream/hub/current/MeXtream.Hub.dll`.
- `01_mextream_hub/deploy/ubuntu/docker-compose.yml` — `network_mode: host`, `ASPNETCORE_URLS` ligado a la IP LAN del `.env`, sin publicar en comodin; resto de configuracion de HW-F00 mantenida.
- `01_mextream_hub/deploy/ubuntu/01-postgres.sh`, `02-firewall-tls.sh`, `03-verify.sh`, `mextream.env.example` y `README.md` — ajustados para que la configuracion generada y la verificacion correspondan al contenedor en red host y a la conexion por la IP LAN.
- `03_Documentacion/linea_principal/fase1_hub_win_task.md` — solo T-BE-02 y T-BE-03 marcadas `[x]`; T-BE-01 y T-INT-01 siguen `[ ]`.
- `03_Documentacion/linea_principal/fase1_hub_win_backend.md` — este reporte.
- Artefactos locales ignorados por Git: `01_mextream_hub/publish/linux-x64/` y compilaciones `bin/`/`obj/`.

## 3. Endpoints y servicios implementados

- `GET /api/v1/health` (publico, sin autenticacion): responde `200` con JSON camelCase `{"status":"ok","serverTimeUtc":"<ISO-8601 UTC>"}` y cabecera `X-Server-Time` con la misma marca; el resto de respuestas llevan tambien `X-Server-Time`.
- **Sobre de error unico:** `{ "code", "message", "action", "traceId" }` en JSON; mensajes y acciones en español, sin textos tecnicos crudos ni detalles de excepcion. Cubre 400, 401, 403, 404, 405, 415, otros errores HTTP sin cuerpo y excepciones no controladas (500 `internal_error` con `traceId`).
- **Health verificado en el servidor** con `curl --cacert <stack>/tls/fullchain.pem https://<ip-lan>:5081/api/v1/health`: `HTTP/2 200`, `status=ok`, `X-Server-Time` coincidente con `serverTimeUtc`. Errores 404 y 405 verificados con el sobre completo.

## 4. Despliegue en el servidor y desviaciones

- **Decisiones 1 a 4 ejecutadas** en el servidor, sin tocar contenedores ajenos ni otras bases:
  1. Publicacion copiada a `docker-stacks/mextream/hub/releases/fase1/` con propietario `10001:10001` y enlace `hub/current -> releases/fase1` dentro del stack.
  2. Imagen `mextream-hub:runtime-10` actualizada solo en su comando (`dotnet /opt/mextream/hub/current/MeXtream.Hub.dll`) y contenedor `mextream-hub` recreado unicamente; conserva `restart: unless-stopped`, usuario `10001:10001`, volumenes y salud `healthy`.
  3. Configuracion tomada del `.env` del stack; no se creo `/etc/mextream` ni usuario/rutas en el host. La cadena de conexion del stack apunta a la IP LAN publicada del PostgreSQL existente.
  4. Health HTTPS verificado con el certificado del stack.
- **Desviacion tecnica de red (solo en `mextream-hub`):** el contenedor intento primero conectarse por la red bridge `postgres_default`, pero el `pg_hba.conf` del contenedor `postgres` existente solo admite loopback, LAN y Tailscale, no la subred bridge. Como no se permite modificar el contenedor `postgres` ni su red, `mextream-hub` paso a `network_mode: host` y consume el PostgreSQL publicado por la IP LAN del servidor. La escucha de Kestrel se fija en esa misma IP LAN en el puerto 5081 (nunca `0.0.0.0`). No se modifico ningun otro contenedor ni base.
- **Decision 5 ejecutada parcialmente para cerrar T-BE-01:** `docker stop mextream-hub` de 08:11:16Z a 08:11:47Z (30 s de caida para observacion desde Windows; primer reinicio 08:11:52Z). Como `unless-stopped` respeta la parada manual, el contenedor quedo `exited` tras ese primer reinicio; se inicio de nuevo a las 08:14:33Z y se repitio el reinicio completo a las 08:14:45Z. El servidor arranco a las 08:15:09Z y `mextream-hub` volvio solo a las 08:16:38Z, `running`/`healthy`, sin intervencion manual. Health HTTPS verificado a las 08:17:27Z (`HTTP/2 200`, `status=ok`, `X-Server-Time` igual a `serverTimeUtc`), huella del certificado coincide con la registrada, `schema_migrations` y `20261219000000_InitialSchemaMigrations` siguen aplicados en `mextream`. `postgres`, `vaultwarden` y `portainer` volvieron solos con los mismos IDs y sanos; `hermes-agent` sigue sin contenedor.
- **T-BE-01 cerrada con reinicio completo del servidor:** verificado el arranque automatico descrito en la seccion 4 y la persistencia de la migracion.

## 5. Variables de Entorno y BD

- **Variables del stack (sin valores en el repo):** las de HW-F00 (`MEXTREAM_BIND_IP`, `MEXTREAM_DB_*`, `ConnectionStrings__Mextream`, `ConnectionStrings__MextreamTest`) viven solo en `docker-stacks/mextream/.env` (600). El host de conexion del `.env` se ajusto a la IP LAN para el contenedor en red host; no se escribieron valores reales en archivos versionados.
- **Base de datos:** base `mextream` del contenedor `postgres` existente. Migracion EF Core aplicada al arrancar: tabla `schema_migrations` (`id integer`, `aplicada_en timestamp with time zone`) y registro `20261219000000_InitialSchemaMigrations` en `__EFMigrationsHistory` (tabla de control de EF). `schema_migrations` quedo con 0 filas. Las bases `mextream_test`, `veronik_balance`, `veronik_cutover` y `veronik_test` no se tocaron.

## 6. Verificacion Tecnica

- `dotnet restore` / `dotnet build` en Windows: 0 errores, 0 advertencias.
- `dotnet test 01_mextream_hub/tests/MeXtream.Hub.Tests/...`: **6/6 correctas** (health y cabecera de servidor, 404, 405, middleware de excepcion saneado, contrato `schema_migrations`).
- `dotnet format --verify-no-changes` sobre `MeXtream.Hub.csproj`: limpio.
- `dotnet publish -c Release -r linux-x64 --self-contained false`: 13 archivos publicados.
- `curl --cacert` contra `https://<ip-lan>:5081/api/v1/health`: `HTTP/2 200` con `status=ok` y `X-Server-Time`; 404/405 con sobre `{code,message,action,traceId}`.
- PostgreSQL: `schema_migrations` y `__EFMigrationsHistory` presentes en `mextream`; migracion registrada.
- Contenedores tras el despliegue: `mextream-hub` healthy; `postgres`, `vaultwarden` y `portainer` siguen corriendo sin cambios. `hermes-agent` no tiene contenedor desplegado y no se toco.
- `T-INT-01` y decision 5: pendientes de la integracion coordinada.
