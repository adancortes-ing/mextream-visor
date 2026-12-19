#!/usr/bin/env bash
# HW-F00 - T-BE-04, T-BE-05 y T-BE-06 adaptados a las decisiones del dueno:
# no se toca UFW ni se instala systemd; el contenedor se publica solo en la IP
# LAN, el certificado vive en los volumenes del stack y Docker gestiona el Hub.
set -euo pipefail

OWNER_USER="${SUDO_USER:-${USER}}"
OWNER_GROUP="$(id -gn "${OWNER_USER}")"
STACK_DIR="${MEXTREAM_STACK_DIR:-/home/${OWNER_USER}/docker-stacks/mextream}"
ENV_FILE="${STACK_DIR}/.env"
TLS_DIR="${STACK_DIR}/tls"
APP_UID=10001
APP_GID=10001

if [[ "${EUID}" -ne 0 ]]; then
    echo "[ERROR] Ejecutar con sudo para ajustar permisos del stack y del certificado." >&2
    exit 1
fi
if [[ ! -f "${ENV_FILE}" || ! -f "${STACK_DIR}/docker-compose.yml" ]]; then
    echo "[ERROR] Faltan archivos del stack; ejecutar 00-system-base.sh y 01-postgres.sh." >&2
    exit 1
fi

BIND_IP="$(sed -n 's/^MEXTREAM_BIND_IP=//p' "${ENV_FILE}" | tail -n 1)"
if [[ ! "${BIND_IP}" =~ ^([0-9]{1,3}\.){3}[0-9]{1,3}$ || "${BIND_IP}" == "0.0.0.0" ]]; then
    echo "[ERROR] MEXTREAM_BIND_IP invalida en ${ENV_FILE}." >&2
    exit 1
fi
if ! hostname -I | tr ' ' '\n' | grep -qx "${BIND_IP}"; then
    echo "[ERROR] La IP de publicacion no pertenece al servidor." >&2
    exit 1
fi
if ! grep -q 'network_mode: host' "${STACK_DIR}/docker-compose.yml" || \
   ! grep -q 'ASPNETCORE_URLS: "https://\${MEXTREAM_BIND_IP}:5081"' "${STACK_DIR}/docker-compose.yml"; then
    echo "[ERROR] El compose no publica el 5081 solo en la IP LAN configurada." >&2
    exit 1
fi

# UFW no se modifica en esta fase: el servidor es compartido y ya tiene servicios activos.
echo "[OK] UFW no se modifica (decision del dueno para servidor compartido)"

echo "[..] Generando certificado autofirmado dentro del stack"
install -d -m 750 -o "${APP_UID}" -g "${APP_GID}" "${TLS_DIR}"
if [[ ! -s "${TLS_DIR}/privkey.pem" || ! -s "${TLS_DIR}/fullchain.pem" ]]; then
    openssl req -x509 -newkey rsa:2048 -nodes -sha256 -days 825 \
        -keyout "${TLS_DIR}/privkey.pem" \
        -out "${TLS_DIR}/fullchain.pem" \
        -subj "/CN=MeXtream Visor Hub" \
        -addext "subjectAltName=IP:${BIND_IP}" \
        -addext "keyUsage=critical,digitalSignature,keyEncipherment" \
        -addext "extendedKeyUsage=serverAuth" >/dev/null 2>&1
    echo "[OK] Certificado autofirmado generado en ${TLS_DIR}"
else
    echo "[OK] Certificado existente conservado en ${TLS_DIR}"
fi
chown "${APP_UID}:${APP_GID}" "${TLS_DIR}/privkey.pem" "${TLS_DIR}/fullchain.pem"
chmod 600 "${TLS_DIR}/privkey.pem"
chmod 644 "${TLS_DIR}/fullchain.pem"
FINGERPRINT="$(openssl x509 -in "${TLS_DIR}/fullchain.pem" -noout -fingerprint -sha256 | cut -d= -f2-)"
if ! openssl x509 -in "${TLS_DIR}/fullchain.pem" -noout -ext subjectAltName | grep -q 'IP Address'; then
    echo "[ERROR] El certificado no contiene SAN de tipo IP." >&2
    exit 1
fi
printf '%s\n' "${FINGERPRINT}" > "${STACK_DIR}/tls/fingerprint.sha256"
chown "${OWNER_USER}:${OWNER_GROUP}" "${STACK_DIR}/tls/fingerprint.sha256"
chmod 644 "${STACK_DIR}/tls/fingerprint.sha256"
echo "[OK] Huella SHA-256 del certificado: ${FINGERPRINT}"

chown -R "${APP_UID}:${APP_GID}" "${STACK_DIR}/hub" "${STACK_DIR}/data" "${TLS_DIR}"
chmod 750 "${STACK_DIR}/hub" "${STACK_DIR}/data" "${TLS_DIR}"

echo "[..] Levantando el contenedor exclusivo con Docker Compose"
cd "${STACK_DIR}"
docker compose up -d --no-build >/dev/null

for _ in $(seq 1 30); do
    status="$(docker inspect -f '{{.State.Status}}' mextream-hub 2>/dev/null || true)"
    health="$(docker inspect -f '{{if .State.Health}}{{.State.Health.Status}}{{else}}none{{end}}' mextream-hub 2>/dev/null || true)"
    if [[ "${status}" == "running" && ( "${health}" == "healthy" || "${health}" == "none" ) ]]; then
        break
    fi
    sleep 2
done
status="$(docker inspect -f '{{.State.Status}}' mextream-hub 2>/dev/null || true)"
health="$(docker inspect -f '{{if .State.Health}}{{.State.Health.Status}}{{else}}none{{end}}' mextream-hub 2>/dev/null || true)"
if [[ "${status}" != "running" || ( "${health}" != "healthy" && "${health}" != "none" ) ]]; then
    echo "[ERROR] El contenedor mextream-hub no quedo sano (estado=${status}, salud=${health})." >&2
    exit 1
fi
echo "[OK] Contenedor mextream-hub corriendo y sano (Docker, restart unless-stopped)"
echo "[OK] T-BE-04, T-BE-05 y T-BE-06 (adaptadas) completadas"
