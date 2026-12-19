#!/usr/bin/env bash
# HW-F00 - T-BE-01 y T-BE-02 adaptados a la decision del dueno:
# el host no se modifica (sin apt, sin usuario mextream, sin /opt ni /etc),
# el runtime ASP.NET Core 10 vive en la imagen del contenedor exclusivo.
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
OWNER_USER="${SUDO_USER:-${USER}}"
OWNER_GROUP="$(id -gn "${OWNER_USER}")"
STACK_DIR="${MEXTREAM_STACK_DIR:-/home/${OWNER_USER}/docker-stacks/mextream}"
APP_UID=10001
APP_GID=10001

if [[ "${EUID}" -ne 0 ]]; then
    echo "[ERROR] Ejecutar con sudo (solo para crear directorios y permisos del stack)." >&2
    exit 1
fi

echo "[..] Comprobando Ubuntu 24.04 y NTP"
. /etc/os-release
if [[ "${ID:-}" != "ubuntu" || "${VERSION_ID:-}" != "24.04" ]]; then
    echo "[ERROR] Se esperaba Ubuntu 24.04 y se encontro ${PRETTY_NAME:-desconocido}." >&2
    exit 1
fi
if [[ "$(timedatectl show -p NTP --value 2>/dev/null || true)" != "yes" ]]; then
    echo "[ERROR] NTP no esta habilitado en el host." >&2
    exit 1
fi
if [[ "$(timedatectl show -p NTPSynchronized --value 2>/dev/null || true)" != "yes" ]]; then
    echo "[ERROR] El reloj del host no esta sincronizado por NTP." >&2
    exit 1
fi
echo "[OK] Ubuntu 24.04 y NTP sincronizado"

echo "[..] Comprobando Docker, Compose y archivos de plantilla"
command -v docker >/dev/null 2>&1 || { echo "[ERROR] Docker no esta instalado." >&2; exit 1; }
docker compose version >/dev/null 2>&1 || { echo "[ERROR] Docker Compose no esta disponible." >&2; exit 1; }
for required in Dockerfile docker-compose.yml mextream.env.example 01-postgres.sh 02-firewall-tls.sh 03-verify.sh; do
    if [[ ! -f "${SCRIPT_DIR}/${required}" ]]; then
        echo "[ERROR] Falta la plantilla ${required} junto al script." >&2
        exit 1
    fi
done

# Decision del dueno: el host compartido no recibe usuario, carpetas /opt ni /etc.
if id mextream >/dev/null 2>&1; then
    echo "[ERROR] Existe un usuario mextream en el host; esta fase no debe crearlo ni modificarlo." >&2
    exit 1
fi
if [[ -e /opt/mextream || -e /etc/mextream ]]; then
    echo "[ERROR] Existen rutas /opt/mextream o /etc/mextream en el host; esta fase no las gestiona." >&2
    exit 1
fi
echo "[OK] Host sin usuario mextream ni rutas /opt/mextream o /etc/mextream"

echo "[..] Creando directorios del stack en ${STACK_DIR}"
install -d -m 755 -o "${OWNER_USER}" -g "${OWNER_GROUP}" "${STACK_DIR}"
install -d -m 750 -o "${APP_UID}" -g "${APP_GID}" \
    "${STACK_DIR}/hub" \
    "${STACK_DIR}/data" \
    "${STACK_DIR}/data/backups" \
    "${STACK_DIR}/tls"

install -m 644 -o "${OWNER_USER}" -g "${OWNER_GROUP}" "${SCRIPT_DIR}/Dockerfile" "${STACK_DIR}/Dockerfile"
install -m 644 -o "${OWNER_USER}" -g "${OWNER_GROUP}" "${SCRIPT_DIR}/docker-compose.yml" "${STACK_DIR}/docker-compose.yml"

echo "[..] Construyendo la imagen con el runtime ASP.NET Core 10"
docker build -t mextream-hub:runtime-10 -f "${STACK_DIR}/Dockerfile" "${STACK_DIR}" >/dev/null

RUNTIMES="$(docker run --rm --entrypoint dotnet mextream-hub:runtime-10 --list-runtimes)"
if ! grep -q '^Microsoft\.AspNetCore\.App 10\.' <<<"${RUNTIMES}"; then
    echo "[ERROR] La imagen no contiene el runtime ASP.NET Core 10." >&2
    exit 1
fi
echo "[OK] Runtime ASP.NET Core 10 presente en la imagen del contenedor"

echo "[OK] T-BE-01 y T-BE-02 (adaptadas) completadas"
