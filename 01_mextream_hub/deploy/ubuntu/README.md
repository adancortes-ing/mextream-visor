# HW-F00 - Runbook de preparacion del servidor (adaptado a servidor compartido)

## Decision de arquitectura aplicada

La fase se ejecuta en el Ubuntu 24.04 LTS existente, sin actualizar paquetes del host, sin crear el usuario `mextream` en el host y sin crear `/opt/mextream` ni `/etc/mextream` en el host. Todo lo del Hub vive en un stack Docker exclusivo:

- Carpeta en el servidor: `<home-del-usuario-sudo>/docker-stacks/mextream/` (fuera del repositorio).
- Contenedor: `mextream-hub`, imagen `mextream-hub:runtime-10`, runtime ASP.NET Core 10 dentro de la imagen.
- **Decision:** el contenedor se deja creado y corriendo en estado inactivo (`sleep infinity`), sin aplicacion desplegada, con `restart: unless-stopped`, para que HW-F01 solo tenga que publicar la primera version de la app. El puerto 5081 queda publicado unicamente en la IP LAN del servidor (nunca en `0.0.0.0`), aunque todavia no haya ningun proceso escuchando dentro del contenedor.
- Red: el contenedor usa red host para alcanzar el PostgreSQL publicado por el contenedor `postgres` existente a traves de la IP LAN, porque su `pg_hba.conf` solo admite loopback, LAN y Tailscale y no se modifica ese contenedor. La escucha del 5081 se fija en la IP LAN (`ASPNETCORE_URLS`), nunca en `0.0.0.0`. La red `mextream_internal` ya no es necesaria para el servicio.
- Volumenes propios del stack: `hub/` (aplicacion), `data/` (datos y `backups/`), `tls/` (certificado y clave privada). El archivo `.env` del stack (permisos 600) guarda la IP de publicacion y la contrasena generada del rol de aplicacion; nunca se versiona.
- PostgreSQL: no se instala PostgreSQL del sistema. Se usa el contenedor compartido `postgres` existente y se crean solo el rol `mextream` y las bases `mextream` y `mextream_test`. Ninguna otra base ni rol se toca.
- Red global: UFW no se modifica. La restriccion de acceso al 5081 se logra publicando el puerto solo en la IP LAN asignada al servidor.
- Systemd: no se instala `mextream-hub.service` en el host. La gestion es Docker con `restart: unless-stopped`.
- TLS: certificado autofirmado generado dentro de `tls/` del stack, con SAN de la IP LAN, clave privada 600 y huella SHA-256 anotada en `fase0_hub_win_task.md` y en `tls/fingerprint.sha256`.

## Datos a aportar antes de ejecutar

1. Copiar esta carpeta `01_mextream_hub/deploy/ubuntu/` al servidor (por ejemplo a un directorio temporal) o ejecutarla desde un clon del repositorio.
2. Ejecutar con un usuario con `sudo` (las credenciales estan en `05_Gestion/.env`, fuera del repositorio; no se escriben aqui).
3. Aportar la IP LAN del servidor en la variable `MEXTREAM_BIND_IP` al ejecutar `01-postgres.sh`; debe ser una IPv4 asignada a una interfaz del servidor y distinta de `0.0.0.0`. No se escribe en archivos versionados.

## Orden real de ejecucion

```bash
# 1) Sistema base adaptado: valida Ubuntu 24.04/NTP/Docker, crea solo el stack y construye la imagen con .NET 10
sudo bash 00-system-base.sh

# 2) PostgreSQL existente: rol mextream, bases mextream y mextream_test, .env del stack
sudo env MEXTREAM_BIND_IP=<ip-lan-del-servidor> bash 01-postgres.sh

# 3) TLS en volumenes del stack, verificacion de publicacion solo LAN y arranque Docker
sudo bash 02-firewall-tls.sh

# 4) Verificacion integral sin imprimir IP ni secretos
sudo bash 03-verify.sh
```

El directorio del stack se puede sobrescribir con `MEXTREAM_STACK_DIR=/ruta/alternativa` si hiciera falta; por defecto se usa `<home-del-usuario-sudo>/docker-stacks/mextream`.

## Que verifica cada paso

- `00-system-base.sh`: Ubuntu 24.04, NTP habilitado y sincronizado, Docker y Compose disponibles, ausencia de usuario/rutas de app en el host, directorios del stack con propietario `10001:10001` y runtime ASP.NET Core 10 dentro de la imagen.
- `01-postgres.sh`: contenedor `postgres` existente, generacion de contrasena en el servidor, creacion idempotente del rol `mextream` y de las bases `mextream` y `mextream_test` UTF8, conexion de prueba del rol a ambas bases en loopback y `.env` con permisos 600.
- `02-firewall-tls.sh`: valida que la IP de publicacion pertenece al servidor, no toca UFW, genera o conserva el certificado en `tls/`, fija permisos (clave 600), guarda la huella SHA-256 y levanta `mextream-hub` con Docker Compose.
- `03-verify.sh`: valida todo lo anterior, el contenedor, su salud, politica `unless-stopped`, usuario no root, ausencia de unidad systemd, bases y logins, certificado y que el 5081 no se publique en direccion comodin.

## Que hacer si un paso falla

- **Falla `00`:** revisar que el host sea Ubuntu 24.04, que NTP este sincronizado y que Docker/Compose funcionen. Si existe usuario `mextream` o rutas `/opt/mextream` o `/etc/mextream`, no continuar: esta fase no las crea ni las elimina; avisar al dueno.
- **Falla `01`:** confirmar que el contenedor `postgres` este sano y que la IP pasada exista en una interfaz del servidor. Si una base o el rol ya existen, el script es idempotente y no los borra; si el login falla, revisar el `.env` del stack sin mostrar su contenido. No ejecutar `DROP DATABASE` ni tocar las bases de otros proyectos.
- **Falla `02`:** revisar que `.env` tenga `MEXTREAM_BIND_IP` valida y que `docker-compose.yml` tenga `network_mode: host` y `ASPNETCORE_URLS: "https://${MEXTREAM_BIND_IP}:5081"`. Si el contenedor no queda sano, revisar `docker logs mextream-hub` y `docker inspect mextream-hub`; no modificar ni reiniciar otros contenedores. El certificado se puede regenerar borrando solo `tls/fullchain.pem`, `tls/privkey.pem` y `tls/fingerprint.sha256` dentro del stack.
- **Falla `03`:** ejecutar la salida `[FAIL]` como diagnostico. Justo despues de un reinicio, Docker puede tardar en levantar todos los contenedores y PostgreSQL puede estar unos instantes en recuperacion (`the database system is in recovery mode`); esperar a que `docker ps` muestre `postgres` y `mextream-hub` como `healthy` y repetir `03-verify.sh` sin tocar configuracion. Para rehacer el contenedor exclusivo: `docker compose down` dentro de `docker-stacks/mextream` (solo afecta `mextream-hub`) y repetir `02`; nunca usar `docker system prune` ni tocar `postgres`, `vaultwarden` o `portainer`.

## Comprobacion tras reinicio (T-INT-01)

1. Reiniciar el servidor de forma controlada (`sudo systemctl reboot`) sin modificar archivos ni configuracion.
2. Esperar a que el servidor vuelva por SSH, a que NTP vuelva a marcar sincronizacion y a que `docker ps` muestre sanos los contenedores preexistentes y `mextream-hub`.
3. Confirmar que `postgres`, `vaultwarden`, `portainer` (los que ya existian desplegados) y `mextream-hub` conservan su ID, arrancan solos con su politica `unless-stopped` y quedan sanos. Si un directorio de `docker-stacks` no tenia contenedor desplegado antes del reinicio, no se crea ni se modifica. Importante: `unless-stopped` no rearranca un contenedor que se detuvo manualmente con `docker stop`; si se detuvo para una prueba, iniciarlo antes del reinicio o el contenedor permanecera detenido tras el arranque.
4. Confirmar que dentro de `mextream-hub` no hay ningun proceso escuchando en el 5081 (la app llega en HW-F01); solo existe la publicacion del puerto en la IP LAN hecha por Docker.
5. Repetir `sudo bash 03-verify.sh` y comprobar que termina sin `[FAIL]`. El resultado esperado es el mismo que antes del reinicio, incluida la huella de TLS registrada en la tarea.
6. La hora debe seguir sincronizada por NTP y el host debe seguir sin usuario `mextream` ni rutas `/opt/mextream` o `/etc/mextream`.

## Estado de integracion

- `T-INT-01` y `T-INT-02`: ejecutadas y verificadas tras el reinicio completo del servidor.
- `T-FE-02`: completada por Frontend (0 secretos en `01_mextream_windows`).
- `T-FE-01`: pendiente y fuera del alcance de esta fase; el puerto 5432 del contenedor `postgres` preexistente ya era alcanzable desde la LAN y no se modifico ese contenedor ni la red por orden expresa del dueno.
- Al terminar la fase, la huella SHA-256 registrada en `fase0_hub_win_task.md` es la que deben fijar los clientes en HW-F08; no hay secretos ni IP en el repositorio.
