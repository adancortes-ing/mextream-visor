#!/usr/bin/env bash
# HW-F00 - T-BE-07: verificacion integral sin imprimir IP ni secretos.
set -euo pipefail

OWNER_USER="${SUDO_USER:-${USER}}"
STACK_DIR="${MEXTREAM_STACK_DIR:-/home/${OWNER_USER}/docker-stacks/mextream}"
ENV_FILE="${STACK_DIR}/.env"
FAILS=0

ok() { echo "[OK] $*"; }
bad() { echo "[FAIL] $*"; FAILS=$((FAILS + 1)); }

. /etc/os-release
if [[ "${ID:-}" == "ubuntu" && "${VERSION_ID:-}" == "24.04" ]]; then
    ok "Sistema Ubuntu 24.04 LTS"
else
    bad "Sistema distinto de Ubuntu 24.04"
fi

if [[ "$(timedatectl show -p NTPSynchronized --value 2>/dev/null || true)" == "yes" ]]; then
    ok "Reloj sincronizado por NTP"
else
    bad "Reloj sin sincronizacion NTP"
fi

# Decision del dueno: el host no recibe usuario ni carpetas de la app.
if id mextream >/dev/null 2>&1; then
    bad "Existe usuario mextream en el host (no debe crearse en esta fase)"
else
    ok "Sin usuario mextream en el host"
fi
if [[ -e /opt/mextream || -e /etc/mextream ]]; then
    bad "Existen /opt/mextream o /etc/mextream en el host (no deben crearse)"
else
    ok "Sin /opt/mextream ni /etc/mextream en el host"
fi

for path in "${STACK_DIR}/docker-compose.yml" "${STACK_DIR}/Dockerfile" "${ENV_FILE}" \
            "${STACK_DIR}/hub" "${STACK_DIR}/data" "${STACK_DIR}/data/backups" "${STACK_DIR}/tls"; do
    if [[ -e "${path}" ]]; then
        ok "Existe ${path#${STACK_DIR}/}"
    else
        bad "Falta ${path#${STACK_DIR}/}"
    fi
done
if [[ -f "${ENV_FILE}" && "$(stat -c '%a' "${ENV_FILE}")" == "600" ]]; then
    ok ".env del stack con permisos 600"
else
    bad ".env del stack ausente o con permisos distintos de 600"
fi

RUNTIMES="$(docker run --rm --entrypoint dotnet mextream-hub:runtime-10 --list-runtimes 2>/dev/null || true)"
if grep -q '^Microsoft\.AspNetCore\.App 10\.' <<<"${RUNTIMES}"; then
    ok "Runtime ASP.NET Core 10 en la imagen del contenedor"
else
    bad "Runtime ASP.NET Core 10 ausente en la imagen"
fi

if [[ "$(docker inspect -f '{{.State.Status}}' mextream-hub 2>/dev/null || true)" == "running" ]]; then
    ok "Contenedor mextream-hub en estado running"
else
    bad "Contenedor mextream-hub no esta running"
fi
if [[ "$(docker inspect -f '{{if .State.Health}}{{.State.Health.Status}}{{else}}none{{end}}' mextream-hub 2>/dev/null || true)" == "healthy" ]]; then
    ok "Salud del contenedor mextream-hub: healthy"
else
    bad "Contenedor mextream-hub sin salud healthy"
fi
if [[ "$(docker inspect -f '{{.HostConfig.RestartPolicy.Name}}' mextream-hub 2>/dev/null || true)" == "unless-stopped" ]]; then
    ok "Politica de reinicio Docker: unless-stopped (sin systemd en el host)"
else
    bad "Politica de reinicio de mextream-hub distinta de unless-stopped"
fi
if [[ "$(docker inspect -f '{{.Config.User}}' mextream-hub 2>/dev/null || true)" == "10001:10001" ]]; then
    ok "Contenedor ejecutado con usuario no root (10001:10001)"
else
    bad "Usuario del contenedor distinto del usuario de servicio esperado"
fi
if systemctl list-unit-files mextream-hub.service 2>/dev/null | grep -q '^mextream-hub\.service'; then
    bad "Existe unidad systemd mextream-hub.service en el host (no debe instalarse)"
else
    ok "Sin unidad systemd mextream-hub.service en el host"
fi

if docker exec postgres pg_isready -h 127.0.0.1 -p 5432 >/dev/null 2>&1; then
    ok "PostgreSQL acepta conexiones en loopback dentro del contenedor"
else
    bad "PostgreSQL no responde en loopback"
fi
DBS="$(docker exec -i postgres sh -c 'psql -U "$POSTGRES_USER" -d postgres -At' <<'SQL'
SELECT datname || ':' || pg_get_userbyid(datdba) FROM pg_database WHERE datname IN ('mextream','mextream_test') ORDER BY 1;
SQL
)"
if grep -qx 'mextream:mextream' <<<"${DBS}" && grep -qx 'mextream_test:mextream' <<<"${DBS}"; then
    ok "Bases mextream y mextream_test existen con propietario mextream"
else
    bad "Bases mextream/mextream_test ausentes o con propietario incorrecto"
fi

DB_PASSWORD="$(sed -n 's/^MEXTREAM_DB_PASSWORD=//p' "${ENV_FILE}" 2>/dev/null | tail -n 1)"
for db in mextream mextream_test; do
    RESULT="$(printf '%s\n' "${DB_PASSWORD}" | docker exec -i postgres sh -c 'read -r pw; PGPASSWORD="$pw" psql -h 127.0.0.1 -U mextream -d "$1" -Atc "select current_database()"' -- "${db}" 2>/dev/null || true)"
    if [[ "${RESULT}" == "${db}" ]]; then
        ok "Login del rol mextream en ${db} verificado"
    else
        bad "Login del rol mextream en ${db} fallo"
    fi
done

TLS_DIR="${STACK_DIR}/tls"
if [[ -f "${TLS_DIR}/fullchain.pem" && -f "${TLS_DIR}/privkey.pem" ]]; then
    if [[ "$(stat -c '%a' "${TLS_DIR}/privkey.pem")" == "600" ]]; then
        ok "Clave privada TLS con permisos 600"
    else
        bad "Clave privada TLS sin permisos 600"
    fi
    if openssl x509 -in "${TLS_DIR}/fullchain.pem" -checkend 86400 -noout >/dev/null 2>&1; then
        ok "Certificado TLS vigente"
    else
        bad "Certificado TLS caducado o invalido"
    fi
    FP_NOW="$(openssl x509 -in "${TLS_DIR}/fullchain.pem" -noout -fingerprint -sha256 | cut -d= -f2-)"
    if [[ -f "${TLS_DIR}/fingerprint.sha256" && "${FP_NOW}" == "$(tr -d '\r\n' < "${TLS_DIR}/fingerprint.sha256")" ]]; then
        ok "Huella SHA-256 del certificado: ${FP_NOW}"
    else
        bad "Huella del certificado no coincide con la registrada"
    fi
else
    bad "Certificado TLS ausente en los volumenes del stack"
fi

BIND_IP="$(sed -n 's/^MEXTREAM_BIND_IP=//p' "${ENV_FILE}" 2>/dev/null | tail -n 1)"
NET_MODE="$(docker inspect -f '{{.HostConfig.NetworkMode}}' mextream-hub 2>/dev/null || true)"
LISTEN_ADDR="$(ss -ltnH 'sport = :5081' 2>/dev/null | awk '{print $4}' | head -n 1 || true)"
if [[ "${NET_MODE}" == "host" && "${LISTEN_ADDR}" == "${BIND_IP}:5081" ]]; then
    ok "Puerto 5081 publicado solo en la IP LAN configurada (no en 0.0.0.0)"
else
    bad "El puerto 5081 no esta publicado exclusivamente en la IP LAN configurada"
fi

if ss -ltnH 'sport = :5081' 2>/dev/null | grep -q '0\.0\.0\.0:5081\|\*:5081\|\[::\]:5081'; then
    bad "Existe escucha del 5081 en direccion comodin"
else
    ok "Sin escucha del 5081 en 0.0.0.0 ni ::"
fi

if [[ "${FAILS}" -eq 0 ]]; then
    echo "[OK] Verificacion HW-F00 completada sin fallos"
    exit 0
fi
echo "[FAIL] Verificacion HW-F00 con ${FAILS} fallo(s)"
exit 1
