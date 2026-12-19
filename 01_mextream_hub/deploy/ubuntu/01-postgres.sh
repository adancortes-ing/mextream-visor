#!/usr/bin/env bash
# HW-F00 - T-BE-03 adaptado a la decision del dueno:
# crear solo rol mextream y bases mextream / mextream_test dentro del
# contenedor postgres existente, sin tocar las otras bases ni el contenedor.
set -euo pipefail

OWNER_USER="${SUDO_USER:-${USER}}"
OWNER_GROUP="$(id -gn "${OWNER_USER}")"
STACK_DIR="${MEXTREAM_STACK_DIR:-/home/${OWNER_USER}/docker-stacks/mextream}"
ENV_FILE="${STACK_DIR}/.env"
DB_NAME="mextream"
DB_TEST_NAME="mextream_test"
DB_ROLE="mextream"

if [[ "${EUID}" -ne 0 ]]; then
    echo "[ERROR] Ejecutar con sudo para escribir el .env del stack con permisos 600." >&2
    exit 1
fi

if ! docker ps --format '{{.Names}}' | grep -qx 'postgres'; then
    echo "[ERROR] No esta corriendo el contenedor postgres existente; no se instala PostgreSQL en el host." >&2
    exit 1
fi
if [[ ! -d "${STACK_DIR}" ]]; then
    echo "[ERROR] Falta ${STACK_DIR}; ejecutar primero 00-system-base.sh." >&2
    exit 1
fi

umask 077
touch "${ENV_FILE}"
chown "${OWNER_USER}:${OWNER_GROUP}" "${ENV_FILE}"
chmod 600 "${ENV_FILE}"

DB_PASSWORD="$(sed -n 's/^MEXTREAM_DB_PASSWORD=//p' "${ENV_FILE}" | tail -n 1)"
if [[ -z "${DB_PASSWORD}" ]]; then
    DB_PASSWORD="$(openssl rand -hex 24)"
    echo "[OK] Contrasena del rol ${DB_ROLE} generada en el servidor"
fi

EXISTING_BIND="$(sed -n 's/^MEXTREAM_BIND_IP=//p' "${ENV_FILE}" | tail -n 1)"
BIND_IP="${MEXTREAM_BIND_IP:-${EXISTING_BIND}}"
if [[ -z "${BIND_IP}" ]]; then
    echo "[ERROR] Falta la IP LAN del servidor. Ejecutar con MEXTREAM_BIND_IP=<ip-lan> o dejarla en ${ENV_FILE}." >&2
    exit 1
fi
if [[ ! "${BIND_IP}" =~ ^([0-9]{1,3}\.){3}[0-9]{1,3}$ || "${BIND_IP}" == "0.0.0.0" ]]; then
    echo "[ERROR] MEXTREAM_BIND_IP debe ser una IPv4 valida distinta de 0.0.0.0." >&2
    exit 1
fi
if ! hostname -I | tr ' ' '\n' | grep -qx "${BIND_IP}"; then
    echo "[ERROR] MEXTREAM_BIND_IP no corresponde a ninguna interfaz del servidor." >&2
    exit 1
fi

TMP_ENV="$(mktemp "${STACK_DIR}/.env.XXXXXX")"
cat >"${TMP_ENV}" <<EOF
MEXTREAM_BIND_IP=${BIND_IP}
MEXTREAM_DB_HOST=${BIND_IP}
MEXTREAM_DB_PORT=5432
MEXTREAM_DB_USER=${DB_ROLE}
MEXTREAM_DB_PASSWORD=${DB_PASSWORD}
MEXTREAM_DB_NAME=${DB_NAME}
MEXTREAM_DB_TEST_NAME=${DB_TEST_NAME}
ConnectionStrings__Mextream=Host=${BIND_IP};Port=5432;Database=${DB_NAME};Username=${DB_ROLE};Password=${DB_PASSWORD}
ConnectionStrings__MextreamTest=Host=${BIND_IP};Port=5432;Database=${DB_TEST_NAME};Username=${DB_ROLE};Password=${DB_PASSWORD}
EOF
chown "${OWNER_USER}:${OWNER_GROUP}" "${TMP_ENV}"
chmod 600 "${TMP_ENV}"
mv "${TMP_ENV}" "${ENV_FILE}"
echo "[OK] ${ENV_FILE} escrito con permisos 600 (sin imprimir secretos)"

echo "[..] Creando rol ${DB_ROLE} en el contenedor postgres"
ROLE_EXISTS="$(docker exec -i postgres sh -c 'psql -U "$POSTGRES_USER" -d postgres -At' <<SQL
SELECT 1 FROM pg_roles WHERE rolname='${DB_ROLE}';
SQL
)"
if [[ "${ROLE_EXISTS}" != "1" ]]; then
    docker exec -i postgres sh -c 'psql -v ON_ERROR_STOP=1 -U "$POSTGRES_USER" -d postgres' >/dev/null <<SQL
CREATE ROLE ${DB_ROLE} LOGIN PASSWORD '${DB_PASSWORD}';
SQL
    echo "[OK] Rol ${DB_ROLE} creado"
else
    echo "[OK] Rol ${DB_ROLE} ya existia; no se modifico"
fi

ensure_db() {
    local name="$1"
    local exists
    exists="$(docker exec -i postgres sh -c 'psql -U "$POSTGRES_USER" -d postgres -At' <<SQL
SELECT 1 FROM pg_database WHERE datname='${name}';
SQL
)"
    if [[ "${exists}" != "1" ]]; then
        docker exec -i postgres sh -c 'psql -v ON_ERROR_STOP=1 -U "$POSTGRES_USER" -d postgres' >/dev/null <<SQL
CREATE DATABASE ${name} OWNER ${DB_ROLE} ENCODING 'UTF8' TEMPLATE template0;
SQL
        echo "[OK] Base ${name} creada con propietario ${DB_ROLE}"
    else
        echo "[OK] Base ${name} ya existia; no se modifico"
    fi
}

echo "[..] Asegurando bases ${DB_NAME} y ${DB_TEST_NAME}"
ensure_db "${DB_NAME}"
ensure_db "${DB_TEST_NAME}"

for db in "${DB_NAME}" "${DB_TEST_NAME}"; do
    RESULT="$(printf '%s\n' "${DB_PASSWORD}" | docker exec -i postgres sh -c 'read -r pw; PGPASSWORD="$pw" psql -h 127.0.0.1 -U mextream -d "$1" -Atc "select current_database()"' -- "${db}")"
    if [[ "${RESULT}" != "${db}" ]]; then
        echo "[ERROR] No se pudo autenticar el rol ${DB_ROLE} en la base ${db}." >&2
        exit 1
    fi
    echo "[OK] Conexion de ${DB_ROLE} a ${db} verificada en loopback"
done

echo "[OK] T-BE-03 (adaptada) completada"
