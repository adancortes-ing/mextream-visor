# Fase 0 Hub+Windows (HW-F00) - Reporte de Backend

- **Unidad:** `M0`, línea principal (`main`, sin cambiar de rama)
- **Fecha de ejecución:** 2026-12-19
- **Estado:** T-BE-01 a T-BE-07 completadas y verificadas según las decisiones del dueño para servidor compartido. T-INT-01 y T-INT-02 quedan pendientes de coordinación; T-FE-01 y T-FE-02 quedan para Frontend.

## 1. Tareas completadas (`fase0_hub_win_task.md`)

- `[x]` **T-BE-01:** Ubuntu 24.04.5 LTS verificado, NTP habilitado y sincronizado, host sin cambios (sin usuario `mextream`, sin `/opt/mextream` ni `/etc/mextream`), stack exclusivo preparado en `<home-del-usuario-sudo>/docker-stacks/mextream/`. La comprobación tras reinicio queda cubierta por T-INT-01, que no se ejecutó por orden del Orquestador.
- `[x]` **T-BE-02:** runtime ASP.NET Core 10 dentro de la imagen `mextream-hub:runtime-10` (base `mcr.microsoft.com/dotnet/aspnet:10.0`), verificado con `dotnet --list-runtimes`; ninguna aplicación desplegada todavía.
- `[x]` **T-BE-03:** adaptado al contenedor `postgres` (`postgres:17`) existente: rol nuevo `mextream` y bases `mextream` y `mextream_test` UTF8 con propietario `mextream`. Contrasena generada en el servidor, guardada solo en el `.env` del stack (600). Las bases y roles previos no se tocaron. Conexión del rol verificada en loopback para ambas bases.
- `[x]` **T-BE-04:** UFW no se modificó. El puerto 5081 se publica solo en la IP LAN configurada del servidor, nunca en `0.0.0.0` ni `::`, mediante `${MEXTREAM_BIND_IP}:5081:5081` en el compose del stack. Verificado por `docker port` y `ss`.
- `[x]` **T-BE-05:** certificado autofirmado generado en el volumen `docker-stacks/mextream/tls/`, con SAN de la IP LAN, clave privada en permisos 600 y propietario del usuario de servicio del contenedor (`10001:10001`). Huella SHA-256 registrada en `fase0_hub_win_task.md` y en `tls/fingerprint.sha256`: `16:ED:D1:CF:03:B3:EC:4A:73:E6:8F:C0:9C:C9:EB:35:30:65:B4:33:E7:C2:80:BF:3E:FA:1B:73:71:3E:20:85`.
- `[x]` **T-BE-06:** adaptado a Docker: sin unidad systemd en el host; contenedor `mextream-hub` con `restart: unless-stopped`, corriendo como usuario no root `10001:10001`, sano (`healthy`) y a la espera de la app de HW-F01.
- `[x]` **T-BE-07:** `03-verify.sh` terminó en verde con todas las comprobaciones (sistema, NTP, host intacto, stack, permisos 600, runtime .NET 10, contenedor, salud, política de reinicio, usuario no root, sin systemd, PostgreSQL, bases, logins, TLS, huella y publicación del 5081 solo en LAN). No imprimió IP ni contrasenas.
- `[ ]` **T-INT-01 y T-INT-02:** no ejecutadas, pendientes de coordinación con Frontend según la orden. El `README.md` del runbook quedó escrito con el orden real, la decisión del contenedor y el manejo de fallos, pero no se marca T-INT-02 hasta la coordinación.
- `[ ]` **T-FE-01 y T-FE-02:** son de Frontend (Ramsey), no se tocan.

## 2. Archivos creados/modificados (en `main`, sin commit ni push)

- `01_mextream_hub/deploy/ubuntu/00-system-base.sh` — valida Ubuntu/NTP/Docker, crea directorios del stack (no del host) y construye/verifica la imagen con ASP.NET Core 10.
- `01_mextream_hub/deploy/ubuntu/01-postgres.sh` — crea rol y bases solo en el contenedor `postgres` existente y genera el `.env` del stack (600).
- `01_mextream_hub/deploy/ubuntu/02-firewall-tls.sh` — valida publicación solo LAN, genera certificado en `tls/`, deja UFW intacto y levanta el contenedor.
- `01_mextream_hub/deploy/ubuntu/03-verify.sh` — verificación integral sin imprimir secretos ni IP.
- `01_mextream_hub/deploy/ubuntu/Dockerfile` — imagen ASP.NET Core 10 con usuario `mextream` interno UID/GID 10001 y comando inactivo `sleep infinity`.
- `01_mextream_hub/deploy/ubuntu/docker-compose.yml` — stack `mextream-hub`, redes interna y `postgres_default` externa, volúmenes propios, puerto 5081 ligado a la IP LAN, `restart: unless-stopped`, `read_only` con `/tmp` tmpfs y healthcheck.
- `01_mextream_hub/deploy/ubuntu/mextream.env.example` — plantilla sin valores reales.
- `01_mextream_hub/deploy/ubuntu/README.md` — runbook con orden real, decisión del contenedor corriendo y tratamiento de fallos.
- `03_Documentacion/linea_principal/fase0_hub_win_task.md` — T-BE-01 a T-BE-07 marcadas `[x]`; T-BE-05 con huella SHA-256; T-FE y T-INT sin marcar.
- `03_Documentacion/linea_principal/fase0_hub_win_backend.md` — este reporte.

En el servidor, fuera del repositorio, quedó creado `<home-del-usuario-sudo>/docker-stacks/mextream/` con `Dockerfile`, `docker-compose.yml`, `.env` (600), `hub/`, `data/backups/`, `tls/` y `tls/fingerprint.sha256`.

## 3. Servicios y recursos implementados

- Sin API, tablas ni aplicación desplegada todavía: el contenedor `mextream-hub` corre inactivo con el runtime listo para HW-F01.
- **Decisión sobre el contenedor:** se dejó creado y corriendo con `restart: unless-stopped` (no solo el stack Preparado), para que HW-F01 solo publique la primera versión de la app y para verificar desde ya salud, permisos, redes y política de reinicio. El proceso interno es `sleep infinity`; nada escucha aún dentro del contenedor en 5081.
- **Redes:** red propia `mextream_internal` y red externa `postgres_default` (creada por el stack `postgres` existente, sin modificarlo). El puerto 5081 se publica solo en la IP LAN del servidor.
- **Volúmenes del stack:** `hub/` montado en `/opt/mextream/hub`, `data/` en `/var/lib/mextream` (con `backups/`), `tls/` en `/etc/mextream/tls` (solo lectura para el contenedor). El `.env` del stack inyecta variables al contenedor mediante `env_file`.
- **Redes y contenedores ajenos:** `vaultwarden`, `portainer` y `postgres` siguieron corriendo sin cambios; no se alteraron sus configuraciones. Las bases `veronik_balance`, `veronik_cutover` y `veronik_test` y sus propietarios siguen intactos.

## 4. Desviaciones de Contrato (decisiones del dueño)

- **PostgreSQL:** no se instala PostgreSQL del sistema ni se crea `/etc/mextream/mextream.env`; se usa el contenedor `postgres` existente y el `.env` del stack con permisos 600.
- **Host:** no se actualizan paquetes, no se crea usuario `mextream` en el host y no se crean `/opt/mextream` ni `/etc/mextream`; todo vive en Docker y en `docker-stacks`.
- **Systemd:** se omite `mextream-hub.service`; la gestión es Docker con `restart: unless-stopped`.
- **UFW:** no se modifica la configuración global; la restricción del 5081 se logra ligando el puerto a la IP LAN.
- **TLS:** el certificado y la clave viven en `docker-stacks/mextream/tls/` (volumen del stack), no en `/etc/mextream/tls` del host.
- **Runtime:** ASP.NET Core 10 vive en la imagen Docker, no en el host.
- **T-BE-01:** la comprobación tras reinicio completo corresponde a T-INT-01 y queda pendiente por orden expresa.
- **T-BE-06:** el criterio de unidad systemd se sustituye por contenedor Docker con `restart: unless-stopped` verificado.

## 5. Variables de Entorno y BD

- **Variables del stack (sin valores en el repo):** `MEXTREAM_BIND_IP`, `MEXTREAM_DB_HOST`, `MEXTREAM_DB_PORT`, `MEXTREAM_DB_USER`, `MEXTREAM_DB_PASSWORD`, `MEXTREAM_DB_NAME`, `MEXTREAM_DB_TEST_NAME`, `ConnectionStrings__Mextream`, `ConnectionStrings__MextreamTest`. Viven solo en `<home-del-usuario-sudo>/docker-stacks/mextream/.env` con permisos 600.
- **Credenciales de administración usadas:** las del `.env` de `05_Gestion` se usaron de forma interna para `sudo` y conexión administrativa al contenedor; no se copiaron al repositorio, al stack ni a la salida de los scripts.
- **Base de datos:** contenedor `postgres` (`postgres:17`); rol nuevo `mextream`; bases nuevas `mextream` y `mextream_test` UTF8 con propietario `mextream`. Sin migraciones ni tablas todavía.
- **Red:** sin cambios en UFW ni en reglas ajenas; solo la red Docker nueva `mextream_internal` y la publicación del 5081 en la IP LAN.

## 6. Verificación Técnica

- `00-system-base.sh`: ejecutado con `sudo`; Ubuntu 24.04.5, NTP sincronizado, sin usuario/rutas de app en host, imagen `mextream-hub:runtime-10` construida y runtime ASP.NET Core 10 verificado.
- `01-postgres.sh`: ejecutado con `sudo`; rol `mextream` creado, bases `mextream` y `mextream_test` creadas con propietario `mextream`, login de prueba correcto en ambas por loopback; las bases previas permanecen con sus propietarios originales.
- `02-firewall-tls.sh`: ejecutado con `sudo`; certificado generado con SAN de IP, clave 600, huella registrada; contenedor `mextream-hub` creado, sano y con `restart: unless-stopped`; redes `mextream_internal` y `postgres_default` conectadas.
- `03-verify.sh`: salida en verde con todos los `[OK]`, sin `[FAIL]`, sin IP ni contrasenas en la salida.
- Comprobación independiente: `docker ps` muestra `mextream-hub` (healthy) junto a `vaultwarden`, `portainer` y `postgres` sin cambios; `git` sin commit ni push; pendiente T-INT-01 (reinicio) y T-INT-02 (cierre de runbook) por coordinación.
